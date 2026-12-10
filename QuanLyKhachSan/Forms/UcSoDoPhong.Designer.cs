namespace QuanLyKhachSan.Forms
{
    partial class UcSoDoPhong
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            pnlLoc = new Panel();
            btnLamMoi = new Button();
            cboTang = new ComboBox();
            lblTang = new Label();
            lblBaoTri = new Label();
            lblDonDep = new Label();
            lblDangO = new Label();
            lblTrong = new Label();
            pnlSoDo = new Panel();
            cmsPhong = new ContextMenuStrip(components);
            mnuTenPhong = new ToolStripMenuItem();
            mnuTach = new ToolStripSeparator();
            mnuDonXong = new ToolStripMenuItem();
            mnuBaoTri = new ToolStripMenuItem();
            mnuHetBaoTri = new ToolStripMenuItem();
            pnlLoc.SuspendLayout();
            cmsPhong.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLoc
            // 
            pnlLoc.BackColor = Color.White;
            pnlLoc.Controls.Add(btnLamMoi);
            pnlLoc.Controls.Add(cboTang);
            pnlLoc.Controls.Add(lblTang);
            pnlLoc.Controls.Add(lblBaoTri);
            pnlLoc.Controls.Add(lblDonDep);
            pnlLoc.Controls.Add(lblDangO);
            pnlLoc.Controls.Add(lblTrong);
            pnlLoc.Dock = DockStyle.Top;
            pnlLoc.Location = new Point(0, 0);
            pnlLoc.Name = "pnlLoc";
            pnlLoc.Size = new Size(1100, 56);
            pnlLoc.TabIndex = 0;
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(770, 11);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 34);
            btnLamMoi.TabIndex = 1;
            btnLamMoi.Text = "Làm mới";
            btnLamMoi.UseVisualStyleBackColor = true;
            btnLamMoi.Click += btnLamMoi_Click;
            // 
            // cboTang
            // 
            cboTang.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTang.Location = new Point(614, 12);
            cboTang.Name = "cboTang";
            cboTang.Size = new Size(150, 36);
            cboTang.TabIndex = 0;
            cboTang.SelectedIndexChanged += cboTang_SelectedIndexChanged;
            // 
            // lblTang
            // 
            lblTang.AutoSize = true;
            lblTang.Location = new Point(560, 17);
            lblTang.Name = "lblTang";
            lblTang.Size = new Size(55, 28);
            lblTang.TabIndex = 2;
            lblTang.Text = "Xem:";
            // 
            // lblBaoTri
            // 
            lblBaoTri.BackColor = Color.FromArgb(107, 114, 128);
            lblBaoTri.ForeColor = Color.White;
            lblBaoTri.Location = new Point(405, 12);
            lblBaoTri.Name = "lblBaoTri";
            lblBaoTri.Size = new Size(120, 32);
            lblBaoTri.TabIndex = 3;
            lblBaoTri.Text = "Bảo trì: 0";
            lblBaoTri.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDonDep
            // 
            lblDonDep.BackColor = Color.FromArgb(245, 158, 11);
            lblDonDep.ForeColor = Color.White;
            lblDonDep.Location = new Point(275, 12);
            lblDonDep.Name = "lblDonDep";
            lblDonDep.Size = new Size(120, 32);
            lblDonDep.TabIndex = 4;
            lblDonDep.Text = "Đang dọn: 0";
            lblDonDep.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDangO
            // 
            lblDangO.BackColor = Color.FromArgb(239, 68, 68);
            lblDangO.ForeColor = Color.White;
            lblDangO.Location = new Point(145, 12);
            lblDangO.Name = "lblDangO";
            lblDangO.Size = new Size(120, 32);
            lblDangO.TabIndex = 5;
            lblDangO.Text = "Đang ở: 0";
            lblDangO.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTrong
            // 
            lblTrong.BackColor = Color.FromArgb(34, 197, 94);
            lblTrong.ForeColor = Color.White;
            lblTrong.Location = new Point(15, 12);
            lblTrong.Name = "lblTrong";
            lblTrong.Size = new Size(120, 32);
            lblTrong.TabIndex = 6;
            lblTrong.Text = "Trống: 0";
            lblTrong.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlSoDo
            // 
            pnlSoDo.AutoScroll = true;
            pnlSoDo.Dock = DockStyle.Fill;
            pnlSoDo.Location = new Point(0, 56);
            pnlSoDo.Name = "pnlSoDo";
            pnlSoDo.Padding = new Padding(12);
            pnlSoDo.Size = new Size(1100, 544);
            pnlSoDo.TabIndex = 1;
            pnlSoDo.Resize += pnlSoDo_Resize;
            // 
            // cmsPhong
            // 
            cmsPhong.Font = new Font("Segoe UI", 10F);
            cmsPhong.ImageScalingSize = new Size(16, 16);
            cmsPhong.Items.AddRange(new ToolStripItem[] { mnuTenPhong, mnuTach, mnuDonXong, mnuBaoTri, mnuHetBaoTri });
            cmsPhong.Name = "cmsPhong";
            cmsPhong.Size = new Size(378, 146);
            // 
            // mnuTenPhong
            // 
            mnuTenPhong.Enabled = false;
            mnuTenPhong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            mnuTenPhong.Name = "mnuTenPhong";
            mnuTenPhong.Size = new Size(377, 34);
            mnuTenPhong.Text = "Phòng";
            // 
            // mnuTach
            // 
            mnuTach.Name = "mnuTach";
            mnuTach.Size = new Size(374, 6);
            // 
            // mnuDonXong
            // 
            mnuDonXong.Name = "mnuDonXong";
            mnuDonXong.Size = new Size(377, 34);
            mnuDonXong.Text = "Đã dọn xong (chuyển sang Trống)";
            mnuDonXong.Click += mnuDonXong_Click;
            // 
            // mnuBaoTri
            // 
            mnuBaoTri.Name = "mnuBaoTri";
            mnuBaoTri.Size = new Size(377, 34);
            mnuBaoTri.Text = "Chuyển sang Bảo trì";
            mnuBaoTri.Click += mnuBaoTri_Click;
            // 
            // mnuHetBaoTri
            // 
            mnuHetBaoTri.Name = "mnuHetBaoTri";
            mnuHetBaoTri.Size = new Size(377, 34);
            mnuHetBaoTri.Text = "Bảo trì xong (chuyển sang Trống)";
            mnuHetBaoTri.Click += mnuHetBaoTri_Click;
            // 
            // UcSoDoPhong
            // 
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            Controls.Add(pnlSoDo);
            Controls.Add(pnlLoc);
            Font = new Font("Segoe UI", 10F);
            Name = "UcSoDoPhong";
            Size = new Size(1100, 600);
            Load += UcSoDoPhong_Load;
            pnlLoc.ResumeLayout(false);
            pnlLoc.PerformLayout();
            cmsPhong.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLoc;
        private Label lblTrong;
        private Label lblDangO;
        private Label lblDonDep;
        private Label lblBaoTri;
        private Label lblTang;
        private ComboBox cboTang;
        private Button btnLamMoi;
        private Panel pnlSoDo;
        private ContextMenuStrip cmsPhong;
        private ToolStripMenuItem mnuTenPhong;
        private ToolStripSeparator mnuTach;
        private ToolStripMenuItem mnuDonXong;
        private ToolStripMenuItem mnuBaoTri;
        private ToolStripMenuItem mnuHetBaoTri;
    }
}
