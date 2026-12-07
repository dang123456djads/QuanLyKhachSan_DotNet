using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyKhachSan.Models
{
    // Phụ trách: Đăng
    [Table("SuDungDichVu")] //Tên trùng với tên table trong csdl (giống mẫu ItemPhongBan của thầy)
    public class ItemSuDungDichVu
    {
        [Key]
        public int MaSDDV { get; set; }
        public int MaCTDP { get; set; }                     // FK -> ChiTietDatPhong
        public int MaDV { get; set; }                       // FK -> DichVu
        public int SoLuong { get; set; }
        [Column(TypeName = "decimal(18,0)")]
        public decimal DonGia { get; set; }                 // giá tại thời điểm sử dụng
        public DateTime NgaySuDung { get; set; }
    }
}
