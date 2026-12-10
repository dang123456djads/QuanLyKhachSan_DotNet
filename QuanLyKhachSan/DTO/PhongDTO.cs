using System.ComponentModel;

namespace QuanLyKhachSan.DTO
{
    // ===== Phụ trách: Nguyên =====
    // DTO = lớp chỉ dùng để hiển thị lên DataGridView. [DisplayName] là tiêu đề cột,
    // [Browsable(false)] là cột ẩn (vẫn dùng được trong code).

    public class LoaiPhongDTO
    {
        [DisplayName("Mã")] public int MaLoaiPhong { get; set; }
        [DisplayName("Tên loại")] public string TenLoai { get; set; } = "";
        [DisplayName("Giá/đêm")] public decimal GiaTheoDem { get; set; }
        [DisplayName("Số người tối đa")] public int SoNguoiToiDa { get; set; }
        [DisplayName("Số phòng")] public int SoLuongPhong { get; set; }
        [DisplayName("Mô tả")] public string? MoTa { get; set; }
    }

    public class PhongDTO
    {
        [DisplayName("Mã")] public int MaPhong { get; set; }
        [DisplayName("Số phòng")] public string SoPhong { get; set; } = "";
        [DisplayName("Tầng")] public int Tang { get; set; }
        [Browsable(false)] public int MaLoaiPhong { get; set; }
        [DisplayName("Loại phòng")] public string TenLoai { get; set; } = "";
        [DisplayName("Giá/đêm")] public decimal GiaTheoDem { get; set; }
        [DisplayName("Sức chứa")] public int SoNguoiToiDa { get; set; }
        [Browsable(false)] public string TrangThaiMa { get; set; } = "";
        [DisplayName("Trạng thái")] public string TrangThai { get; set; } = "";
        [DisplayName("Ghi chú")] public string? GhiChu { get; set; }
    }

    /// <summary>Phòng còn trống trong khoảng ngày (dùng cho tìm phòng và đặt phòng).</summary>
    public class PhongTrongDTO
    {
        [DisplayName("Chọn")] public bool Chon { get; set; }
        [Browsable(false)] public int MaPhong { get; set; }
        [DisplayName("Số phòng")] public string SoPhong { get; set; } = "";
        [DisplayName("Tầng")] public int Tang { get; set; }
        [DisplayName("Loại phòng")] public string TenLoai { get; set; } = "";
        [DisplayName("Sức chứa")] public int SoNguoiToiDa { get; set; }
        [DisplayName("Giá/đêm")] public decimal GiaTheoDem { get; set; }
        [Browsable(false)] public string TrangThaiMa { get; set; } = "";
        [DisplayName("Hiện tại")] public string TrangThai { get; set; } = "";
    }

    /// <summary>Một ô trên sơ đồ phòng.</summary>
    public class PhongSoDoDTO
    {
        public int MaPhong { get; set; }
        public string SoPhong { get; set; } = "";
        public int Tang { get; set; }
        public string TenLoai { get; set; } = "";
        public string TrangThai { get; set; } = "";
        public string? TenKhach { get; set; }
    }

    /// <summary>Điều kiện lọc + sắp xếp + phân trang cho màn hình Quản lý phòng.</summary>
    public class LocPhong
    {
        public string TuKhoa { get; set; } = "";
        public int? MaLoaiPhong { get; set; }
        public string? TrangThai { get; set; }
        public string SapXep { get; set; } = "SoPhong";   // SoPhong | Tang | GiaTang | GiaGiam
        public int Trang { get; set; } = 1;
        public int KichThuocTrang { get; set; } = 12;
    }

    /// <summary>Kết quả 1 trang dữ liệu kèm tổng số dòng (để tính số trang).</summary>
    public class KetQuaTrangPhong
    {
        public List<PhongDTO> DanhSach { get; set; } = new List<PhongDTO>();
        public int TongSo { get; set; }
    }
}
