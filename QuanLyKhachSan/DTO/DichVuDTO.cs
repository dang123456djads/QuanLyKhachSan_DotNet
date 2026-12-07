using System.ComponentModel;

namespace QuanLyKhachSan.DTO
{
    // ===== Phụ trách: Đăng =====

    public class NhanVienDTO
    {
        [DisplayName("Mã")] public int MaNV { get; set; }
        [DisplayName("Họ tên")] public string HoTen { get; set; } = "";
        [DisplayName("Tên đăng nhập")] public string TenDangNhap { get; set; } = "";
        [Browsable(false)] public string VaiTroMa { get; set; } = "";
        [DisplayName("Vai trò")] public string VaiTro { get; set; } = "";
        [DisplayName("SĐT")] public string? SDT { get; set; }
        [DisplayName("Đang làm")] public bool TrangThai { get; set; }
        [DisplayName("Số phiếu đã lập")] public int SoPhieuDaLap { get; set; }
    }

    public class DichVuDTO
    {
        [DisplayName("Mã")] public int MaDV { get; set; }
        [DisplayName("Tên dịch vụ")] public string TenDV { get; set; } = "";
        [DisplayName("Đơn vị tính")] public string DonViTinh { get; set; } = "";
        [DisplayName("Đơn giá")] public decimal DonGia { get; set; }
        [DisplayName("Đang kinh doanh")] public bool TrangThai { get; set; }
        [DisplayName("Số lần được gọi")] public int SoLanSuDung { get; set; }
    }

    /// <summary>Phòng đang có khách ở (để ghi dịch vụ).</summary>
    public class PhongDangODTO
    {
        [Browsable(false)] public int MaCTDP { get; set; }
        [DisplayName("Phòng")] public string SoPhong { get; set; } = "";
        [DisplayName("Khách hàng")] public string KhachHang { get; set; } = "";
        [DisplayName("Mã phiếu")] public int MaDatPhong { get; set; }
        [DisplayName("Thời gian nhận")] public DateTime? ThoiGianNhan { get; set; }
        [DisplayName("Trả dự kiến")] public DateTime NgayTraDuKien { get; set; }
    }

    public class SuDungDichVuDTO
    {
        [Browsable(false)] public int MaSDDV { get; set; }
        [DisplayName("Dịch vụ")] public string TenDV { get; set; } = "";
        [DisplayName("ĐVT")] public string DonViTinh { get; set; } = "";
        [DisplayName("SL")] public int SoLuong { get; set; }
        [DisplayName("Đơn giá")] public decimal DonGia { get; set; }
        [DisplayName("Thành tiền")] public decimal ThanhTien { get; set; }
        [DisplayName("Thời gian gọi")] public DateTime ThoiGianDung { get; set; }
    }

    /// <summary>1 dòng trên hóa đơn (tiền phòng hoặc 1 loại dịch vụ).</summary>
    public class DongHoaDonDTO
    {
        [DisplayName("Nội dung")] public string NoiDung { get; set; } = "";
        [DisplayName("SL")] public int SoLuong { get; set; }
        [DisplayName("ĐVT")] public string DonViTinh { get; set; } = "";
        [DisplayName("Đơn giá")] public decimal DonGia { get; set; }
        [DisplayName("Thành tiền")] public decimal ThanhTien { get; set; }
    }

    /// <summary>Hóa đơn (tạm tính trước khi thanh toán, hoặc đã lập xong để in).</summary>
    public class HoaDonDTO
    {
        public int MaHD { get; set; }
        public int MaDatPhong { get; set; }
        public string TenKhach { get; set; } = "";
        public string CCCD { get; set; } = "";
        public string SDT { get; set; } = "";
        public DateTime NgayNhan { get; set; }
        public DateTime NgayTra { get; set; }
        public List<DongHoaDonDTO> CacDong { get; set; } = new();
        public decimal TienPhong { get; set; }
        public decimal TienDichVu { get; set; }
        public decimal GiamGia { get; set; }
        public decimal TongTien { get; set; }
        public decimal TienCoc { get; set; }
        public decimal ConPhaiTra => TongTien - TienCoc;
        public string PhuongThucTT { get; set; } = "";
        public string NhanVienLap { get; set; } = "";
        public DateTime NgayLap { get; set; }
    }
}
