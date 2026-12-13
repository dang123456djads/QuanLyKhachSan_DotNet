"""Tạo lại TaiLieu/SoDoChucNang_QuanLyKhachSan.html từ mã nguồn và file Word giải thích.
Chạy:  python TaiLieu/TaoSoDo/tao_so_do.py   (cần Python 3, không cần cài thêm thư viện)"""
import os, subprocess, sys
d = os.path.dirname(os.path.abspath(__file__))
for b in ('phantich.py', 'tailieu.py', 'ghep.py', 'buoc.py', 'dung.py'):
    print('==>', b)
    subprocess.run([sys.executable, os.path.join(d, b)], check=True)
print('Xong: TaiLieu/SoDoChucNang_QuanLyKhachSan.html')
