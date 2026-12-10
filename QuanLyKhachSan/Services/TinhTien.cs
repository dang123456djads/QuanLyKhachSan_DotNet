namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Quy tắc tính tiền dùng chung. Phụ trách: Đăng
    /// </summary>
    public static class TinhTien
    {
        /// <summary>
        /// Số đêm tính tiền = số ngày chênh lệch giữa ngày trả và ngày nhận, tối thiểu 1 đêm
        /// (nhận và trả trong cùng ngày vẫn tính 1 đêm).
        /// </summary>
        public static int SoDem(DateTime ngayNhan, DateTime ngayTra)
        {
            int soDem = (ngayTra.Date - ngayNhan.Date).Days;
            if (soDem < 1) soDem = 1;
            return soDem;
        }
    }
}
