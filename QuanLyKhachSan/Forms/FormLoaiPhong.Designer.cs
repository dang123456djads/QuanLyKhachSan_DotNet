namespace QuanLyKhachSan.Forms
{
    partial class FormLoaiPhong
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
            lblTenLoai = new Label();
            txtTenLoai = new TextBox();
            lblGia = new Label();
            numGia = new NumericUpDown();
            lblSoNguoi = new Label();
            numSoNguoi = new NumericUpDown();
            lblMoTa = new Label();
            txtMoTa = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            pnlTimKiem = new Panel();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            btnTim = new Button();
            btnXuatExcel = new Button();
            dgvLoaiPhong = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGia).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numSoNguoi).BeginInit();
            pnlTimKiem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).BeginInit();
            SuspendLayout();
            //
            // grpThongTin
            //
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblTenLoai);
            grpThongTin.Controls.Add(txtTenLoai);
            grpThongTin.Controls.Add(lblGia);
            grpThongTin.Controls.Add(numGia);
            grpThongTin.Controls.Add(lblSoNguoi);
            grpThongTin.Controls.Add(numSoNguoi);
            grpThongTin.Controls.Add(lblMoTa);
            grpThongTin.Controls.Add(txtMoTa);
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
            grpThongTin.Text = "Thông tin loại phòng";
            //
            // lblTenLoai
            //
            lblTenLoai.AutoSize = true;
            lblTenLoai.Location = new Point(20, 35);
            lblTenLoai.Name = "lblTenLoai";
            lblTenLoai.Text = "Tên loại (*):";
            //
            // txtTenLoai
            //
            txtTenLoai.Location = new Point(150, 32);
            txtTenLoai.MaxLength = 50;
            txtTenLoai.Name = "txtTenLoai";
            txtTenLoai.Size = new Size(200, 30);
            txtTenLoai.TabIndex = 0;
            //
            // lblGia
            //
            lblGia.AutoSize = true;
            lblGia.Location = new Point(20, 75);
            lblGia.Name = "lblGia";
            lblGia.Text = "Giá/đêm (*):";
            //
            // numGia
            //
            numGia.Increment = new decimal(new int[] { 50000, 0, 0, 0 });
            numGia.Location = new Point(150, 72);
            numGia.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numGia.Name = "numGia";
            numGia.Size = new Size(200, 30);
            numGia.TabIndex = 1;
            numGia.ThousandsSeparator = true;
            //
            // lblSoNguoi
            //
            lblSoNguoi.AutoSize = true;
            lblSoNguoi.Location = new Point(20, 115);
            lblSoNguoi.Name = "lblSoNguoi";
            lblSoNguoi.Text = "Số người tối đa:";
            //
            // numSoNguoi
            //
            numSoNguoi.Location = new Point(150, 112);
            numSoNguoi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numSoNguoi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoNguoi.Name = "numSoNguoi";
            numSoNguoi.Size = new Size(200, 30);
            numSoNguoi.TabIndex = 2;
            numSoNguoi.Value = new decimal(new int[] { 2, 0, 0, 0 });
            //
            // lblMoTa
            //
            lblMoTa.AutoSize = true;
            lblMoTa.Location = new Point(390, 35);
            lblMoTa.Name = "lblMoTa";
            lblMoTa.Text = "Mô tả:";
            //
            // txtMoTa
            //
            txtMoTa.Location = new Point(470, 32);
            txtMoTa.MaxLength = 255;
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.Size = new Size(230, 110);
            txtMoTa.TabIndex = 3;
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
            lblTim.Text = "Tìm kiếm:";
            //
            // txtTimKiem
            //
            txtTimKiem.Location = new Point(100, 14);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tên loại phòng...";
            txtTimKiem.Size = new Size(250, 30);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            //
            // btnTim
            //
            btnTim.Location = new Point(360, 12);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 34);
            btnTim.TabIndex = 1;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Location = new Point(460, 12);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(120, 34);
            btnXuatExcel.TabIndex = 2;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            //
            // dgvLoaiPhong
            //
            dgvLoaiPhong.Dock = DockStyle.Fill;
            dgvLoaiPhong.Location = new Point(0, 221);
            dgvLoaiPhong.Name = "dgvLoaiPhong";
            dgvLoaiPhong.Size = new Size(1100, 379);
            dgvLoaiPhong.TabIndex = 2;
            dgvLoaiPhong.CellClick += dgvLoaiPhong_CellClick;
            //
            // FormLoaiPhong
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvLoaiPhong);
            Controls.Add(pnlTimKiem);
            Controls.Add(grpThongTin);
            Font = new Font("Segoe UI", 10F);
            Name = "FormLoaiPhong";
            Text = "Quản lý loại phòng";
            Load += FormLoaiPhong_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGia).EndInit();
            ((System.ComponentModel.ISupportInitialize)numSoNguoi).EndInit();
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLoaiPhong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblTenLoai;
        private TextBox txtTenLoai;
        private Label lblGia;
        private NumericUpDown numGia;
        private Label lblSoNguoi;
        private NumericUpDown numSoNguoi;
        private Label lblMoTa;
        private TextBox txtMoTa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Panel pnlTimKiem;
        private Label lblTim;
        private TextBox txtTimKiem;
        private Button btnTim;
        private Button btnXuatExcel;
        private DataGridView dgvLoaiPhong;
    }
}
