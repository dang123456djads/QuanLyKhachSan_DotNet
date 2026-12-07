namespace QuanLyKhachSan.Forms
{
    partial class FormPhong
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
            lblSoPhong = new Label();
            txtSoPhong = new TextBox();
            lblTang = new Label();
            numTang = new NumericUpDown();
            lblLoaiPhong = new Label();
            cboLoaiPhong = new ComboBox();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            btnThem = new Button();
            btnSua = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            pnlTimKiem = new Panel();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            cboLocLoai = new ComboBox();
            cboLocTrangThai = new ComboBox();
            cboSapXep = new ComboBox();
            btnTim = new Button();
            btnXuatExcel = new Button();
            pnlPhanTrang = new Panel();
            btnTruoc = new Button();
            lblTrang = new Label();
            btnSau = new Button();
            lblTongSo = new Label();
            dgvPhong = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTang).BeginInit();
            pnlTimKiem.SuspendLayout();
            pnlPhanTrang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).BeginInit();
            SuspendLayout();
            //
            // grpThongTin
            //
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblSoPhong);
            grpThongTin.Controls.Add(txtSoPhong);
            grpThongTin.Controls.Add(lblTang);
            grpThongTin.Controls.Add(numTang);
            grpThongTin.Controls.Add(lblLoaiPhong);
            grpThongTin.Controls.Add(cboLoaiPhong);
            grpThongTin.Controls.Add(lblTrangThai);
            grpThongTin.Controls.Add(cboTrangThai);
            grpThongTin.Controls.Add(lblGhiChu);
            grpThongTin.Controls.Add(txtGhiChu);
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
            grpThongTin.Text = "Thông tin phòng";
            //
            // lblSoPhong
            //
            lblSoPhong.AutoSize = true;
            lblSoPhong.Location = new Point(20, 35);
            lblSoPhong.Name = "lblSoPhong";
            lblSoPhong.Text = "Số phòng (*):";
            //
            // txtSoPhong
            //
            txtSoPhong.Location = new Point(135, 32);
            txtSoPhong.MaxLength = 10;
            txtSoPhong.Name = "txtSoPhong";
            txtSoPhong.Size = new Size(200, 30);
            txtSoPhong.TabIndex = 0;
            //
            // lblTang
            //
            lblTang.AutoSize = true;
            lblTang.Location = new Point(20, 75);
            lblTang.Name = "lblTang";
            lblTang.Text = "Tầng:";
            //
            // numTang
            //
            numTang.Location = new Point(135, 72);
            numTang.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numTang.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numTang.Name = "numTang";
            numTang.Size = new Size(200, 30);
            numTang.TabIndex = 1;
            numTang.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblLoaiPhong
            //
            lblLoaiPhong.AutoSize = true;
            lblLoaiPhong.Location = new Point(20, 115);
            lblLoaiPhong.Name = "lblLoaiPhong";
            lblLoaiPhong.Text = "Loại phòng (*):";
            //
            // cboLoaiPhong
            //
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.Location = new Point(135, 112);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(200, 31);
            cboLoaiPhong.TabIndex = 2;
            //
            // lblTrangThai
            //
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(370, 35);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Text = "Trạng thái:";
            //
            // cboTrangThai
            //
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Location = new Point(470, 32);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(220, 31);
            cboTrangThai.TabIndex = 3;
            //
            // lblGhiChu
            //
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(370, 75);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Text = "Ghi chú:";
            //
            // txtGhiChu
            //
            txtGhiChu.Location = new Point(470, 72);
            txtGhiChu.MaxLength = 255;
            txtGhiChu.Multiline = true;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(220, 71);
            txtGhiChu.TabIndex = 4;
            //
            // btnThem
            //
            btnThem.Location = new Point(740, 32);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 40);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm";
            btnThem.UseVisualStyleBackColor = true;
            btnThem.Click += btnThem_Click;
            //
            // btnSua
            //
            btnSua.Location = new Point(860, 32);
            btnSua.Name = "btnSua";
            btnSua.Size = new Size(110, 40);
            btnSua.TabIndex = 6;
            btnSua.Text = "Sửa";
            btnSua.UseVisualStyleBackColor = true;
            btnSua.Click += btnSua_Click;
            //
            // btnXoa
            //
            btnXoa.Location = new Point(740, 82);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(110, 40);
            btnXoa.TabIndex = 7;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = true;
            btnXoa.Click += btnXoa_Click;
            //
            // btnLamMoi
            //
            btnLamMoi.Location = new Point(860, 82);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 40);
            btnLamMoi.TabIndex = 8;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            //
            // pnlTimKiem
            //
            pnlTimKiem.Controls.Add(lblTim);
            pnlTimKiem.Controls.Add(txtTimKiem);
            pnlTimKiem.Controls.Add(cboLocLoai);
            pnlTimKiem.Controls.Add(cboLocTrangThai);
            pnlTimKiem.Controls.Add(cboSapXep);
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
            txtTimKiem.PlaceholderText = "Số phòng, loại, ghi chú...";
            txtTimKiem.Size = new Size(190, 30);
            txtTimKiem.TabIndex = 0;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            //
            // cboLocLoai
            //
            cboLocLoai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocLoai.Location = new Point(260, 14);
            cboLocLoai.Name = "cboLocLoai";
            cboLocLoai.Size = new Size(170, 31);
            cboLocLoai.TabIndex = 1;
            //
            // cboLocTrangThai
            //
            cboLocTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLocTrangThai.Location = new Point(440, 14);
            cboLocTrangThai.Name = "cboLocTrangThai";
            cboLocTrangThai.Size = new Size(190, 31);
            cboLocTrangThai.TabIndex = 2;
            //
            // cboSapXep
            //
            cboSapXep.DropDownStyle = ComboBoxStyle.DropDownList;
            cboSapXep.Location = new Point(640, 14);
            cboSapXep.Name = "cboSapXep";
            cboSapXep.Size = new Size(180, 31);
            cboSapXep.TabIndex = 3;
            //
            // btnTim
            //
            btnTim.Location = new Point(830, 12);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(90, 34);
            btnTim.TabIndex = 4;
            btnTim.Text = "Tìm";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Location = new Point(930, 12);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(120, 34);
            btnXuatExcel.TabIndex = 5;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            //
            // pnlPhanTrang
            //
            pnlPhanTrang.Controls.Add(btnTruoc);
            pnlPhanTrang.Controls.Add(lblTrang);
            pnlPhanTrang.Controls.Add(btnSau);
            pnlPhanTrang.Controls.Add(lblTongSo);
            pnlPhanTrang.Dock = DockStyle.Bottom;
            pnlPhanTrang.Location = new Point(0, 555);
            pnlPhanTrang.Name = "pnlPhanTrang";
            pnlPhanTrang.Size = new Size(1100, 45);
            pnlPhanTrang.TabIndex = 3;
            //
            // btnTruoc
            //
            btnTruoc.Location = new Point(15, 6);
            btnTruoc.Name = "btnTruoc";
            btnTruoc.Size = new Size(100, 34);
            btnTruoc.TabIndex = 0;
            btnTruoc.Text = "< Trước";
            btnTruoc.UseVisualStyleBackColor = true;
            btnTruoc.Click += btnTruoc_Click;
            //
            // lblTrang
            //
            lblTrang.Location = new Point(120, 12);
            lblTrang.Name = "lblTrang";
            lblTrang.Size = new Size(120, 23);
            lblTrang.Text = "Trang 1/1";
            lblTrang.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnSau
            //
            btnSau.Location = new Point(245, 6);
            btnSau.Name = "btnSau";
            btnSau.Size = new Size(100, 34);
            btnSau.TabIndex = 1;
            btnSau.Text = "Sau >";
            btnSau.UseVisualStyleBackColor = true;
            btnSau.Click += btnSau_Click;
            //
            // lblTongSo
            //
            lblTongSo.AutoSize = true;
            lblTongSo.Location = new Point(370, 12);
            lblTongSo.Name = "lblTongSo";
            lblTongSo.Text = "Tổng: 0 phòng";
            //
            // dgvPhong
            //
            dgvPhong.Dock = DockStyle.Fill;
            dgvPhong.Location = new Point(0, 221);
            dgvPhong.Name = "dgvPhong";
            dgvPhong.Size = new Size(1100, 334);
            dgvPhong.TabIndex = 2;
            dgvPhong.CellClick += dgvPhong_CellClick;
            //
            // FormPhong
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvPhong);
            Controls.Add(pnlPhanTrang);
            Controls.Add(pnlTimKiem);
            Controls.Add(grpThongTin);
            Font = new Font("Segoe UI", 10F);
            Name = "FormPhong";
            Text = "Quản lý phòng";
            Load += FormPhong_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTang).EndInit();
            pnlTimKiem.ResumeLayout(false);
            pnlTimKiem.PerformLayout();
            pnlPhanTrang.ResumeLayout(false);
            pnlPhanTrang.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblSoPhong;
        private TextBox txtSoPhong;
        private Label lblTang;
        private NumericUpDown numTang;
        private Label lblLoaiPhong;
        private ComboBox cboLoaiPhong;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;
        private Button btnLamMoi;
        private Panel pnlTimKiem;
        private Label lblTim;
        private TextBox txtTimKiem;
        private ComboBox cboLocLoai;
        private ComboBox cboLocTrangThai;
        private ComboBox cboSapXep;
        private Button btnTim;
        private Button btnXuatExcel;
        private Panel pnlPhanTrang;
        private Button btnTruoc;
        private Label lblTrang;
        private Button btnSau;
        private Label lblTongSo;
        private DataGridView dgvPhong;
    }
}
