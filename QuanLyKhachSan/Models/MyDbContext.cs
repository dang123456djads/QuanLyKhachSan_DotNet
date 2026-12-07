using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Models
{
    /// <summary>
    /// Lớp kết nối CSDL, viết theo mẫu MyDbContext của thầy (Lab6).
    /// Mỗi DbSet tương ứng với 1 bảng trong SQL Server.
    /// </summary>
    public class MyDbContext : DbContext
    {
        //Khai báo các bảng trong csdl
        // --- Phần của Đăng ---
        public DbSet<ItemNhanVien> NhanVien { get; set; }
        public DbSet<ItemDichVu> DichVu { get; set; }
        public DbSet<ItemSuDungDichVu> SuDungDichVu { get; set; }
        public DbSet<ItemHoaDon> HoaDon { get; set; }

        // --- Phần của Nguyên ---
        public DbSet<ItemLoaiPhong> LoaiPhong { get; set; }
        public DbSet<ItemPhong> Phong { get; set; }

        // --- Phần của Khánh ---
        public DbSet<ItemKhachHang> KhachHang { get; set; }
        public DbSet<ItemDatPhong> DatPhong { get; set; }
        public DbSet<ItemChiTietDatPhong> ChiTietDatPhong { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Thầy viết thẳng chuỗi kết nối ở đây. Nhóm đọc từ appsettings.json
            // để mỗi bạn chỉ cần sửa file đó cho đúng tên SQL Server trên máy mình.
            optionsBuilder.UseSqlServer(CauHinh.ChuoiKetNoi);
        }
    }
}
