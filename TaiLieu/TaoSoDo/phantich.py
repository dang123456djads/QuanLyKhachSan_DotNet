import os
os.chdir(os.path.dirname(os.path.abspath(__file__)))
# Phân tích mã nguồn C# của dự án -> code.json (hàm, lời gọi, truy vấn CSDL, control, sự kiện)
import re, os, json, sys, glob
sys.stdout.reconfigure(encoding='utf-8')
ROOT = '../../QuanLyKhachSan'
SQL = '../../Database/QuanLyKhachSan.sql'

files = {}
for f in sorted(glob.glob(ROOT + '/**/*.cs', recursive=True)):
    rel = os.path.relpath(f, ROOT).replace('\\', '/')
    if rel.startswith(('obj/', 'bin/', 'Properties/')): continue
    files[rel] = open(f, encoding='utf-8-sig').read().splitlines()
for extra in ('QuanLyKhachSan.csproj','appsettings.json'):
    files[extra] = open(ROOT + '/' + extra, encoding='utf-8-sig').read().splitlines()
files['Database/QuanLyKhachSan.sql'] = open(SQL, encoding='utf-8-sig').read().splitlines()

def strip_line(s):
    """Bỏ chuỗi và chú thích để đếm ngoặc / tìm lời gọi cho chuẩn."""
    out = []; i = 0; n = len(s)
    while i < n:
        c = s[i]
        if s.startswith('//', i): break
        if c == '"' or (c in '$@' and i + 1 < n and s[i+1] == '"') or s.startswith('$@"', i) or s.startswith('@$"', i):
            j = s.index('"', i) + 1
            verb = '@' in s[i:j]
            while j < n:
                if s[j] == '\\' and not verb: j += 2; continue
                if s[j] == '"':
                    if verb and j + 1 < n and s[j+1] == '"': j += 2; continue
                    break
                j += 1
            out.append('""'); i = j + 1; continue
        if c == "'" and i + 2 < n:
            j = i + 1
            if s[j] == '\\': j += 1
            j += 1
            if j < n and s[j] == "'": out.append("' '"); i = j + 1; continue
        out.append(c); i += 1
    return ''.join(out)

KW = {'if','for','foreach','while','switch','return','new','using','catch','lock','else','throw','nameof','typeof','sizeof','await','base','this','get','set','when','var','in','is','as','default'}
SIG = re.compile(r'^\s*((?:public|private|protected|internal|static|override|virtual|async|readonly|partial|sealed|abstract|new|extern|unsafe)\s+)*'
                 r'(?:([\w<>\[\],\?\.]+(?:\s*<[^()]*>)?\??)\s+)?(\w+)\s*(\(|$|\{|=>)')
CLS = re.compile(r'^\s*(?:public|internal|private)?\s*(?:static\s+|partial\s+|sealed\s+|abstract\s+)*(class|struct|record|enum|interface)\s+(\w+)')

members = []   # danh sách hàm/thuộc tính
classes = {}   # tên lớp -> {file, start, end, base}
for rel, lines in files.items():
    if not rel.endswith('.cs'): continue
    clean = [strip_line(l) for l in lines]
    # tìm lớp
    depth = 0; stack = []
    for i, l in enumerate(clean):
        m = CLS.match(l)
        if m:
            base = re.search(r':\s*([\w<>]+)', l)
            stack.append([m.group(2), depth, i, m.group(1), base.group(1) if base else None])
        depth += l.count('{') - l.count('}')
        while stack and depth <= stack[-1][1] and ('}' in l):
            name, d, s0, kind, base = stack.pop()
            c = classes.setdefault(name, {'parts': [], 'kind': kind, 'base': None})
            c['parts'].append({'file': rel, 'start': s0 + 1, 'end': i + 1})
            if base: c['base'] = base
    # tìm thành viên: duyệt theo độ sâu, thành viên nằm ở độ sâu = lớp + 1
    depth = 0
    cls_at = []
    i = 0
    taken_until = -1
    while i < len(clean):
        l = clean[i]
        m = CLS.match(l)
        if m: cls_at.append((m.group(2), depth))
        if i > taken_until and cls_at and depth == cls_at[-1][1] + 1:
            sm = SIG.match(l)
            if sm and sm.group(3) not in KW and not l.strip().startswith(('//', '[', 'case ', 'namespace')):
                ret, name, tail = sm.group(2), sm.group(3), sm.group(4)
                is_ctor = name == cls_at[-1][0]
                is_member = (ret is not None and ret not in KW and ret not in ('class','struct','enum','record','interface','namespace')) or is_ctor
                if is_member and not CLS.match(l):
                    # xác định phạm vi
                    j = i; kind = None
                    if tail == '(' :
                        # gom chữ ký tới ')' cân bằng
                        par = 0; k = i
                        while True:
                            par += clean[k].count('(') - clean[k].count(')')
                            if par <= 0: break
                            k += 1
                        rest = clean[k][clean[k].rfind(')')+1:] if k == i else clean[k]
                        # tìm { hoặc => hoặc ;
                        q = k; txt = clean[k][clean[k].rfind(')')+1:]
                        while '{' not in txt and '=>' not in txt and ';' not in txt and q + 1 < len(clean):
                            q += 1; txt = clean[q]
                        if '=>' in txt and ('{' not in txt or txt.index('=>') < txt.index('{')):
                            e = q
                            while ';' not in clean[e]: e += 1
                            kind = 'method'
                        elif '{' in txt:
                            d = 0; e = q
                            started = False
                            while True:
                                d += clean[e].count('{') - clean[e].count('}')
                                if clean[e].count('{'): started = True
                                if started and d <= 0: break
                                e += 1
                            kind = 'ctor' if is_ctor else 'method'
                        else:
                            e = q; kind = None  # khai báo trừu tượng
                    else:
                        # thuộc tính: '{' cùng dòng hoặc dòng sau, hoặc => biểu thức
                        q = i; txt = l[l.find(name)+len(name):]
                        if tail == '' and i + 1 < len(clean) and clean[i+1].strip().startswith('{'):
                            q = i + 1; txt = clean[q]
                        if '=>' in txt:
                            e = q
                            while ';' not in clean[e]: e += 1
                            kind = 'prop'
                        elif '{' in txt:
                            d = 0; e = q; started = False
                            while True:
                                d += clean[e].count('{') - clean[e].count('}')
                                if clean[e].count('{'): started = True
                                if started and d <= 0: break
                                e += 1
                            body = ' '.join(clean[q:e+1])
                            kind = 'prop' if re.search(r'\bget\s*[{;=]|\bset\s*[{;=]', body) else None
                        else:
                            e = i
                    if kind:
                        # bỏ auto-property đơn giản { get; set; } khỏi đồ thị gọi nhưng vẫn ghi nhận
                        body = ' '.join(clean[i:e+1])
                        auto = kind == 'prop' and re.fullmatch(r'.*\{\s*get;\s*(set;|private set;|init;)?\s*\}.*', body) is not None
                        # bắt đầu thực sự = dòng chú thích /// phía trên
                        s0 = i
                        while s0 - 1 >= 0 and lines[s0-1].strip().startswith(('///', '[')): s0 -= 1
                        doc = ' '.join(re.sub(r'</?\w+>', '', x.strip()[3:]).strip() for x in lines[s0:i] if x.strip().startswith('///')).strip()
                        members.append({'id': f'{cls_at[-1][0]}.{name}' , 'cls': cls_at[-1][0], 'name': name, 'kind': kind,
                                        'file': rel, 'start': i + 1, 'end': e + 1, 'docStart': s0 + 1,
                                        'sig': re.sub(r'\s+', ' ', l.strip()), 'xmldoc': doc, 'auto': auto,
                                        'ret': ret})
                        taken_until = e
        depth += l.count('{') - l.count('}')
        while cls_at and depth <= cls_at[-1][1] and '}' in l:
            cls_at.pop()
        i += 1

# Trùng tên (nạp chồng) -> thêm số dòng vào id
from collections import Counter
cnt = Counter(m['id'] for m in members)
for m in members:
    if cnt[m['id']] > 1: m['id'] = f"{m['id']}@{m['start']}"
byid = {m['id']: m for m in members}
by_cls_name = {}
for m in members: by_cls_name.setdefault((m['cls'], m['name']), []).append(m)

# Lớp nằm ở thư mục nào -> tầng
def layer(rel):
    top = rel.split('/')[0]
    return {'Forms': 'Form', 'Services': 'Service', 'Utils': 'Utils', 'Models': 'Model', 'DTO': 'DTO'}.get(top, 'App')
for m in members: m['layer'] = layer(m['file'])

# DbSet -> bảng
dbsets = {}
for l in files['Models/MyDbContext.cs']:
    mm = re.search(r'DbSet<(\w+)>\s+(\w+)', l)
    if mm: dbsets[mm.group(2)] = mm.group(1)

# Kiểu của các trường/biến trong từng lớp
known = set(classes)
def var_types(m, clean_all):
    t = {}
    # trường của lớp (mọi phần partial)
    for part in classes.get(m['cls'], {}).get('parts', []):
        for l in [strip_line(x) for x in files[part['file']][part['start']-1:part['end']]]:
            for mm in re.finditer(r'\b(\w+)\??\s+(_?\w+)\s*=\s*new\s*(\w*)\s*\(', l):
                ty = mm.group(3) or mm.group(1)
                if ty in known: t[mm.group(2)] = ty
            for mm in re.finditer(r'(?:private|public|protected|internal)\s+(?:readonly\s+|static\s+)*(\w+)\??\s+(_?\w+)\s*[;=]', l):
                if mm.group(1) in known: t.setdefault(mm.group(2), mm.group(1))
    for l in clean_all:
        for mm in re.finditer(r'\bvar\s+(\w+)\s*=\s*new\s+(\w+)\s*\(', l):
            if mm.group(2) in known: t[mm.group(1)] = mm.group(2)
        for mm in re.finditer(r'\b(\w+)\??\s+(\w+)\s*=\s*new\b', l):
            if mm.group(1) in known: t[mm.group(2)] = mm.group(1)
        for mm in re.finditer(r'\((?:[^()]*,\s*)?(\w+)\??\s+(\w+)\s*[,)]', l):
            if mm.group(1) in known: t.setdefault(mm.group(2), mm.group(1))
    return t

def nparams(sig):
    a = sig[sig.find('(')+1:sig.rfind(')')] if '(' in sig else ''
    if not a.strip(): return 0
    d = 0; n = 1
    for ch in a:
        if ch in '<([': d += 1
        elif ch in '>)]': d -= 1
        elif ch == ',' and d == 0: n += 1
    return n
def nargs(text_after_paren):
    d = 0; n = 0; seen = False
    for ch in text_after_paren:
        if ch in '([{': d += 1
        elif ch in ')]}':
            if d == 0: break
            d -= 1
        elif ch == ',' and d == 0: n += 1
        if not ch.isspace(): seen = True
        if ch == ')' and d < 0: break
    return n + 1 if text_after_paren.strip()[:1] not in (')',) else 0
def params(m):
    lines = files[m['file']][m['start']-1:m['end']]
    txt = ' '.join(strip_line(x) for x in lines)
    a = txt[txt.find('(')+1:]
    d = 0; out = ''; 
    for ch in a:
        if ch == '(': d += 1
        elif ch == ')':
            if d == 0: break
            d -= 1
        out += ch
    parts = []; d = 0; cur = ''
    for ch in out:
        if ch in '<[(': d += 1
        elif ch in '>])': d -= 1
        if ch == ',' and d == 0: parts.append(cur); cur = ''
        else: cur += ch
    if cur.strip(): parts.append(cur)
    return [p.strip() for p in parts]
def pick(cands, after, self_id=None):
    if len(cands) <= 1: return cands
    k = nargs(after)
    first = re.match(r'\s*(\w+)', after); first = first.group(1) if first else ''
    def ok(c):
        ps = params(c); req = sum(1 for p in ps if '=' not in p)
        return req <= k <= len(ps)
    good = [c for c in cands if c['id'] != self_id and ok(c)] or [c for c in cands if c['id'] != self_id] or cands
    if len(good) > 1:
        good.sort(key=lambda c: 0 if (params(c)[:1] and ('MyDbContext' in params(c)[0])) == (first == 'db') else 1)
    return good
def resolve(cls, name):
    """Tìm thành viên theo lớp, đi ngược lên lớp cha nếu có."""
    c = cls
    while c:
        if (c, name) in by_cls_name: return by_cls_name[(c, name)]
        c = classes.get(c, {}).get('base')
    return []

LINQ_OPS = ['Where','Select','SelectMany','OrderBy','OrderByDescending','ThenBy','ThenByDescending','GroupBy','Join','Include','Any','All','Count','Sum','Max','Min','Average','First','FirstOrDefault','Single','SingleOrDefault','Find','ToList','ToDictionary','Distinct','Skip','Take','Contains','AsQueryable','AsNoTracking','Add','AddRange','Remove','RemoveRange','Update','SaveChanges','BeginTransaction','Commit','Rollback','ExecuteDelete','ExecuteUpdate','Exists','Last','LastOrDefault']
WRITE_OPS = {'Add','AddRange','Remove','RemoveRange','Update','SaveChanges','ExecuteDelete','ExecuteUpdate','Commit'}

for m in members:
    lines = files[m['file']][m['start']-1:m['end']]
    clean = [strip_line(x) for x in lines]
    vt = var_types(m, clean)
    calls = []; db = []; events = []
    uses_db = any('MyDbContext' in x for x in clean) or re.search(r'MyDbContext\s+db', m['sig'] or '') is not None
    # hàm cục bộ (local function) để không nhầm
    for k, l in enumerate(clean):
        ln = m['start'] + k
        if k == 0 and m['kind'] != 'prop':
            l = l[l.find('(')+1:] if '(' in l else ''   # bỏ tên hàm trên dòng chữ ký
        seen = set()
        # new X(...)
        for mm in re.finditer(r'\bnew\s+(\w+)\s*\(', l):
            ty = mm.group(1)
            if ty == 'MyDbContext':
                oc = resolve('MyDbContext', 'OnConfiguring')
                if oc: calls.append({'line': ln, 'kind': 'call', 'target': oc[0]['id'], 'text': 'new MyDbContext()'})
                continue
            if ty in classes:
                ctors = resolve(ty, ty)
                tgt = ctors[0]['id'] if ctors else None
                calls.append({'line': ln, 'kind': 'new', 'cls': ty, 'target': tgt, 'text': f'new {ty}()'})
                ch = re.match(r'[^()]*\)\s*\.\s*(\w+)\s*\(', l[mm.end():])
                if ch:
                    tg2 = [t for t in resolve(ty, ch.group(1)) if not t['auto']]
                    if tg2: calls.append({'line': ln, 'kind': 'call', 'target': tg2[0]['id'], 'text': f'new {ty}().{ch.group(1)}'})
        # obj.Member( hoặc Class.Member
        for mm in re.finditer(r'\b(\w+)\s*(?:\?)?\.\s*(\w+)\b(\s*\()?', l):
            a, b, par = mm.group(1), mm.group(2), mm.group(3)
            ty = vt.get(a) or (a if a in classes else None)
            if a == 'this': ty = m['cls']
            if a == 'db' and b in dbsets:
                rest = l[mm.end():]
                kk = k
                while ';' not in rest and kk + 1 < len(clean) and kk - k < 25:
                    kk += 1; rest += ' ' + clean[kk]
                rest = rest[:rest.find(';')] if ';' in rest else rest
                ops = [o for o in re.findall(r'\.\s*(\w+)\s*\(', rest) if o in LINQ_OPS]
                qs = {'where': 'Where', 'join': 'Join', 'orderby': 'OrderBy', 'select': 'Select', 'group': 'GroupBy'}
                if re.search(r'\bfrom\s+\w+\s+in\s+db\.' + b, l) or re.search(r'\bjoin\s+\w+\s+in\s+db\.' + b, l):
                    head = ' '.join(clean[k:kk+1])
                    ops = [qs[w] for w in re.findall(r'\b(where|join|orderby|select|group)\b', head)] + ops
                    if re.search(r'\bjoin\s+\w+\s+in\s+db\.' + b, l): ops = ['Join']
                db.append({'line': ln, 'table': b, 'model': dbsets[b], 'ops': ops})
                continue
            if a == 'db' and b in ('SaveChanges','Database'):
                db.append({'line': ln, 'table': None, 'ops': ['SaveChanges' if b == 'SaveChanges' else 'BeginTransaction' if 'BeginTransaction' in l else 'Database']})
                continue
            if ty:
                tg = resolve(ty, b)
                tg = [t for t in tg if not t['auto']]
                if par: tg = pick(tg, l[mm.end():], m['id'])
                if tg and (par or tg[0]['kind'] == 'prop'):
                    key = (ln, tg[0]['id'])
                    if key not in seen:
                        seen.add(key)
                        calls.append({'line': ln, 'kind': 'call', 'target': tg[0]['id'], 'text': f'{a}.{b}'})
        # gọi trực tiếp Name( trong cùng lớp
        for mm in re.finditer(r'(?<![\.\w])(\w+)\s*\(', l):
            nm = mm.group(1)
            if nm in KW or nm == m['name'] and k == 0: continue
            tg = pick([t for t in resolve(m['cls'], nm) if t['kind'] in ('method',)], l[mm.end():], m['id'])
            if tg:
                key = (ln, tg[0]['id'])
                if key not in seen:
                    seen.add(key)
                    calls.append({'line': ln, 'kind': 'call', 'target': tg[0]['id'], 'text': nm + '()'})
        # thuộc tính cùng lớp có thân (vd DangXuat)
        # đăng ký sự kiện trong code: x.Click += Handler
        for mm in re.finditer(r'(\w+)\.(\w+)\s*\+=\s*(\w+)\s*;', l):
            tg = resolve(m['cls'], mm.group(3))
            events.append({'line': ln, 'ctrl': mm.group(1), 'event': mm.group(2), 'target': tg[0]['id'] if tg else None})
        # các dòng truy vấn tiếp theo (dòng nối .Where(...) của câu LINQ nhiều dòng, truy vấn dạng from ... in db.X)
        if uses_db and re.search(r'\b(SaveChanges|BeginTransaction|Commit|Rollback)\s*\(', l) and not any(d['line'] == ln for d in db):
            op = re.search(r'\b(SaveChanges|BeginTransaction|Commit|Rollback)\s*\(', l).group(1)
            db.append({'line': ln, 'table': None, 'ops': [op]})
    m['calls'] = calls; m['db'] = db; m['events'] = events
    m['usesDb'] = uses_db
    for d in db: d['write'] = any(o in WRITE_OPS for o in d['ops'])

# Người gọi
for m in members: m['callers'] = []
for m in members:
    for c in m['calls']:
        if c.get('target') in byid:
            byid[c['target']]['callers'].append({'from': m['id'], 'line': c['line']})
    for ev in m['events']:
        if ev['target'] in byid:
            byid[ev['target']]['callers'].append({'from': m['id'], 'line': ev['line'], 'event': f"{ev['ctrl']}.{ev['event']}"})

# ===== Designer: control, thuộc tính, sự kiện =====
forms = {}
for rel, lines in files.items():
    if not rel.endswith('.Designer.cs'): continue
    cls = os.path.basename(rel)[:-len('.Designer.cs')]
    ctrls = {}; order = []
    for i, l in enumerate(lines):
        mm = re.match(r'\s*(\w+)\s*=\s*new\s+([\w\.]+)\s*\(', l)
        if mm and mm.group(1) not in ('components','resources'):
            ctrls[mm.group(1)] = {'name': mm.group(1), 'type': mm.group(2).split('.')[-1], 'line': i + 1, 'props': {}, 'events': [], 'children': []}
            order.append(mm.group(1))
    for i, l in enumerate(lines):
        mm = re.match(r'\s*(?:this\.)?(\w+)\.(\w+)\s*\+=\s*(?:new\s+[\w\.]+\()?(?:this\.)?(\w+)\)?\s*;', l)
        if mm:
            owner = mm.group(1) if mm.group(1) in ctrls else cls
            tg = resolve(cls, mm.group(3))
            ev = {'event': mm.group(2), 'handler': mm.group(3), 'target': tg[0]['id'] if tg else None, 'line': i + 1}
            if owner == cls:
                forms.setdefault(cls, {}).setdefault('formEvents', []).append(ev)
            else:
                ctrls[owner]['events'].append(ev)
            continue
        mm = re.match(r'\s*(Load|FormClosing|FormClosed|Shown|Resize|KeyDown)\s*\+=\s*(?:this\.)?(\w+)\s*;', l)
        if mm:
            tg = resolve(cls, mm.group(2))
            forms.setdefault(cls, {}).setdefault('formEvents', []).append({'event': mm.group(1), 'handler': mm.group(2), 'target': tg[0]['id'] if tg else None, 'line': i + 1})
            if tg: tg[0]['callers'].append({'from': f'{cls}.InitializeComponent', 'line': i + 1, 'event': f"{cls}.{mm.group(1)}"})
            continue
        mm = re.match(r'\s*(\w+)\.(Text|PlaceholderText|Size|Location|Dock|Anchor|Maximum|Minimum|Interval|Increment|DecimalPlaces|ThousandsSeparator|ReadOnly|DropDownStyle|Font|BackColor|ForeColor|SelectionMode|Multiline|UseSystemPasswordChar|Checked|Visible|Enabled|Spring|AutoSize|Format|CustomFormat|ShowCheckBox|AllowUserToAddRows|MultiSelect|DataPropertyName|HeaderText)\s*=\s*(.+);\s*$', l)
        if mm and mm.group(1) in ctrls:
            v = mm.group(3).strip()
            ctrls[mm.group(1)]['props'][mm.group(2)] = v
        mm = re.match(r'\s*(\w+)\.(?:Controls\.Add|Items\.AddRange|DropDownItems\.AddRange|Columns\.AddRange|TabPages\.Add|Panel1\.Controls\.Add|Panel2\.Controls\.Add)\((.+)\);', l)
        if mm:
            kids = re.findall(r'\b(\w+)\b', mm.group(2))
            parent = mm.group(1)
            for k2 in kids:
                if k2 in ctrls and k2 != parent:
                    if parent in ctrls: ctrls[parent]['children'].append(k2)
                    ctrls[k2]['parent'] = parent
        mm = re.match(r'\s*Controls\.Add\((\w+)\);', l)
        if mm and mm.group(1) in ctrls: ctrls[mm.group(1)]['parent'] = cls
        mm = re.match(r'\s*(Text|ClientSize|Name)\s*=\s*(.+);', l)
        if mm: forms.setdefault(cls, {}).setdefault('props', {})[mm.group(1)] = mm.group(2)
    declared = set(re.findall(r'^\s*(?:private|public|protected|internal)\s+[\w\.<>]+\??\s+(\w+)\s*;', '\n'.join(lines), re.M))
    order = [o for o in order if o in declared]
    f = forms.setdefault(cls, {})
    f.update({'cls': cls, 'designer': rel, 'code': rel.replace('.Designer.cs', '.cs'), 'controls': [ctrls[o] for o in order]})
    f.setdefault('formEvents', [])

# Quan hệ bảng <-> hàm
tables = {}
for t, model in dbsets.items():
    sq = files['Database/QuanLyKhachSan.sql']
    st = next((i for i, l in enumerate(sq) if re.match(rf'\s*CREATE TABLE {t}\b', l)), None)
    en = st
    if st is not None:
        d = 0
        for k in range(st, len(sq)):
            d += sq[k].count('(') - sq[k].count(')')
            if d <= 0 and k > st: en = k; break
    mf = next((r for r in files if r.startswith('Models/') and r.endswith(f'/{model}.cs') or r == f'Models/{model}.cs'), None)
    tables[t] = {'name': t, 'model': model, 'modelFile': mf, 'sqlStart': st + 1 if st is not None else None, 'sqlEnd': en + 1 if en is not None else None, 'readers': [], 'writers': []}
for m in members:
    for d in m['db']:
        if d['table']:
            lst = tables[d['table']]['writers' if d['write'] else 'readers']
            if m['id'] not in lst: lst.append(m['id'])
    # bảng bị ghi gián tiếp qua SaveChanges sau khi sửa đối tượng
    if any('SaveChanges' in d['ops'] for d in m['db']):
        for d in m['db']:
            if d['table'] and m['id'] not in tables[d['table']]['writers']:
                mw = tables[d['table']].setdefault('maybeWrite', [])
                if m['id'] not in mw: mw.append(m['id'])

json.dump({'files': files, 'members': members, 'classes': classes, 'forms': forms, 'tables': tables, 'dbsets': dbsets},
          open('code.json', 'w', encoding='utf-8'), ensure_ascii=False)
print('members', len(members), 'forms', len(forms), 'tables', len(tables))
print('calls', sum(len(m['calls']) for m in members), 'db', sum(len(m['db']) for m in members))
nores = [ (m['id'], c['text']) for m in members for c in m['calls'] if not c.get('target')]
print('chua noi', nores[:20])
