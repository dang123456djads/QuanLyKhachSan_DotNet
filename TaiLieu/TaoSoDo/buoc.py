# Dựng "các bước" dễ đọc cho từng hàm: lời gọi hàm, hộp thông báo, kiểm tra (throw), truy vấn CSDL...
# Đọc data.json (từ ghep.py) -> ghi lại data.json có thêm m['desc'] và m['steps'].
import os, re, json, sys
os.chdir(os.path.dirname(os.path.abspath(__file__)))
sys.stdout.reconfigure(encoding='utf-8')
sys.path.insert(0, '.')
from mota import mo_ta
from phantich_util import strip_line

D = json.load(open('data.json', encoding='utf-8'))
files = D['files']; M = {m['id']: m for m in D['members']}
FORMCLS = {k for k, v in D['classes'].items() if v.get('base') in ('Form', 'UserControl')}
titles = {}
for c in D['doc']:
    if c.get('cls'): titles[c['cls']] = re.sub(r'^CHƯƠNG \d+\.\s*', '', c['title']).split(' – ')[0].strip().capitalize()

# Những hàm tiện ích chỉ làm nhiễu nếu hiện thành một bước
SKIP = {'Session.MaNV', 'Session.LaAdmin', 'Session.LaLeTan', 'Session.LaKeToan', 'HienThi.Ten', 'FormMain.DangXuat', 'FormKhachHang.MaKHVuaThem'}
MSG = {'CanhBao': ('warn', 'Hiện cảnh báo'), 'ThanhCong': ('ok', 'Báo thành công'), 'Loi': ('err', 'Hiện lỗi'), 'XacNhan': ('ask', 'Hỏi xác nhận (Yes/No)'), 'XuLyLoi': ('catch', 'Nếu có lỗi')}


def statement(lines, k):
    """Gom câu lệnh bắt đầu ở dòng k: tới dấu ; ở ngoài mọi ngoặc, hoặc tới { mở khối if/for/try..."""
    s = ''; j = k; depth = 0
    ctrl = re.match(r'\s*(if|else|for|foreach|while|try|catch|finally|do|switch|using\s*\()\b', strip_line(lines[k]))
    while j < len(lines):
        cl = strip_line(lines[j])
        s += ' ' + lines[j].strip()
        if ctrl and (cl.rstrip().endswith('{') or cl.rstrip().endswith(';')): break
        for ch in cl:
            if ch in '({': depth += 1
            elif ch in ')}': depth -= 1
            elif ch == ';' and depth <= 0: return s.strip(), j
        if depth < 0: break
        j += 1
    return s.strip(), j


def literals(text):
    """Nối các chuỗi "..." / $"..." trong câu lệnh thành 1 câu dễ đọc."""
    out = []
    for m in re.finditer(r'\$?@?"((?:[^"\\]|\\.)*)"', text):
        t = m.group(1).replace('\\n', ' ').replace('\\"', '"')
        t = re.sub(r'\{([^{}:]+)(:[^{}]*)?\}', lambda x: '«' + x.group(1).strip() + '»', t)
        out.append(t)
    return re.sub(r'\s+', ' ', ''.join(out)).strip()


def paren(s, i):
    """Trả về nội dung trong ngoặc bắt đầu tại s[i] == '('."""
    d = 0
    for j in range(i, len(s)):
        if s[j] == '(': d += 1
        elif s[j] == ')':
            d -= 1
            if d == 0: return s[i+1:j]
    return s[i+1:]


def condition(clean, k, col=None):
    """Điều kiện if bao quanh dòng k (cùng dòng hoặc dòng if ngay trên)."""
    l = clean[k]
    m = re.match(r'\s*(?:else\s+)?if\s*\(', l)
    if m:
        c = paren(l, l.index('(', m.start()))
        if col is None or l.find(c) < col: return c.strip()
    j = k - 1
    while j >= 0 and clean[j].strip() in ('{', ''): j -= 1
    if j >= 0 and clean[j].strip() != '{':
        pl = clean[j].strip()
        m = re.match(r'(?:else\s+)?if\s*\(', pl)
        if m and pl.endswith(')') and ('{' in clean[j+1:k+1][0] if j + 1 <= k else False) or (m and pl.endswith(')') and j == k - 1):
            return paren(pl, pl.index('(')).strip()
        if pl == 'else': return 'ngược lại'
    return None


def in_catch(clean, k):
    d = 0
    for j in range(k, -1, -1):
        l = clean[j]
        d += l.count('}') - l.count('{')
        if d < 0:
            # tìm dòng mở khối
            h = l if '{' in l and l.strip() != '{' else (clean[j-1] if j > 0 else '')
            return bool(re.search(r'\bcatch\b', h))
    return False


def db_text(tables, ops):
    t = ', '.join(tables) if tables else ''
    if not tables:
        if 'BeginTransaction' in ops: return 'Mở transaction: các thao tác ghi phía sau hoặc cùng thành công, hoặc cùng bị hủy'
        if 'Commit' in ops: return 'Commit transaction: lúc này các thay đổi mới thật sự được lưu cố định'
        if 'Rollback' in ops: return 'Rollback: hủy toàn bộ thay đổi trong transaction'
        if 'SaveChanges' in ops: return 'SaveChanges: gửi các thay đổi đang chờ (thêm/sửa/xóa) xuống SQL Server'
        return 'Thao tác với CSDL'
    one = 'bảng ' + t if len(tables) == 1 else 'các bảng ' + t
    if 'Add' in ops or 'AddRange' in ops: return f'Thêm dòng mới vào {one} (ghi thật khi SaveChanges)'
    if 'Remove' in ops or 'RemoveRange' in ops: return f'Xóa dòng khỏi {one} (xóa thật khi SaveChanges)'
    if 'Find' in ops: return f'Tìm 1 dòng trong {one} theo khóa chính'
    query = any(o in ops for o in ('Select', 'Where', 'OrderBy', 'OrderByDescending', 'Join', 'GroupBy'))
    if 'Any' in ops and 'ToList' not in ops and not query: return f'Kiểm tra trong {one} có dòng nào thỏa điều kiện không'
    if 'Count' in ops and 'ToList' not in ops and not query: return f'Đếm số dòng thỏa điều kiện trong {one}'
    if 'Sum' in ops and 'ToList' not in ops and not query: return f'Tính tổng trên {one}'
    if 'FirstOrDefault' in ops or 'First' in ops: return f'Lấy dòng đầu tiên thỏa điều kiện trong {one}'
    extra = []
    if 'Join' in ops: extra.append('nối bảng')
    elif len(tables) > 1: extra.append('có truy vấn con trên bảng ' + ', '.join(tables[1:]))
    if 'Where' in ops: extra.append('lọc')
    if 'GroupBy' in ops: extra.append('gom nhóm')
    if 'OrderBy' in ops or 'OrderByDescending' in ops: extra.append('sắp xếp')
    if 'Skip' in ops or 'Take' in ops: extra.append('lấy 1 trang')
    if 'Select' in ops: extra.append('chọn cột')
    if query and any(o in ops for o in ('Count', 'Sum', 'Any')): extra.append('kèm đếm/tính tổng bên trong')
    return f'Đọc dữ liệu từ {one}' + (f' ({", ".join(extra)})' if extra else '') + (' — chưa chạy, còn nối tiếp ở dưới' if not any(o in ops for o in ('ToList', 'Count', 'Sum', 'Any', 'Max', 'Min', 'ToDictionary')) else '')


def steps_of(m):
    lines = files[m['file']]
    a, b = m['start'] - 1, m['end']
    raw = lines[a:b]; clean = [strip_line(x) for x in raw]
    notes = D['notes'].get(m['file'], {})
    st = []
    def add(k, d):
        d['line'] = a + k + 1
        n = notes.get(str(d['line']))
        if n: d['note'] = n
        st.append(d)
    calls_by_line = {}
    for c in m['calls']: calls_by_line.setdefault(c['line'] - a - 1, []).append(c)
    db_by_line = {}
    for x in m['db']: db_by_line.setdefault(x['line'] - a - 1, []).append(x)
    db_end = -1; last_db = None
    for k in range(1 if m['kind'] != 'prop' else 0, len(raw)):
        l = clean[k]
        # hộp thông báo
        for mm in re.finditer(r'ThongBao\.(\w+)\s*\(', l):
            kind, label = MSG.get(mm.group(1), ('info', mm.group(1)))
            stmt, _ = statement(raw, k)
            d = {'t': 'msg', 'm': kind, 'label': label, 'text': literals(stmt[stmt.find('ThongBao.' + mm.group(1)):]) if kind != 'catch' else '',
                 'cond': condition(clean, k, mm.start()), 'target': 'ThongBao.' + mm.group(1)}
            if kind == 'ask':
                if re.search(r'!\s*ThongBao\.XacNhan', l) and 'return' in l: d['after'] = 'Chọn No thì dừng lại, không làm tiếp.'
                elif re.search(r'!\s*ThongBao\.XacNhan', l) and 'e.Cancel' in ' '.join(clean[k:k+2]): d['after'] = 'Chọn No thì hủy việc đóng.'
                elif re.search(r'if\s*\(\s*ThongBao\.XacNhan', l): d['after'] = 'Chọn Yes thì: ' + re.sub(r'.*\)\s*\)\s*', '', l).strip().rstrip(';')
                d['cond'] = None
            if kind in ('warn', 'err', 'ok') and 'after' not in d:
                # cảnh báo rồi return (cùng dòng, hoặc trong khối if ngay sau)
                rest = l[mm.end():]
                if re.search(r'\breturn\b', rest): d['after'] = 'rồi dừng lại, không làm tiếp.'
                else:
                    j = k + 1
                    while j < len(clean) and clean[j].strip() not in ('}',) and j < k + 4:
                        if re.match(r'\s*return\s*;', clean[j]): d['after'] = 'rồi dừng lại, không làm tiếp.'; break
                        j += 1
            if kind == 'catch': d['label'] = 'Nếu một bước ở trên bị lỗi (ví dụ Service ném Exception) → nhảy vào catch, hiện thông báo lỗi'
            add(k, d)
        # throw
        if re.search(r'\bthrow\s+new\s+Exception\s*\(', l):
            stmt, _ = statement(raw, k)
            add(k, {'t': 'throw', 'text': literals(stmt[stmt.find('throw'):]), 'cond': condition(clean, k, l.find('throw'))})
        # kiểm tra nhập
        for mm in re.finditer(r'KiemTra\.(BatBuoc|DoDaiToiDa)\s*\(', l):
            rl = raw[k]; p0 = rl.find('KiemTra.' + mm.group(1))
            args = paren(rl, rl.index('(', p0))
            lit = literals(args)
            if mm.group(1) == 'BatBuoc': txt = f'Bắt buộc nhập {lit}'
            else:
                n = re.search(r',\s*(\d+)\s*,', args); txt = f'{lit} tối đa {n.group(1) if n else "?"} ký tự'
            add(k, {'t': 'check', 'text': txt, 'target': 'KiemTra.' + mm.group(1)})
        # CSDL (gộp các bảng trong cùng một câu lệnh)
        for x in db_by_line.get(k, []):
            if last_db is not None and k <= db_end and x['table'] and last_db.get('tables'):
                if x['table'] not in last_db['tables']: last_db['tables'].append(x['table'])
                last_db['ops'] = list(dict.fromkeys(last_db['ops'] + x['ops']))
                last_db['text'] = db_text(last_db['tables'], last_db['ops'])
                continue
            stmt, j = statement(raw, k)
            d = {'t': 'db', 'tables': [x['table']] if x['table'] else [], 'ops': x['ops'], 'write': x.get('write', False), 'cond': condition(clean, k)}
            d['text'] = db_text(d['tables'], d['ops'])
            # truy vấn con nằm trong .Select(...) / select new {...} của một câu lệnh bắt đầu ở trên
            back = ''; jj = k - 1
            while jj >= 0 and not clean[jj].rstrip().endswith(';') and not re.match(r'\s*(if|else|for|foreach|while|try)\b', clean[jj]):
                back = clean[jj] + ' ' + back; jj -= 1
            if re.search(r'\.Select\s*\(|\bselect\s+new\b', back) and x['table']:
                w = 'đếm số dòng' if 'Count' in x['ops'] else 'tính tổng' if 'Sum' in x['ops'] else 'kiểm tra có dòng nào' if 'Any' in x['ops'] else 'lấy dữ liệu'
                d['text'] = f'Truy vấn con bên trong Select: {w} trong bảng {x["table"]} cho từng dòng kết quả (EF Core gộp vào cùng một câu SQL với truy vấn chính)'
            add(k, d); last_db = d; db_end = j
        # lời gọi hàm trong dự án — hàm nằm trong ngoặc của hàm khác (tham số) chạy TRƯỚC: Sua(DocForm())
        def span(c):
            nm = M[c['target']]['name'] if c.get('target') in M else c['text'].split('.')[-1].split('(')[0]
            mm = re.search(r'\b' + re.escape(nm) + r'\s*\(', raw[k])
            if not mm: return None
            p = raw[k].index('(', mm.start())
            return (mm.start(), p + len(paren(raw[k], p)) + 1)
        cl = calls_by_line.get(k, [])
        sp = [span(c) for c in cl]
        def depth(i):
            if not sp[i]: return 0
            return sum(1 for j, o in enumerate(sp) if j != i and o and o[0] < sp[i][0] and sp[i][1] <= o[1])
        order = sorted(range(len(cl)), key=lambda i: (-depth(i), sp[i][0] if sp[i] else 0))
        for c in [cl[i] for i in order]:
            if c['text'].startswith('ThongBao.') or c['text'].startswith('KiemTra.BatBuoc') or c['text'].startswith('KiemTra.DoDaiToiDa'): continue
            if c['kind'] == 'new' and c['cls'] in FORMCLS:
                dlg = 'ShowDialog' in ' '.join(clean[k:k+3])
                add(k, {'t': 'form', 'cls': c['cls'], 'title': titles.get(c['cls'], c['cls']), 'dialog': dlg, 'cond': condition(clean, k)})
                continue
            if c['kind'] == 'new': continue
            tid = c.get('target')
            if not tid or tid in SKIP or tid not in M or M[tid]['auto']: continue
            if tid == m['id']: continue
            if any(s.get('target') == tid and s['line'] == a + k + 1 for s in st): continue
            show = None
            mm = re.search(r'(\w+)\.(DataSource|Text)\s*=', l)
            if mm and mm.group(1) != 'loc': show = mm.group(1)
            ret = re.match(r'\s*(?:var|[\w<>\?]+)\s+(\w+)\s*=', l)
            add(k, {'t': 'call', 'target': tid, 'cond': condition(clean, k, l.find(M[tid]['name'])), 'show': show,
                    'ret': ret.group(1) if ret and not show else None, 'db': c['text'] == 'new MyDbContext()'})
        # gắn sự kiện trong code
        for ev in m['events']:
            if ev['line'] == a + k + 1 and ev.get('target'):
                add(k, {'t': 'ev', 'target': ev['target'], 'ev': ev['ctrl'] + '.' + ev['event']})
    st.sort(key=lambda s: s['line'])
    # gộp "truy vấn làm điều kiện" + "throw" ngay sau: if (db.X.Any(...)) throw ...
    out = []
    for s in st:
        p = out[-1] if out else None
        if s['t'] == 'throw' and p and p['t'] == 'db' and p.get('cond') and s.get('cond') == p['cond']:
            p['then'] = s['text']; p['thenCond'] = p['cond']; p['cond'] = None; continue
        out.append(s)
    return out


for m in D['members']:
    m['desc'] = mo_ta(m, titles)
    if m['auto'] or m['name'] in ('Dispose',): m['steps'] = []; continue
    if m['name'] == 'InitializeComponent': m['steps'] = []; continue
    m['steps'] = steps_of(m)
D['titles'] = titles
json.dump(D, open('data.json', 'w', encoding='utf-8'), ensure_ascii=False)
ms = [m for m in D['members'] if not m['auto'] and m['layer'] not in ('Model', 'DTO') and m['name'] not in ('Dispose', 'InitializeComponent')]
print('co mo ta', sum(1 for m in ms if m['desc']), '/', len(ms), '| khong:', [m['id'] for m in ms if not m['desc']][:40])
for k in ['FormLoaiPhong.btnXoa_Click', 'LoaiPhongService.Xoa', 'DatPhongService.TaoDatPhong']:
    print('==', k, M[k]['desc'][:80])
    for s in M[k]['steps']: print('   ', s['line'], s['t'], s.get('target') or '', s.get('text', '')[:70], '| if', s.get('cond'), s.get('after', ''))
