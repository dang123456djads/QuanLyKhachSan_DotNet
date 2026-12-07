namespace QuanLyKhachSan.Forms
{
    partial class FormSaoLuu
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
            grpSaoLuu = new GroupBox();
            lblMoTaSaoLuu = new Label();
            btnSaoLuu = new Button();
            grpPhucHoi = new GroupBox();
            lblMoTaPhucHoi = new Label();
            btnPhucHoi = new Button();
            txtNhatKy = new TextBox();
            grpSaoLuu.SuspendLayout();
            grpPhucHoi.SuspendLayout();
            SuspendLayout();
            //
            // grpSaoLuu
            //
            grpSaoLuu.BackColor = Color.White;
            grpSaoLuu.Controls.Add(lblMoTaSaoLuu);
            grpSaoLuu.Controls.Add(btnSaoLuu);
            grpSaoLuu.Location = new Point(20, 20);
            grpSaoLuu.Name = "grpSaoLuu";
            grpSaoLuu.Size = new Size(500, 180);
            grpSaoLuu.TabIndex = 0;
            grpSaoLuu.TabStop = false;
            grpSaoLuu.Text = "Sao lưu";
            //
            // lblMoTaSaoLuu
            //
            lblMoTaSaoLuu.Location = new Point(20, 35);
            lblMoTaSaoLuu.Name = "lblMoTaSaoLuu";
            lblMoTaSaoLuu.Size = new Size(460, 70);
            lblMoTaSaoLuu.Text = "Tạo file sao lưu (.bak) chứa toàn bộ dữ liệu hiện tại.\r\nNên lưu vào thư mục mà SQL Server có quyền ghi (ví dụ D:\\Backup).";
            //
            // btnSaoLuu
            //
            btnSaoLuu.BackColor = Color.FromArgb(37, 99, 235);
            btnSaoLuu.FlatStyle = FlatStyle.Flat;
            btnSaoLuu.ForeColor = Color.White;
            btnSaoLuu.Location = new Point(20, 115);
            btnSaoLuu.Name = "btnSaoLuu";
            btnSaoLuu.Size = new Size(200, 42);
            btnSaoLuu.TabIndex = 0;
            btnSaoLuu.Text = "Sao lưu dữ liệu...";
            btnSaoLuu.UseVisualStyleBackColor = false;
            btnSaoLuu.Click += btnSaoLuu_Click;
            //
            // grpPhucHoi
            //
            grpPhucHoi.BackColor = Color.White;
            grpPhucHoi.Controls.Add(lblMoTaPhucHoi);
            grpPhucHoi.Controls.Add(btnPhucHoi);
            grpPhucHoi.Location = new Point(540, 20);
            grpPhucHoi.Name = "grpPhucHoi";
            grpPhucHoi.Size = new Size(500, 180);
            grpPhucHoi.TabIndex = 1;
            grpPhucHoi.TabStop = false;
            grpPhucHoi.Text = "Phục hồi";
            //
            // lblMoTaPhucHoi
            //
            lblMoTaPhucHoi.ForeColor = Color.FromArgb(185, 28, 28);
            lblMoTaPhucHoi.Location = new Point(20, 35);
            lblMoTaPhucHoi.Name = "lblMoTaPhucHoi";
            lblMoTaPhucHoi.Size = new Size(460, 70);
            lblMoTaPhucHoi.Text = "CẢNH BÁO: dữ liệu hiện tại sẽ bị THAY THẾ hoàn toàn bằng dữ liệu trong file sao lưu. Sau khi phục hồi cần đăng nhập lại.";
            //
            // btnPhucHoi
            //
            btnPhucHoi.Location = new Point(20, 115);
            btnPhucHoi.Name = "btnPhucHoi";
            btnPhucHoi.Size = new Size(200, 42);
            btnPhucHoi.TabIndex = 0;
            btnPhucHoi.Text = "Phục hồi từ file...";
            btnPhucHoi.UseVisualStyleBackColor = true;
            btnPhucHoi.Click += btnPhucHoi_Click;
            //
            // txtNhatKy
            //
            txtNhatKy.Location = new Point(20, 220);
            txtNhatKy.Multiline = true;
            txtNhatKy.Name = "txtNhatKy";
            txtNhatKy.ReadOnly = true;
            txtNhatKy.ScrollBars = ScrollBars.Vertical;
            txtNhatKy.Size = new Size(1020, 200);
            txtNhatKy.TabIndex = 2;
            //
            // FormSaoLuu
            //
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(243, 246, 252);
            ClientSize = new Size(1100, 600);
            Controls.Add(txtNhatKy);
            Controls.Add(grpPhucHoi);
            Controls.Add(grpSaoLuu);
            Font = new Font("Segoe UI", 10F);
            Name = "FormSaoLuu";
            Text = "Sao lưu / Phục hồi";
            grpSaoLuu.ResumeLayout(false);
            grpPhucHoi.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpSaoLuu;
        private Label lblMoTaSaoLuu;
        private Button btnSaoLuu;
        private GroupBox grpPhucHoi;
        private Label lblMoTaPhucHoi;
        private Button btnPhucHoi;
        private TextBox txtNhatKy;
    }
}
