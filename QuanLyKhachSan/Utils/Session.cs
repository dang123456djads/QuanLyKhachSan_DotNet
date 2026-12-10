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

        public static int MaNV
        {
            get
            {
                if (NhanVien == null) return 0;
                return NhanVien.MaNV;
            }
        }

        public static bool LaAdmin
        {
            get { return NhanVien != null && NhanVien.VaiTro == VaiTroNV.Admin; }
        }

        public static bool LaLeTan
        {
            get { return NhanVien != null && NhanVien.VaiTro == VaiTroNV.LeTan; }
        }

        public static bool LaKeToan
        {
            get { return NhanVien != null && NhanVien.VaiTro == VaiTroNV.KeToan; }
        }
    }
}
