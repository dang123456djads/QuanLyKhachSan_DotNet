using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Models
{
    /// <summary>
    /// Lớp kết nối CSDL.
    /// Mỗi DbSet tương ứng với 1 bảng trong SQL Server.
    /// </summary>
    public class MyDbContext : DbContext
    {
        public DbSet<ItemNhanVien> NhanVien { get; set; }
        public DbSet<ItemDichVu> DichVu { get; set; }
        public DbSet<ItemSuDungDichVu> SuDungDichVu { get; set; }
        public DbSet<ItemHoaDon> HoaDon { get; set; }

        public DbSet<ItemLoaiPhong> LoaiPhong { get; set; }
        public DbSet<ItemPhong> Phong { get; set; }

        public DbSet<ItemKhachHang> KhachHang { get; set; }
        public DbSet<ItemDatPhong> DatPhong { get; set; }
        public DbSet<ItemChiTietDatPhong> ChiTietDatPhong { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(CauHinh.ChuoiKetNoi);
        }
    }
}
