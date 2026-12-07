namespace QuanLyKhachSan.Forms
{
    partial class FormLichSuKhach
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
            lblKhach = new Label();
            dgvLichSu = new DataGridView();
            lblTongKet = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).BeginInit();
            SuspendLayout();
            //
            // lblKhach
            //
            lblKhach.Dock = DockStyle.Top;
            lblKhach.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblKhach.ForeColor = Color.FromArgb(37, 99, 235);
            lblKhach.Location = new Point(0, 0);
            lblKhach.Name = "lblKhach";
            lblKhach.Padding = new Padding(12, 0, 0, 0);
            lblKhach.Size = new Size(900, 45);
            lblKhach.Text = "Lịch sử lưu trú";
            lblKhach.TextAlign = ContentAlignment.MiddleLeft;
            //
            // dgvLichSu
            //
            dgvLichSu.Dock = DockStyle.Fill;
            dgvLichSu.Location = new Point(0, 45);
            dgvLichSu.Name = "dgvLichSu";
            dgvLichSu.Size = new Size(900, 405);
            dgvLichSu.TabIndex = 0;
            //
            // lblTongKet
            //
            lblTongKet.Dock = DockStyle.Bottom;
            lblTongKet.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTongKet.Location = new Point(0, 450);
            lblTongKet.Name = "lblTongKet";
            lblTongKet.Padding = new Padding(12, 0, 0, 0);
            lblTongKet.Size = new Size(900, 45);
            lblTongKet.TextAlign = ContentAlignment.MiddleLeft;
            //
            // FormLichSuKhach
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            ClientSize = new Size(900, 495);
            Controls.Add(dgvLichSu);
            Controls.Add(lblTongKet);
            Controls.Add(lblKhach);
            Font = new Font("Segoe UI", 10F);
            MinimizeBox = false;
            Name = "FormLichSuKhach";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Lịch sử lưu trú";
            Load += FormLichSuKhach_Load;
            ((System.ComponentModel.ISupportInitialize)dgvLichSu).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label lblKhach;
        private DataGridView dgvLichSu;
        private Label lblTongKet;
    }
}
