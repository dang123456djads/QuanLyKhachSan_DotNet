namespace QuanLyKhachSan.Forms
{
    partial class FormDatPhong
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
            lblKhach = new Label();
            cboKhachHang = new ComboBox();
            btnKhachMoi = new Button();
            lblNgayNhan = new Label();
            dtpNgayNhan = new DateTimePicker();
            lblNgayTra = new Label();
            dtpNgayTra = new DateTimePicker();
            lblLoai = new Label();
            cboLoaiPhong = new ComboBox();
            lblSoNguoi = new Label();
            numSoNguoi = new NumericUpDown();
            btnTimPhong = new Button();
            lblTienCoc = new Label();
            numTienCoc = new NumericUpDown();
            lblGhiChu = new Label();
            txtGhiChu = new TextBox();
            lblTamTinh = new Label();
            btnDatPhong = new Button();
            lblHuongDan = new Label();
            dgvPhongTrong = new DataGridView();
            grpThongTin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNguoi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTienCoc).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhongTrong).BeginInit();
            SuspendLayout();
            // 
            // grpThongTin
            // 
            grpThongTin.BackColor = Color.White;
            grpThongTin.Controls.Add(lblKhach);
            grpThongTin.Controls.Add(cboKhachHang);
            grpThongTin.Controls.Add(btnKhachMoi);
            grpThongTin.Controls.Add(lblNgayNhan);
            grpThongTin.Controls.Add(dtpNgayNhan);
            grpThongTin.Controls.Add(lblNgayTra);
            grpThongTin.Controls.Add(dtpNgayTra);
            grpThongTin.Controls.Add(lblLoai);
            grpThongTin.Controls.Add(cboLoaiPhong);
            grpThongTin.Controls.Add(lblSoNguoi);
            grpThongTin.Controls.Add(numSoNguoi);
            grpThongTin.Controls.Add(btnTimPhong);
            grpThongTin.Controls.Add(lblTienCoc);
            grpThongTin.Controls.Add(numTienCoc);
            grpThongTin.Controls.Add(lblGhiChu);
            grpThongTin.Controls.Add(txtGhiChu);
            grpThongTin.Controls.Add(lblTamTinh);
            grpThongTin.Controls.Add(btnDatPhong);
            grpThongTin.Dock = DockStyle.Top;
            grpThongTin.Location = new Point(0, 0);
            grpThongTin.Name = "grpThongTin";
            grpThongTin.Size = new Size(1100, 205);
            grpThongTin.TabIndex = 0;
            grpThongTin.TabStop = false;
            grpThongTin.Text = "Thông tin đặt phòng";
            // 
            // lblKhach
            // 
            lblKhach.AutoSize = true;
            lblKhach.Location = new Point(20, 37);
            lblKhach.Name = "lblKhach";
            lblKhach.Size = new Size(143, 28);
            lblKhach.TabIndex = 0;
            lblKhach.Text = "Khách hàng:";
            // 
            // cboKhachHang
            // 
            cboKhachHang.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cboKhachHang.AutoCompleteSource = AutoCompleteSource.ListItems;
            cboKhachHang.Location = new Point(140, 33);
            cboKhachHang.Name = "cboKhachHang";
            cboKhachHang.Size = new Size(340, 36);
            cboKhachHang.TabIndex = 0;
            // 
            // btnKhachMoi
            // 
            btnKhachMoi.Location = new Point(490, 31);
            btnKhachMoi.Name = "btnKhachMoi";
            btnKhachMoi.Size = new Size(140, 34);
            btnKhachMoi.TabIndex = 1;
            btnKhachMoi.Text = "+ Khách mới";
            btnKhachMoi.UseVisualStyleBackColor = true;
            btnKhachMoi.Click += btnKhachMoi_Click;
            // 
            // lblNgayNhan
            // 
            lblNgayNhan.AutoSize = true;
            lblNgayNhan.Location = new Point(20, 78);
            lblNgayNhan.Name = "lblNgayNhan";
            lblNgayNhan.Size = new Size(111, 28);
            lblNgayNhan.TabIndex = 2;
            lblNgayNhan.Text = "Ngày nhận:";
            // 
            // dtpNgayNhan
            // 
            dtpNgayNhan.CustomFormat = "dd/MM/yyyy";
            dtpNgayNhan.Format = DateTimePickerFormat.Custom;
            dtpNgayNhan.Location = new Point(140, 74);
            dtpNgayNhan.Name = "dtpNgayNhan";
            dtpNgayNhan.Size = new Size(150, 34);
            dtpNgayNhan.TabIndex = 2;
            dtpNgayNhan.ValueChanged += dtpNgay_ValueChanged;
            // 
            // lblNgayTra
            // 
            lblNgayTra.AutoSize = true;
            lblNgayTra.Location = new Point(305, 78);
            lblNgayTra.Name = "lblNgayTra";
            lblNgayTra.Size = new Size(92, 28);
            lblNgayTra.TabIndex = 3;
            lblNgayTra.Text = "Ngày trả:";
            // 
            // dtpNgayTra
            // 
            dtpNgayTra.CustomFormat = "dd/MM/yyyy";
            dtpNgayTra.Format = DateTimePickerFormat.Custom;
            dtpNgayTra.Location = new Point(390, 74);
            dtpNgayTra.Name = "dtpNgayTra";
            dtpNgayTra.Size = new Size(150, 34);
            dtpNgayTra.TabIndex = 3;
            dtpNgayTra.ValueChanged += dtpNgay_ValueChanged;
            // 
            // lblLoai
            // 
            lblLoai.AutoSize = true;
            lblLoai.Location = new Point(20, 119);
            lblLoai.Name = "lblLoai";
            lblLoai.Size = new Size(115, 28);
            lblLoai.TabIndex = 4;
            lblLoai.Text = "Loại phòng:";
            // 
            // cboLoaiPhong
            // 
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.Location = new Point(140, 115);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(200, 36);
            cboLoaiPhong.TabIndex = 4;
            // 
            // lblSoNguoi
            // 
            lblSoNguoi.AutoSize = true;
            lblSoNguoi.Location = new Point(355, 119);
            lblSoNguoi.Name = "lblSoNguoi";
            lblSoNguoi.Size = new Size(96, 28);
            lblSoNguoi.TabIndex = 5;
            lblSoNguoi.Text = "Số người:";
            // 
            // numSoNguoi
            // 
            numSoNguoi.Location = new Point(440, 115);
            numSoNguoi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numSoNguoi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoNguoi.Name = "numSoNguoi";
            numSoNguoi.Size = new Size(60, 34);
            numSoNguoi.TabIndex = 5;
            numSoNguoi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnTimPhong
            // 
            btnTimPhong.Location = new Point(510, 113);
            btnTimPhong.Name = "btnTimPhong";
            btnTimPhong.Size = new Size(160, 34);
            btnTimPhong.TabIndex = 6;
            btnTimPhong.Text = "Tìm phòng trống";
            btnTimPhong.UseVisualStyleBackColor = true;
            btnTimPhong.Click += btnTimPhong_Click;
            // 
            // lblTienCoc
            // 
            lblTienCoc.AutoSize = true;
            lblTienCoc.Location = new Point(20, 161);
            lblTienCoc.Name = "lblTienCoc";
            lblTienCoc.Size = new Size(87, 28);
            lblTienCoc.TabIndex = 7;
            lblTienCoc.Text = "Tiền cọc:";
            // 
            // numTienCoc
            // 
            numTienCoc.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            numTienCoc.Location = new Point(140, 157);
            numTienCoc.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numTienCoc.Name = "numTienCoc";
            numTienCoc.Size = new Size(200, 34);
            numTienCoc.TabIndex = 7;
            numTienCoc.ThousandsSeparator = true;
            // 
            // lblGhiChu
            // 
            lblGhiChu.AutoSize = true;
            lblGhiChu.Location = new Point(355, 161);
            lblGhiChu.Name = "lblGhiChu";
            lblGhiChu.Size = new Size(82, 28);
            lblGhiChu.TabIndex = 8;
            lblGhiChu.Text = "Ghi chú:";
            // 
            // txtGhiChu
            // 
            txtGhiChu.Location = new Point(440, 157);
            txtGhiChu.MaxLength = 200;
            txtGhiChu.Name = "txtGhiChu";
            txtGhiChu.Size = new Size(230, 34);
            txtGhiChu.TabIndex = 8;
            // 
            // lblTamTinh
            // 
            lblTamTinh.BackColor = Color.FromArgb(239, 246, 255);
            lblTamTinh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTamTinh.Location = new Point(700, 30);
            lblTamTinh.Name = "lblTamTinh";
            lblTamTinh.Padding = new Padding(8);
            lblTamTinh.Size = new Size(360, 110);
            lblTamTinh.TabIndex = 9;
            lblTamTinh.Text = "Chưa chọn phòng";
            // 
            // btnDatPhong
            // 
            btnDatPhong.BackColor = Color.FromArgb(37, 99, 235);
            btnDatPhong.FlatStyle = FlatStyle.Flat;
            btnDatPhong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDatPhong.ForeColor = Color.White;
            btnDatPhong.Location = new Point(700, 150);
            btnDatPhong.Name = "btnDatPhong";
            btnDatPhong.Size = new Size(360, 42);
            btnDatPhong.TabIndex = 9;
            btnDatPhong.Text = "Xác nhận đặt phòng";
            btnDatPhong.UseVisualStyleBackColor = false;
            btnDatPhong.Click += btnDatPhong_Click;
            // 
            // lblHuongDan
            // 
            lblHuongDan.Dock = DockStyle.Top;
            lblHuongDan.ForeColor = Color.FromArgb(75, 85, 99);
            lblHuongDan.Location = new Point(0, 205);
            lblHuongDan.Name = "lblHuongDan";
            lblHuongDan.Padding = new Padding(10, 0, 0, 0);
            lblHuongDan.Size = new Size(1100, 34);
            lblHuongDan.TabIndex = 2;
            lblHuongDan.Text = "Bấm \"Tìm phòng trống\" rồi đánh dấu cột \"Chọn\" cho các phòng muốn đặt (có thể chọn nhiều phòng).";
            lblHuongDan.TextAlign = ContentAlignment.MiddleLeft;
            lblHuongDan.Click += lblHuongDan_Click;
            // 
            // dgvPhongTrong
            // 
            dgvPhongTrong.ColumnHeadersHeight = 34;
            dgvPhongTrong.Dock = DockStyle.Fill;
            dgvPhongTrong.Location = new Point(0, 239);
            dgvPhongTrong.Name = "dgvPhongTrong";
            dgvPhongTrong.RowHeadersWidth = 62;
            dgvPhongTrong.Size = new Size(1100, 361);
            dgvPhongTrong.TabIndex = 1;
            dgvPhongTrong.CellValueChanged += dgvPhongTrong_CellValueChanged;
            dgvPhongTrong.CurrentCellDirtyStateChanged += dgvPhongTrong_CurrentCellDirtyStateChanged;
            // 
            // FormDatPhong
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvPhongTrong);
            Controls.Add(lblHuongDan);
            Controls.Add(grpThongTin);
            Font = new Font("Segoe UI", 10F);
            Name = "FormDatPhong";
            Text = "Đặt phòng";
            Load += FormDatPhong_Load;
            grpThongTin.ResumeLayout(false);
            grpThongTin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNguoi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTienCoc).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPhongTrong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpThongTin;
        private Label lblKhach;
        private ComboBox cboKhachHang;
        private Button btnKhachMoi;
        private Label lblNgayNhan;
        private DateTimePicker dtpNgayNhan;
        private Label lblNgayTra;
        private DateTimePicker dtpNgayTra;
        private Label lblLoai;
        private ComboBox cboLoaiPhong;
        private Label lblSoNguoi;
        private NumericUpDown numSoNguoi;
        private Button btnTimPhong;
        private Label lblTienCoc;
        private NumericUpDown numTienCoc;
        private Label lblGhiChu;
        private TextBox txtGhiChu;
        private Label lblTamTinh;
        private Button btnDatPhong;
        private Label lblHuongDan;
        private DataGridView dgvPhongTrong;
    }
}
