using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Nghiệp vụ Đặt phòng -> Nhận phòng -> (Hủy). Theo dõi trạng thái phiếu đặt.
    /// Phụ trách: Khánh
    /// </summary>
    public class DatPhongService
    {
        /// <summary>Danh sách phiếu đặt phòng có lọc theo trạng thái, từ khóa, khoảng ngày nhận.</summary>
        public List<DatPhongDTO> LayDanhSach(string? trangThai, string tuKhoa = "", DateTime? tuNgay = null, DateTime? denNgay = null)
        {
            tuKhoa = tuKhoa.Trim();
            using var db = new MyDbContext();

            // [LINQ - Truy vấn 2 bảng] DatPhong + KhachHang
            var q = from dp in db.DatPhong
                    join kh in db.KhachHang on dp.MaKH equals kh.MaKH
                    select new { dp, kh };

            // [LINQ - Lọc]
            if (!string.IsNullOrEmpty(trangThai)) q = q.Where(x => x.dp.TrangThai == trangThai);
            if (tuKhoa != "")
                q = q.Where(x => x.kh.HoTen.Contains(tuKhoa) || x.kh.SDT.Contains(tuKhoa) || x.kh.CCCD.Contains(tuKhoa));
            if (tuNgay.HasValue) q = q.Where(x => x.dp.NgayNhanDuKien >= tuNgay.Value.Date);
            if (denNgay.HasValue) q = q.Where(x => x.dp.NgayNhanDuKien <= denNgay.Value.Date);

            // [LINQ - Sắp xếp + Chuyển đổi]
            var ds = q.OrderByDescending(x => x.dp.NgayNhanDuKien).ThenByDescending(x => x.dp.MaDatPhong)
                      .Select(x => new DatPhongDTO
                      {
                          MaDatPhong = x.dp.MaDatPhong,
                          MaKH = x.kh.MaKH,
                          KhachHang = x.kh.HoTen,
                          SDT = x.kh.SDT,
                          NgayNhan = x.dp.NgayNhanDuKien,
                          NgayTra = x.dp.NgayTraDuKien,
                          TienCoc = x.dp.TienCoc,
                          TrangThaiMa = x.dp.TrangThai,
                          ThoiGianDat = x.dp.NgayDat,
                          GhiChu = x.dp.GhiChu
                      })
                      .ToList();

            var phongTheoPhieu = LayPhongTheoPhieu(db, ds.Select(d => d.MaDatPhong).ToList());
            foreach (var d in ds)
            {
                d.DanhSachPhong = phongTheoPhieu.GetValueOrDefault(d.MaDatPhong, "");
                d.SoDem = (d.NgayTra - d.NgayNhan).Days;
                d.TrangThai = HienThi.Ten(HienThi.TrangThaiDatPhong, d.TrangThaiMa);
            }
            return ds;
        }

        /// <summary>Các phiếu đang có khách ở (phần Trả phòng của Đăng gọi hàm này).</summary>
        public List<DatPhongDTO> LayDangO() => LayDanhSach(TTDatPhong.DaNhan);

        /// <summary>
        /// Tạo phiếu đặt phòng cho 1 khách, gồm 1 hoặc nhiều phòng. Trả về mã phiếu.
        /// Kiểm tra phòng trống + lưu DatPhong + ChiTietDatPhong trong cùng 1 transaction.
        /// maNV: nhân viên lập phiếu (Form truyền vào, Service không đọc Session).
        /// </summary>
        public int TaoDatPhong(int maNV, int maKH, DateTime tuNgay, DateTime denNgay, List<int> dsMaPhong, decimal tienCoc, string? ghiChu)
        {
            DateTime tu = tuNgay.Date, den = denNgay.Date;
            if (dsMaPhong.Count == 0) throw new NghiepVuException("Vui lòng chọn ít nhất 1 phòng.");
            if (tu < DateTime.Today) throw new NghiepVuException("Ngày nhận phòng không được ở trong quá khứ.");
            if (den <= tu) throw new NghiepVuException("Ngày trả phải sau ngày nhận ít nhất 1 ngày.");
            if (tienCoc < 0) throw new NghiepVuException("Tiền cọc không được âm.");
            KiemTra.DoDaiToiDa(ghiChu, 255, "Ghi chú");

            using var db = new MyDbContext();
            if (!db.KhachHang.Any(k => k.MaKH == maKH))
                throw new NghiepVuException("Vui lòng chọn khách hàng.");

            using var tran = db.Database.BeginTransaction();

            // Chống đặt trùng khi 2 lễ tân bấm "Xác nhận" cùng lúc:
            // xin khóa ứng dụng "DatPhong" của SQL Server (sp_getapplock), khóa giữ tới khi transaction kết thúc.
            // Tại một thời điểm chỉ 1 giao dịch được "kiểm tra phòng trống + ghi phiếu";
            // giao dịch thứ 2 phải chờ, và khi được chạy sẽ thấy phiếu của giao dịch thứ nhất.
            int kqKhoa = db.Database
                .SqlQueryRaw<int>("DECLARE @kq INT; " +
                                  "EXEC @kq = sp_getapplock @Resource = N'DatPhong', @LockMode = 'Exclusive', " +
                                  "@LockOwner = 'Transaction', @LockTimeout = 10000; " +
                                  "SELECT @kq AS Value;")
                .AsEnumerable().First();
            if (kqKhoa < 0)
                throw new NghiepVuException("Hệ thống đang bận xử lý đặt phòng khác. Vui lòng thử lại.");

            // Gọi sang phần của Nguyên: kiểm tra lại phòng còn trống, dùng CHUNG transaction ở trên
            var phongCon = PhongService.TimPhongTrong(db, tu, den).Select(p => p.MaPhong).ToHashSet();
            if (dsMaPhong.Any(m => !phongCon.Contains(m)))
                throw new NghiepVuException("Có phòng vừa được người khác đặt. Hãy tìm lại phòng trống.");

            // [LINQ - Truy vấn 2 bảng] lấy giá hiện tại của các phòng được chọn
            var giaPhong = (from p in db.Phong
                            join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
                            where dsMaPhong.Contains(p.MaPhong)
                            select new { p.MaPhong, l.GiaTheoDem })
                           .ToList();

            decimal tongDuKien = giaPhong.Sum(g => g.GiaTheoDem) * (den - tu).Days;
            if (tienCoc > tongDuKien)
                throw new NghiepVuException($"Tiền cọc không được lớn hơn tổng tiền phòng dự kiến ({tongDuKien:N0} đ).");

            var phieu = new ItemDatPhong
            {
                MaKH = maKH,
                MaNV = maNV,
                NgayDat = DateTime.Now,
                NgayNhanDuKien = tu,
                NgayTraDuKien = den,
                TienCoc = tienCoc,
                TrangThai = TTDatPhong.DaDat,
                GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()
            };
            db.DatPhong.Add(phieu);
            db.SaveChanges();   // để có MaDatPhong

            foreach (var g in giaPhong)
            {
                db.ChiTietDatPhong.Add(new ItemChiTietDatPhong
                {
                    MaDatPhong = phieu.MaDatPhong,
                    MaPhong = g.MaPhong,
                    DonGia = g.GiaTheoDem      // lưu giá tại thời điểm đặt
                });
            }
            db.SaveChanges();
            tran.Commit();
            return phieu.MaDatPhong;
        }

        /// <summary>
        /// Nhận phòng (check-in): phiếu Đã đặt -> Đang ở, các phòng -> Đang ở,
        /// ghi thời gian nhận thực tế. Thực hiện trong 1 transaction.
        /// </summary>
        public void NhanPhong(int maDatPhong)
        {
            using var db = new MyDbContext();
            using var tran = db.Database.BeginTransaction();

            var phieu = db.DatPhong.Find(maDatPhong) ?? throw new NghiepVuException("Không tìm thấy phiếu đặt phòng.");
            if (phieu.TrangThai != TTDatPhong.DaDat)
                throw new NghiepVuException("Chỉ nhận phòng cho phiếu đang ở trạng thái \"Đã đặt\".");
            if (phieu.NgayNhanDuKien.Date > DateTime.Today)
                throw new NghiepVuException($"Chưa đến ngày nhận phòng ({phieu.NgayNhanDuKien:dd/MM/yyyy}).");
            if (phieu.NgayTraDuKien.Date <= DateTime.Today)
                throw new NghiepVuException("Phiếu đã quá ngày trả phòng dự kiến. Hãy hủy phiếu và đặt lại.");

            var chiTiet = db.ChiTietDatPhong.Where(ct => ct.MaDatPhong == maDatPhong).ToList();
            var dsMaPhong = chiTiet.Select(ct => ct.MaPhong).ToList();
            var cacPhong = db.Phong.Where(p => dsMaPhong.Contains(p.MaPhong)).ToList();

            // [LINQ - Lọc trong bộ nhớ] phòng chưa sẵn sàng (đang dọn, bảo trì, còn khách)
            var chuaSanSang = cacPhong.Where(p => p.TrangThai != TTPhong.Trong).ToList();
            if (chuaSanSang.Any())
                throw new NghiepVuException("Phòng chưa sẵn sàng: " +
                    string.Join(", ", chuaSanSang.Select(p => $"{p.SoPhong} ({HienThi.Ten(HienThi.TrangThaiPhong, p.TrangThai)})")) +
                    ".\nHãy cập nhật trạng thái phòng trên Sơ đồ phòng trước khi nhận.");

            DateTime bayGio = DateTime.Now;
            foreach (var ct in chiTiet) ct.NgayNhanThucTe = bayGio;
            foreach (var p in cacPhong) p.TrangThai = TTPhong.DangO;
            phieu.TrangThai = TTDatPhong.DaNhan;

            db.SaveChanges();
            tran.Commit();
        }

        /// <summary>Hủy phiếu đặt (chỉ hủy được khi khách chưa nhận phòng).</summary>
        public void HuyDatPhong(int maDatPhong, string lyDo)
        {
            using var db = new MyDbContext();
            var phieu = db.DatPhong.Find(maDatPhong) ?? throw new NghiepVuException("Không tìm thấy phiếu đặt phòng.");
            if (phieu.TrangThai != TTDatPhong.DaDat)
                throw new NghiepVuException("Chỉ hủy được phiếu đang ở trạng thái \"Đã đặt\".");

            phieu.TrangThai = TTDatPhong.DaHuy;
            string ghiChu = $"Hủy {DateTime.Now:dd/MM/yyyy HH:mm}: {lyDo}".Trim();
            phieu.GhiChu = (string.IsNullOrEmpty(phieu.GhiChu) ? ghiChu : phieu.GhiChu + " | " + ghiChu);
            if (phieu.GhiChu.Length > 255) phieu.GhiChu = phieu.GhiChu[..255];
            db.SaveChanges();
        }

        /// <summary>Lịch sử đặt phòng của 1 khách, kèm tổng tiền hóa đơn (nếu có).</summary>
        public List<LichSuDTO> LichSuKhach(int maKH)
        {
            using var db = new MyDbContext();

            // [LINQ - Left join 2 bảng] DatPhong + HoaDon (phiếu hủy thì không có hóa đơn)
            // Ngày nhận/trả: ưu tiên ngày THỰC TẾ ghi ở ChiTietDatPhong (khách trả sớm thì hiện đúng ngày trả),
            // phiếu chưa nhận / đã hủy thì chưa có ngày thực tế nên dùng ngày dự kiến.
            var ds = (from dp in db.DatPhong
                      join hd in db.HoaDon on dp.MaDatPhong equals hd.MaDatPhong into g
                      from hd in g.DefaultIfEmpty()
                      where dp.MaKH == maKH
                      orderby dp.NgayNhanDuKien descending
                      select new LichSuDTO
                      {
                          MaDatPhong = dp.MaDatPhong,
                          NgayNhan = db.ChiTietDatPhong.Where(ct => ct.MaDatPhong == dp.MaDatPhong)
                                                       .Min(ct => ct.NgayNhanThucTe) ?? dp.NgayNhanDuKien,
                          NgayTra = db.ChiTietDatPhong.Where(ct => ct.MaDatPhong == dp.MaDatPhong)
                                                      .Max(ct => ct.NgayTraThucTe) ?? dp.NgayTraDuKien,
                          TrangThaiMa = dp.TrangThai,
                          TongTien = hd != null ? hd.TongTien : (decimal?)null
                      }).ToList();

            var phongTheoPhieu = LayPhongTheoPhieu(db, ds.Select(d => d.MaDatPhong).ToList());
            foreach (var d in ds)
            {
                d.DanhSachPhong = phongTheoPhieu.GetValueOrDefault(d.MaDatPhong, "");
                d.TrangThai = HienThi.Ten(HienThi.TrangThaiDatPhong, d.TrangThaiMa);
            }
            return ds;
        }

        /// <summary>
        /// Ghép số phòng của mỗi phiếu thành chuỗi, ví dụ "205, 206".
        /// [LINQ - Truy vấn 2 bảng + Nhóm (GroupBy) trong bộ nhớ]
        /// </summary>
        private static Dictionary<int, string> LayPhongTheoPhieu(MyDbContext db, List<int> dsMaPhieu)
        {
            return (from ct in db.ChiTietDatPhong
                    join p in db.Phong on ct.MaPhong equals p.MaPhong
                    where dsMaPhieu.Contains(ct.MaDatPhong)
                    select new { ct.MaDatPhong, p.SoPhong })
                   .AsEnumerable()
                   .GroupBy(x => x.MaDatPhong)
                   .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.SoPhong).OrderBy(s => s)));
        }
    }
}
