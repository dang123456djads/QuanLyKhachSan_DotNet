using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Nghiệp vụ Phòng (dữ liệu chính): thêm/sửa/xóa, lọc, sắp xếp, phân trang,
    /// tìm phòng trống, sơ đồ phòng.
    /// </summary>
    public class PhongService
    {
        /// <summary>Danh sách phòng có lọc, sắp xếp và phân trang.</summary>
        public KetQuaTrangPhong LayDanhSach(LocPhong loc)
        {
            using var db = new MyDbContext();

            // [LINQ - Truy vấn 2 bảng] Nối Phong với LoaiPhong để lấy tên loại, giá
            var q = from p in db.Phong
                    join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
                    select new { p, l };

            // [LINQ - Lọc] theo từ khóa, loại phòng, trạng thái
            string tuKhoa = loc.TuKhoa.Trim();
            if (tuKhoa != "")
                q = q.Where(x => x.p.SoPhong.Contains(tuKhoa) || x.l.TenLoai.Contains(tuKhoa) || (x.p.GhiChu != null && x.p.GhiChu.Contains(tuKhoa)));
            if (loc.MaLoaiPhong.HasValue)
                q = q.Where(x => x.p.MaLoaiPhong == loc.MaLoaiPhong.Value);
            if (!string.IsNullOrEmpty(loc.TrangThai))
                q = q.Where(x => x.p.TrangThai == loc.TrangThai);

            // [LINQ - Sắp xếp]
            if (loc.SapXep == "Tang")
                q = q.OrderBy(x => x.p.Tang).ThenBy(x => x.p.SoPhong);
            else if (loc.SapXep == "GiaTang")
                q = q.OrderBy(x => x.l.GiaTheoDem).ThenBy(x => x.p.SoPhong);
            else if (loc.SapXep == "GiaGiam")
                q = q.OrderByDescending(x => x.l.GiaTheoDem).ThenBy(x => x.p.SoPhong);
            else
                q = q.OrderBy(x => x.p.SoPhong);

            int tongSo = q.Count();

            // [LINQ - Phân trang (Skip/Take) + Chuyển đổi dữ liệu hiển thị (Select)]
            var ds = q.Skip((loc.Trang - 1) * loc.KichThuocTrang)
                      .Take(loc.KichThuocTrang)
                      .Select(x => new PhongDTO
                      {
                          MaPhong = x.p.MaPhong,
                          SoPhong = x.p.SoPhong,
                          Tang = x.p.Tang,
                          MaLoaiPhong = x.l.MaLoaiPhong,
                          TenLoai = x.l.TenLoai,
                          GiaTheoDem = x.l.GiaTheoDem,
                          SoNguoiToiDa = x.l.SoNguoiToiDa,
                          TrangThaiMa = x.p.TrangThai,
                          GhiChu = x.p.GhiChu
                      })
                      .ToList();

            foreach (var d in ds) d.TrangThai = HienThi.Ten(HienThi.TrangThaiPhong, d.TrangThaiMa);
            return new KetQuaTrangPhong { DanhSach = ds, TongSo = tongSo };
        }

        /// <summary>
        /// Tìm các phòng còn trống trong khoảng [tuNgay, denNgay).
        /// Phòng bị coi là bận nếu có phiếu Đã đặt/Đang ở có khoảng ngày giao nhau.
        /// </summary>
        public List<PhongTrongDTO> TimPhongTrong(DateTime tuNgay, DateTime denNgay, int? maLoaiPhong = null,
                                                 int soNguoi = 1, decimal? giaToiDa = null)
        {
            using var db = new MyDbContext();
            return TimPhongTrong(db, tuNgay, denNgay, maLoaiPhong, soNguoi, giaToiDa);
        }

        /// <summary>
        /// Bản dùng chung DbContext (và transaction) của người gọi.
        /// DatPhongService.TaoDatPhong gọi bản này BÊN TRONG transaction để kiểm tra lại phòng trống.
        /// </summary>
        internal static List<PhongTrongDTO> TimPhongTrong(MyDbContext db, DateTime tuNgay, DateTime denNgay,
                                                          int? maLoaiPhong = null, int soNguoi = 1, decimal? giaToiDa = null)
        {
            DateTime tu = tuNgay.Date, den = denNgay.Date;
            if (den <= tu) throw new Exception("Ngày trả phải sau ngày nhận ít nhất 1 ngày.");
            DateTime ngayMai = DateTime.Today.AddDays(1);

            // [LINQ - Truy vấn nhiều bảng] Phong + LoaiPhong, loại bỏ phòng có lịch trùng
            // (truy vấn con trên ChiTietDatPhong + DatPhong, dịch ra SQL là NOT EXISTS)
            var q = from p in db.Phong
                    join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
                    where p.TrangThai != TTPhong.BaoTri
                       && l.SoNguoiToiDa >= soNguoi
                       && !(from ct in db.ChiTietDatPhong
                            join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
                            where ct.MaPhong == p.MaPhong
                               && (dp.TrangThai == TTDatPhong.DaDat || dp.TrangThai == TTDatPhong.DaNhan)
                               && dp.NgayNhanDuKien < den
                               // Khách đang ở mà quá ngày trả dự kiến vẫn còn chiếm phòng ít nhất hết hôm nay
                               && (dp.NgayTraDuKien > tu || (dp.TrangThai == TTDatPhong.DaNhan && ngayMai > tu))
                            select ct.MaCTDP).Any()
                    select new { p, l };

            if (maLoaiPhong.HasValue) q = q.Where(x => x.p.MaLoaiPhong == maLoaiPhong.Value);
            if (giaToiDa.HasValue) q = q.Where(x => x.l.GiaTheoDem <= giaToiDa.Value);

            var ds = q.OrderBy(x => x.l.GiaTheoDem).ThenBy(x => x.p.SoPhong)
                      .Select(x => new PhongTrongDTO
                      {
                          MaPhong = x.p.MaPhong,
                          SoPhong = x.p.SoPhong,
                          Tang = x.p.Tang,
                          TenLoai = x.l.TenLoai,
                          SoNguoiToiDa = x.l.SoNguoiToiDa,
                          GiaTheoDem = x.l.GiaTheoDem,
                          TrangThaiMa = x.p.TrangThai
                      })
                      .ToList();

            foreach (var d in ds) d.TrangThai = HienThi.Ten(HienThi.TrangThaiPhong, d.TrangThaiMa);
            return ds;
        }

        /// <summary>Dữ liệu sơ đồ phòng: mọi phòng kèm tên khách đang ở (nếu có).</summary>
        public List<PhongSoDoDTO> LaySoDoPhong()
        {
            using var db = new MyDbContext();

            // Khách đang ở từng phòng (3 bảng)
            var khachDangO = from ct in db.ChiTietDatPhong
                             join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
                             join kh in db.KhachHang on dp.MaKH equals kh.MaKH
                             where dp.TrangThai == TTDatPhong.DaNhan
                             select new { ct.MaPhong, kh.HoTen };

            // [LINQ - Left join] phòng nào không có khách thì TenKhach = null
            var q = from p in db.Phong
                    join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
                    join k in khachDangO on p.MaPhong equals k.MaPhong into g
                    from k in g.DefaultIfEmpty()
                    orderby p.Tang, p.SoPhong
                    select new PhongSoDoDTO
                    {
                        MaPhong = p.MaPhong,
                        SoPhong = p.SoPhong,
                        Tang = p.Tang,
                        TenLoai = l.TenLoai,
                        TrangThai = p.TrangThai,
                        TenKhach = k != null ? k.HoTen : null
                    };
            return q.ToList();
        }

        /// <summary>[LINQ - Lọc + Đếm] Đếm số phòng đang ở 1 trạng thái.</summary>
        public int DemTheoTrangThai(string trangThai)
        {
            using var db = new MyDbContext();
            return db.Phong.Count(p => p.TrangThai == trangThai);
        }

        /// <summary>Thêm phòng; số phòng không trùng, phòng mới chỉ được Trống hoặc Bảo trì.</summary>
        public void Them(ItemPhong phong)
        {
            using var db = new MyDbContext();
            KiemTraHopLe(db, phong);
            if (phong.TrangThai == TTPhong.DangO || phong.TrangThai == TTPhong.DonDep)
                throw new Exception("Phòng mới chỉ được ở trạng thái Trống hoặc Bảo trì.");
            if (db.Phong.Any(p => p.SoPhong == phong.SoPhong))
                throw new Exception($"Số phòng {phong.SoPhong} đã tồn tại.");
            db.Phong.Add(phong);
            db.SaveChanges();
        }

        /// <summary>Sửa phòng; không cho đổi tay sang/khỏi trạng thái Đang ở (chỉ đổi qua nghiệp vụ nhận/trả phòng).</summary>
        public void Sua(ItemPhong phong)
        {
            using var db = new MyDbContext();
            KiemTraHopLe(db, phong);
            var cu = db.Phong.Find(phong.MaPhong);
            if (cu == null) throw new Exception("Phòng không còn tồn tại.");
            if (db.Phong.Any(p => p.SoPhong == phong.SoPhong && p.MaPhong != phong.MaPhong))
                throw new Exception($"Số phòng {phong.SoPhong} đã tồn tại.");
            KiemTraDoiTrangThai(cu.TrangThai, phong.TrangThai);

            cu.SoPhong = phong.SoPhong;
            cu.Tang = phong.Tang;
            cu.MaLoaiPhong = phong.MaLoaiPhong;
            cu.TrangThai = phong.TrangThai;
            cu.GhiChu = phong.GhiChu;
            db.SaveChanges();
        }

        /// <summary>Xóa phòng chưa từng được đặt; đã có lịch sử thì chỉ chuyển sang Bảo trì.</summary>
        public void Xoa(int maPhong)
        {
            using var db = new MyDbContext();
            var phong = db.Phong.Find(maPhong);
            if (phong == null) throw new Exception("Phòng không còn tồn tại.");
            // Ràng buộc: phòng đã từng được đặt thì không xóa để giữ lịch sử hóa đơn
            if (db.ChiTietDatPhong.Any(ct => ct.MaPhong == maPhong))
                throw new Exception($"Phòng {phong.SoPhong} đã có lịch sử đặt phòng, không thể xóa.\nHãy chuyển sang trạng thái Bảo trì nếu không dùng nữa.");
            db.Phong.Remove(phong);
            db.SaveChanges();
        }

        /// <summary>Đổi trạng thái phòng từ sơ đồ phòng (dọn xong, bảo trì...).</summary>
        public void CapNhatTrangThai(int maPhong, string trangThaiMoi)
        {
            using var db = new MyDbContext();
            var phong = db.Phong.Find(maPhong);
            if (phong == null) throw new Exception("Phòng không còn tồn tại.");
            KiemTraDoiTrangThai(phong.TrangThai, trangThaiMoi);
            phong.TrangThai = trangThaiMoi;
            db.SaveChanges();
        }

        /// <summary>Trạng thái "Đang ở" chỉ được đổi qua nghiệp vụ nhận phòng / trả phòng.</summary>
        private static void KiemTraDoiTrangThai(string cu, string moi)
        {
            if (cu == moi) return;
            if (cu == TTPhong.DangO)
                throw new Exception("Phòng đang có khách ở. Trạng thái chỉ thay đổi khi khách trả phòng.");
            if (moi == TTPhong.DangO)
                throw new Exception("Trạng thái \"Đang ở\" chỉ được cập nhật qua nghiệp vụ Nhận phòng.");
        }

        private static void KiemTraHopLe(MyDbContext db, ItemPhong phong)
        {
            phong.SoPhong = phong.SoPhong.Trim();
            KiemTra.BatBuoc(phong.SoPhong, "số phòng");
            KiemTra.DoDaiToiDa(phong.SoPhong, 10, "Số phòng");
            KiemTra.DoDaiToiDa(phong.GhiChu, 255, "Ghi chú");
            if (phong.Tang < 1 || phong.Tang > 50) throw new Exception("Tầng phải từ 1 đến 50.");
            if (!db.LoaiPhong.Any(l => l.MaLoaiPhong == phong.MaLoaiPhong))
                throw new Exception("Vui lòng chọn loại phòng.");
            if (!HienThi.TrangThaiPhong.ContainsKey(phong.TrangThai))
                throw new Exception("Trạng thái phòng không hợp lệ.");
        }
    }
}
