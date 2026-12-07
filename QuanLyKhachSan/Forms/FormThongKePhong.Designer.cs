namespace QuanLyKhachSan.Forms
{
    partial class FormThongKePhong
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
            pnlLoc = new Panel();
            lblTu = new Label();
            dtpTu = new DateTimePicker();
            lblDen = new Label();
            dtpDen = new DateTimePicker();
            lblBieuDo = new Label();
            cboBieuDo = new ComboBox();
            btnXem = new Button();
            btnXuatExcel = new Button();
            dgvThongKe = new DataGridView();
            bieuDo = new QuanLyKhachSan.Utils.BieuDoCot();
            pnlLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).BeginInit();
            SuspendLayout();
            //
            // pnlLoc
            //
            pnlLoc.BackColor = Color.White;
            pnlLoc.Controls.Add(lblTu);
            pnlLoc.Controls.Add(dtpTu);
            pnlLoc.Controls.Add(lblDen);
            pnlLoc.Controls.Add(dtpDen);
            pnlLoc.Controls.Add(lblBieuDo);
            pnlLoc.Controls.Add(cboBieuDo);
            pnlLoc.Controls.Add(btnXem);
            pnlLoc.Controls.Add(btnXuatExcel);
            pnlLoc.Dock = DockStyle.Top;
            pnlLoc.Location = new Point(0, 0);
            pnlLoc.Name = "pnlLoc";
            pnlLoc.Size = new Size(1100, 60);
            pnlLoc.TabIndex = 0;
            //
            // lblTu
            //
            lblTu.AutoSize = true;
            lblTu.Location = new Point(15, 19);
            lblTu.Name = "lblTu";
            lblTu.Text = "Từ ngày:";
            //
            // dtpTu
            //
            dtpTu.CustomFormat = "dd/MM/yyyy";
            dtpTu.Format = DateTimePickerFormat.Custom;
            dtpTu.Location = new Point(90, 15);
            dtpTu.Name = "dtpTu";
            dtpTu.Size = new Size(140, 30);
            dtpTu.TabIndex = 0;
            //
            // lblDen
            //
            lblDen.AutoSize = true;
            lblDen.Location = new Point(245, 19);
            lblDen.Name = "lblDen";
            lblDen.Text = "Đến ngày:";
            //
            // dtpDen
            //
            dtpDen.CustomFormat = "dd/MM/yyyy";
            dtpDen.Format = DateTimePickerFormat.Custom;
            dtpDen.Location = new Point(330, 15);
            dtpDen.Name = "dtpDen";
            dtpDen.Size = new Size(140, 30);
            dtpDen.TabIndex = 1;
            //
            // lblBieuDo
            //
            lblBieuDo.AutoSize = true;
            lblBieuDo.Location = new Point(490, 19);
            lblBieuDo.Name = "lblBieuDo";
            lblBieuDo.Text = "Biểu đồ:";
            //
            // cboBieuDo
            //
            cboBieuDo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboBieuDo.Items.AddRange(new object[] { "Doanh thu phòng", "Công suất (%)", "Lượt thuê" });
            cboBieuDo.Location = new Point(560, 15);
            cboBieuDo.Name = "cboBieuDo";
            cboBieuDo.Size = new Size(180, 31);
            cboBieuDo.TabIndex = 2;
            cboBieuDo.SelectedIndexChanged += cboBieuDo_SelectedIndexChanged;
            //
            // btnXem
            //
            btnXem.BackColor = Color.FromArgb(37, 99, 235);
            btnXem.FlatStyle = FlatStyle.Flat;
            btnXem.ForeColor = Color.White;
            btnXem.Location = new Point(760, 13);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(110, 34);
            btnXem.TabIndex = 3;
            btnXem.Text = "Thống kê";
            btnXem.UseVisualStyleBackColor = false;
            btnXem.Click += btnXem_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Location = new Point(880, 13);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(120, 34);
            btnXuatExcel.TabIndex = 4;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            //
            // dgvThongKe
            //
            dgvThongKe.Dock = DockStyle.Top;
            dgvThongKe.Location = new Point(0, 60);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.Size = new Size(1100, 220);
            dgvThongKe.TabIndex = 1;
            //
            // bieuDo
            //
            bieuDo.Dock = DockStyle.Fill;
            bieuDo.Location = new Point(0, 280);
            bieuDo.Name = "bieuDo";
            bieuDo.Size = new Size(1100, 320);
            bieuDo.TabIndex = 2;
            //
            // FormThongKePhong
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(bieuDo);
            Controls.Add(dgvThongKe);
            Controls.Add(pnlLoc);
            Font = new Font("Segoe UI", 10F);
            Name = "FormThongKePhong";
            Text = "Thống kê theo loại phòng";
            Load += FormThongKePhong_Load;
            pnlLoc.ResumeLayout(false);
            pnlLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongKe).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLoc;
        private Label lblTu;
        private DateTimePicker dtpTu;
        private Label lblDen;
        private DateTimePicker dtpDen;
        private Label lblBieuDo;
        private ComboBox cboBieuDo;
        private Button btnXem;
        private Button btnXuatExcel;
        private DataGridView dgvThongKe;
        private QuanLyKhachSan.Utils.BieuDoCot bieuDo;
    }
}
