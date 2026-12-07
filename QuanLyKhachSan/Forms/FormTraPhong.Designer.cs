namespace QuanLyKhachSan.Forms
{
    partial class FormTraPhong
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
            grpDangO = new GroupBox();
            dgvDangO = new DataGridView();
            pnlPhai = new Panel();
            dgvChiTiet = new DataGridView();
            grpThanhToan = new GroupBox();
            lblGiamGia = new Label();
            numGiamGia = new NumericUpDown();
            lblPhuongThuc = new Label();
            cboPhuongThuc = new ComboBox();
            btnThanhToan = new Button();
            btnInHoaDon = new Button();
            lblTienPhong = new Label();
            lblTienDichVu = new Label();
            lblGiam = new Label();
            lblTongTien = new Label();
            lblTienCoc = new Label();
            lblConPhaiTra = new Label();
            lblThongTin = new Label();
            grpDangO.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDangO).BeginInit();
            pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).BeginInit();
            grpThanhToan.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numGiamGia).BeginInit();
            SuspendLayout();
            //
            // grpDangO
            //
            grpDangO.BackColor = Color.White;
            grpDangO.Controls.Add(dgvDangO);
            grpDangO.Dock = DockStyle.Left;
            grpDangO.Location = new Point(0, 0);
            grpDangO.Name = "grpDangO";
            grpDangO.Size = new Size(470, 600);
            grpDangO.TabIndex = 0;
            grpDangO.TabStop = false;
            grpDangO.Text = "Khách đang ở";
            //
            // dgvDangO
            //
            dgvDangO.Dock = DockStyle.Fill;
            dgvDangO.Location = new Point(3, 26);
            dgvDangO.Name = "dgvDangO";
            dgvDangO.Size = new Size(464, 571);
            dgvDangO.TabIndex = 0;
            dgvDangO.CellClick += dgvDangO_CellClick;
            //
            // pnlPhai
            //
            pnlPhai.Controls.Add(dgvChiTiet);
            pnlPhai.Controls.Add(grpThanhToan);
            pnlPhai.Controls.Add(lblThongTin);
            pnlPhai.Dock = DockStyle.Fill;
            pnlPhai.Location = new Point(470, 0);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(10, 0, 0, 0);
            pnlPhai.Size = new Size(630, 600);
            pnlPhai.TabIndex = 1;
            //
            // dgvChiTiet
            //
            dgvChiTiet.Dock = DockStyle.Fill;
            dgvChiTiet.Location = new Point(10, 80);
            dgvChiTiet.Name = "dgvChiTiet";
            dgvChiTiet.Size = new Size(620, 315);
            dgvChiTiet.TabIndex = 1;
            //
            // grpThanhToan
            //
            grpThanhToan.BackColor = Color.White;
            grpThanhToan.Controls.Add(lblGiamGia);
            grpThanhToan.Controls.Add(numGiamGia);
            grpThanhToan.Controls.Add(lblPhuongThuc);
            grpThanhToan.Controls.Add(cboPhuongThuc);
            grpThanhToan.Controls.Add(btnThanhToan);
            grpThanhToan.Controls.Add(btnInHoaDon);
            grpThanhToan.Controls.Add(lblTienPhong);
            grpThanhToan.Controls.Add(lblTienDichVu);
            grpThanhToan.Controls.Add(lblGiam);
            grpThanhToan.Controls.Add(lblTongTien);
            grpThanhToan.Controls.Add(lblTienCoc);
            grpThanhToan.Controls.Add(lblConPhaiTra);
            grpThanhToan.Dock = DockStyle.Bottom;
            grpThanhToan.Location = new Point(10, 395);
            grpThanhToan.Name = "grpThanhToan";
            grpThanhToan.Size = new Size(620, 205);
            grpThanhToan.TabIndex = 2;
            grpThanhToan.TabStop = false;
            grpThanhToan.Text = "Thanh toán";
            //
            // lblGiamGia
            //
            lblGiamGia.AutoSize = true;
            lblGiamGia.Location = new Point(15, 35);
            lblGiamGia.Name = "lblGiamGia";
            lblGiamGia.Text = "Giảm giá:";
            //
            // numGiamGia
            //
            numGiamGia.Increment = new decimal(new int[] { 10000, 0, 0, 0 });
            numGiamGia.Location = new Point(120, 31);
            numGiamGia.Maximum = new decimal(new int[] { 1000000000, 0, 0, 0 });
            numGiamGia.Name = "numGiamGia";
            numGiamGia.Size = new Size(180, 30);
            numGiamGia.TabIndex = 0;
            numGiamGia.ThousandsSeparator = true;
            numGiamGia.ValueChanged += numGiamGia_ValueChanged;
            //
            // lblPhuongThuc
            //
            lblPhuongThuc.AutoSize = true;
            lblPhuongThuc.Location = new Point(15, 77);
            lblPhuongThuc.Name = "lblPhuongThuc";
            lblPhuongThuc.Text = "Hình thức:";
            //
            // cboPhuongThuc
            //
            cboPhuongThuc.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPhuongThuc.Location = new Point(120, 73);
            cboPhuongThuc.Name = "cboPhuongThuc";
            cboPhuongThuc.Size = new Size(180, 31);
            cboPhuongThuc.TabIndex = 1;
            //
            // btnThanhToan
            //
            btnThanhToan.BackColor = Color.FromArgb(34, 197, 94);
            btnThanhToan.FlatStyle = FlatStyle.Flat;
            btnThanhToan.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnThanhToan.ForeColor = Color.White;
            btnThanhToan.Location = new Point(15, 125);
            btnThanhToan.Name = "btnThanhToan";
            btnThanhToan.Size = new Size(140, 60);
            btnThanhToan.TabIndex = 2;
            btnThanhToan.Text = "Thanh toán && trả phòng";
            btnThanhToan.UseVisualStyleBackColor = false;
            btnThanhToan.Click += btnThanhToan_Click;
            //
            // btnInHoaDon
            //
            btnInHoaDon.Enabled = false;
            btnInHoaDon.Location = new Point(165, 125);
            btnInHoaDon.Name = "btnInHoaDon";
            btnInHoaDon.Size = new Size(135, 60);
            btnInHoaDon.TabIndex = 3;
            btnInHoaDon.Text = "In hóa đơn";
            btnInHoaDon.UseVisualStyleBackColor = true;
            btnInHoaDon.Click += btnInHoaDon_Click;
            //
            // lblTienPhong
            //
            lblTienPhong.Location = new Point(330, 28);
            lblTienPhong.Name = "lblTienPhong";
            lblTienPhong.Size = new Size(275, 25);
            lblTienPhong.Text = "Tiền phòng: 0";
            lblTienPhong.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblTienDichVu
            //
            lblTienDichVu.Location = new Point(330, 54);
            lblTienDichVu.Name = "lblTienDichVu";
            lblTienDichVu.Size = new Size(275, 25);
            lblTienDichVu.Text = "Tiền dịch vụ: 0";
            lblTienDichVu.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblGiam
            //
            lblGiam.Location = new Point(330, 80);
            lblGiam.Name = "lblGiam";
            lblGiam.Size = new Size(275, 25);
            lblGiam.Text = "Giảm giá: 0";
            lblGiam.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblTongTien
            //
            lblTongTien.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongTien.Location = new Point(330, 106);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(275, 25);
            lblTongTien.Text = "Tổng tiền: 0";
            lblTongTien.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblTienCoc
            //
            lblTienCoc.Location = new Point(330, 132);
            lblTienCoc.Name = "lblTienCoc";
            lblTienCoc.Size = new Size(275, 25);
            lblTienCoc.Text = "Đã cọc: 0";
            lblTienCoc.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblConPhaiTra
            //
            lblConPhaiTra.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblConPhaiTra.ForeColor = Color.FromArgb(220, 38, 38);
            lblConPhaiTra.Location = new Point(300, 160);
            lblConPhaiTra.Name = "lblConPhaiTra";
            lblConPhaiTra.Size = new Size(305, 32);
            lblConPhaiTra.Text = "Còn phải trả: 0 đ";
            lblConPhaiTra.TextAlign = ContentAlignment.MiddleRight;
            //
            // lblThongTin
            //
            lblThongTin.BackColor = Color.White;
            lblThongTin.Dock = DockStyle.Top;
            lblThongTin.Location = new Point(10, 0);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Padding = new Padding(10, 5, 0, 0);
            lblThongTin.Size = new Size(620, 80);
            lblThongTin.Text = "Chọn khách ở bảng bên trái để xem hóa đơn tạm tính.";
            //
            // FormTraPhong
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(pnlPhai);
            Controls.Add(grpDangO);
            Font = new Font("Segoe UI", 10F);
            Name = "FormTraPhong";
            Text = "Trả phòng - Thanh toán";
            Load += FormTraPhong_Load;
            grpDangO.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDangO).EndInit();
            pnlPhai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvChiTiet).EndInit();
            grpThanhToan.ResumeLayout(false);
            grpThanhToan.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numGiamGia).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpDangO;
        private DataGridView dgvDangO;
        private Panel pnlPhai;
        private DataGridView dgvChiTiet;
        private GroupBox grpThanhToan;
        private Label lblGiamGia;
        private NumericUpDown numGiamGia;
        private Label lblPhuongThuc;
        private ComboBox cboPhuongThuc;
        private Button btnThanhToan;
        private Button btnInHoaDon;
        private Label lblTienPhong;
        private Label lblTienDichVu;
        private Label lblGiam;
        private Label lblTongTien;
        private Label lblTienCoc;
        private Label lblConPhaiTra;
        private Label lblThongTin;
    }
}
