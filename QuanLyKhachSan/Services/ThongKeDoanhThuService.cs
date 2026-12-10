using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Thống kê doanh thu theo tháng và dịch vụ bán chạy.
    /// Phụ trách: Đăng
    /// </summary>
    public class ThongKeDoanhThuService
    {
        /// <summary>[LINQ - Nhóm theo tháng + Tổng hợp Sum/Count] Doanh thu 12 tháng của 1 năm.</summary>
        public List<DoanhThuThangDTO> DoanhThuTheoThang(int nam)
        {
            using var db = new MyDbContext();
            var theoThang = db.HoaDon
                .Where(h => h.NgayLap.Year == nam)
                .GroupBy(h => h.NgayLap.Month)
                .Select(g => new DoanhThuThangDTO
                {
                    Thang = g.Key,
                    SoHoaDon = g.Count(),
                    TienPhong = g.Sum(x => x.TienPhong),
                    TienDichVu = g.Sum(x => x.TienDichVu),
                    GiamGia = g.Sum(x => x.GiamGia),
                    DoanhThu = g.Sum(x => x.TongTien)
                })
                .ToList();

            // Bổ sung các tháng không có hóa đơn để đủ 12 tháng
            List<DoanhThuThangDTO> ketQua = new List<DoanhThuThangDTO>();
            for (int thang = 1; thang <= 12; thang++)
            {
                DoanhThuThangDTO? dong = theoThang.FirstOrDefault(x => x.Thang == thang);
                if (dong == null)
                {
                    dong = new DoanhThuThangDTO();
                    dong.Thang = thang;
                }
                ketQua.Add(dong);
            }
            return ketQua;
        }

        /// <summary>[LINQ - Truy vấn 2 bảng + Nhóm + Sắp xếp] Dịch vụ có doanh thu cao nhất trong năm.</summary>
        public List<TopDichVuDTO> TopDichVu(int nam, int soLuong)
        {
            using var db = new MyDbContext();
            var q = from s in db.SuDungDichVu
                    join d in db.DichVu on s.MaDV equals d.MaDV
                    where s.NgaySuDung.Year == nam
                    group s by d.TenDV into g
                    select new TopDichVuDTO
                    {
                        TenDV = g.Key,
                        SoLuong = g.Sum(x => x.SoLuong),
                        DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                    };
            return q.OrderByDescending(x => x.DoanhThu).Take(soLuong).ToList();
        }

        /// <summary>Các năm có hóa đơn (để chọn trong ComboBox).</summary>
        public List<int> LayCacNam()
        {
            using var db = new MyDbContext();
            var ds = db.HoaDon.Select(h => h.NgayLap.Year).Distinct().OrderByDescending(n => n).ToList();
            if (!ds.Contains(DateTime.Today.Year)) ds.Insert(0, DateTime.Today.Year);
            return ds;
        }
    }
}
