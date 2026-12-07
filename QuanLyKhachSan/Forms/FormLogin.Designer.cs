namespace QuanLyKhachSan.Forms
{
    partial class FormLogin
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
            pnlTieuDe = new Panel();
            lblPhuDe = new Label();
            lblTieuDe = new Label();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            chkHienMatKhau = new CheckBox();
            btnDangNhap = new Button();
            btnThoat = new Button();
            lblGoiY = new Label();
            pnlTieuDe.SuspendLayout();
            SuspendLayout();
            //
            // pnlTieuDe
            //
            pnlTieuDe.BackColor = Color.FromArgb(37, 99, 235);
            pnlTieuDe.Controls.Add(lblPhuDe);
            pnlTieuDe.Controls.Add(lblTieuDe);
            pnlTieuDe.Dock = DockStyle.Top;
            pnlTieuDe.Location = new Point(0, 0);
            pnlTieuDe.Name = "pnlTieuDe";
            pnlTieuDe.Size = new Size(440, 100);
            pnlTieuDe.TabIndex = 0;
            //
            // lblPhuDe
            //
            lblPhuDe.ForeColor = Color.FromArgb(219, 234, 254);
            lblPhuDe.Location = new Point(0, 60);
            lblPhuDe.Name = "lblPhuDe";
            lblPhuDe.Size = new Size(440, 25);
            lblPhuDe.TabIndex = 1;
            lblPhuDe.Text = "Đăng nhập hệ thống";
            lblPhuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblTieuDe
            //
            lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.White;
            lblTieuDe.Location = new Point(0, 18);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(440, 42);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ KHÁCH SẠN";
            lblTieuDe.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblTenDangNhap
            //
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Location = new Point(40, 122);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(104, 23);
            lblTenDangNhap.TabIndex = 1;
            lblTenDangNhap.Text = "Tên đăng nhập";
            //
            // txtTenDangNhap
            //
            txtTenDangNhap.Location = new Point(40, 148);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(360, 30);
            txtTenDangNhap.TabIndex = 2;
            //
            // lblMatKhau
            //
            lblMatKhau.AutoSize = true;
            lblMatKhau.Location = new Point(40, 190);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(78, 23);
            lblMatKhau.TabIndex = 3;
            lblMatKhau.Text = "Mật khẩu";
            //
            // txtMatKhau
            //
            txtMatKhau.Location = new Point(40, 216);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(360, 30);
            txtMatKhau.TabIndex = 4;
            txtMatKhau.UseSystemPasswordChar = true;
            //
            // chkHienMatKhau
            //
            chkHienMatKhau.AutoSize = true;
            chkHienMatKhau.Location = new Point(40, 254);
            chkHienMatKhau.Name = "chkHienMatKhau";
            chkHienMatKhau.Size = new Size(133, 27);
            chkHienMatKhau.TabIndex = 5;
            chkHienMatKhau.Text = "Hiện mật khẩu";
            chkHienMatKhau.UseVisualStyleBackColor = true;
            chkHienMatKhau.CheckedChanged += chkHienMatKhau_CheckedChanged;
            //
            // btnDangNhap
            //
            btnDangNhap.BackColor = Color.FromArgb(37, 99, 235);
            btnDangNhap.FlatStyle = FlatStyle.Flat;
            btnDangNhap.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDangNhap.ForeColor = Color.White;
            btnDangNhap.Location = new Point(40, 294);
            btnDangNhap.Name = "btnDangNhap";
            btnDangNhap.Size = new Size(175, 42);
            btnDangNhap.TabIndex = 6;
            btnDangNhap.Text = "Đăng nhập";
            btnDangNhap.UseVisualStyleBackColor = false;
            btnDangNhap.Click += btnDangNhap_Click;
            //
            // btnThoat
            //
            btnThoat.Location = new Point(225, 294);
            btnThoat.Name = "btnThoat";
            btnThoat.Size = new Size(175, 42);
            btnThoat.TabIndex = 7;
            btnThoat.Text = "Thoát";
            btnThoat.UseVisualStyleBackColor = true;
            btnThoat.Click += btnThoat_Click;
            //
            // lblGoiY
            //
            lblGoiY.ForeColor = Color.Gray;
            lblGoiY.Location = new Point(40, 348);
            lblGoiY.Name = "lblGoiY";
            lblGoiY.Size = new Size(360, 48);
            lblGoiY.TabIndex = 8;
            lblGoiY.Text = "Tài khoản mẫu: admin / letan1 / ketoan\r\nMật khẩu: 123456";
            lblGoiY.TextAlign = ContentAlignment.TopCenter;
            //
            // FormLogin
            //
            AcceptButton = btnDangNhap;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnThoat;
            ClientSize = new Size(440, 410);
            Controls.Add(lblGoiY);
            Controls.Add(btnThoat);
            Controls.Add(btnDangNhap);
            Controls.Add(chkHienMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(lblMatKhau);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblTenDangNhap);
            Controls.Add(pnlTieuDe);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập - Quản lý khách sạn";
            pnlTieuDe.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlTieuDe;
        private Label lblPhuDe;
        private Label lblTieuDe;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private CheckBox chkHienMatKhau;
        private Button btnDangNhap;
        private Button btnThoat;
        private Label lblGoiY;
    }
}
