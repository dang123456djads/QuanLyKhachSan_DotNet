using System.ComponentModel;

namespace QuanLyKhachSan.DTO
{
    // ===== Phụ trách: Khánh =====

    public class KhachHangDTO
    {
        [DisplayName("Mã")] public int MaKH { get; set; }
        [DisplayName("Họ tên")] public string HoTen { get; set; } = "";
        [DisplayName("CCCD/Hộ chiếu")] public string CCCD { get; set; } = "";
        [DisplayName("SĐT")] public string SDT { get; set; } = "";
        [DisplayName("Email")] public string? Email { get; set; }
        [DisplayName("Ngày sinh")] public DateTime? NgaySinh { get; set; }
        [DisplayName("Giới tính")] public string? GioiTinh { get; set; }
        [DisplayName("Quốc tịch")] public string QuocTich { get; set; } = "";
        [DisplayName("Số lần lưu trú")] public int SoLanLuuTru { get; set; }
    }

    /// <summary>Dùng cho ComboBox chọn khách hàng.</summary>
    public class KhachHangChonDTO
    {
        public int MaKH { get; set; }
        public string HienThi { get; set; } = "";
    }

    public class DatPhongDTO
    {
        [DisplayName("Mã phiếu")] public int MaDatPhong { get; set; }
        [Browsable(false)] public int MaKH { get; set; }
        [DisplayName("Khách hàng")] public string KhachHang { get; set; } = "";
        [DisplayName("SĐT")] public string SDT { get; set; } = "";
        [DisplayName("Phòng")] public string DanhSachPhong { get; set; } = "";
        [DisplayName("Ngày nhận")] public DateTime NgayNhan { get; set; }
        [DisplayName("Ngày trả")] public DateTime NgayTra { get; set; }
        [DisplayName("Số đêm")] public int SoDem { get; set; }
        [DisplayName("Tiền cọc")] public decimal TienCoc { get; set; }
        [Browsable(false)] public string TrangThaiMa { get; set; } = "";
        [DisplayName("Trạng thái")] public string TrangThai { get; set; } = "";
        [DisplayName("Thời gian đặt")] public DateTime ThoiGianDat { get; set; }
        [DisplayName("Ghi chú")] public string? GhiChu { get; set; }
    }

    public class LichSuDTO
    {
        [DisplayName("Mã phiếu")] public int MaDatPhong { get; set; }
        [DisplayName("Phòng")] public string DanhSachPhong { get; set; } = "";
        [DisplayName("Ngày nhận")] public DateTime NgayNhan { get; set; }
        [DisplayName("Ngày trả")] public DateTime NgayTra { get; set; }
        [Browsable(false)] public string TrangThaiMa { get; set; } = "";
        [DisplayName("Trạng thái")] public string TrangThai { get; set; } = "";
        [DisplayName("Tổng tiền HĐ")] public decimal? TongTien { get; set; }
    }
}
