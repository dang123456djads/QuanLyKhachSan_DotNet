namespace QuanLyKhachSan.Forms
{
    partial class FormThongKeKhachHang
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
            lblTop = new Label();
            numTop = new NumericUpDown();
            btnXem = new Button();
            tabThongKe = new TabControl();
            tabTopKhach = new TabPage();
            dgvTopKhach = new DataGridView();
            tabLuotDat = new TabPage();
            dgvLuotDat = new DataGridView();
            pnlLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTop).BeginInit();
            tabThongKe.SuspendLayout();
            tabTopKhach.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTopKhach).BeginInit();
            tabLuotDat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLuotDat).BeginInit();
            SuspendLayout();
            //
            // pnlLoc
            //
            pnlLoc.BackColor = Color.White;
            pnlLoc.Controls.Add(lblNam);
            pnlLoc.Controls.Add(cboNam);
            pnlLoc.Controls.Add(lblTop);
            pnlLoc.Controls.Add(numTop);
            pnlLoc.Controls.Add(btnXem);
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
            // lblTop
            //
            lblTop.AutoSize = true;
            lblTop.Location = new Point(195, 19);
            lblTop.Name = "lblTop";
            lblTop.Text = "Số khách top:";
            //
            // numTop
            //
            numTop.Location = new Point(300, 15);
            numTop.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            numTop.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numTop.Name = "numTop";
            numTop.Size = new Size(70, 30);
            numTop.TabIndex = 1;
            numTop.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // btnXem
            //
            btnXem.BackColor = Color.FromArgb(37, 99, 235);
            btnXem.FlatStyle = FlatStyle.Flat;
            btnXem.ForeColor = Color.White;
            btnXem.Location = new Point(390, 13);
            btnXem.Name = "btnXem";
            btnXem.Size = new Size(110, 34);
            btnXem.TabIndex = 2;
            btnXem.Text = "Thống kê";
            btnXem.UseVisualStyleBackColor = false;
            btnXem.Click += btnXem_Click;
            //
            // tabThongKe
            //
            tabThongKe.Controls.Add(tabTopKhach);
            tabThongKe.Controls.Add(tabLuotDat);
            tabThongKe.Dock = DockStyle.Fill;
            tabThongKe.Location = new Point(0, 60);
            tabThongKe.Name = "tabThongKe";
            tabThongKe.SelectedIndex = 0;
            tabThongKe.Size = new Size(1100, 540);
            tabThongKe.TabIndex = 1;
            //
            // tabTopKhach
            //
            tabTopKhach.Controls.Add(dgvTopKhach);
            tabTopKhach.Location = new Point(4, 32);
            tabTopKhach.Name = "tabTopKhach";
            tabTopKhach.Size = new Size(1092, 504);
            tabTopKhach.TabIndex = 0;
            tabTopKhach.Text = "Top khách hàng chi tiêu";
            tabTopKhach.UseVisualStyleBackColor = true;
            //
            // dgvTopKhach
            //
            dgvTopKhach.Dock = DockStyle.Fill;
            dgvTopKhach.Location = new Point(0, 0);
            dgvTopKhach.Name = "dgvTopKhach";
            dgvTopKhach.Size = new Size(1092, 220);
            dgvTopKhach.TabIndex = 0;
            //
            // tabLuotDat
            //
            tabLuotDat.Controls.Add(dgvLuotDat);
            tabLuotDat.Location = new Point(4, 32);
            tabLuotDat.Name = "tabLuotDat";
            tabLuotDat.Size = new Size(1092, 504);
            tabLuotDat.TabIndex = 1;
            tabLuotDat.Text = "Lượt đặt / hủy theo tháng";
            tabLuotDat.UseVisualStyleBackColor = true;
            //
            // dgvLuotDat
            //
            dgvLuotDat.Dock = DockStyle.Fill;
            dgvLuotDat.Location = new Point(0, 0);
            dgvLuotDat.Name = "dgvLuotDat";
            dgvLuotDat.Size = new Size(1092, 220);
            dgvLuotDat.TabIndex = 0;
            //
            // FormThongKeKhachHang
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(tabThongKe);
            Controls.Add(pnlLoc);
            Font = new Font("Segoe UI", 10F);
            Name = "FormThongKeKhachHang";
            Text = "Thống kê khách hàng";
            Load += FormThongKeKhachHang_Load;
            pnlLoc.ResumeLayout(false);
            pnlLoc.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTop).EndInit();
            tabThongKe.ResumeLayout(false);
            tabTopKhach.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTopKhach).EndInit();
            tabLuotDat.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvLuotDat).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLoc;
        private Label lblNam;
        private ComboBox cboNam;
        private Label lblTop;
        private NumericUpDown numTop;
        private Button btnXem;
        private TabControl tabThongKe;
        private TabPage tabTopKhach;
        private DataGridView dgvTopKhach;
        private TabPage tabLuotDat;
        private DataGridView dgvLuotDat;
    }
}
