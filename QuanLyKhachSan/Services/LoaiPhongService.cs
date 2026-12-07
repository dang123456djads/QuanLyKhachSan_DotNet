using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Nghiệp vụ Loại phòng (dữ liệu liên quan của Phòng).
    /// Phụ trách: Nguyên
    /// </summary>
    public class LoaiPhongService
    {
        /// <summary>Danh sách loại phòng kèm số phòng thuộc mỗi loại.</summary>
        public List<LoaiPhongDTO> LayDanhSach(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();
            using var db = new MyDbContext();

            // [LINQ - Lọc + Sắp xếp + Chuyển đổi + Truy vấn 2 bảng]
            // Đếm số phòng của từng loại bằng truy vấn con trên bảng Phong
            var q = from l in db.LoaiPhong
                    where tuKhoa == "" || l.TenLoai.Contains(tuKhoa)
                    orderby l.GiaTheoDem
                    select new LoaiPhongDTO
                    {
                        MaLoaiPhong = l.MaLoaiPhong,
                        TenLoai = l.TenLoai,
                        GiaTheoDem = l.GiaTheoDem,
                        SoNguoiToiDa = l.SoNguoiToiDa,
                        MoTa = l.MoTa,
                        SoLuongPhong = db.Phong.Count(p => p.MaLoaiPhong == l.MaLoaiPhong)
                    };
            return q.ToList();
        }

        /// <summary>Tất cả loại phòng, dùng để đổ vào ComboBox.</summary>
        public List<ItemLoaiPhong> LayTatCa()
        {
            using var db = new MyDbContext();
            return db.LoaiPhong.OrderBy(l => l.GiaTheoDem).ToList();
        }

        /// <summary>Thêm loại phòng mới; chặn trùng tên loại.</summary>
        public void Them(ItemLoaiPhong loai)
        {
            KiemTraHopLe(loai);
            using var db = new MyDbContext();
            if (db.LoaiPhong.Any(l => l.TenLoai == loai.TenLoai))
                throw new NghiepVuException($"Loại phòng \"{loai.TenLoai}\" đã tồn tại.");
            db.LoaiPhong.Add(loai);
            db.SaveChanges();
        }

        /// <summary>
        /// Sửa loại phòng. Lưu ý: đổi giá KHÔNG ảnh hưởng các phiếu đã đặt
        /// vì ChiTietDatPhong đã lưu lại đơn giá tại thời điểm đặt.
        /// </summary>
        public void Sua(ItemLoaiPhong loai)
        {
            KiemTraHopLe(loai);
            using var db = new MyDbContext();
            var cu = db.LoaiPhong.Find(loai.MaLoaiPhong) ?? throw new NghiepVuException("Loại phòng không còn tồn tại.");
            if (db.LoaiPhong.Any(l => l.TenLoai == loai.TenLoai && l.MaLoaiPhong != loai.MaLoaiPhong))
                throw new NghiepVuException($"Loại phòng \"{loai.TenLoai}\" đã tồn tại.");

            cu.TenLoai = loai.TenLoai;
            cu.GiaTheoDem = loai.GiaTheoDem;
            cu.SoNguoiToiDa = loai.SoNguoiToiDa;
            cu.MoTa = loai.MoTa;
            db.SaveChanges();
        }

        /// <summary>Xóa loại phòng chưa có phòng nào thuộc loại đó.</summary>
        public void Xoa(int maLoaiPhong)
        {
            using var db = new MyDbContext();
            var loai = db.LoaiPhong.Find(maLoaiPhong) ?? throw new NghiepVuException("Loại phòng không còn tồn tại.");
            // Ràng buộc: không xóa loại phòng đang có phòng sử dụng
            if (db.Phong.Any(p => p.MaLoaiPhong == maLoaiPhong))
                throw new NghiepVuException("Loại phòng này đang có phòng sử dụng, không thể xóa.");
            db.LoaiPhong.Remove(loai);
            db.SaveChanges();
        }

        private static void KiemTraHopLe(ItemLoaiPhong loai)
        {
            loai.TenLoai = loai.TenLoai.Trim();
            KiemTra.BatBuoc(loai.TenLoai, "tên loại phòng");
            KiemTra.DoDaiToiDa(loai.TenLoai, 50, "Tên loại phòng");
            KiemTra.DoDaiToiDa(loai.MoTa, 255, "Mô tả");
            if (loai.GiaTheoDem <= 0) throw new NghiepVuException("Giá theo đêm phải lớn hơn 0.");
            if (loai.SoNguoiToiDa < 1 || loai.SoNguoiToiDa > 10)
                throw new NghiepVuException("Số người tối đa phải từ 1 đến 10.");
        }
    }
}
