using System.Drawing.Printing;
using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Trả phòng: xem hóa đơn tạm tính, áp giảm giá, thanh toán (transaction), in hóa đơn.
    /// Danh sách khách đang ở lấy từ DatPhongService của Khánh.
    /// Phụ trách: Đăng
    /// </summary>
    public partial class FormTraPhong : Form
    {
        private const string TEN_KHACH_SAN = "KHÁCH SẠN DNK";

        private readonly ThanhToanService _service = new();
        private DatPhongDTO? _phieuChon;
        private HoaDonDTO? _hoaDonDaLap;   // hóa đơn vừa thanh toán (để in)

        public FormTraPhong()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvDangO);
            GiaoDien.DinhDangLuoi(dgvChiTiet);
        }

        private void FormTraPhong_Load(object sender, EventArgs e)
        {
            cboPhuongThuc.Items.AddRange(HienThi.PhuongThucThanhToan);
            cboPhuongThuc.SelectedIndex = 0;
            TaiDanhSach();
        }

        private void TaiDanhSach()
        {
            try
            {
                // Gọi sang phần của Khánh
                dgvDangO.DataSource = new DatPhongService().LayDangO();
                // Ẩn bớt các cột không cần xem khi trả phòng
                string[] cacCotAn = { "SDT", "NgayNhan", "SoDem", "TienCoc", "TrangThai", "ThoiGianDat", "GhiChu" };
                foreach (string tenCot in cacCotAn)
                {
                    DataGridViewColumn? cot = dgvDangO.Columns[tenCot];
                    if (cot != null) cot.Visible = false;
                }
                dgvDangO.ClearSelection();
                XoaHoaDonTam();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void XoaHoaDonTam()
        {
            _phieuChon = null;
            dgvChiTiet.DataSource = null;
            lblThongTin.Text = "Chọn khách ở bảng bên trái để xem hóa đơn tạm tính.";
            HienTien(null);
        }

        private void dgvDangO_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _phieuChon = null;
            if (dgvDangO.CurrentRow != null) _phieuChon = dgvDangO.CurrentRow.DataBoundItem as DatPhongDTO;
            if (_phieuChon == null) return;
            numGiamGia.Value = 0;
            btnInHoaDon.Enabled = false;
            TinhLai();
        }

        private void numGiamGia_ValueChanged(object sender, EventArgs e)
        {
            if (_phieuChon != null) TinhLai();
        }

        /// <summary>Tính lại hóa đơn tạm (chưa lưu CSDL).</summary>
        private void TinhLai()
        {
            if (_phieuChon == null) return;
            try
            {
                var hd = _service.TinhHoaDon(_phieuChon.MaDatPhong, numGiamGia.Value);
                lblThongTin.Text = $"Phiếu {hd.MaDatPhong}  |  Khách: {hd.TenKhach}  |  CCCD/HC: {hd.CCCD}  |  SĐT: {hd.SDT}\n" +
                                   $"Nhận phòng: {hd.NgayNhan:dd/MM/yyyy HH:mm}   →   Trả phòng: {hd.NgayTra:dd/MM/yyyy HH:mm}";
                dgvChiTiet.DataSource = hd.CacDong;
                HienTien(hd);
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
                numGiamGia.Value = 0;
            }
        }

        private void HienTien(HoaDonDTO? hd)
        {
            // hd = null nghĩa là chưa chọn khách: hiện tất cả bằng 0
            decimal tienPhong = 0, tienDichVu = 0, giamGia = 0, tongTien = 0, tienCoc = 0, con = 0;
            if (hd != null)
            {
                tienPhong = hd.TienPhong;
                tienDichVu = hd.TienDichVu;
                giamGia = hd.GiamGia;
                tongTien = hd.TongTien;
                tienCoc = hd.TienCoc;
                con = hd.ConPhaiTra;
            }
            lblTienPhong.Text = $"Tiền phòng: {tienPhong:N0} đ";
            lblTienDichVu.Text = $"Tiền dịch vụ: {tienDichVu:N0} đ";
            lblGiam.Text = $"Giảm giá: -{giamGia:N0} đ";
            lblTongTien.Text = $"Tổng tiền: {tongTien:N0} đ";
            lblTienCoc.Text = $"Đã cọc: -{tienCoc:N0} đ";
            lblConPhaiTra.Text = con >= 0 ? $"Còn phải trả: {con:N0} đ" : $"Hoàn lại khách: {-con:N0} đ";
        }

        private void btnThanhToan_Click(object sender, EventArgs e)
        {
            if (_phieuChon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn khách cần trả phòng.");
                return;
            }
            string phuongThuc = cboPhuongThuc.Text;
            if (!ThongBao.XacNhan($"Xác nhận trả phòng {_phieuChon.DanhSachPhong} cho khách {_phieuChon.KhachHang}\n" +
                                  $"và thanh toán bằng {phuongThuc}?\n\n{lblConPhaiTra.Text}")) return;
            try
            {
                _hoaDonDaLap = _service.ThanhToan(Session.MaNV, _phieuChon.MaDatPhong, numGiamGia.Value, phuongThuc);
                ThongBao.ThanhCong($"Thanh toán thành công. Mã hóa đơn: {_hoaDonDaLap.MaHD}\nPhòng đã chuyển sang trạng thái \"Đang dọn\".");
                TaiDanhSach();
                btnInHoaDon.Enabled = true;
                if (ThongBao.XacNhan("Bạn có muốn in hóa đơn không?")) InHoaDon();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnInHoaDon_Click(object sender, EventArgs e)

        {

            InHoaDon();

        }

        /// <summary>Xem trước bản in hóa đơn (có thể in ra máy in hoặc "Microsoft Print to PDF").</summary>
        private void InHoaDon()
        {
            if (_hoaDonDaLap == null) return;
            using var tai = new PrintDocument { DocumentName = $"HoaDon_{_hoaDonDaLap.MaHD}" };
            tai.PrintPage += VeHoaDon;
            using var xemTruoc = new PrintPreviewDialog { Document = tai, Width = 900, Height = 750, StartPosition = FormStartPosition.CenterScreen };
            xemTruoc.ShowDialog(this);
        }

        private void VeHoaDon(object sender, PrintPageEventArgs e)
        {
            if (_hoaDonDaLap == null || e.Graphics == null) return;
            HoaDonDTO hd = _hoaDonDaLap;
            Graphics g = e.Graphics;
            using var fTieuDe = new Font("Segoe UI", 16, FontStyle.Bold);
            using var fDam = new Font("Segoe UI", 10, FontStyle.Bold);
            using var fThuong = new Font("Segoe UI", 10);
            float trai = e.MarginBounds.Left, phai = e.MarginBounds.Right, y = e.MarginBounds.Top;
            var canGiua = new StringFormat { Alignment = StringAlignment.Center };
            var canPhai = new StringFormat { Alignment = StringAlignment.Far };
            float rong = phai - trai;

            g.DrawString(TEN_KHACH_SAN, fDam, Brushes.Black, new RectangleF(trai, y, rong, 25), canGiua); y += 28;
            g.DrawString("HÓA ĐƠN THANH TOÁN", fTieuDe, Brushes.Black, new RectangleF(trai, y, rong, 35), canGiua); y += 45;

            void Dong(string nhan, string giaTri)
            {
                g.DrawString(nhan, fThuong, Brushes.Black, trai, y);
                g.DrawString(giaTri, fThuong, Brushes.Black, trai + 150, y);
                y += 22;
            }
            Dong("Số hóa đơn:", hd.MaHD.ToString());
            Dong("Ngày lập:", hd.NgayLap.ToString("dd/MM/yyyy HH:mm"));
            Dong("Khách hàng:", hd.TenKhach);
            Dong("CCCD/Hộ chiếu:", hd.CCCD);
            Dong("Nhận - trả:", $"{hd.NgayNhan:dd/MM/yyyy HH:mm}  -  {hd.NgayTra:dd/MM/yyyy HH:mm}");
            Dong("Thu ngân:", hd.NhanVienLap);
            y += 10;

            // Bảng chi tiết
            float[] x = { trai, trai + rong * 0.45f, trai + rong * 0.55f, trai + rong * 0.68f, phai };
            g.DrawLine(Pens.Black, trai, y, phai, y); y += 4;
            g.DrawString("Nội dung", fDam, Brushes.Black, x[0], y);
            g.DrawString("SL", fDam, Brushes.Black, x[1], y);
            g.DrawString("ĐVT", fDam, Brushes.Black, x[2], y);
            g.DrawString("Đơn giá", fDam, Brushes.Black, new RectangleF(x[3], y, x[4] - x[3] - 110, 20), canPhai);
            g.DrawString("Thành tiền", fDam, Brushes.Black, new RectangleF(x[3], y, x[4] - x[3], 20), canPhai);
            y += 24;
            g.DrawLine(Pens.Black, trai, y, phai, y); y += 4;
            foreach (var d in hd.CacDong)
            {
                g.DrawString(d.NoiDung, fThuong, Brushes.Black, x[0], y);
                g.DrawString(d.SoLuong.ToString(), fThuong, Brushes.Black, x[1], y);
                g.DrawString(d.DonViTinh, fThuong, Brushes.Black, x[2], y);
                g.DrawString(d.DonGia.ToString("N0"), fThuong, Brushes.Black, new RectangleF(x[3], y, x[4] - x[3] - 110, 20), canPhai);
                g.DrawString(d.ThanhTien.ToString("N0"), fThuong, Brushes.Black, new RectangleF(x[3], y, x[4] - x[3], 20), canPhai);
                y += 22;
            }
            g.DrawLine(Pens.Black, trai, y, phai, y); y += 8;

            void Tong(string nhan, decimal tien, Font f)
            {
                g.DrawString(nhan, f, Brushes.Black, new RectangleF(trai, y, rong - 150, 22), canPhai);
                g.DrawString(tien.ToString("N0") + " đ", f, Brushes.Black, new RectangleF(trai, y, rong, 22), canPhai);
                y += 24;
            }
            Tong("Tiền phòng:", hd.TienPhong, fThuong);
            Tong("Tiền dịch vụ:", hd.TienDichVu, fThuong);
            Tong("Giảm giá:", -hd.GiamGia, fThuong);
            Tong("TỔNG CỘNG:", hd.TongTien, fDam);
            Tong("Đã đặt cọc:", -hd.TienCoc, fThuong);
            Tong(hd.ConPhaiTra >= 0 ? "KHÁCH THANH TOÁN:" : "HOÀN LẠI KHÁCH:", Math.Abs(hd.ConPhaiTra), fDam);
            Dong("Hình thức:", hd.PhuongThucTT);
            y += 25;
            g.DrawString("Cảm ơn quý khách và hẹn gặp lại!", fThuong, Brushes.Black, new RectangleF(trai, y, rong, 22), canGiua);
        }
    }
}
