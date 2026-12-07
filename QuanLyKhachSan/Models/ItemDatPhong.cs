using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Models
{
    // Phụ trách: Khánh
    [Table("DatPhong")] //Tên trùng với tên table trong csdl (giống mẫu ItemPhongBan của thầy)
    public class ItemDatPhong
    {
        [Key]
        public int MaDatPhong { get; set; }
        public int MaKH { get; set; }                       // FK -> KhachHang
        public int MaNV { get; set; }                       // FK -> NhanVien (người tạo phiếu)
        public DateTime NgayDat { get; set; }
        public DateTime NgayNhanDuKien { get; set; }
        public DateTime NgayTraDuKien { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal TienCoc { get; set; }
        public string TrangThai { get; set; } = TTDatPhong.DaDat;    // DaDat | DaNhan | DaTra | DaHuy
        public string? GhiChu { get; set; }
    }
}
