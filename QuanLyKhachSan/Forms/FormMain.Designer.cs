namespace QuanLyKhachSan.Forms
{
    partial class FormMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            mnuChinh = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuTrangChu = new ToolStripMenuItem();
            mnuDoiMatKhau = new ToolStripMenuItem();
            mnuSaoLuu = new ToolStripMenuItem();
            mnuTach1 = new ToolStripSeparator();
            mnuDangXuat = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuDanhMuc = new ToolStripMenuItem();
            mnuLoaiPhong = new ToolStripMenuItem();
            mnuPhong = new ToolStripMenuItem();
            mnuDichVu = new ToolStripMenuItem();
            mnuKhachHang = new ToolStripMenuItem();
            mnuNhanVien = new ToolStripMenuItem();
            mnuNghiepVu = new ToolStripMenuItem();
            mnuTimPhong = new ToolStripMenuItem();
            mnuDatPhong = new ToolStripMenuItem();
            mnuNhanPhong = new ToolStripMenuItem();
            mnuGoiDichVu = new ToolStripMenuItem();
            mnuTraPhong = new ToolStripMenuItem();
            mnuThongKe = new ToolStripMenuItem();
            mnuTKDoanhThu = new ToolStripMenuItem();
            mnuTKPhong = new ToolStripMenuItem();
            mnuTKKhachHang = new ToolStripMenuItem();
            tsNhanh = new ToolStrip();
            tsbSoDo = new ToolStripButton();
            tsbDatPhong = new ToolStripButton();
            tsbNhanPhong = new ToolStripButton();
            tsbGoiDichVu = new ToolStripButton();
            tsbTraPhong = new ToolStripButton();
            tsbKhachHang = new ToolStripButton();
            pnlTieuDe = new Panel();
            lblTieuDe = new Label();
            pnlNoiDung = new Panel();
            ssTrangThai = new StatusStrip();
            lblNguoiDung = new ToolStripStatusLabel();
            lblThoiGian = new ToolStripStatusLabel();
            tmrDongHo = new System.Windows.Forms.Timer(components);
            mnuChinh.SuspendLayout();
            tsNhanh.SuspendLayout();
            pnlTieuDe.SuspendLayout();
            ssTrangThai.SuspendLayout();
            SuspendLayout();
            //
            // mnuChinh
            //
            mnuChinh.Font = new Font("Segoe UI", 10F);
            mnuChinh.ImageScalingSize = new Size(20, 20);
            mnuChinh.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuDanhMuc, mnuNghiepVu, mnuThongKe });
            mnuChinh.Location = new Point(0, 0);
            mnuChinh.Name = "mnuChinh";
            mnuChinh.Size = new Size(1280, 31);
            mnuChinh.TabIndex = 0;
            //
            // mnuHeThong
            //
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuTrangChu, mnuDoiMatKhau, mnuSaoLuu, mnuTach1, mnuDangXuat, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Text = "Hệ thống";
            //
            // mnuTrangChu
            //
            mnuTrangChu.Name = "mnuTrangChu";
            mnuTrangChu.Text = "Trang chủ - Sơ đồ phòng";
            mnuTrangChu.Click += mnuTrangChu_Click;
            //
            // mnuDoiMatKhau
            //
            mnuDoiMatKhau.Name = "mnuDoiMatKhau";
            mnuDoiMatKhau.Text = "Đổi mật khẩu";
            mnuDoiMatKhau.Click += mnuDoiMatKhau_Click;
            //
            // mnuSaoLuu
            //
            mnuSaoLuu.Name = "mnuSaoLuu";
            mnuSaoLuu.Text = "Sao lưu / Phục hồi dữ liệu";
            mnuSaoLuu.Click += mnuSaoLuu_Click;
            //
            // mnuTach1
            //
            mnuTach1.Name = "mnuTach1";
            //
            // mnuDangXuat
            //
            mnuDangXuat.Name = "mnuDangXuat";
            mnuDangXuat.Text = "Đăng xuất";
            mnuDangXuat.Click += mnuDangXuat_Click;
            //
            // mnuThoat
            //
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            //
            // mnuDanhMuc
            //
            mnuDanhMuc.DropDownItems.AddRange(new ToolStripItem[] { mnuLoaiPhong, mnuPhong, mnuDichVu, mnuKhachHang, mnuNhanVien });
            mnuDanhMuc.Name = "mnuDanhMuc";
            mnuDanhMuc.Text = "Danh mục";
            //
            // mnuLoaiPhong
            //
            mnuLoaiPhong.Name = "mnuLoaiPhong";
            mnuLoaiPhong.Text = "Loại phòng";
            mnuLoaiPhong.Click += mnuLoaiPhong_Click;
            //
            // mnuPhong
            //
            mnuPhong.Name = "mnuPhong";
            mnuPhong.Text = "Phòng";
            mnuPhong.Click += mnuPhong_Click;
            //
            // mnuDichVu
            //
            mnuDichVu.Name = "mnuDichVu";
            mnuDichVu.Text = "Dịch vụ";
            mnuDichVu.Click += mnuDichVu_Click;
            //
            // mnuKhachHang
            //
            mnuKhachHang.Name = "mnuKhachHang";
            mnuKhachHang.Text = "Khách hàng";
            mnuKhachHang.Click += mnuKhachHang_Click;
            //
            // mnuNhanVien
            //
            mnuNhanVien.Name = "mnuNhanVien";
            mnuNhanVien.Text = "Nhân viên";
            mnuNhanVien.Click += mnuNhanVien_Click;
            //
            // mnuNghiepVu
            //
            mnuNghiepVu.DropDownItems.AddRange(new ToolStripItem[] { mnuTimPhong, mnuDatPhong, mnuNhanPhong, mnuGoiDichVu, mnuTraPhong });
            mnuNghiepVu.Name = "mnuNghiepVu";
            mnuNghiepVu.Text = "Nghiệp vụ";
            //
            // mnuTimPhong
            //
            mnuTimPhong.Name = "mnuTimPhong";
            mnuTimPhong.Text = "Tìm phòng trống";
            mnuTimPhong.Click += mnuTimPhong_Click;
            //
            // mnuDatPhong
            //
            mnuDatPhong.Name = "mnuDatPhong";
            mnuDatPhong.Text = "Đặt phòng";
            mnuDatPhong.Click += mnuDatPhong_Click;
            //
            // mnuNhanPhong
            //
            mnuNhanPhong.Name = "mnuNhanPhong";
            mnuNhanPhong.Text = "Nhận phòng / Theo dõi đặt phòng";
            mnuNhanPhong.Click += mnuNhanPhong_Click;
            //
            // mnuGoiDichVu
            //
            mnuGoiDichVu.Name = "mnuGoiDichVu";
            mnuGoiDichVu.Text = "Gọi dịch vụ";
            mnuGoiDichVu.Click += mnuGoiDichVu_Click;
            //
            // mnuTraPhong
            //
            mnuTraPhong.Name = "mnuTraPhong";
            mnuTraPhong.Text = "Trả phòng - Thanh toán";
            mnuTraPhong.Click += mnuTraPhong_Click;
            //
            // mnuThongKe
            //
            mnuThongKe.DropDownItems.AddRange(new ToolStripItem[] { mnuTKDoanhThu, mnuTKPhong, mnuTKKhachHang });
            mnuThongKe.Name = "mnuThongKe";
            mnuThongKe.Text = "Thống kê";
            //
            // mnuTKDoanhThu
            //
            mnuTKDoanhThu.Name = "mnuTKDoanhThu";
            mnuTKDoanhThu.Text = "Doanh thu";
            mnuTKDoanhThu.Click += mnuTKDoanhThu_Click;
            //
            // mnuTKPhong
            //
            mnuTKPhong.Name = "mnuTKPhong";
            mnuTKPhong.Text = "Theo loại phòng";
            mnuTKPhong.Click += mnuTKPhong_Click;
            //
            // mnuTKKhachHang
            //
            mnuTKKhachHang.Name = "mnuTKKhachHang";
            mnuTKKhachHang.Text = "Khách hàng";
            mnuTKKhachHang.Click += mnuTKKhachHang_Click;
            //
            // tsNhanh
            //
            tsNhanh.BackColor = Color.White;
            tsNhanh.Font = new Font("Segoe UI", 10F);
            tsNhanh.GripStyle = ToolStripGripStyle.Hidden;
            tsNhanh.ImageScalingSize = new Size(20, 20);
            tsNhanh.Items.AddRange(new ToolStripItem[] { tsbSoDo, tsbDatPhong, tsbNhanPhong, tsbGoiDichVu, tsbTraPhong, tsbKhachHang });
            tsNhanh.Location = new Point(0, 31);
            tsNhanh.Name = "tsNhanh";
            tsNhanh.Padding = new Padding(8, 4, 0, 4);
            tsNhanh.Size = new Size(1280, 35);
            tsNhanh.TabIndex = 1;
            //
            // tsbSoDo
            //
            tsbSoDo.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbSoDo.Name = "tsbSoDo";
            tsbSoDo.Text = "🏨 Sơ đồ phòng";
            tsbSoDo.Click += mnuTrangChu_Click;
            //
            // tsbDatPhong
            //
            tsbDatPhong.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbDatPhong.Name = "tsbDatPhong";
            tsbDatPhong.Text = "📝 Đặt phòng";
            tsbDatPhong.Click += mnuDatPhong_Click;
            //
            // tsbNhanPhong
            //
            tsbNhanPhong.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbNhanPhong.Name = "tsbNhanPhong";
            tsbNhanPhong.Text = "🔑 Nhận phòng";
            tsbNhanPhong.Click += mnuNhanPhong_Click;
            //
            // tsbGoiDichVu
            //
            tsbGoiDichVu.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbGoiDichVu.Name = "tsbGoiDichVu";
            tsbGoiDichVu.Text = "🍽 Gọi dịch vụ";
            tsbGoiDichVu.Click += mnuGoiDichVu_Click;
            //
            // tsbTraPhong
            //
            tsbTraPhong.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbTraPhong.Name = "tsbTraPhong";
            tsbTraPhong.Text = "💳 Trả phòng";
            tsbTraPhong.Click += mnuTraPhong_Click;
            //
            // tsbKhachHang
            //
            tsbKhachHang.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbKhachHang.Name = "tsbKhachHang";
            tsbKhachHang.Text = "👤 Khách hàng";
            tsbKhachHang.Click += mnuKhachHang_Click;
            //
            // pnlTieuDe
            //
            pnlTieuDe.BackColor = Color.FromArgb(37, 99, 235);
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Location = new Point(0, 66);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(1280, 46);
            pnlTieuDe.TabIndex = 2;
            //
            // lblTieuDe
            //
            lblTieuDe.Dock = DockStyle.Fill;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(0, 0);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Padding = new Padding(14, 0, 0, 0);
            lblTieuDe.Size = new Size(1280, 46);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "SƠ ĐỒ PHÒNG";
            lblTieuDe.TextAlign = ContentAlignment.MiddleLeft;
            //
            // pnlNoiDung
            //
            pnlNoiDung.BackColor = Color.FromArgb(243, 246, 252);
            pnlNoiDung.Dock = DockStyle.Fill;
            pnlNoiDung.Location = new Point(0, 112);
            pnlNoiDung.Name = "pnlNoiDung";
            pnlNoiDung.Size = new Size(1280, 582);
            pnlNoiDung.TabIndex = 3;
            //
            // ssTrangThai
            //
            ssTrangThai.ImageScalingSize = new Size(20, 20);
            ssTrangThai.Items.AddRange(new ToolStripItem[] { lblNguoiDung, lblThoiGian });
            ssTrangThai.Location = new Point(0, 694);
            ssTrangThai.Name = "ssTrangThai";
            ssTrangThai.Size = new Size(1280, 26);
            ssTrangThai.TabIndex = 4;
            //
            // lblNguoiDung
            //
            lblNguoiDung.Name = "lblNguoiDung";
            lblNguoiDung.Spring = true;
            lblNguoiDung.Text = "Nhân viên:";
            lblNguoiDung.TextAlign = ContentAlignment.MiddleLeft;
            //
            // lblThoiGian
            //
            lblThoiGian.Name = "lblThoiGian";
            lblThoiGian.Text = "00:00:00";
            //
            // tmrDongHo
            //
            tmrDongHo.Interval = 1000;
            tmrDongHo.Tick += tmrDongHo_Tick;
            //
            // FormMain
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlNoiDung);
            Controls.Add(pnlTieuDe);
            Controls.Add(tsNhanh);
            Controls.Add(mnuChinh);
            Controls.Add(ssTrangThai);
            Font = new Font("Segoe UI", 10F);
            MainMenuStrip = mnuChinh;
            MinimumSize = new Size(1100, 650);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý khách sạn";
            WindowState = FormWindowState.Maximized;
            FormClosing += FormMain_FormClosing;
            Load += FormMain_Load;
            mnuChinh.ResumeLayout(false);
            mnuChinh.PerformLayout();
            tsNhanh.ResumeLayout(false);
            tsNhanh.PerformLayout();
            pnlTieuDe.ResumeLayout(false);
            ssTrangThai.ResumeLayout(false);
            ssTrangThai.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mnuChinh;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuTrangChu;
        private ToolStripMenuItem mnuDoiMatKhau;
        private ToolStripMenuItem mnuSaoLuu;
        private ToolStripSeparator mnuTach1;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuThoat;
        private ToolStripMenuItem mnuDanhMuc;
        private ToolStripMenuItem mnuLoaiPhong;
        private ToolStripMenuItem mnuPhong;
        private ToolStripMenuItem mnuDichVu;
        private ToolStripMenuItem mnuKhachHang;
        private ToolStripMenuItem mnuNhanVien;
        private ToolStripMenuItem mnuNghiepVu;
        private ToolStripMenuItem mnuTimPhong;
        private ToolStripMenuItem mnuDatPhong;
        private ToolStripMenuItem mnuNhanPhong;
        private ToolStripMenuItem mnuGoiDichVu;
        private ToolStripMenuItem mnuTraPhong;
        private ToolStripMenuItem mnuThongKe;
        private ToolStripMenuItem mnuTKDoanhThu;
        private ToolStripMenuItem mnuTKPhong;
        private ToolStripMenuItem mnuTKKhachHang;
        private ToolStrip tsNhanh;
        private ToolStripButton tsbSoDo;
        private ToolStripButton tsbDatPhong;
        private ToolStripButton tsbNhanPhong;
        private ToolStripButton tsbGoiDichVu;
        private ToolStripButton tsbTraPhong;
        private ToolStripButton tsbKhachHang;
        private Panel pnlTieuDe;
        private Label lblTieuDe;
        private Panel pnlNoiDung;
        private StatusStrip ssTrangThai;
        private ToolStripStatusLabel lblNguoiDung;
        private ToolStripStatusLabel lblThoiGian;
        private System.Windows.Forms.Timer tmrDongHo;
    }
}
