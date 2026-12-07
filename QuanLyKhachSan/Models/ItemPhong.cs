using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Models
{
    // Phụ trách: Nguyên
    [Table("Phong")] //Tên trùng với tên table trong csdl (giống mẫu ItemPhongBan của thầy)
    public class ItemPhong
    {
        [Key]
        public int MaPhong { get; set; }
        public string SoPhong { get; set; } = "";
        public int Tang { get; set; }
        public int MaLoaiPhong { get; set; }                // FK -> LoaiPhong
        public string TrangThai { get; set; } = TTPhong.Trong;    // Trong | DangO | DonDep | BaoTri
        public string? GhiChu { get; set; }
    }
}
