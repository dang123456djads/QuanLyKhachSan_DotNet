using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.Models
{
    // Phụ trách: Khánh
    [Table("KhachHang")] //Tên trùng với tên table trong csdl (giống mẫu ItemPhongBan của thầy)
    public class ItemKhachHang
    {
        [Key]
        public int MaKH { get; set; }
        public string HoTen { get; set; } = "";
        public string CCCD { get; set; } = "";              // CCCD (người Việt) hoặc số hộ chiếu
        public string SDT { get; set; } = "";
        public string? Email { get; set; }
        public DateTime? NgaySinh { get; set; }
        public string? GioiTinh { get; set; }
        public string QuocTich { get; set; } = "Việt Nam";
    }
}
