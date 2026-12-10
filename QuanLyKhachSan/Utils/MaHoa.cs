using System.Security.Cryptography;
using System.Text;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Băm mật khẩu bằng SHA-256 trước khi lưu vào CSDL (không lưu mật khẩu gốc).
    /// Kết quả là chuỗi 64 ký tự hexa, lưu trong cột NhanVien.MatKhauHash.
    /// Phụ trách: Đăng
    /// </summary>
    public static class MaHoa
    {
        public static string BamMatKhau(string matKhau)
        {
            byte[] duLieu = Encoding.UTF8.GetBytes(matKhau);
            byte[] hash = SHA256.HashData(duLieu);
            return Convert.ToHexString(hash);
        }

        /// <summary>Băm mật khẩu người dùng nhập rồi so với chuỗi đã lưu.</summary>
        public static bool KiemTraMatKhau(string matKhau, string chuoiDaLuu)
        {
            string hashNhap = BamMatKhau(matKhau);
            return hashNhap == chuoiDaLuu;
        }
    }
}
