using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Đổi mật khẩu tài khoản đang đăng nhập. Phụ trách: Đăng</summary>
    public partial class FormDoiMatKhau : Form
    {
        public FormDoiMatKhau()
        {
            InitializeComponent();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            try
            {
                new NhanVienService().DoiMatKhau(Session.MaNV, txtMatKhauCu.Text, txtMatKhauMoi.Text, txtNhapLai.Text);
                ThongBao.ThanhCong("Đổi mật khẩu thành công.");
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }
    }
}
