using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Models
{
    // Phụ trách: Đăng
    [Table("NhanVien")] //Tên trùng với tên table trong csdl (giống mẫu ItemPhongBan của thầy)
    public class ItemNhanVien
    {
        [Key]
        public int MaNV { get; set; }
        public string HoTen { get; set; } = "";
        public string TenDangNhap { get; set; } = "";
        public string MatKhauHash { get; set; } = "";
        public string VaiTro { get; set; } = VaiTroNV.LeTan;      // Admin | LeTan | KeToan
        public string? SDT { get; set; }
        public bool TrangThai { get; set; } = true;        // true: đang làm, false: đã khóa
    }
}
