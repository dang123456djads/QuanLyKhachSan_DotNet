import os
os.chdir(os.path.dirname(os.path.abspath(__file__)))
# Ghép giải thích Word vào từng dòng code và từng hàm -> data.json
import json, re, sys
sys.stdout.reconfigure(encoding='utf-8')
code = json.load(open('code.json', encoding='utf-8'))
doc = json.load(open('doc.json', encoding='utf-8'))
files = code['files']; members = code['members']
for c in doc:
    if 'Program.cs' in c['title']: c['cls'] = 'Program'
    if c['cls'] == 'Z': c['cls'] = None
norm = lambda s: re.sub(r'\s+', '', s).rstrip(';')
notes = {}      # file -> {line: [expl runs]}
miss = []
def member_at(f, ln):
    best = None
    for m in members:
        if m['file'] == f and m['docStart'] <= ln <= m['end'] and m['kind'] != 'prop' or (m['file'] == f and m['start'] <= ln <= m['end']):
            if best is None or (m['end'] - m['start']) < (best['end'] - best['start']): best = m
    return best
for ci, c in enumerate(doc):
    for si, s in enumerate(c['sections']):
        prose = []
        for it in s['items']:
            if it['k'] in ('p', 'li'): prose.append(it); continue
            if it['k'] != 'code': continue
            f = it['file']
            if f not in files: miss.append(('file', f)); continue
            L = files[f]
            for n in it['notes']:
                key = norm(n['code'].replace('…', ''))
                cand = [i for i in range(it['a'], it['b'] + 1) if i <= len(L) and key and key in norm(L[i-1])]
                if not cand: cand = [i for i in range(1, len(L) + 1) if key and key in norm(L[i-1])]
                if not cand and len(key) > 12:
                    cand = [i for i in range(it['a'], it['b'] + 1) if i <= len(L) and norm(L[i-1]).startswith(key[:max(12, len(key)//2)])]
                if not cand: miss.append((f, n['code'][:60])); continue
                ln = min(cand, key=lambda i: (not (it['a'] <= i <= it['b']), abs(i - it['a'])))
                n['line'] = ln
                notes.setdefault(f, {}).setdefault(str(ln), []).append(n['expl'])
            # gắn mục tài liệu cho hàm
            seen = set()
            for ln in range(it['a'], it['b'] + 1):
                m = member_at(f, ln)
                if m and m['id'] not in seen:
                    seen.add(m['id'])
                    refs = m.setdefault('docRefs', [])
                    if not any(r['ch'] == ci and r['sec'] == si for r in refs):
                        refs.append({'ch': ci, 'sec': si, 'title': s['title'] or c['title']})
            it['members'] = sorted(seen)
print('khop', sum(len(v) for x in notes.values() for v in x.values()), 'truot', len(miss))
for x in miss[:30]: print('  ', x)
code['notes'] = notes; code['doc'] = doc
json.dump(code, open('data.json', 'w', encoding='utf-8'), ensure_ascii=False)
print('ham co tai lieu', sum(1 for m in members if m.get('docRefs')), '/', sum(1 for m in members if m['kind'] != 'prop'))
