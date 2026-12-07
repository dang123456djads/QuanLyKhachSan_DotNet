using System.Text.Json;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Đọc chuỗi kết nối từ file appsettings.json (nằm cạnh file .exe).
    /// Phụ trách: Đăng
    /// </summary>
    public static class CauHinh
    {
        private static string? _chuoiKetNoi;

        public static string ChuoiKetNoi
        {
            get
            {
                if (_chuoiKetNoi == null) _chuoiKetNoi = DocChuoiKetNoi();
                return _chuoiKetNoi;
            }
        }

        private static string DocChuoiKetNoi()
        {
            string duongDan = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(duongDan))
                throw new NghiepVuException("Không tìm thấy file appsettings.json cạnh file chạy chương trình.");

            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(duongDan));
            string? chuoi = doc.RootElement.GetProperty("ConnectionStrings").GetProperty("QuanLyKhachSan").GetString();
            if (string.IsNullOrWhiteSpace(chuoi))
                throw new NghiepVuException("Chuỗi kết nối trong appsettings.json đang để trống.");
            return chuoi;
        }
    }
}
