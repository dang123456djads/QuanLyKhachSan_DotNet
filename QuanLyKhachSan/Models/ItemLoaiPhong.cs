using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.Models
{
    [Table("LoaiPhong")]
    public class ItemLoaiPhong
    {
        [Key]
        public int MaLoaiPhong { get; set; }
        public string TenLoai { get; set; } = "";
        [Column(TypeName = "decimal(18,0)")]
        public decimal GiaTheoDem { get; set; }
        public int SoNguoiToiDa { get; set; }
        public string? MoTa { get; set; }
    }
}
