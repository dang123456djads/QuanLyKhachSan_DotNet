namespace QuanLyKhachSan.Forms
{
    partial class FormThongKeDoanhThu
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
            lblNam = new Label();
            cboNam = new ComboBox();
            btnXem = new Button();
            btnXuatExcel = new Button();
            lblTongNam = new Label();
            tabThongKe = new TabControl();
            tabThang = new TabPage();
            bieuDoThang = new QuanLyKhachSan.Utils.BieuDoCot();
            dgvThang = new DataGridView();
            tabDichVu = new TabPage();
            bieuDoDichVu = new QuanLyKhachSan.Utils.BieuDoCot();
            dgvDichVu = new DataGridView();
            pnlLoc.SuspendLayout();
            tabThongKe.SuspendLayout();
            tabThang.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThang).BeginInit();
            tabDichVu.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).BeginInit();
            SuspendLayout();
            //
            // pnlLoc
            //
            pnlLoc.BackColor = Color.White;
            pnlLoc.Controls.Add(lblNam);
            pnlLoc.Controls.Add(cboNam);
            pnlLoc.Controls.Add(btnXem);
            pnlLoc.Controls.Add(btnXuatExcel);
            pnlLoc.Controls.Add(lblTongNam);
            pnlLoc.Dock = DockStyle.Top;
            pnlLoc.Location = new Point(0, 0);
            pnlLoc.Name = "pnlLoc";
            pnlLoc.Size = new Size(1100, 60);
            pnlLoc.TabIndex = 0;
            //
            // lblNam
            //
            lblNam.AutoSize = true;
            lblNam.Location = new Point(15, 19);
            lblNam.Name = "lblNam";
            lblNam.Text = "Năm:";
            //
            // cboNam
            //
            cboNam.DropDownStyle = ComboBoxStyle.DropDownList;
            cboNam.Location = new Point(65, 15);
            cboNam.Name = "cboNam";
            cboNam.Size = new Size(110, 31);
            cboNam.TabIndex = 0;
            //
            // btnXem
            //
            btnXem.BackColor = Color.FromArgb(37, 99, 235);
            btnXem.FlatStyle = FlatStyle.Flat;
            btnXem.ForeColor = Color.White;
            btnXem.Location = new Point(190, 13);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(110, 34);
            btnXem.TabIndex = 1;
            btnXem.Text = "Thống kê";
            btnXem.UseVisualStyleBackColor = false;
            btnXem.Click += btnXem_Click;
            //
            // btnXuatExcel
            //
            btnXuatExcel.Location = new Point(310, 13);
            btnXuatExcel.Name = "btnXuatExcel";
            btnXuatExcel.Size = new Size(120, 34);
            btnXuatExcel.TabIndex = 2;
            btnXuatExcel.Text = "Xuất Excel";
            btnXuatExcel.UseVisualStyleBackColor = true;
            btnXuatExcel.Click += btnXuatExcel_Click;
            //
            // lblTongNam
            //
            lblTongNam.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblTongNam.ForeColor = Color.FromArgb(37, 99, 235);
            lblTongNam.Location = new Point(450, 17);
            lblTongNam.Name = "lblTongNam";
            lblTongNam.Size = new Size(640, 28);
            lblTongNam.Text = "Tổng doanh thu năm: 0 đ";
            //
            // tabThongKe
            //
            tabThongKe.Controls.Add(tabThang);
            tabThongKe.Controls.Add(tabDichVu);
            tabThongKe.Dock = DockStyle.Fill;
            tabThongKe.Location = new Point(0, 60);
            tabThongKe.Name = "tabThongKe";
            tabThongKe.SelectedIndex = 0;
            tabThongKe.Size = new Size(1100, 540);
            tabThongKe.TabIndex = 1;
            //
            // tabThang
            //
            tabThang.Controls.Add(bieuDoThang);
            tabThang.Controls.Add(dgvThang);
            tabThang.Location = new Point(4, 32);
            tabThang.Name = "tabThang";
            tabThang.Size = new Size(1092, 504);
            tabThang.TabIndex = 0;
            tabThang.Text = "Doanh thu theo tháng";
            tabThang.UseVisualStyleBackColor = true;
            //
            // bieuDoThang
            //
            bieuDoThang.Dock = DockStyle.Fill;
            bieuDoThang.Location = new Point(0, 220);
            bieuDoThang.Name = "bieuDoThang";
            bieuDoThang.Size = new Size(1092, 284);
            bieuDoThang.TabIndex = 1;
            //
            // dgvThang
            //
            dgvThang.Dock = DockStyle.Top;
            dgvThang.Location = new Point(0, 0);
            dgvThang.Name = "dgvThang";
            dgvThang.Size = new Size(1092, 220);
            dgvThang.TabIndex = 0;
            //
            // tabDichVu
            //
            tabDichVu.Controls.Add(bieuDoDichVu);
            tabDichVu.Controls.Add(dgvDichVu);
            tabDichVu.Location = new Point(4, 32);
            tabDichVu.Name = "tabDichVu";
            tabDichVu.Size = new Size(1092, 504);
            tabDichVu.TabIndex = 1;
            tabDichVu.Text = "Dịch vụ bán chạy";
            tabDichVu.UseVisualStyleBackColor = true;
            //
            // bieuDoDichVu
            //
            bieuDoDichVu.Dock = DockStyle.Fill;
            bieuDoDichVu.Location = new Point(0, 220);
            bieuDoDichVu.Name = "bieuDoDichVu";
            bieuDoDichVu.Size = new Size(1092, 284);
            bieuDoDichVu.TabIndex = 1;
            //
            // dgvDichVu
            //
            dgvDichVu.Dock = DockStyle.Top;
            dgvDichVu.Location = new Point(0, 0);
            dgvDichVu.Name = "dgvDichVu";
            dgvDichVu.Size = new Size(1092, 220);
            dgvDichVu.TabIndex = 0;
            //
            // FormThongKeDoanhThu
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(tabThongKe);
            Controls.Add(pnlLoc);
            Font = new Font("Segoe UI", 10F);
            Name = "FormThongKeDoanhThu";
            Text = "Thống kê doanh thu";
            Load += FormThongKeDoanhThu_Load;
            pnlLoc.ResumeLayout(false);
            pnlLoc.PerformLayout();
            tabThongKe.ResumeLayout(false);
            tabThang.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvThang).EndInit();
            tabDichVu.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDichVu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLoc;
        private Label lblNam;
        private ComboBox cboNam;
        private Button btnXem;
        private Button btnXuatExcel;
        private Label lblTongNam;
        private TabControl tabThongKe;
        private TabPage tabThang;
        private QuanLyKhachSan.Utils.BieuDoCot bieuDoThang;
        private DataGridView dgvThang;
        private TabPage tabDichVu;
        private QuanLyKhachSan.Utils.BieuDoCot bieuDoDichVu;
        private DataGridView dgvDichVu;
    }
}
