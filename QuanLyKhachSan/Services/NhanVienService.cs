using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>
    /// Đăng nhập và quản lý nhân viên.
    /// Phụ trách: Đăng
    /// </summary>
    public class NhanVienService
    {
        /// <summary>Kiểm tra tài khoản; đúng thì trả về nhân viên, sai thì ném NghiepVuException.</summary>
        public ItemNhanVien DangNhap(string tenDangNhap, string matKhau)
        {
            tenDangNhap = tenDangNhap.Trim();
            KiemTra.BatBuoc(tenDangNhap, "tên đăng nhập");
            KiemTra.BatBuoc(matKhau, "mật khẩu");

            using var db = new MyDbContext();

            // [LINQ - Lọc lấy 1 phần tử] FirstOrDefault theo tên đăng nhập.
            // Không lọc theo mật khẩu trong SQL được vì mỗi tài khoản có salt riêng:
            // lấy tài khoản ra trước, rồi mới băm mật khẩu nhập vào với salt của tài khoản đó để so.
            var nv = db.NhanVien.FirstOrDefault(x => x.TenDangNhap == tenDangNhap);
            // Sai tên hay sai mật khẩu đều báo cùng 1 câu, để không lộ tên đăng nhập nào có thật
            if (nv == null || !MaHoa.KiemTraMatKhau(matKhau, nv.MatKhauHash))
                throw new NghiepVuException("Sai tên đăng nhập hoặc mật khẩu.");
            if (!nv.TrangThai) throw new NghiepVuException("Tài khoản đã bị khóa. Vui lòng liên hệ quản lý.");
            return nv;
        }

        /// <summary>Đổi mật khẩu: kiểm tra mật khẩu cũ, mật khẩu mới ≥ 6 ký tự và nhập lại khớp, rồi băm lại bằng PBKDF2.</summary>
        public void DoiMatKhau(int maNV, string matKhauCu, string matKhauMoi, string nhapLai)
        {
            KiemTra.BatBuoc(matKhauCu, "mật khẩu hiện tại");
            KiemTraMatKhau(matKhauMoi);
            if (matKhauMoi != nhapLai) throw new NghiepVuException("Nhập lại mật khẩu mới không khớp.");

            using var db = new MyDbContext();
            var nv = db.NhanVien.Find(maNV) ?? throw new NghiepVuException("Tài khoản không còn tồn tại.");
            if (!MaHoa.KiemTraMatKhau(matKhauCu, nv.MatKhauHash)) throw new NghiepVuException("Mật khẩu hiện tại không đúng.");
            nv.MatKhauHash = MaHoa.BamMatKhau(matKhauMoi);
            db.SaveChanges();
        }

        /// <summary>Danh sách nhân viên, lọc theo từ khóa và vai trò, kèm số phiếu đã lập.</summary>
        public List<NhanVienDTO> LayDanhSach(string tuKhoa, string? vaiTro)
        {
            tuKhoa = tuKhoa.Trim();
            using var db = new MyDbContext();

            // [LINQ - Lọc]
            var q = db.NhanVien.AsQueryable();
            if (tuKhoa != "") q = q.Where(x => x.HoTen.Contains(tuKhoa) || x.TenDangNhap.Contains(tuKhoa));
            if (!string.IsNullOrEmpty(vaiTro)) q = q.Where(x => x.VaiTro == vaiTro);

            // [LINQ - Sắp xếp + Chuyển đổi + Truy vấn 2 bảng (đếm phiếu ở bảng DatPhong)]
            var ds = q.OrderBy(x => x.VaiTro).ThenBy(x => x.HoTen)
                      .Select(x => new NhanVienDTO
                      {
                          MaNV = x.MaNV,
                          HoTen = x.HoTen,
                          TenDangNhap = x.TenDangNhap,
                          VaiTroMa = x.VaiTro,
                          SDT = x.SDT,
                          TrangThai = x.TrangThai,
                          SoPhieuDaLap = db.DatPhong.Count(d => d.MaNV == x.MaNV)
                      })
                      .ToList();
            foreach (var d in ds) d.VaiTro = HienThi.Ten(HienThi.VaiTro, d.VaiTroMa);
            return ds;
        }

        /// <summary>Thêm nhân viên; tên đăng nhập không được trùng, mật khẩu được băm trước khi lưu.</summary>
        public void Them(ItemNhanVien nv, string matKhau)
        {
            KiemTraHopLe(nv);
            KiemTraMatKhau(matKhau);
            using var db = new MyDbContext();
            if (db.NhanVien.Any(x => x.TenDangNhap == nv.TenDangNhap))
                throw new NghiepVuException($"Tên đăng nhập \"{nv.TenDangNhap}\" đã được sử dụng.");
            nv.MatKhauHash = MaHoa.BamMatKhau(matKhau);
            db.NhanVien.Add(nv);
            db.SaveChanges();
        }

        /// <summary>
        /// Sửa thông tin; matKhauMoi để trống thì giữ mật khẩu cũ.
        /// maNVDangNhap: người đang đăng nhập (để chặn tự khóa / tự hạ quyền).
        /// </summary>
        public void Sua(ItemNhanVien nv, string matKhauMoi, int maNVDangNhap)
        {
            KiemTraHopLe(nv);
            using var db = new MyDbContext();
            var cu = db.NhanVien.Find(nv.MaNV) ?? throw new NghiepVuException("Nhân viên không còn tồn tại.");
            if (db.NhanVien.Any(x => x.TenDangNhap == nv.TenDangNhap && x.MaNV != nv.MaNV))
                throw new NghiepVuException($"Tên đăng nhập \"{nv.TenDangNhap}\" đã được sử dụng.");
            if (nv.MaNV == maNVDangNhap && (!nv.TrangThai || nv.VaiTro != VaiTroNV.Admin))
                throw new NghiepVuException("Không thể tự khóa hoặc tự hạ quyền tài khoản đang đăng nhập.");

            cu.HoTen = nv.HoTen;
            cu.TenDangNhap = nv.TenDangNhap;
            cu.VaiTro = nv.VaiTro;
            cu.SDT = nv.SDT;
            cu.TrangThai = nv.TrangThai;
            if (!string.IsNullOrEmpty(matKhauMoi))
            {
                KiemTraMatKhau(matKhauMoi);
                cu.MatKhauHash = MaHoa.BamMatKhau(matKhauMoi);
            }
            db.SaveChanges();
        }

        /// <summary>Xóa nhân viên chưa lập phiếu/hóa đơn; không cho xóa chính mình (maNVDangNhap).</summary>
        public void Xoa(int maNV, int maNVDangNhap)
        {
            if (maNV == maNVDangNhap) throw new NghiepVuException("Không thể xóa tài khoản đang đăng nhập.");
            using var db = new MyDbContext();
            var nv = db.NhanVien.Find(maNV) ?? throw new NghiepVuException("Nhân viên không còn tồn tại.");
            // Ràng buộc: nhân viên đã lập phiếu/hóa đơn thì chỉ được khóa, không được xóa
            if (db.DatPhong.Any(d => d.MaNV == maNV) || db.HoaDon.Any(h => h.MaNV == maNV))
                throw new NghiepVuException("Nhân viên đã lập phiếu đặt phòng/hóa đơn nên không thể xóa.\nHãy bỏ chọn \"Đang làm\" để khóa tài khoản.");
            db.NhanVien.Remove(nv);
            db.SaveChanges();
        }

        private static void KiemTraHopLe(ItemNhanVien nv)
        {
            nv.HoTen = nv.HoTen.Trim();
            nv.TenDangNhap = nv.TenDangNhap.Trim().ToLower();
            nv.SDT = string.IsNullOrWhiteSpace(nv.SDT) ? null : nv.SDT.Trim();

            KiemTra.BatBuoc(nv.HoTen, "họ tên");
            KiemTra.DoDaiToiDa(nv.HoTen, 100, "Họ tên");
            KiemTra.BatBuoc(nv.TenDangNhap, "tên đăng nhập");
            if (!System.Text.RegularExpressions.Regex.IsMatch(nv.TenDangNhap, @"^[a-z0-9_.]{3,50}$"))
                throw new NghiepVuException("Tên đăng nhập gồm 3-50 ký tự: chữ thường không dấu, số, dấu _ hoặc dấu chấm.");
            if (!HienThi.VaiTro.ContainsKey(nv.VaiTro)) throw new NghiepVuException("Vui lòng chọn vai trò.");
            if (nv.SDT != null && !KiemTra.LaSDTVietNam(nv.SDT))
                throw new NghiepVuException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.");
        }

        private static void KiemTraMatKhau(string matKhau)
        {
            if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 6)
                throw new NghiepVuException("Mật khẩu phải có ít nhất 6 ký tự.");
        }
    }
}
