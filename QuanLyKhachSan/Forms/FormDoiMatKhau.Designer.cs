namespace QuanLyKhachSan.Forms
{
    partial class FormDoiMatKhau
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
            lblMatKhauCu = new Label();
            txtMatKhauCu = new TextBox();
            lblMatKhauMoi = new Label();
            txtMatKhauMoi = new TextBox();
            lblNhapLai = new Label();
            txtNhapLai = new TextBox();
            btnLuu = new Button();
            btnHuy = new Button();
            SuspendLayout();
            //
            // lblMatKhauCu
            //
            lblMatKhauCu.AutoSize = true;
            lblMatKhauCu.Location = new Point(25, 25);
            lblMatKhauCu.Name = "lblMatKhauCu";
            lblMatKhauCu.Text = "Mật khẩu hiện tại";
            //
            // txtMatKhauCu
            //
            txtMatKhauCu.Location = new Point(25, 50);
            txtMatKhauCu.Name = "txtMatKhauCu";
            txtMatKhauCu.Size = new Size(330, 30);
            txtMatKhauCu.TabIndex = 0;
            txtMatKhauCu.UseSystemPasswordChar = true;
            //
            // lblMatKhauMoi
            //
            lblMatKhauMoi.AutoSize = true;
            lblMatKhauMoi.Location = new Point(25, 90);
            lblMatKhauMoi.Name = "lblMatKhauMoi";
            lblMatKhauMoi.Text = "Mật khẩu mới (ít nhất 6 ký tự)";
            //
            // txtMatKhauMoi
            //
            txtMatKhauMoi.Location = new Point(25, 115);
            txtMatKhauMoi.Name = "txtMatKhauMoi";
            txtMatKhauMoi.Size = new Size(330, 30);
            txtMatKhauMoi.TabIndex = 1;
            txtMatKhauMoi.UseSystemPasswordChar = true;
            //
            // lblNhapLai
            //
            lblNhapLai.AutoSize = true;
            lblNhapLai.Location = new Point(25, 155);
            lblNhapLai.Name = "lblNhapLai";
            lblNhapLai.Text = "Nhập lại mật khẩu mới";
            //
            // txtNhapLai
            //
            txtNhapLai.Location = new Point(25, 180);
            txtNhapLai.Name = "txtNhapLai";
            txtNhapLai.Size = new Size(330, 30);
            txtNhapLai.TabIndex = 2;
            txtNhapLai.UseSystemPasswordChar = true;
            //
            // btnLuu
            //
            btnLuu.BackColor = Color.FromArgb(37, 99, 235);
            btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.ForeColor = Color.White;
            btnLuu.Location = new Point(25, 228);
            btnLuu.Name = "btnLuu";
            btnLuu.Size = new Size(160, 40);
            btnLuu.TabIndex = 3;
            btnLuu.Text = "Lưu";
            btnLuu.UseVisualStyleBackColor = false;
            btnLuu.Click += btnLuu_Click;
            //
            // btnHuy
            //
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.Location = new Point(195, 228);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(160, 40);
            btnHuy.TabIndex = 4;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = true;
            //
            // FormDoiMatKhau
            //
            AcceptButton = btnLuu;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.White;
            CancelButton = btnHuy;
            ClientSize = new Size(380, 290);
            Controls.Add(btnHuy);
            Controls.Add(btnLuu);
            Controls.Add(txtNhapLai);
            Controls.Add(lblNhapLai);
            Controls.Add(txtMatKhauMoi);
            Controls.Add(lblMatKhauMoi);
            Controls.Add(txtMatKhauCu);
            Controls.Add(lblMatKhauCu);
            Font = new Font("Segoe UI", 10F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormDoiMatKhau";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đổi mật khẩu";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblMatKhauCu;
        private TextBox txtMatKhauCu;
        private Label lblMatKhauMoi;
        private TextBox txtMatKhauMoi;
        private Label lblNhapLai;
        private TextBox txtNhapLai;
        private Button btnLuu;
        private Button btnHuy;
    }
}
