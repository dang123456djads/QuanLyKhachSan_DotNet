namespace QuanLyKhachSan.Forms
{
    partial class FormGoiDichVu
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
            grpPhong = new GroupBox();
            dgvPhongDangO = new DataGridView();
            pnlPhai = new Panel();
            dgvDaDung = new DataGridView();
            pnlTong = new Panel();
            btnXoaDV = new Button();
            lblTongDV = new Label();
            grpThem = new GroupBox();
            lblPhongChon = new Label();
            lblDichVu = new Label();
            cboDichVu = new ComboBox();
            lblSoLuong = new Label();
            numSoLuong = new NumericUpDown();
            btnThemDV = new Button();
            lblDonGia = new Label();
            grpPhong.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPhongDangO).BeginInit();
            pnlPhai.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDaDung).BeginInit();
            pnlTong.SuspendLayout();
            grpThem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).BeginInit();
            SuspendLayout();
            //
            // grpPhong
            //
            grpPhong.BackColor = Color.White;
            grpPhong.Controls.Add(dgvPhongDangO);
            grpPhong.Dock = DockStyle.Left;
            grpPhong.Location = new Point(0, 0);
            grpPhong.Name = "grpPhong";
            grpPhong.Size = new Size(480, 600);
            grpPhong.TabIndex = 0;
            grpPhong.TabStop = false;
            grpPhong.Text = "Phòng đang có khách";
            //
            // dgvPhongDangO
            //
            dgvPhongDangO.Dock = DockStyle.Fill;
            dgvPhongDangO.Location = new Point(3, 26);
            dgvPhongDangO.Name = "dgvPhongDangO";
            dgvPhongDangO.Size = new Size(474, 571);
            dgvPhongDangO.TabIndex = 0;
            dgvPhongDangO.CellClick += dgvPhongDangO_CellClick;
            //
            // pnlPhai
            //
            pnlPhai.Controls.Add(dgvDaDung);
            pnlPhai.Controls.Add(pnlTong);
            pnlPhai.Controls.Add(grpThem);
            pnlPhai.Dock = DockStyle.Fill;
            pnlPhai.Location = new Point(480, 0);
            pnlPhai.Name = "pnlPhai";
            pnlPhai.Padding = new Padding(10, 0, 0, 0);
            pnlPhai.Size = new Size(620, 600);
            pnlPhai.TabIndex = 1;
            //
            // dgvDaDung
            //
            dgvDaDung.Dock = DockStyle.Fill;
            dgvDaDung.Location = new Point(10, 140);
            dgvDaDung.Name = "dgvDaDung";
            dgvDaDung.Size = new Size(610, 405);
            dgvDaDung.TabIndex = 1;
            //
            // pnlTong
            //
            pnlTong.BackColor = Color.White;
            pnlTong.Controls.Add(btnXoaDV);
            pnlTong.Controls.Add(lblTongDV);
            pnlTong.Dock = DockStyle.Bottom;
            pnlTong.Location = new Point(10, 545);
            pnlTong.Name = "pnlTong";
            pnlTong.Size = new Size(610, 55);
            pnlTong.TabIndex = 2;
            //
            // btnXoaDV
            //
            btnXoaDV.Location = new Point(10, 9);
            btnXoaDV.Name = "btnXoaDV";
            btnXoaDV.Size = new Size(180, 38);
            btnXoaDV.TabIndex = 0;
            btnXoaDV.Text = "Xóa dòng đã chọn";
            btnXoaDV.UseVisualStyleBackColor = true;
            btnXoaDV.Click += btnXoaDV_Click;
            //
            // lblTongDV
            //
            lblTongDV.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongDV.ForeColor = Color.FromArgb(37, 99, 235);
            lblTongDV.Location = new Point(210, 15);
            lblTongDV.Name = "lblTongDV";
            lblTongDV.Size = new Size(390, 28);
            lblTongDV.Text = "Tổng dịch vụ: 0 đ";
            lblTongDV.TextAlign = ContentAlignment.MiddleRight;
            //
            // grpThem
            //
            grpThem.BackColor = Color.White;
            grpThem.Controls.Add(lblPhongChon);
            grpThem.Controls.Add(lblDichVu);
            grpThem.Controls.Add(cboDichVu);
            grpThem.Controls.Add(lblSoLuong);
            grpThem.Controls.Add(numSoLuong);
            grpThem.Controls.Add(btnThemDV);
            grpThem.Controls.Add(lblDonGia);
            grpThem.Dock = DockStyle.Top;
            grpThem.Location = new Point(10, 0);
            grpThem.Name = "grpThem";
            grpThem.Size = new Size(610, 140);
            grpThem.TabIndex = 0;
            grpThem.TabStop = false;
            grpThem.Text = "Ghi dịch vụ cho phòng";
            //
            // lblPhongChon
            //
            lblPhongChon.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblPhongChon.ForeColor = Color.FromArgb(220, 38, 38);
            lblPhongChon.Location = new Point(15, 28);
            lblPhongChon.Name = "lblPhongChon";
            lblPhongChon.Size = new Size(580, 28);
            lblPhongChon.Text = "Chọn 1 phòng ở bảng bên trái";
            //
            // lblDichVu
            //
            lblDichVu.AutoSize = true;
            lblDichVu.Location = new Point(15, 70);
            lblDichVu.Name = "lblDichVu";
            lblDichVu.Text = "Dịch vụ:";
            //
            // cboDichVu
            //
            cboDichVu.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDichVu.Location = new Point(90, 66);
            cboDichVu.Name = "cboDichVu";
            cboDichVu.Size = new Size(230, 31);
            cboDichVu.TabIndex = 0;
            cboDichVu.SelectedIndexChanged += cboDichVu_SelectedIndexChanged;
            //
            // lblSoLuong
            //
            lblSoLuong.AutoSize = true;
            lblSoLuong.Location = new Point(335, 70);
            lblSoLuong.Name = "lblSoLuong";
            lblSoLuong.Text = "SL:";
            //
            // numSoLuong
            //
            numSoLuong.Location = new Point(370, 66);
            numSoLuong.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSoLuong.Name = "numSoLuong";
            numSoLuong.Size = new Size(70, 30);
            numSoLuong.TabIndex = 1;
            numSoLuong.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnThemDV
            //
            btnThemDV.BackColor = Color.FromArgb(37, 99, 235);
            btnThemDV.FlatStyle = FlatStyle.Flat;
            btnThemDV.ForeColor = Color.White;
            btnThemDV.Location = new Point(455, 63);
            btnThemDV.Name = "btnThemDV";
            btnThemDV.Size = new Size(140, 36);
            btnThemDV.TabIndex = 2;
            btnThemDV.Text = "Thêm dịch vụ";
            btnThemDV.UseVisualStyleBackColor = false;
            btnThemDV.Click += btnThemDV_Click;
            //
            // lblDonGia
            //
            lblDonGia.AutoSize = true;
            lblDonGia.ForeColor = Color.Gray;
            lblDonGia.Location = new Point(90, 105);
            lblDonGia.Name = "lblDonGia";
            lblDonGia.Text = "Đơn giá: -";
            //
            // FormGoiDichVu
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(pnlPhai);
            Controls.Add(grpPhong);
            Font = new Font("Segoe UI", 10F);
            Name = "FormGoiDichVu";
            Text = "Gọi dịch vụ";
            Load += FormGoiDichVu_Load;
            grpPhong.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPhongDangO).EndInit();
            pnlPhai.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDaDung).EndInit();
            pnlTong.ResumeLayout(false);
            grpThem.ResumeLayout(false);
            grpThem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSoLuong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpPhong;
        private DataGridView dgvPhongDangO;
        private Panel pnlPhai;
        private DataGridView dgvDaDung;
        private Panel pnlTong;
        private Button btnXoaDV;
        private Label lblTongDV;
        private GroupBox grpThem;
        private Label lblPhongChon;
        private Label lblDichVu;
        private ComboBox cboDichVu;
        private Label lblSoLuong;
        private NumericUpDown numSoLuong;
        private Button btnThemDV;
        private Label lblDonGia;
    }
}
