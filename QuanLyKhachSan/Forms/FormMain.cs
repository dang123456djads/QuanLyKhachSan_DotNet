using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Màn hình chính: menu điều hướng, phân quyền, nhúng các màn hình chức năng vào giữa.
    /// Phụ trách: Đăng (mỗi bạn tự thêm menu cho màn hình của mình)
    /// </summary>
    public partial class FormMain : Form
    {
        private Control? _manHinhHienTai;
        private bool _dangXuat;

        /// <summary>true nếu người dùng chọn Đăng xuất (Program sẽ mở lại màn hình đăng nhập).</summary>
        public bool DangXuat
        {
            get { return _dangXuat; }
        }

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            var nv = Session.NhanVien;
            if (nv == null) return;
            lblNguoiDung.Text = $"Nhân viên: {nv.HoTen}  |  Vai trò: {HienThi.Ten(HienThi.VaiTro, nv.VaiTro)}";
            Text = $"Quản lý khách sạn - {nv.HoTen}";
            PhanQuyen();
            tmrDongHo_Tick(this, EventArgs.Empty);
            tmrDongHo.Start();
            MoManHinh(new UcSoDoPhong(), "SƠ ĐỒ PHÒNG");
        }

        /// <summary>
        /// Ẩn các chức năng theo vai trò:
        ///  - Quản lý (Admin): toàn quyền
        ///  - Lễ tân: khách hàng, đặt/nhận/trả phòng, gọi dịch vụ
        ///  - Kế toán: trả phòng - thanh toán, thống kê
        /// </summary>
        private void PhanQuyen()
        {
            bool admin = Session.LaAdmin;
            bool leTan = Session.LaAdmin || Session.LaLeTan;
            bool keToan = Session.LaAdmin || Session.LaKeToan;

            mnuLoaiPhong.Visible = admin;
            mnuPhong.Visible = admin;
            mnuDichVu.Visible = admin;
            mnuNhanVien.Visible = admin;
            mnuKhachHang.Visible = leTan;
            mnuDanhMuc.Visible = admin || leTan;

            mnuTimPhong.Visible = leTan;
            mnuDatPhong.Visible = leTan;
            mnuNhanPhong.Visible = leTan;
            mnuGoiDichVu.Visible = leTan;
            mnuTraPhong.Visible = leTan || keToan;

            mnuThongKe.Visible = keToan;

            tsbDatPhong.Visible = leTan;
            tsbNhanPhong.Visible = leTan;
            tsbGoiDichVu.Visible = leTan;
            tsbKhachHang.Visible = leTan;
            tsbTraPhong.Visible = leTan || keToan;
        }

        /// <summary>
        /// Nhúng 1 màn hình (Form hoặc UserControl) vào vùng nội dung ở giữa,
        /// đóng màn hình trước đó.
        /// </summary>
        private void MoManHinh(Control manHinh, string tieuDe)
        {
            try
            {
                if (_manHinhHienTai != null) _manHinhHienTai.Dispose();
                pnlNoiDung.Controls.Clear();

                // Form con muốn nhúng vào Panel thì phải tắt TopLevel và bỏ viền
                Form? f = manHinh as Form;
                if (f != null)
                {
                    f.TopLevel = false;
                    f.FormBorderStyle = FormBorderStyle.None;
                }
                manHinh.Dock = DockStyle.Fill;
                pnlNoiDung.Controls.Add(manHinh);
                manHinh.Show();

                lblTieuDe.Text = tieuDe;
                _manHinhHienTai = manHinh;
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        /// <summary>Đăng xuất: đóng màn hình chính, Program sẽ mở lại màn hình đăng nhập.</summary>
        public void DangXuatHeThong()
        {
            _dangXuat = true;
            Close();
        }

        // ================= HỆ THỐNG =================
        private void mnuTrangChu_Click(object sender, EventArgs e)
        {
            MoManHinh(new UcSoDoPhong(), "SƠ ĐỒ PHÒNG");
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {
            using var f = new FormDoiMatKhau();
            f.ShowDialog(this);
        }


        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (ThongBao.XacNhan("Bạn có muốn đăng xuất không?")) DangXuatHeThong();
        }

        private void mnuThoat_Click(object sender, EventArgs e)

        {

            Close();

        }

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_dangXuat) return;
            if (!ThongBao.XacNhan("Bạn có chắc muốn thoát chương trình?")) e.Cancel = true;
        }

        // ================= DANH MỤC =================
        private void mnuLoaiPhong_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormLoaiPhong(), "QUẢN LÝ LOẠI PHÒNG");
        }
        private void mnuPhong_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormPhong(), "QUẢN LÝ PHÒNG");
        }
        private void mnuDichVu_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormDichVu(), "QUẢN LÝ DỊCH VỤ");
        }
        private void mnuKhachHang_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormKhachHang(), "QUẢN LÝ KHÁCH HÀNG");
        }
        private void mnuNhanVien_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormNhanVien(), "QUẢN LÝ NHÂN VIÊN");
        }

        // ================= NGHIỆP VỤ =================
        private void mnuTimPhong_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormTimPhong(), "TÌM PHÒNG TRỐNG");
        }
        private void mnuDatPhong_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormDatPhong(), "ĐẶT PHÒNG");
        }
        private void mnuNhanPhong_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormNhanPhong(), "NHẬN PHÒNG / THEO DÕI ĐẶT PHÒNG");
        }
        private void mnuGoiDichVu_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormGoiDichVu(), "GỌI DỊCH VỤ");
        }
        private void mnuTraPhong_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormTraPhong(), "TRẢ PHÒNG - THANH TOÁN");
        }

        // ================= THỐNG KÊ =================
        private void mnuTKDoanhThu_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormThongKeDoanhThu(), "THỐNG KÊ DOANH THU");
        }
        private void mnuTKPhong_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormThongKePhong(), "THỐNG KÊ THEO LOẠI PHÒNG");
        }
        private void mnuTKKhachHang_Click(object sender, EventArgs e)
        {
            MoManHinh(new FormThongKeKhachHang(), "THỐNG KÊ KHÁCH HÀNG");
        }

        private void tmrDongHo_Tick(object sender, EventArgs e)
        {
            lblThoiGian.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy  HH:mm:ss", new System.Globalization.CultureInfo("vi-VN"));
        }
    }
}
