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

            // [LINQ - Nhóm trên CSDL] Số phòng của từng loại
            var soPhongTheoLoai = db.Phong.GroupBy(p => p.MaLoaiPhong)
                                          .Select(g => new { MaLoai = g.Key, SoPhong = g.Count() })
                                          .ToDictionary(x => x.MaLoai, x => x.SoPhong);

            var cacLoai = db.LoaiPhong.OrderBy(l => l.GiaTheoDem).ToList();

            // [LINQ - Nhóm (group join) + Tổng hợp] trong bộ nhớ: mỗi loại phòng 1 dòng
            var ketQua = from l in cacLoai
                         join x in luotThue on l.MaLoaiPhong equals x.MaLoaiPhong into nhom
                         let soDem = nhom.Sum(x => TinhTien.SoDem(x.NgayNhanThucTe!.Value, x.NgayTraThucTe!.Value))
                         let soPhong = soPhongTheoLoai.GetValueOrDefault(l.MaLoaiPhong)
                         select new ThongKeLoaiPhongDTO
                         {
                             TenLoai = l.TenLoai,
                             SoPhong = soPhong,
                             SoLuotThue = nhom.Count(),
                             SoDemDaBan = soDem,
                             DoanhThu = nhom.Sum(x => x.DonGia * TinhTien.SoDem(x.NgayNhanThucTe!.Value, x.NgayTraThucTe!.Value)),
                             CongSuat = soPhong == 0 ? 0 : Math.Round(100.0 * soDem / (soPhong * soNgay), 1)
                         };
            return ketQua.ToList();
        }
    }
}
