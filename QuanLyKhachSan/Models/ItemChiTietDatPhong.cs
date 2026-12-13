using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.Models
{
    [Table("ChiTietDatPhong")]
    public class ItemChiTietDatPhong
    {
        [Key]
        public int MaCTDP { get; set; }
        public int MaDatPhong { get; set; }                 // FK -> DatPhong
        public int MaPhong { get; set; }                    // FK -> Phong
        [Column(TypeName = "decimal(18,0)")]
        public decimal DonGia { get; set; }                 // giá phòng tại thời điểm đặt
        public DateTime? NgayNhanThucTe { get; set; }
        public DateTime? NgayTraThucTe { get; set; }
    }
}
