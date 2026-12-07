namespace QuanLyKhachSan.Forms
{
    partial class FormDichVu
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
            lblTenDV = new Label();
            txtTenDV = new TextBox();
            lblDonViTinh = new Label();
            txtDonViTinh = new TextBox();
            lblDonGia = new Label();
            numDonGia = new NumericUpDown();
            chkKinhDoanh = new CheckBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            pnlTimKiem = new Panel();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            chkChiDangKD = new CheckBox();
            btnTim = new Button();
            btnXuatExcel = new Button();
            dgvDichVu = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGia).BeginInit();
            pnlTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            SuspendLayout();
            //
            // grpThongTin
            //
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblTenDV);
            grpThongTin.Controls.Add(txtTenDV);
            grpThongTin.Controls.Add(lblDonViTinh);
            grpThongTin.Controls.Add(txtDonViTinh);
            grpThongTin.Controls.Add(lblDonGia);
            grpThongTin.Controls.Add(numDonGia);
            grpThongTin.Controls.Add(chkKinhDoanh);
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
            grpThongTin.Text = "Thông tin dịch vụ";
            //
            // lblTenDV
            //
            lblTenDV.AutoSize = true;
            lblTenDV.Location = new Point(20, 35);
            lblTenDV.Name = "lblTenDV";
            lblTenDV.Text = "Tên dịch vụ (*):";
            //
            // txtTenDV
            //
            txtTenDV.Location = new Point(150, 32);
            txtTenDV.MaxLength = 100;
            txtTenDV.Name = "txtTenDV";
            txtTenDV.Size = new Size(230, 30);
            txtTenDV.TabIndex = 0;
            //
            // lblDonViTinh
            //
            lblDonViTinh.AutoSize = true;
            lblDonViTinh.Location = new Point(20, 75);
            lblDonViTinh.Name = "lblDonViTinh";
            lblDonViTinh.Text = "Đơn vị tính (*):";
            //
            // txtDonViTinh
            //
            txtDonViTinh.Location = new Point(150, 72);
            txtDonViTinh.MaxLength = 20;
            txtDonViTinh.Name = "txtDonViTinh";
            txtDonViTinh.Size = new Size(230, 30);
            txtDonViTinh.TabIndex = 1;
            //
            // lblDonGia
            //
            lblDonGia.AutoSize = true;
            lblDonGia.Location = new Point(20, 115);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Text = "Đơn giá:";
            //
            // numDonGia
            //
            numDonGia.Increment = new decimal(new int[] { 5000, 0, 0, 0 });
            numDonGia.Location = new Point(150, 112);
            numDonGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numDonGia.Name = "numDonGia";
            numDonGia.Size = new Size(230, 30);
            numDonGia.TabIndex = 2;
            numDonGia.ThousandsSeparator = true;
            //
            // chkKinhDoanh
            //
            chkKinhDoanh.AutoSize = true;
            chkKinhDoanh.Checked = true;
            chkKinhDoanh.CheckState = CheckState.Checked;
            chkKinhDoanh.Location = new Point(420, 34);
            chkKinhDoanh.Name = "chkKinhDoanh";
            chkKinhDoanh.TabIndex = 3;
            chkKinhDoanh.Text = "Đang kinh doanh";
            chkKinhDoanh.UseVisualStyleBackColor = true;
            //
            // btnThem
            //
            btnThem.Location = new Point(740, 32);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 40);
            btnThem.TabIndex = 4;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(860, 32);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(110, 40);
            btnSua.TabIndex = 5;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(740, 82);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(110, 40);
            btnXoa.TabIndex = 6;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.Location = new Point(860, 82);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 40);
            btnLamMoi.TabIndex = 7;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // pnlTimKiem
            //
            pnlTimKiem.Controls.Add(lblTim);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(chkChiDangKD);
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
            txtTimKiem.PlaceholderText = "Tên dịch vụ, đơn vị tính...";
            txtTimKiem.Size = new Size(250, 30);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            //
            // chkChiDangKD
            //
            chkChiDangKD.AutoSize = true;
            chkChiDangKD.Location = new Point(325, 16);
            chkChiDangKD.Name = "chkChiDangKD";
            chkChiDangKD.TabIndex = 1;
            chkChiDangKD.Text = "Chỉ dịch vụ đang kinh doanh";
            chkChiDangKD.UseVisualStyleBackColor = true;
            //
            // btnTim
            //
            btnTim.Location = new Point(580, 12);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 34);
            btnTim.TabIndex = 2;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Location = new Point(680, 12);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(120, 34);
            btnXuatExcel.TabIndex = 3;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            //
            // dgvDichVu
            //
            dgvDichVu.Dock = DockStyle.Fill;
            dgvDichVu.Location = new Point(0, 221);
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.Size = new Size(1100, 379);
            dgvDichVu.TabIndex = 2;
            dgvDichVu.CellClick += dgvDichVu_CellClick;
            //
            // FormDichVu
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvDichVu);
            Controls.Add(pnlTimKiem);
            Controls.Add(grpThongTin);
            Font = new Font("Segoe UI", 10F);
            Name = "FormDichVu";
            Text = "Quản lý dịch vụ";
            Load += FormDichVu_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numDonGia).EndInit();
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblTenDV;
        private TextBox txtTenDV;
        private Label lblDonViTinh;
        private TextBox txtDonViTinh;
        private Label lblDonGia;
        private NumericUpDown numDonGia;
        private CheckBox chkKinhDoanh;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Panel pnlTimKiem;
        private Label lblTim;
        private TextBox txtTimKiem;
        private CheckBox chkChiDangKD;
        private Button btnTim;
        private Button btnXuatExcel;
        private DataGridView dgvDichVu;
    }
}
