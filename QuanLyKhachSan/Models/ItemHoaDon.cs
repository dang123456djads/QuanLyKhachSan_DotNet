using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.Models
{
    // Phụ trách: Đăng
    [Table("HoaDon")] //Tên trùng với tên table trong csdl (giống mẫu ItemPhongBan của thầy)
    public class ItemHoaDon
    {
        [Key]
        public int MaHD { get; set; }
        public int MaDatPhong { get; set; }                 // FK -> DatPhong (UNIQUE)
        public int MaNV { get; set; }                       // FK -> NhanVien (người lập)
        public DateTime NgayLap { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal TienPhong { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal TienDichVu { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal GiamGia { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal TongTien { get; set; }
        public string PhuongThucTT { get; set; } = "";
    }
}
