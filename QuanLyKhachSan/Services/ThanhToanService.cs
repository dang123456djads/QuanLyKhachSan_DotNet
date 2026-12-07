using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Trả phòng (check-out) và lập hóa đơn thanh toán.
    /// Phụ trách: Đăng
    /// </summary>
    public class ThanhToanService
    {
        /// <summary>Tính hóa đơn tạm (chưa lưu) để hiển thị cho khách xem trước khi thanh toán.</summary>
        public HoaDonDTO TinhHoaDon(int maDatPhong, decimal giamGia)
        {
            using var db = new MyDbContext();
            return TinhHoaDon(db, maDatPhong, giamGia, DateTime.Now);
        }

        private static HoaDonDTO TinhHoaDon(MyDbContext db, int maDatPhong, decimal giamGia, DateTime thoiDiemTra)
        {
            var phieu = db.DatPhong.Find(maDatPhong) ?? throw new NghiepVuException("Không tìm thấy phiếu đặt phòng.");
            var khach = db.KhachHang.Find(phieu.MaKH)!;

            // [LINQ - Truy vấn 3 bảng] các phòng trong phiếu
            var cacPhong = (from ct in db.ChiTietDatPhong
                            join p in db.Phong on ct.MaPhong equals p.MaPhong
                            join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
                            where ct.MaDatPhong == maDatPhong
                            orderby p.SoPhong
                            select new { p.SoPhong, l.TenLoai, ct.DonGia, ct.NgayNhanThucTe })
                           .ToList();

            var dongPhong = cacPhong.Select(p =>
            {
                int soDem = TinhTien.SoDem(p.NgayNhanThucTe ?? phieu.NgayNhanDuKien, thoiDiemTra);
                return new DongHoaDonDTO
                {
                    NoiDung = $"Phòng {p.SoPhong} ({p.TenLoai})",
                    SoLuong = soDem,
                    DonViTinh = "Đêm",
                    DonGia = p.DonGia,
                    ThanhTien = soDem * p.DonGia
                };
            }).ToList();

            // [LINQ - Truy vấn 3 bảng + Nhóm + Tổng hợp] gộp các lần gọi cùng 1 dịch vụ, cùng đơn giá
            var dongDichVu = (from s in db.SuDungDichVu
                              join ct in db.ChiTietDatPhong on s.MaCTDP equals ct.MaCTDP
                              join d in db.DichVu on s.MaDV equals d.MaDV
                              where ct.MaDatPhong == maDatPhong
                              group s by new { d.TenDV, d.DonViTinh, s.DonGia } into g
                              select new DongHoaDonDTO
                              {
                                  NoiDung = g.Key.TenDV,
                                  DonViTinh = g.Key.DonViTinh,
                                  DonGia = g.Key.DonGia,
                                  SoLuong = g.Sum(x => x.SoLuong),
                                  ThanhTien = g.Sum(x => x.SoLuong * x.DonGia)
                              })
                             .ToList();

            decimal tienPhong = dongPhong.Sum(d => d.ThanhTien);
            decimal tienDichVu = dongDichVu.Sum(d => d.ThanhTien);
            if (giamGia < 0 || giamGia > tienPhong + tienDichVu)
                throw new NghiepVuException("Số tiền giảm giá không hợp lệ (từ 0 đến tổng tiền).");

            return new HoaDonDTO
            {
                MaDatPhong = maDatPhong,
                TenKhach = khach.HoTen,
                CCCD = khach.CCCD,
                SDT = khach.SDT,
                NgayNhan = cacPhong.Min(p => p.NgayNhanThucTe) ?? phieu.NgayNhanDuKien,
                NgayTra = thoiDiemTra,
                CacDong = dongPhong.Concat(dongDichVu).ToList(),
                TienPhong = tienPhong,
                TienDichVu = tienDichVu,
                GiamGia = giamGia,
                TongTien = tienPhong + tienDichVu - giamGia,
                TienCoc = phieu.TienCoc,
                NgayLap = thoiDiemTra
            };
        }

        /// <summary>
        /// Thanh toán & trả phòng. Trong CÙNG 1 transaction:
        ///  1. Ghi thời gian trả thực tế cho các phòng
        ///  2. Phòng -> "Đang dọn"
        ///  3. Phiếu đặt -> "Đã trả phòng"
        ///  4. Tạo hóa đơn
        /// Lỗi ở bất kỳ bước nào thì toàn bộ bị hủy (rollback) để dữ liệu nhất quán.
        /// maNV: nhân viên thu ngân (Form truyền vào, Service không đọc Session).
        /// </summary>
        public HoaDonDTO ThanhToan(int maNV, int maDatPhong, decimal giamGia, string phuongThuc)
        {
            if (!HienThi.PhuongThucThanhToan.Contains(phuongThuc))
                throw new NghiepVuException("Vui lòng chọn phương thức thanh toán.");

            using var db = new MyDbContext();
            using var tran = db.Database.BeginTransaction();

            var phieu = db.DatPhong.Find(maDatPhong) ?? throw new NghiepVuException("Không tìm thấy phiếu đặt phòng.");
            if (phieu.TrangThai != TTDatPhong.DaNhan)
                throw new NghiepVuException("Phiếu này không ở trạng thái đang ở nên không thể trả phòng.");

            DateTime bayGio = DateTime.Now;
            HoaDonDTO hd = TinhHoaDon(db, maDatPhong, giamGia, bayGio);

            var chiTiet = db.ChiTietDatPhong.Where(ct => ct.MaDatPhong == maDatPhong).ToList();
            var dsMaPhong = chiTiet.Select(ct => ct.MaPhong).ToList();
            foreach (var ct in chiTiet) ct.NgayTraThucTe = bayGio;
            foreach (var p in db.Phong.Where(p => dsMaPhong.Contains(p.MaPhong)).ToList()) p.TrangThai = TTPhong.DonDep;
            phieu.TrangThai = TTDatPhong.DaTra;

            var hoaDon = new ItemHoaDon
            {
                MaDatPhong = maDatPhong,
                MaNV = maNV,
                NgayLap = bayGio,
                TienPhong = hd.TienPhong,
                TienDichVu = hd.TienDichVu,
                GiamGia = hd.GiamGia,
                TongTien = hd.TongTien,
                PhuongThucTT = phuongThuc
            };
            db.HoaDon.Add(hoaDon);
            db.SaveChanges();
            tran.Commit();

            hd.MaHD = hoaDon.MaHD;
            hd.PhuongThucTT = phuongThuc;
            hd.NhanVienLap = db.NhanVien.Find(maNV)?.HoTen ?? "";
            return hd;
        }
    }
}
