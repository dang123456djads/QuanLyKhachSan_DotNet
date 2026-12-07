namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Chuyển mã trạng thái/vai trò lưu trong CSDL sang chữ tiếng Việt để hiển thị,
    /// và đổ danh sách đó vào ComboBox.
    /// </summary>
    public static class HienThi
    {
        public static readonly Dictionary<string, string> TrangThaiPhong = new()
        {
            [TTPhong.Trong] = "Trống",
            [TTPhong.DangO] = "Đang ở",
            [TTPhong.DonDep] = "Đang dọn",
            [TTPhong.BaoTri] = "Bảo trì"
        };

        public static readonly Dictionary<string, string> TrangThaiDatPhong = new()
        {
            [TTDatPhong.DaDat] = "Đã đặt",
            [TTDatPhong.DaNhan] = "Đang ở",
            [TTDatPhong.DaTra] = "Đã trả phòng",
            [TTDatPhong.DaHuy] = "Đã hủy"
        };

        public static readonly Dictionary<string, string> VaiTro = new()
        {
            [VaiTroNV.Admin] = "Quản lý",
            [VaiTroNV.LeTan] = "Lễ tân",
            [VaiTroNV.KeToan] = "Kế toán"
        };

        public static readonly string[] PhuongThucThanhToan = { "Tiền mặt", "Chuyển khoản", "Thẻ" };

        /// <summary>Lấy tên hiển thị của 1 mã; không có thì trả về chính mã đó.</summary>
        public static string Ten(Dictionary<string, string> bang, string? ma)
            => ma != null && bang.TryGetValue(ma, out string? ten) ? ten : (ma ?? "");

        /// <summary>
        /// Đổ dữ liệu vào ComboBox: SelectedValue = mã, chữ hiển thị = tên.
        /// Nếu truyền dongTatCa thì thêm dòng đầu tiên có mã rỗng (dùng cho bộ lọc).
        /// </summary>
        public static void DoVaoCombo(ComboBox cbo, Dictionary<string, string> bang, string? dongTatCa = null)
        {
            var ds = bang.Select(x => new KeyValuePair<string, string>(x.Key, x.Value)).ToList();
            if (dongTatCa != null) ds.Insert(0, new KeyValuePair<string, string>("", dongTatCa));
            cbo.DisplayMember = "Value";
            cbo.ValueMember = "Key";
            cbo.DataSource = ds;
        }
    }
}
