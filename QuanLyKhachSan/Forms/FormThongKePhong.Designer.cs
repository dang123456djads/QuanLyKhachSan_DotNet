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
            btnXem = new Button();
            dgvThongKe = new DataGridView();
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
            pnlLoc.Controls.Add(btnXem);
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
            // btnXem
            //
            btnXem.BackColor = Color.FromArgb(37, 99, 235);
            btnXem.FlatStyle = FlatStyle.Flat;
            btnXem.ForeColor = Color.White;
            btnXem.Location = new Point(490, 13);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(110, 34);
            btnXem.TabIndex = 3;
            btnXem.Text = "Thống kê";
            btnXem.UseVisualStyleBackColor = false;
            btnXem.Click += btnXem_Click;
            //
            // dgvThongKe
            //
            dgvThongKe.Dock = DockStyle.Fill;
            dgvThongKe.Location = new Point(0, 60);
            dgvThongKe.Name = "dgvThongKe";
            dgvThongKe.Size = new Size(1100, 220);
            dgvThongKe.TabIndex = 1;
            //
            // FormThongKePhong
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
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
        private Button btnXem;
        private DataGridView dgvThongKe;
    }
}
