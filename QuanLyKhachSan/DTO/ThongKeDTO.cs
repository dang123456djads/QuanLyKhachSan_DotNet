using System.ComponentModel;

namespace QuanLyKhachSan.DTO
{
    // ----- Đăng: doanh thu -----
    public class DoanhThuThangDTO
    {
        [DisplayName("Tháng")] public int Thang { get; set; }
        [DisplayName("Số hóa đơn")] public int SoHoaDon { get; set; }
        [DisplayName("Tiền phòng")] public decimal TienPhong { get; set; }
        [DisplayName("Tiền dịch vụ")] public decimal TienDichVu { get; set; }
        [DisplayName("Giảm giá")] public decimal GiamGia { get; set; }
        [DisplayName("Doanh thu")] public decimal DoanhThu { get; set; }
    }

    public class TopDichVuDTO
    {
        [DisplayName("Dịch vụ")] public string TenDV { get; set; } = "";
        [DisplayName("Số lượng bán")] public int SoLuong { get; set; }
        [DisplayName("Doanh thu")] public decimal DoanhThu { get; set; }
    }

    // ----- Nguyên: phòng -----
    public class ThongKeLoaiPhongDTO
    {
        [DisplayName("Loại phòng")] public string TenLoai { get; set; } = "";
        [DisplayName("Số phòng")] public int SoPhong { get; set; }
        [DisplayName("Lượt thuê")] public int SoLuotThue { get; set; }
        [DisplayName("Số đêm đã bán")] public int SoDemDaBan { get; set; }
        [DisplayName("Doanh thu phòng")] public decimal DoanhThu { get; set; }
        [DisplayName("Công suất (%)")] public double CongSuat { get; set; }
    }

    // ----- Khánh: khách hàng -----
    public class TopKhachHangDTO
    {
        [DisplayName("Họ tên")] public string HoTen { get; set; } = "";
        [DisplayName("CCCD/Hộ chiếu")] public string CCCD { get; set; } = "";
        [DisplayName("Quốc tịch")] public string QuocTich { get; set; } = "";
        [DisplayName("Số lần lưu trú")] public int SoLanLuuTru { get; set; }
        [DisplayName("Tổng chi tiêu")] public decimal TongChiTieu { get; set; }
    }

    public class LuotDatThangDTO
    {
        [DisplayName("Tháng")] public int Thang { get; set; }
        [DisplayName("Tổng lượt đặt")] public int TongLuot { get; set; }
        [DisplayName("Hoàn thành")] public int HoanThanh { get; set; }
        [DisplayName("Đã hủy")] public int DaHuy { get; set; }
        [DisplayName("Tỷ lệ hủy (%)")] public double TyLeHuy { get; set; }
    }
}
