namespace QuanLyKhachSan.Forms
{
    partial class FormNhanVien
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
            grpThongTin = new GroupBox();
            lblHoTen = new Label();
            txtHoTen = new TextBox();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblVaiTro = new Label();
            cboVaiTro = new ComboBox();
            lblSDT = new Label();
            txtSDT = new TextBox();
            chkDangLam = new CheckBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            pnlTimKiem = new Panel();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            cboLocVaiTro = new ComboBox();
            btnTim = new Button();
            btnXuatExcel = new Button();
            dgvNhanVien = new DataGridView();
            grpThongTin.SuspendLayout();
            pnlTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).BeginInit();
            SuspendLayout();
            //
            // grpThongTin
            //
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblTenDangNhap);
            grpThongTin.Controls.Add(txtTenDangNhap);
            grpThongTin.Controls.Add(lblMatKhau);
            grpThongTin.Controls.Add(txtMatKhau);
            grpThongTin.Controls.Add(lblVaiTro);
            grpThongTin.Controls.Add(cboVaiTro);
            grpThongTin.Controls.Add(lblSDT);
            grpThongTin.Controls.Add(txtSDT);
            grpThongTin.Controls.Add(chkDangLam);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Dock = DockStyle.Top;
            grpThongTin.Location = new Point(0, 0);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1100, 165);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin nhân viên";
            //
            // lblHoTen
            //
            lblHoTen.AutoSize = true;
            lblHoTen.Location = new Point(20, 35);
            lblHoTen.Name = "lblHoTen";
            lblHoTen.Text = "Họ tên (*):";
            //
            // txtHoTen
            //
            txtHoTen.Location = new Point(150, 32);
            txtHoTen.MaxLength = 100;
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(210, 30);
            txtHoTen.TabIndex = 0;
            //
            // lblTenDangNhap
            //
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(20, 75);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Text = "Tên đăng nhập (*):";
            //
            // txtTenDangNhap
            //
            txtTenDangNhap.Location = new Point(150, 72);
            txtTenDangNhap.MaxLength = 50;
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(210, 30);
            txtTenDangNhap.TabIndex = 1;
            //
            // lblMatKhau
            //
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(20, 115);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Text = "Mật khẩu:";
            //
            // txtMatKhau
            //
            txtMatKhau.Location = new Point(150, 112);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PlaceholderText = "Khi sửa: để trống = giữ nguyên";
            txtMatKhau.Size = new Size(210, 30);
            txtMatKhau.TabIndex = 2;
            txtMatKhau.UseSystemPasswordChar = true;
            //
            // lblVaiTro
            //
            lblVaiTro.AutoSize = true;
            lblVaiTro.Location = new Point(390, 35);
            lblVaiTro.Name = "lblVaiTro";
            lblVaiTro.Text = "Vai trò (*):";
            //
            // cboVaiTro
            //
            cboVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboVaiTro.Location = new Point(490, 32);
            cboVaiTro.Name = "cboVaiTro";
            cboVaiTro.Size = new Size(210, 31);
            cboVaiTro.TabIndex = 3;
            //
            // lblSDT
            //
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(390, 75);
            lblSDT.Name = "lblSDT";
            lblSDT.Text = "SĐT:";
            //
            // txtSDT
            //
            txtSDT.Location = new Point(490, 72);
            txtSDT.MaxLength = 10;
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(210, 30);
            txtSDT.TabIndex = 4;
            //
            // chkDangLam
            //
            chkDangLam.AutoSize = true;
            chkDangLam.Checked = true;
            chkDangLam.CheckState = CheckState.Checked;
            chkDangLam.Location = new Point(490, 114);
            chkDangLam.Name = "chkDangLam";
            chkDangLam.TabIndex = 5;
            chkDangLam.Text = "Đang làm (bỏ chọn = khóa tài khoản)";
            chkDangLam.UseVisualStyleBackColor = true;
            //
            // btnThem
            //
            btnThem.Location = new Point(760, 32);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 40);
            btnThem.TabIndex = 6;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(880, 32);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(110, 40);
            btnSua.TabIndex = 7;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(760, 82);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(110, 40);
            btnXoa.TabIndex = 8;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.Location = new Point(880, 82);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 40);
            btnLamMoi.TabIndex = 9;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // pnlTimKiem
            //
            pnlTimKiem.Controls.Add(lblTim);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(cboLocVaiTro);
            pnlTimKiem.Controls.Add(btnTim);
            pnlTimKiem.Controls.Add(btnXuatExcel);
            pnlTimKiem.Dock = DockStyle.Top;
            pnlTimKiem.Location = new Point(0, 165);
            pnlTimKiem.Name = "pnlTimKiem";
            pnlTimKiem.Size = new Size(1100, 56);
            pnlTimKiem.TabIndex = 1;
            //
            // lblTim
            //
            lblTim.AutoSize = true;
            lblTim.Location = new Point(15, 17);
            lblTim.Name = "lblTim";
            lblTim.Text = "Tìm:";
            //
            // txtTimKiem
            //
            txtTimKiem.Location = new Point(60, 14);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Họ tên hoặc tên đăng nhập...";
            txtTimKiem.Size = new Size(250, 30);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            //
            // cboLocVaiTro
            //
            cboLocVaiTro.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocVaiTro.Location = new Point(320, 14);
            cboLocVaiTro.Name = "cboLocVaiTro";
            cboLocVaiTro.Size = new Size(180, 31);
            cboLocVaiTro.TabIndex = 1;
            //
            // btnTim
            //
            btnTim.Location = new Point(510, 12);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 34);
            btnTim.TabIndex = 2;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Location = new Point(610, 12);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(120, 34);
            btnXuatExcel.TabIndex = 3;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            //
            // dgvNhanVien
            //
            dgvNhanVien.Dock = DockStyle.Fill;
            dgvNhanVien.Location = new Point(0, 221);
            dgvNhanVien.Name = "dgvNhanVien";
            dgvNhanVien.Size = new Size(1100, 379);
            dgvNhanVien.TabIndex = 2;
            dgvNhanVien.CellClick += dgvNhanVien_CellClick;
            //
            // FormNhanVien
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvNhanVien);
            Controls.Add(pnlTimKiem);
            Controls.Add(grpThongTin);
            Font = new Font("Segoe UI", 10F);
            Name = "FormNhanVien";
            Text = "Quản lý nhân viên";
            Load += FormNhanVien_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvNhanVien).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblVaiTro;
        private ComboBox cboVaiTro;
        private Label lblSDT;
        private TextBox txtSDT;
        private CheckBox chkDangLam;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Panel pnlTimKiem;
        private Label lblTim;
        private TextBox txtTimKiem;
        private ComboBox cboLocVaiTro;
        private Button btnTim;
        private Button btnXuatExcel;
        private DataGridView dgvNhanVien;
    }
}
