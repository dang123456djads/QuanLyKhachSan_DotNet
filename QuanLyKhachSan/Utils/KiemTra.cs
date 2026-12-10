using System.Text.RegularExpressions;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Các hàm kiểm tra dữ liệu nhập dùng chung.
    /// Phụ trách: Khánh
    /// </summary>
    public static class KiemTra
    {
        /// <summary>Ném lỗi nếu trường bắt buộc bị bỏ trống.</summary>
        public static void BatBuoc(string? giaTri, string tenTruong)
        {
            if (string.IsNullOrWhiteSpace(giaTri))
                throw new Exception($"Vui lòng nhập {tenTruong}.");
        }

        /// <summary>Ném lỗi nếu chuỗi dài quá số ký tự cho phép của cột trong CSDL.</summary>
        public static void DoDaiToiDa(string? giaTri, int toiDa, string tenTruong)
        {
            if (giaTri != null && giaTri.Length > toiDa)
                throw new Exception($"{tenTruong} không được dài quá {toiDa} ký tự.");
        }

        /// <summary>CCCD của người Việt Nam: đúng 12 chữ số.</summary>
        public static bool LaCCCD(string s)
        {
            return Regex.IsMatch(s, @"^\d{12}$");
        }

        /// <summary>Số hộ chiếu: 6-12 ký tự chữ hoặc số.</summary>
        public static bool LaHoChieu(string s)
        {
            return Regex.IsMatch(s, @"^[A-Za-z0-9]{6,12}$");
        }

        /// <summary>SĐT Việt Nam: 10 số, bắt đầu bằng 0.</summary>
        public static bool LaSDTVietNam(string s)
        {
            return Regex.IsMatch(s, @"^0\d{9}$");
        }

        /// <summary>SĐT quốc tế: có thể có dấu +, 8-14 chữ số.</summary>
        public static bool LaSDTQuocTe(string s)
        {
            return Regex.IsMatch(s, @"^\+?\d{8,14}$");
        }

        public static bool LaEmail(string s)
        {
            return Regex.IsMatch(s, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        }
    }
}
