using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Quản lý dịch vụ và ghi nhận khách gọi dịch vụ trong thời gian ở.
    /// Phụ trách: Đăng
    /// </summary>
    public class DichVuService
    {
        public List<DichVuDTO> LayDanhSach(string tuKhoa, bool chiDangKinhDoanh)
        {
            tuKhoa = tuKhoa.Trim();
            using var db = new MyDbContext();

            // [LINQ - Lọc 2 tiêu chí]
            var q = db.DichVu.AsQueryable();
            if (tuKhoa != "") q = q.Where(d => d.TenDV.Contains(tuKhoa) || d.DonViTinh.Contains(tuKhoa));
            if (chiDangKinhDoanh) q = q.Where(d => d.TrangThai);

            // [LINQ - Sắp xếp + Chuyển đổi + Truy vấn 2 bảng]
            return q.OrderBy(d => d.TenDV)
                    .Select(d => new DichVuDTO
                    {
                        MaDV = d.MaDV,
                        TenDV = d.TenDV,
                        DonViTinh = d.DonViTinh,
                        DonGia = d.DonGia,
                        TrangThai = d.TrangThai,
                        SoLanSuDung = db.SuDungDichVu.Count(s => s.MaDV == d.MaDV)
                    })
                    .ToList();
        }

        /// <summary>Dịch vụ đang kinh doanh, để chọn khi khách gọi.</summary>
        public List<ItemDichVu> LayDangKinhDoanh()
        {
            using var db = new MyDbContext();
            return db.DichVu.Where(d => d.TrangThai).OrderBy(d => d.TenDV).ToList();
        }

        /// <summary>Thêm dịch vụ mới; chặn trùng tên dịch vụ.</summary>
        public void Them(ItemDichVu dv)
        {
            KiemTraHopLe(dv);
            using var db = new MyDbContext();
            if (db.DichVu.Any(d => d.TenDV == dv.TenDV))
                throw new NghiepVuException($"Dịch vụ \"{dv.TenDV}\" đã tồn tại.");
            db.DichVu.Add(dv);
            db.SaveChanges();
        }

        /// <summary>Sửa dịch vụ; đổi đơn giá không ảnh hưởng lần gọi cũ vì SuDungDichVu đã lưu giá lúc gọi.</summary>
        public void Sua(ItemDichVu dv)
        {
            KiemTraHopLe(dv);
            using var db = new MyDbContext();
            var cu = db.DichVu.Find(dv.MaDV) ?? throw new NghiepVuException("Dịch vụ không còn tồn tại.");
            if (db.DichVu.Any(d => d.TenDV == dv.TenDV && d.MaDV != dv.MaDV))
                throw new NghiepVuException($"Dịch vụ \"{dv.TenDV}\" đã tồn tại.");
            cu.TenDV = dv.TenDV;
            cu.DonViTinh = dv.DonViTinh;
            cu.DonGia = dv.DonGia;
            cu.TrangThai = dv.TrangThai;
            db.SaveChanges();
        }

        /// <summary>Xóa dịch vụ chưa từng được dùng; đã dùng thì chỉ được ngừng kinh doanh để giữ lịch sử hóa đơn.</summary>
        public void Xoa(int maDV)
        {
            using var db = new MyDbContext();
            var dv = db.DichVu.Find(maDV) ?? throw new NghiepVuException("Dịch vụ không còn tồn tại.");
            if (db.SuDungDichVu.Any(s => s.MaDV == maDV))
                throw new NghiepVuException("Dịch vụ đã từng được sử dụng, không thể xóa.\nHãy bỏ chọn \"Đang kinh doanh\" để ngừng bán.");
            db.DichVu.Remove(dv);
            db.SaveChanges();
        }

        // ================= GHI DỊCH VỤ CHO PHÒNG ĐANG Ở =================

        /// <summary>[LINQ - Truy vấn 4 bảng] Các phòng đang có khách (ChiTietDatPhong + DatPhong + Phong + KhachHang).</summary>
        public List<PhongDangODTO> LayPhongDangO()
        {
            using var db = new MyDbContext();
            var q = from ct in db.ChiTietDatPhong
                    join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
                    join p in db.Phong on ct.MaPhong equals p.MaPhong
                    join kh in db.KhachHang on dp.MaKH equals kh.MaKH
                    where dp.TrangThai == TTDatPhong.DaNhan
                    orderby p.SoPhong
                    select new PhongDangODTO
                    {
                        MaCTDP = ct.MaCTDP,
                        SoPhong = p.SoPhong,
                        KhachHang = kh.HoTen,
                        MaDatPhong = dp.MaDatPhong,
                        ThoiGianNhan = ct.NgayNhanThucTe,
                        NgayTraDuKien = dp.NgayTraDuKien
                    };
            return q.ToList();
        }

        /// <summary>[LINQ - Truy vấn 2 bảng] Dịch vụ phòng đã dùng (SuDungDichVu + DichVu).</summary>
        public List<SuDungDichVuDTO> LayDichVuDaDung(int maCTDP)
        {
            using var db = new MyDbContext();
            var q = from s in db.SuDungDichVu
                    join d in db.DichVu on s.MaDV equals d.MaDV
                    where s.MaCTDP == maCTDP
                    orderby s.NgaySuDung descending
                    select new SuDungDichVuDTO
                    {
                        MaSDDV = s.MaSDDV,
                        TenDV = d.TenDV,
                        DonViTinh = d.DonViTinh,
                        SoLuong = s.SoLuong,
                        DonGia = s.DonGia,
                        ThanhTien = s.SoLuong * s.DonGia,
                        ThoiGianDung = s.NgaySuDung
                    };
            return q.ToList();
        }

        /// <summary>
        /// Ghi 1 lần gọi dịch vụ cho phòng đang có khách (bảng SuDungDichVu).
        /// Chỉ ghi khi phiếu còn ở trạng thái Đang ở và dịch vụ còn kinh doanh;
        /// đơn giá được chép sang tại thời điểm gọi để hóa đơn không đổi khi bảng giá thay đổi.
        /// </summary>
        public void ThemSuDung(int maCTDP, int maDV, int soLuong)
        {
            if (soLuong < 1 || soLuong > 100) throw new NghiepVuException("Số lượng phải từ 1 đến 100.");
            using var db = new MyDbContext();
            KiemTraPhongDangO(db, maCTDP);
            var dv = db.DichVu.Find(maDV);
            if (dv == null || !dv.TrangThai) throw new NghiepVuException("Dịch vụ không tồn tại hoặc đã ngừng kinh doanh.");

            db.SuDungDichVu.Add(new ItemSuDungDichVu
            {
                MaCTDP = maCTDP,
                MaDV = maDV,
                SoLuong = soLuong,
                DonGia = dv.DonGia,       // lưu giá tại thời điểm gọi
                NgaySuDung = DateTime.Now
            });
            db.SaveChanges();
        }

        /// <summary>Xóa 1 dòng dịch vụ ghi nhầm; chỉ cho xóa khi khách chưa trả phòng.</summary>
        public void XoaSuDung(int maSDDV)
        {
            using var db = new MyDbContext();
            var s = db.SuDungDichVu.Find(maSDDV) ?? throw new NghiepVuException("Dòng dịch vụ không còn tồn tại.");
            KiemTraPhongDangO(db, s.MaCTDP);
            db.SuDungDichVu.Remove(s);
            db.SaveChanges();
        }

        /// <summary>Chỉ được thêm/xóa dịch vụ khi khách còn đang ở (chưa thanh toán).</summary>
        private static void KiemTraPhongDangO(MyDbContext db, int maCTDP)
        {
            string? trangThai = (from ct in db.ChiTietDatPhong
                                 join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
                                 where ct.MaCTDP == maCTDP
                                 select dp.TrangThai).FirstOrDefault();
            if (trangThai != TTDatPhong.DaNhan)
                throw new NghiepVuException("Phòng này không còn khách ở (đã trả phòng), không thể thay đổi dịch vụ.");
        }

        private static void KiemTraHopLe(ItemDichVu dv)
        {
            dv.TenDV = dv.TenDV.Trim();
            dv.DonViTinh = dv.DonViTinh.Trim();
            KiemTra.BatBuoc(dv.TenDV, "tên dịch vụ");
            KiemTra.DoDaiToiDa(dv.TenDV, 100, "Tên dịch vụ");
            KiemTra.BatBuoc(dv.DonViTinh, "đơn vị tính");
            KiemTra.DoDaiToiDa(dv.DonViTinh, 20, "Đơn vị tính");
            if (dv.DonGia < 0) throw new NghiepVuException("Đơn giá không được âm.");
        }
    }
}
