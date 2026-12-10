namespace QuanLyKhachSan.Utils
{
    // Các mã trạng thái / vai trò lưu trong CSDL (khớp với ràng buộc CHECK trong QuanLyKhachSan.sql).
    // Code dùng hằng số thay vì gõ chuỗi trực tiếp: gõ sai tên hằng thì trình biên dịch báo lỗi ngay,
    // còn gõ sai chuỗi "DaDat" thì chương trình vẫn chạy nhưng lọc ra kết quả sai.
    // Lớp HienThi bên dưới đổi các mã này sang chữ tiếng Việt để hiển thị.

    /// <summary>Trạng thái phòng (cột Phong.TrangThai).</summary>
    public static class TTPhong
    {
        public const string Trong = "Trong";
        public const string DangO = "DangO";
        public const string DonDep = "DonDep";
        public const string BaoTri = "BaoTri";
    }

    /// <summary>Trạng thái phiếu đặt phòng (cột DatPhong.TrangThai).</summary>
    public static class TTDatPhong
    {
        public const string DaDat = "DaDat";
        public const string DaNhan = "DaNhan";
        public const string DaTra = "DaTra";
        public const string DaHuy = "DaHuy";
    }

    /// <summary>Vai trò nhân viên (cột NhanVien.VaiTro).</summary>
    public static class VaiTroNV
    {
        public const string Admin = "Admin";
        public const string LeTan = "LeTan";
        public const string KeToan = "KeToan";
    }

    /// <summary>
    /// Chuyển mã trạng thái/vai trò lưu trong CSDL sang chữ tiếng Việt để hiển thị,
    /// và đổ danh sách đó vào ComboBox.
    /// </summary>
    public static class HienThi
    {
        public static Dictionary<string, string> TrangThaiPhong = new Dictionary<string, string>
        {
            { TTPhong.Trong, "Trống" },
            { TTPhong.DangO, "Đang ở" },
            { TTPhong.DonDep, "Đang dọn" },
            { TTPhong.BaoTri, "Bảo trì" }
        };

        public static Dictionary<string, string> TrangThaiDatPhong = new Dictionary<string, string>
        {
            { TTDatPhong.DaDat, "Đã đặt" },
            { TTDatPhong.DaNhan, "Đang ở" },
            { TTDatPhong.DaTra, "Đã trả phòng" },
            { TTDatPhong.DaHuy, "Đã hủy" }
        };

        public static Dictionary<string, string> VaiTro = new Dictionary<string, string>
        {
            { VaiTroNV.Admin, "Quản lý" },
            { VaiTroNV.LeTan, "Lễ tân" },
            { VaiTroNV.KeToan, "Kế toán" }
        };

        public static string[] PhuongThucThanhToan = { "Tiền mặt", "Chuyển khoản", "Thẻ" };

        /// <summary>Lấy tên hiển thị của 1 mã; không có trong bảng thì trả về chính mã đó.</summary>
        public static string Ten(Dictionary<string, string> bang, string? ma)
        {
            if (ma == null) return "";
            if (bang.ContainsKey(ma)) return bang[ma];
            return ma;
        }

        /// <summary>
        /// Đổ dữ liệu vào ComboBox: SelectedValue = mã, chữ hiển thị = tên.
        /// Nếu truyền dongTatCa thì thêm dòng đầu tiên có mã rỗng (dùng cho bộ lọc).
        /// </summary>
        public static void DoVaoCombo(ComboBox cbo, Dictionary<string, string> bang, string dongTatCa = "")
        {
            List<KeyValuePair<string, string>> ds = new List<KeyValuePair<string, string>>();
            if (dongTatCa != "")
            {
                ds.Add(new KeyValuePair<string, string>("", dongTatCa));
            }
            foreach (KeyValuePair<string, string> dong in bang)
            {
                ds.Add(dong);
            }
            cbo.DisplayMember = "Value";
            cbo.ValueMember = "Key";
            cbo.DataSource = ds;
        }
    }
}
