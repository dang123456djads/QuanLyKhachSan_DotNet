import os
os.chdir(os.path.dirname(os.path.abspath(__file__)))
import json
from phancong import PHAN_CONG
d = json.load(open('data.json', encoding='utf-8'))
for m in d['members']:
    for k in ('ret',): m.pop(k, None)
d['team'] = PHAN_CONG
s = json.dumps(d, ensure_ascii=False, separators=(',', ':')).replace('</', '<\\/')
mau = open('mau.html', encoding='utf-8').read().replace('/*DATA*/', s)
# bản đầy đủ cho cả nhóm
open('../SoDoChucNang_QuanLyKhachSan.html', 'w', encoding='utf-8').write(mau.replace('/*WHO*/', 'null'))
print('SoDoChucNang_QuanLyKhachSan.html', len(mau) // 1024, 'KB')
# 3 bản riêng cho từng thành viên
for p in PHAN_CONG:
    h = mau.replace('/*WHO*/', json.dumps(p['key']))
    h = h.replace('<title>Sơ đồ chức năng – Phần mềm Quản lý khách sạn</title>', f'<title>Phần của {p["ten"]} – Quản lý khách sạn</title>')
    h = h.replace('<span class="sub">từ nút bấm trên giao diện ➜ Service ➜ LINQ ➜ bảng SQL</span>', f'<span class="sub">📘 Bản học riêng của {p["ten"]}</span>')
    out = f'../HocPhan_{p["key"]}.html'
    open(out, 'w', encoding='utf-8').write(h)
    print(out[3:], len(h) // 1024, 'KB')
