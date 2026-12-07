using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Sao lưu và phục hồi CSDL bằng lệnh BACKUP/RESTORE của SQL Server.
    /// Phụ trách: Khánh
    /// </summary>
    public class SaoLuuService
    {
        private static string TenCSDL => new SqlConnectionStringBuilder(CauHinh.ChuoiKetNoi).InitialCatalog;

        /// <summary>Sao lưu toàn bộ CSDL ra file .bak bằng lệnh BACKUP DATABASE (ghi đè nếu file đã có).</summary>
        public void SaoLuu(string duongDanFile)
        {
            using var db = new MyDbContext();
            // Tên CSDL không truyền được bằng tham số nên đặt trong [ ] ; đường dẫn file thì dùng tham số {0}
            string sql = "BACKUP DATABASE [" + TenCSDL + "] TO DISK = {0} WITH INIT, FORMAT";
            db.Database.ExecuteSqlRaw(sql, duongDanFile);
        }

        /// <summary>Phục hồi: phải kết nối vào master và ngắt các kết nối khác tới CSDL.</summary>
        public void PhucHoi(string duongDanFile)
        {
            var csb = new SqlConnectionStringBuilder(CauHinh.ChuoiKetNoi) { InitialCatalog = "master" };
            SqlConnection.ClearAllPools();

            using var conn = new SqlConnection(csb.ConnectionString);
            conn.Open();
            string ten = TenCSDL;
            string sql = $@"
ALTER DATABASE [{ten}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE [{ten}] FROM DISK = @file WITH REPLACE;
ALTER DATABASE [{ten}] SET MULTI_USER;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@file", duongDanFile);
            cmd.CommandTimeout = 300;
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch
            {
                // Lỗi giữa chừng thì cố mở lại chế độ nhiều người dùng
                using var mo = new SqlCommand($"ALTER DATABASE [{ten}] SET MULTI_USER;", conn);
                try { mo.ExecuteNonQuery(); } catch { /* bỏ qua */ }
                throw;
            }
        }
    }
}
