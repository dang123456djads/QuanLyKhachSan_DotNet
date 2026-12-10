using Microsoft.Data.SqlClient;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Các hộp thoại thông báo dùng chung (thành công, cảnh báo, lỗi, xác nhận).
    /// Phụ trách: Đăng
    /// </summary>
    public static class ThongBao
    {
        public static void ThanhCong(string noiDung)
        {
            MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void CanhBao(string noiDung)
        {
            MessageBox.Show(noiDung, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Loi(string noiDung)
        {
            MessageBox.Show(noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Hỏi xác nhận trước các thao tác quan trọng (xóa, thanh toán...).</summary>
        public static bool XacNhan(string noiDung)
        {
            DialogResult kq = MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            return kq == DialogResult.Yes;
        }

        /// <summary>
        /// Các form gọi hàm này trong khối catch để chương trình không bị dừng đột ngột.
        /// Lỗi do SQL Server (mất kết nối, sai dữ liệu khi lưu) thì báo lỗi kèm chi tiết;
        /// các lỗi còn lại là lỗi kiểm tra dữ liệu do Service ném ra, chỉ cần hiện câu thông báo.
        /// </summary>
        public static void XuLyLoi(Exception ex)
        {
            Exception goc = ex.GetBaseException();
            if (goc is SqlException)
            {
                Loi("Lỗi cơ sở dữ liệu. Hãy kiểm tra SQL Server đã chạy và chuỗi kết nối trong file appsettings.json.\n\n" +
                    "Chi tiết: " + goc.Message);
            }
            else
            {
                CanhBao(ex.Message);
            }
        }
    }
}
