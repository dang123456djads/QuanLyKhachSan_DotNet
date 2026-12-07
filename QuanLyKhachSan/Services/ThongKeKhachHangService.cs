using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Thống kê khách hàng: top khách chi tiêu nhiều, lượt đặt/hủy theo tháng.
    /// Phụ trách: Khánh
    /// </summary>
    public class ThongKeKhachHangService
    {
        /// <summary>[LINQ - Truy vấn 3 bảng + Nhóm + Tổng hợp + Sắp xếp] Top khách chi tiêu nhiều nhất trong năm.</summary>
        public List<TopKhachHangDTO> TopKhachHang(int nam, int soLuong)
        {
            using var db = new MyDbContext();
            var q = from hd in db.HoaDon
                    join dp in db.DatPhong on hd.MaDatPhong equals dp.MaDatPhong
                    join kh in db.KhachHang on dp.MaKH equals kh.MaKH
                    where hd.NgayLap.Year == nam
                    group hd by new { kh.MaKH, kh.HoTen, kh.CCCD, kh.QuocTich } into g
                    select new TopKhachHangDTO
                    {
                        HoTen = g.Key.HoTen,
                        CCCD = g.Key.CCCD,
                        QuocTich = g.Key.QuocTich,
                        SoLanLuuTru = g.Count(),
                        TongChiTieu = g.Sum(x => x.TongTien)
                    };
            return q.OrderByDescending(x => x.TongChiTieu).Take(soLuong).ToList();
        }

        /// <summary>[LINQ - Nhóm theo tháng + Đếm có điều kiện] Lượt đặt, hoàn thành, hủy theo từng tháng.</summary>
        public List<LuotDatThangDTO> LuotDatTheoThang(int nam)
        {
            using var db = new MyDbContext();
            var theoThang = db.DatPhong
                .Where(d => d.NgayDat.Year == nam)
                .GroupBy(d => d.NgayDat.Month)
                .Select(g => new
                {
                    Thang = g.Key,
                    Tong = g.Count(),
                    HoanThanh = g.Count(x => x.TrangThai == TTDatPhong.DaTra),
                    Huy = g.Count(x => x.TrangThai == TTDatPhong.DaHuy)
                })
                .ToList();

            // Đủ 12 tháng (tháng không có dữ liệu = 0)
            return Enumerable.Range(1, 12).Select(t =>
            {
                var x = theoThang.FirstOrDefault(r => r.Thang == t);
                int tong = x?.Tong ?? 0, huy = x?.Huy ?? 0;
                return new LuotDatThangDTO
                {
                    Thang = t,
                    TongLuot = tong,
                    HoanThanh = x?.HoanThanh ?? 0,
                    DaHuy = huy,
                    TyLeHuy = tong == 0 ? 0 : Math.Round(100.0 * huy / tong, 1)
                };
            }).ToList();
        }

        public List<int> LayCacNam()
        {
            using var db = new MyDbContext();
            var ds = db.DatPhong.Select(d => d.NgayDat.Year).Distinct().OrderByDescending(n => n).ToList();
            if (!ds.Contains(DateTime.Today.Year)) ds.Insert(0, DateTime.Today.Year);
            return ds;
        }
    }
}
