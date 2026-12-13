import os
os.chdir(os.path.dirname(os.path.abspath(__file__)))
# Trích nội dung file Word giải thích -> doc.json (chương, mục, đoạn văn, khối code, ghi chú từng dòng, bảng control, hỏi đáp, hình)
import re, json, sys, zipfile
import xml.etree.ElementTree as ET
sys.stdout.reconfigure(encoding='utf-8')
W = '{http://schemas.openxmlformats.org/wordprocessingml/2006/main}'
z = zipfile.ZipFile('../GiaiThichChucNang_QuanLyKhachSan.docx')
root = ET.fromstring(z.read('word/document.xml'))
body = root.find(W + 'body')

def ptext(p): return ''.join(t.text or '' for t in p.iter(W + 't'))
def pstyle(p):
    s = p.find(f'{W}pPr/{W}pStyle'); return s.get(W + 'val') if s is not None else ''
def pfill(p):
    s = p.find(f'{W}pPr/{W}shd'); return s.get(W + 'fill') if s is not None else ''
def runs(p):
    out = []
    for r in p.iter(W + 'r'):
        t = ''.join(x.text or '' for x in r.iter(W + 't'))
        if not t: continue
        rp = r.find(W + 'rPr')
        code = rp is not None and rp.find(W + 'rFonts') is not None and 'Consolas' in (rp.find(W + 'rFonts').get(W + 'ascii') or '')
        bold = rp is not None and rp.find(W + 'b') is not None
        out.append({'t': t, 'c': code, 'b': bold})
    # gộp run liền nhau cùng kiểu
    m = []
    for r in out:
        if m and m[-1]['c'] == r['c'] and m[-1]['b'] == r['b']: m[-1]['t'] += r['t']
        else: m.append(dict(r))
    return m

chapters = []; ch = None; sec = None
def new_sec(title, level):
    global sec
    sec = {'title': title, 'level': level, 'items': []}
    ch['sections'].append(sec)

started = False
for el in body:
    tag = el.tag[len(W):]
    if tag == 'p':
        st = pstyle(el); t = ptext(el).strip(); fill = pfill(el)
        if st == 'Heading1':
            started = True
            m = re.search(r'–\s*(\w+)\s*$', t)
            ch = {'title': t, 'cls': m.group(1) if m else None, 'sections': []}
            chapters.append(ch); new_sec('', 1); continue
        if not started: continue
        if st in ('Heading2', 'Heading3'):
            new_sec(t, 2 if st == 'Heading2' else 3); continue
        if t.startswith('📄'):
            m = re.match(r'📄\s*(\S+)\s*\(dòng\s*(\d+)\s*[–-]\s*(\d+)\)', t)
            if m: sec['items'].append({'k': 'code', 'file': m.group(1), 'a': int(m.group(2)), 'b': int(m.group(3)), 'notes': []})
            else: sec['items'].append({'k': 'p', 'runs': runs(el)})
            continue
        if fill == 'F3F4F6': continue   # dòng code: lấy từ mã nguồn thật
        if st == 'ListParagraph':
            rs = runs(el); full = ''.join(r['t'] for r in rs)
            if '→' in full and rs and rs[0]['c']:
                code = rs[0]['t'].strip()
                k = full.find('→'); expl = full[k+1:].strip()
                # phần giải thích giữ định dạng code nội tuyến
                acc = 0; ex = []
                for r in rs:
                    s0, s1 = acc, acc + len(r['t']); acc = s1
                    if s1 <= k + 1: continue
                    tt = r['t'][max(0, k + 1 - s0):]
                    if tt: ex.append({'t': tt, 'c': r['c'], 'b': r['b']})
                if ex: ex[0]['t'] = ex[0]['t'].lstrip()
                last = next((it for it in reversed(sec['items']) if it['k'] == 'code'), None)
                note = {'code': code, 'expl': ex}
                if last is not None and sec['items'] and sec['items'][-1]['k'] in ('code', 'note'):
                    last['notes'].append(note); sec['items'].append({'k': 'note', 'ref': True})
                else:
                    sec['items'].append({'k': 'li', 'runs': rs})
            else:
                sec['items'].append({'k': 'li', 'runs': rs})
            continue
        if not t: continue
        if t.startswith('Hình '):
            m = re.match(r'(Hình [\d\.]+):\s*(.*?)\s*\((\S+\.png)\)\s*$', t)
            if m: sec['items'].append({'k': 'fig', 'no': m.group(1), 'cap': m.group(2), 'img': m.group(3)}); continue
        if t.startswith('Hỏi:'):
            sec['items'].append({'k': 'q', 'text': t[4:].strip()}); continue
        if t.startswith('Gợi ý trả lời:'):
            sec['items'].append({'k': 'a', 'runs': runs(el)}); continue
        sec['items'].append({'k': 'p', 'runs': runs(el)})
    elif tag == 'tbl' and started:
        rows = []
        for tr in el.iter(W + 'tr'):
            cells = []
            for tc in tr.findall(W + 'tc'):
                cells.append(' '.join(ptext(p).strip() for p in tc.iter(W + 'p') if ptext(p).strip()))
            rows.append(cells)
        sec['items'].append({'k': 'tbl', 'rows': rows})

for c in chapters:
    for s in c['sections']:
        s['items'] = [i for i in s['items'] if i['k'] != 'note']
json.dump(chapters, open('doc.json', 'w', encoding='utf-8'), ensure_ascii=False)
print(len(chapters), sum(len(s['items']) for c in chapters for s in c['sections']))
for c in chapters: print(c['cls'], '|', c['title'][:60], len(c['sections']))
print(sum(len(i['notes']) for c in chapters for s in c['sections'] for i in s['items'] if i['k']=='code'), 'ghi chu dong')
print(sum(1 for c in chapters for s in c['sections'] for i in s['items'] if i['k']=='li'), 'li thuong')
