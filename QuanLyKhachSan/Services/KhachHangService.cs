using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Nghiệp vụ Khách hàng: thêm/sửa/xóa, tìm kiếm nhiều tiêu chí.
    /// Phụ trách: Khánh
    /// </summary>
    public class KhachHangService
    {
        /// <summary>
        /// Tìm khách theo từ khóa (tên / CCCD / SĐT) và quốc tịch, có sắp xếp.
        /// </summary>
        public List<KhachHangDTO> LayDanhSach(string tuKhoa, string? quocTich, string sapXep)
        {
            tuKhoa = tuKhoa.Trim();
            using var db = new MyDbContext();

            // [LINQ - Lọc] theo 2 tiêu chí: từ khóa và quốc tịch
            var q = db.KhachHang.AsQueryable();
            if (tuKhoa != "")
                q = q.Where(k => k.HoTen.Contains(tuKhoa) || k.CCCD.Contains(tuKhoa) || k.SDT.Contains(tuKhoa));
            if (!string.IsNullOrEmpty(quocTich))
                q = q.Where(k => k.QuocTich == quocTich);

            // [LINQ - Chuyển đổi + Truy vấn 2 bảng] đếm số lần lưu trú từ bảng DatPhong
            var ds = q.Select(k => new KhachHangDTO
            {
                MaKH = k.MaKH,
                HoTen = k.HoTen,
                CCCD = k.CCCD,
                SDT = k.SDT,
                Email = k.Email,
                NgaySinh = k.NgaySinh,
                GioiTinh = k.GioiTinh,
                QuocTich = k.QuocTich,
                SoLanLuuTru = db.DatPhong.Count(d => d.MaKH == k.MaKH && d.TrangThai == TTDatPhong.DaTra)
            });

            // [LINQ - Sắp xếp]
            ds = sapXep switch
            {
                "TenAZ" => ds.OrderBy(x => x.HoTen),
                "LuuTruNhieu" => ds.OrderByDescending(x => x.SoLanLuuTru).ThenBy(x => x.HoTen),
                _ => ds.OrderByDescending(x => x.MaKH)   // mới thêm gần nhất
            };
            return ds.ToList();
        }

        /// <summary>Danh sách quốc tịch đang có (không trùng) để làm bộ lọc.</summary>
        public List<string> LayDanhSachQuocTich()
        {
            using var db = new MyDbContext();
            // [LINQ - Distinct + Sắp xếp]
            return db.KhachHang.Select(k => k.QuocTich).Distinct().OrderBy(x => x).ToList();
        }

        /// <summary>Danh sách khách cho ComboBox: "Họ tên - CCCD".</summary>
        public List<KhachHangChonDTO> LayChoCombo()
        {
            using var db = new MyDbContext();
            return db.KhachHang.OrderBy(k => k.HoTen)
                     .Select(k => new KhachHangChonDTO { MaKH = k.MaKH, HienThi = k.HoTen + " - " + k.CCCD })
                     .ToList();
        }

        public ItemKhachHang? LayTheoMa(int maKH)
        {
            using var db = new MyDbContext();
            return db.KhachHang.Find(maKH);
        }

        /// <summary>Thêm khách mới, trả về mã khách vừa tạo.</summary>
        public int Them(ItemKhachHang kh)
        {
            KiemTraHopLe(kh);
            using var db = new MyDbContext();
            if (db.KhachHang.Any(k => k.CCCD == kh.CCCD))
                throw new NghiepVuException($"CCCD/Hộ chiếu {kh.CCCD} đã tồn tại.");
            db.KhachHang.Add(kh);
            db.SaveChanges();
            return kh.MaKH;
        }

        /// <summary>Sửa thông tin khách; CCCD/hộ chiếu không được trùng với khách khác.</summary>
        public void Sua(ItemKhachHang kh)
        {
            KiemTraHopLe(kh);
            using var db = new MyDbContext();
            var cu = db.KhachHang.Find(kh.MaKH) ?? throw new NghiepVuException("Khách hàng không còn tồn tại.");
            if (db.KhachHang.Any(k => k.CCCD == kh.CCCD && k.MaKH != kh.MaKH))
                throw new NghiepVuException($"CCCD/Hộ chiếu {kh.CCCD} đã thuộc về khách khác.");

            cu.HoTen = kh.HoTen;
            cu.CCCD = kh.CCCD;
            cu.SDT = kh.SDT;
            cu.Email = kh.Email;
            cu.NgaySinh = kh.NgaySinh;
            cu.GioiTinh = kh.GioiTinh;
            cu.QuocTich = kh.QuocTich;
            db.SaveChanges();
        }

        /// <summary>Xóa khách chưa có phiếu đặt phòng nào; đã có lịch sử thì không cho xóa.</summary>
        public void Xoa(int maKH)
        {
            using var db = new MyDbContext();
            var kh = db.KhachHang.Find(maKH) ?? throw new NghiepVuException("Khách hàng không còn tồn tại.");
            if (db.DatPhong.Any(d => d.MaKH == maKH))
                throw new NghiepVuException($"Khách {kh.HoTen} đã có lịch sử đặt phòng, không thể xóa.");
            db.KhachHang.Remove(kh);
            db.SaveChanges();
        }

        /// <summary>Kiểm tra dữ liệu nhập; người Việt dùng CCCD 12 số, người nước ngoài dùng hộ chiếu.</summary>
        private static void KiemTraHopLe(ItemKhachHang kh)
        {
            kh.HoTen = kh.HoTen.Trim();
            kh.CCCD = kh.CCCD.Trim().ToUpper();
            kh.SDT = kh.SDT.Trim();
            kh.QuocTich = string.IsNullOrWhiteSpace(kh.QuocTich) ? "Việt Nam" : kh.QuocTich.Trim();
            kh.Email = string.IsNullOrWhiteSpace(kh.Email) ? null : kh.Email.Trim();

            KiemTra.BatBuoc(kh.HoTen, "họ tên");
            KiemTra.DoDaiToiDa(kh.HoTen, 100, "Họ tên");
            KiemTra.BatBuoc(kh.CCCD, "CCCD/Hộ chiếu");
            KiemTra.BatBuoc(kh.SDT, "số điện thoại");
            KiemTra.DoDaiToiDa(kh.QuocTich, 50, "Quốc tịch");

            bool laNguoiViet = kh.QuocTich == "Việt Nam";
            if (laNguoiViet && !KiemTra.LaCCCD(kh.CCCD))
                throw new NghiepVuException("CCCD của khách Việt Nam phải gồm đúng 12 chữ số.");
            if (!laNguoiViet && !KiemTra.LaHoChieu(kh.CCCD))
                throw new NghiepVuException("Số hộ chiếu phải gồm 6-12 ký tự chữ hoặc số.");
            if (laNguoiViet && !KiemTra.LaSDTVietNam(kh.SDT))
                throw new NghiepVuException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.");
            if (!laNguoiViet && !KiemTra.LaSDTQuocTe(kh.SDT))
                throw new NghiepVuException("Số điện thoại quốc tế không hợp lệ (8-14 chữ số, có thể có dấu +).");
            if (kh.Email != null && !KiemTra.LaEmail(kh.Email))
                throw new NghiepVuException("Email không đúng định dạng.");
            if (kh.NgaySinh.HasValue)
            {
                if (kh.NgaySinh.Value.Date > DateTime.Today.AddYears(-16))
                    throw new NghiepVuException("Khách đứng tên phải từ 16 tuổi trở lên.");
                if (kh.NgaySinh.Value.Year < 1900)
                    throw new NghiepVuException("Ngày sinh không hợp lệ.");
            }
        }
    }
}
