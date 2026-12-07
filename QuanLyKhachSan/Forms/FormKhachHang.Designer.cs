namespace QuanLyKhachSan.Forms
{
    partial class FormKhachHang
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
            lblCCCD = new Label();
            txtCCCD = new TextBox();
            lblSDT = new Label();
            txtSDT = new TextBox();
            lblQuocTich = new Label();
            cboQuocTich = new ComboBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGioiTinh = new Label();
            cboGioiTinh = new ComboBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            btnLichSu = new Button();
            pnlTimKiem = new Panel();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            cboLocQuocTich = new ComboBox();
            cboSapXep = new ComboBox();
            btnTim = new Button();
            btnXuatExcel = new Button();
            dgvKhachHang = new DataGridView();
            grpThongTin.SuspendLayout();
            pnlTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).BeginInit();
            SuspendLayout();
            //
            // grpThongTin
            //
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblHoTen);
            grpThongTin.Controls.Add(txtHoTen);
            grpThongTin.Controls.Add(lblCCCD);
            grpThongTin.Controls.Add(txtCCCD);
            grpThongTin.Controls.Add(lblSDT);
            grpThongTin.Controls.Add(txtSDT);
            grpThongTin.Controls.Add(lblQuocTich);
            grpThongTin.Controls.Add(cboQuocTich);
            grpThongTin.Controls.Add(lblEmail);
            grpThongTin.Controls.Add(txtEmail);
            grpThongTin.Controls.Add(lblNgaySinh);
            grpThongTin.Controls.Add(dtpNgaySinh);
            grpThongTin.Controls.Add(lblGioiTinh);
            grpThongTin.Controls.Add(cboGioiTinh);
            grpThongTin.Controls.Add(btnThem);
            grpThongTin.Controls.Add(btnSua);
            grpThongTin.Controls.Add(btnXoa);
            grpThongTin.Controls.Add(btnLamMoi);
            grpThongTin.Controls.Add(btnLichSu);
            grpThongTin.Dock = DockStyle.Top;
            grpThongTin.Location = new Point(0, 0);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1100, 200);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin khách hàng";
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
            // lblCCCD
            //
            lblCCCD.AutoSize = true;
            lblCCCD.Location = new Point(20, 75);
            lblCCCD.Name = "lblCCCD";
            lblCCCD.Text = "CCCD/Hộ chiếu (*):";
            //
            // txtCCCD
            //
            txtCCCD.Location = new Point(150, 72);
            txtCCCD.MaxLength = 12;
            txtCCCD.Name = "txtCCCD";
            txtCCCD.Size = new Size(210, 30);
            txtCCCD.TabIndex = 1;
            //
            // lblSDT
            //
            lblSDT.AutoSize = true;
            lblSDT.Location = new Point(20, 115);
            lblSDT.Name = "lblSDT";
            lblSDT.Text = "Số điện thoại (*):";
            //
            // txtSDT
            //
            txtSDT.Location = new Point(150, 112);
            txtSDT.MaxLength = 15;
            txtSDT.Name = "txtSDT";
            txtSDT.Size = new Size(210, 30);
            txtSDT.TabIndex = 2;
            //
            // lblQuocTich
            //
            lblQuocTich.AutoSize = true;
            lblQuocTich.Location = new Point(20, 155);
            lblQuocTich.Name = "lblQuocTich";
            lblQuocTich.Text = "Quốc tịch:";
            //
            // cboQuocTich
            //
            cboQuocTich.Location = new Point(150, 152);
            cboQuocTich.MaxLength = 50;
            cboQuocTich.Name = "cboQuocTich";
            cboQuocTich.Size = new Size(210, 31);
            cboQuocTich.TabIndex = 3;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(390, 35);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email:";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(490, 32);
            txtEmail.MaxLength = 100;
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(210, 30);
            txtEmail.TabIndex = 4;
            //
            // lblNgaySinh
            //
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Location = new Point(390, 75);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Text = "Ngày sinh:";
            //
            // dtpNgaySinh
            //
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(490, 72);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.ShowCheckBox = true;
            dtpNgaySinh.Size = new Size(210, 30);
            dtpNgaySinh.TabIndex = 5;
            //
            // lblGioiTinh
            //
            lblGioiTinh.AutoSize = true;
            lblGioiTinh.Location = new Point(390, 115);
            lblGioiTinh.Name = "lblGioiTinh";
            lblGioiTinh.Text = "Giới tính:";
            //
            // cboGioiTinh
            //
            cboGioiTinh.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGioiTinh.Items.AddRange(new object[] { "", "Nam", "Nữ" });
            cboGioiTinh.Location = new Point(490, 112);
            cboGioiTinh.Name = "cboGioiTinh";
            cboGioiTinh.Size = new Size(210, 31);
            cboGioiTinh.TabIndex = 6;
            //
            // btnThem
            //
            btnThem.Location = new Point(740, 32);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 40);
            btnThem.TabIndex = 7;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(860, 32);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(110, 40);
            btnSua.TabIndex = 8;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(740, 82);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(110, 40);
            btnXoa.TabIndex = 9;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.Location = new Point(860, 82);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 40);
            btnLamMoi.TabIndex = 10;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // btnLichSu
            //
            btnLichSu.Location = new Point(740, 132);
            btnLichSu.Name = "btnLichSu";
            btnLichSu.Size = new Size(230, 40);
            btnLichSu.TabIndex = 11;
            btnLichSu.Text = "Xem lịch sử lưu trú";
            btnLichSu.UseVisualStyleBackColor = true;
            btnLichSu.Click += btnLichSu_Click;
            //
            // pnlTimKiem
            //
            pnlTimKiem.Controls.Add(lblTim);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(cboLocQuocTich);
            pnlTimKiem.Controls.Add(cboSapXep);
            pnlTimKiem.Controls.Add(btnTim);
            pnlTimKiem.Controls.Add(btnXuatExcel);
            pnlTimKiem.Dock = DockStyle.Top;
            pnlTimKiem.Location = new Point(0, 200);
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
            txtTimKiem.PlaceholderText = "Tên, CCCD hoặc SĐT...";
            txtTimKiem.Size = new Size(240, 30);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            //
            // cboLocQuocTich
            //
            cboLocQuocTich.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocQuocTich.Location = new Point(310, 14);
            cboLocQuocTich.Name = "cboLocQuocTich";
            cboLocQuocTich.Size = new Size(190, 31);
            cboLocQuocTich.TabIndex = 1;
            //
            // cboSapXep
            //
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.Location = new Point(510, 14);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(220, 31);
            cboSapXep.TabIndex = 2;
            //
            // btnTim
            //
            btnTim.Location = new Point(740, 12);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 34);
            btnTim.TabIndex = 3;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Location = new Point(840, 12);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(120, 34);
            btnXuatExcel.TabIndex = 4;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            //
            // dgvKhachHang
            //
            dgvKhachHang.Dock = DockStyle.Fill;
            dgvKhachHang.Location = new Point(0, 256);
            dgvKhachHang.Name = "dgvKhachHang";
            dgvKhachHang.Size = new Size(1100, 344);
            dgvKhachHang.TabIndex = 2;
            dgvKhachHang.CellClick += dgvKhachHang_CellClick;
            //
            // FormKhachHang
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvKhachHang);
            Controls.Add(pnlTimKiem);
            Controls.Add(grpThongTin);
            Font = new Font("Segoe UI", 10F);
            Name = "FormKhachHang";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Quản lý khách hàng";
            Load += FormKhachHang_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKhachHang).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblHoTen;
        private TextBox txtHoTen;
        private Label lblCCCD;
        private TextBox txtCCCD;
        private Label lblSDT;
        private TextBox txtSDT;
        private Label lblQuocTich;
        private ComboBox cboQuocTich;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblGioiTinh;
        private ComboBox cboGioiTinh;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Button btnLichSu;
        private Panel pnlTimKiem;
        private Label lblTim;
        private TextBox txtTimKiem;
        private ComboBox cboLocQuocTich;
        private ComboBox cboSapXep;
        private Button btnTim;
        private Button btnXuatExcel;
        private DataGridView dgvKhachHang;
    }
}
