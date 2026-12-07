using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.Models
{
    // Phụ trách: Đăng
    [Table("DichVu")] //Tên trùng với tên table trong csdl (giống mẫu ItemPhongBan của thầy)
    public class ItemDichVu
    {
        [Key]
        public int MaDV { get; set; }
        public string TenDV { get; set; } = "";
        public string DonViTinh { get; set; } = "";
        [Column(TypeName = "decimal(18,0)")]
        public decimal DonGia { get; set; }
        public bool TrangThai { get; set; } = true;        // true: đang kinh doanh
    }
}
