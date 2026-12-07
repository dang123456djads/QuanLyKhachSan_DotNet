namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Lỗi do dữ liệu nhập sai hoặc vi phạm quy tắc nghiệp vụ.
    /// Tầng Service ném ra, tầng giao diện bắt lại và hiện cảnh báo cho người dùng.
    /// </summary>
    public class NghiepVuException : Exception
    {
        public NghiepVuException(string message) : base(message) { }
    }
}
