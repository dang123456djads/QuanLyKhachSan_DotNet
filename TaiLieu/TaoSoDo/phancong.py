# Phân công theo bảng trong TaiLieu_OnBaoVe_QuanLyKhachSan_v2.docx và TaiLieuDacTa (Bảng 2),
# chỉ giữ những file còn tồn tại trong code hiện tại (SaoLuuService, FormSaoLuu, XuatExcel đã bỏ).
PHAN_CONG = [
    {
        'key': 'Dang', 'ten': 'Đăng', 'hoTen': 'Đặng Hải Đăng', 'vaiTro': 'nhóm trưởng',
        'bang': ['NhanVien', 'DichVu', 'SuDungDichVu', 'HoaDon'],
        'service': ['NhanVienService', 'DichVuService', 'ThanhToanService', 'ThongKeDoanhThuService', 'TinhTien'],
        'form': ['FormLogin', 'FormMain', 'FormDoiMatKhau', 'FormNhanVien', 'FormDichVu', 'FormGoiDichVu', 'FormTraPhong', 'FormThongKeDoanhThu'],
        'utils': ['CauHinh', 'ThongBao', 'Session', 'MaHoa'],
        'chucNang': 'Đăng nhập, phân quyền, màn hình chính, nhân viên, dịch vụ, gọi dịch vụ, trả phòng – hóa đơn, thống kê doanh thu',
        'linq': 'FirstOrDefault, join 3–4 bảng, GroupBy + Sum theo tháng',
    },
    {
        'key': 'Nguyen', 'ten': 'Nguyên', 'hoTen': 'Trương Nguyễn Chí Nguyên', 'vaiTro': '',
        'bang': ['LoaiPhong', 'Phong'],
        'service': ['LoaiPhongService', 'PhongService', 'ThongKePhongService'],
        'form': ['FormLoaiPhong', 'FormPhong', 'FormTimPhong', 'UcSoDoPhong', 'FormThongKePhong'],
        'utils': ['GiaoDien'],
        'chucNang': 'Loại phòng, phòng (lọc, sắp xếp, phân trang), tìm phòng trống, sơ đồ phòng, thống kê theo loại phòng',
        'linq': 'Where, OrderBy, Skip/Take, join + !Any(), left join',
    },
    {
        'key': 'Khanh', 'ten': 'Khánh', 'hoTen': 'Nguyễn Văn Khánh', 'vaiTro': '',
        'bang': ['KhachHang', 'DatPhong', 'ChiTietDatPhong'],
        'service': ['KhachHangService', 'DatPhongService', 'ThongKeKhachHangService'],
        'form': ['FormKhachHang', 'FormLichSuKhach', 'FormDatPhong', 'FormNhanPhong', 'FormThongKeKhachHang'],
        'utils': ['KiemTra'],
        'chucNang': 'Khách hàng, lịch sử lưu trú, đặt phòng, nhận phòng / hủy phiếu, thống kê khách hàng',
        'linq': 'Any, Distinct, join + GroupBy, Count có điều kiện',
    },
]
# Phần dùng chung cả nhóm (ai cũng nên biết sơ qua)
DUNG_CHUNG = ['Program', 'MyDbContext', 'HienThi']
