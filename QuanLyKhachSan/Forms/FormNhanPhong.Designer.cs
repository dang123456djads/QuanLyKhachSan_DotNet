namespace QuanLyKhachSan.Forms
{
    partial class FormNhanPhong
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
            grpLoc = new GroupBox();
            lblTrangThai = new Label();
            cboTrangThai = new ComboBox();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            chkLocNgay = new CheckBox();
            dtpTu = new DateTimePicker();
            lblDen = new Label();
            dtpDen = new DateTimePicker();
            btnTim = new Button();
            pnlLenh = new Panel();
            btnNhanPhong = new Button();
            lblLyDo = new Label();
            txtLyDo = new TextBox();
            btnHuyPhieu = new Button();
            lblSoPhieu = new Label();
            dgvDatPhong = new DataGridView();
            grpLoc.SuspendLayout();
            pnlLenh.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatPhong).BeginInit();
            SuspendLayout();
            //
            // grpLoc
            //
            grpLoc.BackColor = Color.White;
            grpLoc.Controls.Add(lblTrangThai);
            grpLoc.Controls.Add(cboTrangThai);
            grpLoc.Controls.Add(lblTim);
            grpLoc.Controls.Add(txtTimKiem);
            grpLoc.Controls.Add(chkLocNgay);
            grpLoc.Controls.Add(dtpTu);
            grpLoc.Controls.Add(lblDen);
            grpLoc.Controls.Add(dtpDen);
            grpLoc.Controls.Add(btnTim);
            grpLoc.Dock = DockStyle.Top;
            grpLoc.Location = new Point(0, 0);
            grpLoc.Name = "grpLoc";
            grpLoc.Size = new Size(1100, 120);
            grpLoc.TabIndex = 0;
            grpLoc.TabStop = false;
            grpLoc.Text = "Lọc phiếu đặt phòng";
            //
            // lblTrangThai
            //
            lblTrangThai.AutoSize = true;
            lblTrangThai.Location = new Point(20, 36);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Text = "Trạng thái:";
            //
            // cboTrangThai
            //
            cboTrangThai.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTrangThai.Location = new Point(115, 32);
            cboTrangThai.Name = "cboTrangThai";
            cboTrangThai.Size = new Size(200, 31);
            cboTrangThai.TabIndex = 0;
            //
            // lblTim
            //
            lblTim.AutoSize = true;
            lblTim.Location = new Point(340, 36);
            lblTim.Name = "lblTim";
            lblTim.Text = "Khách:";
            //
            // txtTimKiem
            //
            txtTimKiem.Location = new Point(400, 32);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.PlaceholderText = "Tên, SĐT hoặc CCCD...";
            txtTimKiem.Size = new Size(250, 30);
            txtTimKiem.TabIndex = 1;
            txtTimKiem.KeyDown += txtTimKiem_KeyDown;
            //
            // chkLocNgay
            //
            chkLocNgay.AutoSize = true;
            chkLocNgay.Location = new Point(20, 78);
            chkLocNgay.Name = "chkLocNgay";
            chkLocNgay.TabIndex = 2;
            chkLocNgay.Text = "Ngày nhận từ:";
            chkLocNgay.UseVisualStyleBackColor = true;
            //
            // dtpTu
            //
            dtpTu.CustomFormat = "dd/MM/yyyy";
            dtpTu.Format = DateTimePickerFormat.Custom;
            dtpTu.Location = new Point(155, 75);
            dtpTu.Name = "dtpTu";
            dtpTu.Size = new Size(150, 30);
            dtpTu.TabIndex = 3;
            //
            // lblDen
            //
            lblDen.AutoSize = true;
            lblDen.Location = new Point(320, 79);
            lblDen.Name = "lblDen";
            lblDen.Text = "đến:";
            //
            // dtpDen
            //
            dtpDen.CustomFormat = "dd/MM/yyyy";
            dtpDen.Format = DateTimePickerFormat.Custom;
            dtpDen.Location = new Point(365, 75);
            dtpDen.Name = "dtpDen";
            dtpDen.Size = new Size(150, 30);
            dtpDen.TabIndex = 4;
            //
            // btnTim
            //
            btnTim.Location = new Point(680, 30);
            btnTim.Name = "btnTim";
            btnTim.Size = new Size(110, 34);
            btnTim.TabIndex = 5;
            btnTim.Text = "Lọc";
            btnTim.UseVisualStyleBackColor = true;
            btnTim.Click += btnTim_Click;
            //
            // pnlLenh
            //
            pnlLenh.BackColor = Color.White;
            pnlLenh.Controls.Add(btnNhanPhong);
            pnlLenh.Controls.Add(lblLyDo);
            pnlLenh.Controls.Add(txtLyDo);
            pnlLenh.Controls.Add(btnHuyPhieu);
            pnlLenh.Controls.Add(lblSoPhieu);
            pnlLenh.Dock = DockStyle.Bottom;
            pnlLenh.Location = new Point(0, 540);
            pnlLenh.Name = "pnlLenh";
            pnlLenh.Size = new Size(1100, 60);
            pnlLenh.TabIndex = 2;
            //
            // btnNhanPhong
            //
            btnNhanPhong.BackColor = Color.FromArgb(34, 197, 94);
            btnNhanPhong.FlatStyle = FlatStyle.Flat;
            btnNhanPhong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnNhanPhong.ForeColor = Color.White;
            btnNhanPhong.Location = new Point(15, 10);
            btnNhanPhong.Name = "btnNhanPhong";
            btnNhanPhong.Size = new Size(180, 40);
            btnNhanPhong.TabIndex = 0;
            btnNhanPhong.Text = "Nhận phòng";
            btnNhanPhong.UseVisualStyleBackColor = false;
            btnNhanPhong.Click += btnNhanPhong_Click;
            //
            // lblLyDo
            //
            lblLyDo.AutoSize = true;
            lblLyDo.Location = new Point(230, 19);
            lblLyDo.Name = "lblLyDo";
            lblLyDo.Text = "Lý do hủy:";
            //
            // txtLyDo
            //
            txtLyDo.Location = new Point(315, 15);
            txtLyDo.MaxLength = 100;
            txtLyDo.Name = "txtLyDo";
            txtLyDo.Size = new Size(260, 30);
            txtLyDo.TabIndex = 1;
            //
            // btnHuyPhieu
            //
            btnHuyPhieu.Location = new Point(585, 10);
            btnHuyPhieu.Name = "btnHuyPhieu";
            btnHuyPhieu.Size = new Size(140, 40);
            btnHuyPhieu.TabIndex = 2;
            btnHuyPhieu.Text = "Hủy phiếu";
            btnHuyPhieu.UseVisualStyleBackColor = true;
            btnHuyPhieu.Click += btnHuyPhieu_Click;
            //
            // lblSoPhieu
            //
            lblSoPhieu.AutoSize = true;
            lblSoPhieu.Location = new Point(760, 19);
            lblSoPhieu.Name = "lblSoPhieu";
            lblSoPhieu.Text = "0 phiếu";
            //
            // dgvDatPhong
            //
            dgvDatPhong.Dock = DockStyle.Fill;
            dgvDatPhong.Location = new Point(0, 120);
            dgvDatPhong.Name = "dgvDatPhong";
            dgvDatPhong.Size = new Size(1100, 420);
            dgvDatPhong.TabIndex = 1;
            dgvDatPhong.CellFormatting += dgvDatPhong_CellFormatting;
            dgvDatPhong.SelectionChanged += dgvDatPhong_SelectionChanged;
            //
            // FormNhanPhong
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(dgvDatPhong);
            Controls.Add(pnlLenh);
            Controls.Add(grpLoc);
            Font = new Font("Segoe UI", 10F);
            Name = "FormNhanPhong";
            Text = "Nhận phòng / Theo dõi đặt phòng";
            Load += FormNhanPhong_Load;
            grpLoc.ResumeLayout(false);
            grpLoc.PerformLayout();
            pnlLenh.ResumeLayout(false);
            pnlLenh.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDatPhong).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpLoc;
        private Label lblTrangThai;
        private ComboBox cboTrangThai;
        private Label lblTim;
        private TextBox txtTimKiem;
        private CheckBox chkLocNgay;
        private DateTimePicker dtpTu;
        private Label lblDen;
        private DateTimePicker dtpDen;
        private Button btnTim;
        private Panel pnlLenh;
        private Button btnNhanPhong;
        private Label lblLyDo;
        private TextBox txtLyDo;
        private Button btnHuyPhieu;
        private Label lblSoPhieu;
        private DataGridView dgvDatPhong;
    }
}
