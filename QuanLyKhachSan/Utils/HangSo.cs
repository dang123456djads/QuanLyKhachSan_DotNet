namespace QuanLyKhachSan.Utils
{
    // Các mã trạng thái / vai trò lưu trong CSDL (khớp với ràng buộc CHECK trong QuanLyKhachSan.sql).
    // Code dùng hằng số thay vì gõ chuỗi trực tiếp: gõ sai tên hằng thì trình biên dịch báo lỗi ngay,
    // còn gõ sai chuỗi "DaDat" thì chương trình vẫn chạy nhưng lọc ra kết quả sai.
    // Tên tiếng Việt để hiển thị nằm ở HienThi.cs.

    /// <summary>Trạng thái phòng (cột Phong.TrangThai).</summary>
    public static class TTPhong
    {
        public const string Trong = "Trong";
        public const string DangO = "DangO";
        public const string DonDep = "DonDep";
        public const string BaoTri = "BaoTri";
    }

    /// <summary>Trạng thái phiếu đặt phòng (cột DatPhong.TrangThai).</summary>
    public static class TTDatPhong
    {
        public const string DaDat = "DaDat";
        public const string DaNhan = "DaNhan";
        public const string DaTra = "DaTra";
        public const string DaHuy = "DaHuy";
    }

    /// <summary>Vai trò nhân viên (cột NhanVien.VaiTro).</summary>
    public static class VaiTroNV
    {
        public const string Admin = "Admin";
        public const string LeTan = "LeTan";
        public const string KeToan = "KeToan";
    }
}
