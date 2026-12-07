using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Các hộp thoại thông báo dùng chung (thành công, cảnh báo, lỗi, xác nhận).
    /// Phụ trách: Đăng
    /// </summary>
    public static class ThongBao
    {
        public static void ThanhCong(string noiDung)
            => MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

        public static void CanhBao(string noiDung)
            => MessageBox.Show(noiDung, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        public static void Loi(string noiDung)
            => MessageBox.Show(noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

        /// <summary>Hỏi xác nhận trước các thao tác quan trọng (xóa, thanh toán...).</summary>
        public static bool XacNhan(string noiDung)
            => MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>
        /// Hiển thị lỗi dễ hiểu cho người dùng tùy theo loại ngoại lệ.
        /// Các form gọi hàm này trong khối catch để chương trình không bị dừng đột ngột.
        /// </summary>
        public static void XuLyLoi(Exception ex)
        {
            if (ex is NghiepVuException)
            {
                CanhBao(ex.Message);
                return;
            }

            Exception goc = ex.GetBaseException();
            if (ex is DbUpdateException && goc is SqlException sqlLuu)
            {
                Loi("Không lưu được dữ liệu vào CSDL.\n\nChi tiết: " + sqlLuu.Message);
            }
            else if (goc is SqlException sql)
            {
                Loi("Không kết nối hoặc truy vấn được cơ sở dữ liệu.\n" +
                    "Hãy kiểm tra SQL Server đã chạy và chuỗi kết nối trong file appsettings.json.\n\n" +
                    "Chi tiết: " + sql.Message);
            }
            else
            {
                Loi("Đã xảy ra lỗi: " + ex.Message);
            }
        }
    }
}
