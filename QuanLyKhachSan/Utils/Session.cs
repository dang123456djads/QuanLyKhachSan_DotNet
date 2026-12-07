using QuanLyKhachSan.Models;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Lưu nhân viên đang đăng nhập để phân quyền và ghi người lập phiếu/hóa đơn.
    /// Phụ trách: Đăng
    /// </summary>
    public static class Session
    {
        public static ItemNhanVien? NhanVien { get; set; }

        public static int MaNV => NhanVien?.MaNV ?? 0;
        public static bool LaAdmin => NhanVien?.VaiTro == VaiTroNV.Admin;

        /// <summary>Kiểm tra nhân viên hiện tại có thuộc một trong các vai trò được phép hay không.</summary>
        public static bool CoQuyen(params string[] vaiTro)
            => NhanVien != null && vaiTro.Contains(NhanVien.VaiTro);
    }
}
