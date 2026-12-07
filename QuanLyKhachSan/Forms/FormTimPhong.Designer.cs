namespace QuanLyKhachSan.Forms
{
    partial class FormTimPhong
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
            grpDieuKien = new GroupBox();
            lblTuNgay = new Label();
            dtpTuNgay = new DateTimePicker();
            lblDenNgay = new Label();
            dtpDenNgay = new DateTimePicker();
            lblLoai = new Label();
            cboLoaiPhong = new ComboBox();
            lblSoNguoi = new Label();
            numSoNguoi = new NumericUpDown();
            lblGia = new Label();
            numGiaToiDa = new NumericUpDown();
            btnTim = new Button();
            lblKetQua = new Label();
            dgvKetQua = new DataGridView();
            grpDieuKien.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNguoi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numGiaToiDa).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).BeginInit();
            SuspendLayout();
            //
            // grpDieuKien
            //
            grpDieuKien.BackColor = Color.White;
            grpDieuKien.Controls.Add(lblTuNgay);
            grpDieuKien.Controls.Add(dtpTuNgay);
            grpDieuKien.Controls.Add(lblDenNgay);
            grpDieuKien.Controls.Add(dtpDenNgay);
            grpDieuKien.Controls.Add(lblLoai);
            grpDieuKien.Controls.Add(cboLoaiPhong);
            grpDieuKien.Controls.Add(lblSoNguoi);
            grpDieuKien.Controls.Add(numSoNguoi);
            grpDieuKien.Controls.Add(lblGia);
            grpDieuKien.Controls.Add(numGiaToiDa);
            grpDieuKien.Controls.Add(btnTim);
            grpDieuKien.Controls.Add(lblKetQua);
            grpDieuKien.Dock = DockStyle.Top;
            grpDieuKien.Location = new Point(0, 0);
            grpDieuKien.Name = "grpDieuKien";
            grpDieuKien.Size = new Size(1100, 130);
            grpDieuKien.TabIndex = 0;
            grpDieuKien.TabStop = false;
            grpDieuKien.Text = "Điều kiện tìm phòng trống";
            //
            // lblTuNgay
            //
            lblTuNgay.AutoSize = true;
            lblTuNgay.Location = new Point(20, 37);
            lblTuNgay.Name = "lblTuNgay";
            lblTuNgay.Text = "Ngày nhận:";
            //
            // dtpTuNgay
            //
            dtpTuNgay.CustomFormat = "dd/MM/yyyy";
            dtpTuNgay.Format = DateTimePickerFormat.Custom;
            dtpTuNgay.Location = new Point(120, 33);
            dtpTuNgay.Name = "dtpTuNgay";
            dtpTuNgay.Size = new Size(150, 30);
            dtpTuNgay.TabIndex = 0;
            //
            // lblDenNgay
            //
            lblDenNgay.AutoSize = true;
            lblDenNgay.Location = new Point(290, 37);
            lblDenNgay.Name = "lblDenNgay";
            lblDenNgay.Text = "Ngày trả:";
            //
            // dtpDenNgay
            //
            dtpDenNgay.CustomFormat = "dd/MM/yyyy";
            dtpDenNgay.Format = DateTimePickerFormat.Custom;
            dtpDenNgay.Location = new Point(375, 33);
            dtpDenNgay.Name = "dtpDenNgay";
            dtpDenNgay.Size = new Size(150, 30);
            dtpDenNgay.TabIndex = 1;
            //
            // lblLoai
            //
            lblLoai.AutoSize = true;
            lblLoai.Location = new Point(550, 37);
            lblLoai.Name = "lblLoai";
            lblLoai.Text = "Loại phòng:";
            //
            // cboLoaiPhong
            //
            cboLoaiPhong.DropDownStyle = ComboBoxStyle.DropDownList;
            cboLoaiPhong.Location = new Point(650, 33);
            cboLoaiPhong.Name = "cboLoaiPhong";
            cboLoaiPhong.Size = new Size(200, 31);
            cboLoaiPhong.TabIndex = 2;
            //
            // lblSoNguoi
            //
            lblSoNguoi.AutoSize = true;
            lblSoNguoi.Location = new Point(20, 82);
            lblSoNguoi.Name = "lblSoNguoi";
            lblSoNguoi.Text = "Số người:";
            //
            // numSoNguoi
            //
            numSoNguoi.Location = new Point(120, 78);
            numSoNguoi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numSoNguoi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoNguoi.Name = "numSoNguoi";
            numSoNguoi.Size = new Size(150, 30);
            numSoNguoi.TabIndex = 3;
            numSoNguoi.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblGia
            //
            lblGia.AutoSize = true;
            lblGia.Location = new Point(290, 82);
            lblGia.Name = "lblGia";
            lblGia.Text = "Giá tối đa:";
            //
            // numGiaToiDa
            //
            numGiaToiDa.Increment = new decimal(new int[] { 100000, 0, 0, 0 });
            numGiaToiDa.Location = new Point(375, 78);
            numGiaToiDa.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            numGiaToiDa.Name = "numGiaToiDa";
            numGiaToiDa.Size = new Size(150, 30);
            numGiaToiDa.TabIndex = 4;
            numGiaToiDa.ThousandsSeparator = true;
            //
            // btnTim
            //
            btnTim.BackColor = Color.FromArgb(37, 99, 235);
            btnTim.FlatStyle = FlatStyle.Flat;
            btnTim.ForeColor = Color.White;
            btnTim.Location = new Point(650, 75);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(200, 38);
            btnTim.TabIndex = 5;
            btnTim.Text = "Tìm phòng trống";
            btnTim.UseVisualStyleBackColor = false;
            btnTim.Click += btnTim_Click;
            //
            // lblKetQua
            //
            lblKetQua.ForeColor = Color.FromArgb(37, 99, 235);
            lblKetQua.Location = new Point(870, 37);
            lblKetQua.Name = "lblKetQua";
            lblKetQua.Size = new Size(220, 75);
            lblKetQua.Text = "Giá tối đa = 0 nghĩa là không giới hạn.";
            //
            // dgvKetQua
            //
            dgvKetQua.Dock = DockStyle.Fill;
            dgvKetQua.Location = new Point(0, 130);
            dgvKetQua.Name = "dgvKetQua";
            dgvKetQua.Size = new Size(1100, 470);
            dgvKetQua.TabIndex = 1;
            //
            // FormTimPhong
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvKetQua);
            Controls.Add(grpDieuKien);
            Font = new Font("Segoe UI", 10F);
            Name = "FormTimPhong";
            Text = "Tìm phòng trống";
            Load += FormTimPhong_Load;
            grpDieuKien.ResumeLayout(false);
            grpDieuKien.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoNguoi).EndInit();
            ((System.ComponentModel.ISupportInitialize)numGiaToiDa).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvKetQua).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDieuKien;
        private Label lblTuNgay;
        private DateTimePicker dtpTuNgay;
        private Label lblDenNgay;
        private DateTimePicker dtpDenNgay;
        private Label lblLoai;
        private ComboBox cboLoaiPhong;
        private Label lblSoNguoi;
        private NumericUpDown numSoNguoi;
        private Label lblGia;
        private NumericUpDown numGiaToiDa;
        private Button btnTim;
        private Label lblKetQua;
        private DataGridView dgvKetQua;
    }
}
