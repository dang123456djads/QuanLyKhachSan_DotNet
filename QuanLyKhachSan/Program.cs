using QuanLyKhachSan.Forms;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Bắt mọi lỗi chưa được xử lý để chương trình không bị dừng đột ngột
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += Application_ThreadException;

            // Đăng nhập -> màn hình chính -> nếu đăng xuất thì quay lại màn hình đăng nhập
            while (true)
            {
                using (var frmLogin = new FormLogin())
                {
                    if (frmLogin.ShowDialog() != DialogResult.OK) break;
                }

                bool dangXuat;
                using (var frmMain = new FormMain())
                {
                    frmMain.ShowDialog();
                    dangXuat = frmMain.DangXuat;
                }

                Session.NhanVien = null;
                if (!dangXuat) break;
            }
        }

        private static void Application_ThreadException(object sender, ThreadExceptionEventArgs e)
        {
            ThongBao.XuLyLoi(e.Exception);
        }
    }
}
