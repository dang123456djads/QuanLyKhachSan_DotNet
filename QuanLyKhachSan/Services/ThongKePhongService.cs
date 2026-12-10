using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Thống kê theo loại phòng: lượt thuê, số đêm, doanh thu, công suất phòng.
    /// Phụ trách: Nguyên
    /// </summary>
    public class ThongKePhongService
    {
        /// <summary>
        /// Thống kê theo loại phòng trong khoảng ngày (theo ngày trả phòng thực tế):
        /// số lượt thuê, số đêm bán, doanh thu tiền phòng và công suất = đêm bán / (số phòng × số ngày).
        /// </summary>
        public List<ThongKeLoaiPhongDTO> ThongKeTheoLoaiPhong(DateTime tuNgay, DateTime denNgay)
        {
            DateTime tu = tuNgay.Date;
            DateTime denCuoi = denNgay.Date.AddDays(1);
            int soNgay = (denCuoi - tu).Days;

            using var db = new MyDbContext();

            // [LINQ - Truy vấn 4 bảng] Các lượt thuê đã trả phòng trong khoảng thời gian
            var luotThue = (from ct in db.ChiTietDatPhong
                            join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
                            join p in db.Phong on ct.MaPhong equals p.MaPhong
                            join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
                            where dp.TrangThai == TTDatPhong.DaTra
                               && ct.NgayTraThucTe >= tu && ct.NgayTraThucTe < denCuoi
                            select new { l.MaLoaiPhong, ct.DonGia, ct.NgayNhanThucTe, ct.NgayTraThucTe })
                           .ToList();

            var cacLoai = db.LoaiPhong.OrderBy(l => l.GiaTheoDem).ToList();

            // Mỗi loại phòng 1 dòng: cộng dồn các lượt thuê thuộc loại đó
            List<ThongKeLoaiPhongDTO> ketQua = new List<ThongKeLoaiPhongDTO>();
            foreach (var l in cacLoai)
            {
                int soPhong = db.Phong.Count(p => p.MaLoaiPhong == l.MaLoaiPhong);
                int soLuot = 0;
                int soDem = 0;
                decimal doanhThu = 0;
                foreach (var x in luotThue)
                {
                    if (x.MaLoaiPhong != l.MaLoaiPhong) continue;
                    if (x.NgayNhanThucTe == null || x.NgayTraThucTe == null) continue;
                    int dem = TinhTien.SoDem(x.NgayNhanThucTe.Value, x.NgayTraThucTe.Value);
                    soLuot++;
                    soDem += dem;
                    doanhThu += x.DonGia * dem;
                }

                ThongKeLoaiPhongDTO dong = new ThongKeLoaiPhongDTO();
                dong.TenLoai = l.TenLoai;
                dong.SoPhong = soPhong;
                dong.SoLuotThue = soLuot;
                dong.SoDemDaBan = soDem;
                dong.DoanhThu = doanhThu;
                // Công suất = số đêm đã bán / (số phòng × số ngày) × 100%
                if (soPhong > 0) dong.CongSuat = Math.Round(100.0 * soDem / (soPhong * soNgay), 1);
                ketQua.Add(dong);
            }
            return ketQua;
        }
    }
}
