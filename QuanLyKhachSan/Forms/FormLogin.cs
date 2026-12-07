using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Màn hình đăng nhập. Phụ trách: Đăng
    /// </summary>
    public partial class FormLogin : Form
    {
        private readonly NhanVienService _service = new();

        public FormLogin()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                Session.NhanVien = _service.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
                txtMatKhau.SelectAll();
                txtMatKhau.Focus();
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
        }
    }
}
