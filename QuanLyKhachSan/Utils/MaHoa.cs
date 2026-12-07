using System.Security.Cryptography;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Băm mật khẩu bằng PBKDF2-SHA256 có salt ngẫu nhiên (không lưu mật khẩu gốc trong CSDL).
    /// Chuỗi lưu trong cột NhanVien.MatKhauHash có dạng:  PBKDF2$số_vòng_lặp$salt_base64$hash_base64
    /// - Salt ngẫu nhiên: 2 người cùng mật khẩu vẫn có chuỗi băm khác nhau,
    ///   kẻ lấy được CSDL không tra ngược được bằng bảng băm sẵn (rainbow table).
    /// - Lặp 100.000 lần: mỗi lần đoán thử mật khẩu tốn thời gian hơn rất nhiều so với SHA-256 một lần.
    /// Phụ trách: Đăng
    /// </summary>
    public static class MaHoa
    {
        private const int SoVongLap = 100_000;
        private const int DoDaiSalt = 16;   // byte
        private const int DoDaiHash = 32;   // byte

        /// <summary>Băm mật khẩu mới để lưu vào CSDL (mỗi lần gọi ra một chuỗi khác vì salt ngẫu nhiên).</summary>
        public static string BamMatKhau(string matKhau)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(DoDaiSalt);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, SoVongLap, HashAlgorithmName.SHA256, DoDaiHash);
            return $"PBKDF2${SoVongLap}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>
        /// So mật khẩu người dùng nhập với chuỗi đã lưu: lấy lại salt + số vòng lặp từ chuỗi lưu,
        /// băm mật khẩu nhập vào theo đúng cách đó rồi so sánh.
        /// </summary>
        public static bool KiemTraMatKhau(string matKhau, string chuoiDaLuu)
        {
            string[] phan = chuoiDaLuu.Split('$');
            if (phan.Length != 4 || phan[0] != "PBKDF2" || !int.TryParse(phan[1], out int soVongLap))
                return false;
            try
            {
                byte[] salt = Convert.FromBase64String(phan[2]);
                byte[] hashLuu = Convert.FromBase64String(phan[3]);
                byte[] hashNhap = Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, soVongLap, HashAlgorithmName.SHA256, hashLuu.Length);
                // So sánh thời gian cố định: không để lộ "đúng được bao nhiêu byte" qua thời gian chạy
                return CryptographicOperations.FixedTimeEquals(hashNhap, hashLuu);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
