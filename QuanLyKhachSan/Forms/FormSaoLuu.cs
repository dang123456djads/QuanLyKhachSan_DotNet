using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Sao lưu / phục hồi CSDL (chỉ Quản lý). Phụ trách: Khánh</summary>
    public partial class FormSaoLuu : Form
    {
        private readonly SaoLuuService _service = new();

        public FormSaoLuu()
        {
            InitializeComponent();
        }

        private void GhiNhatKy(string noiDung)
        {
            txtNhatKy.AppendText($"[{DateTime.Now:HH:mm:ss}] {noiDung}{Environment.NewLine}");
        }

        private void btnSaoLuu_Click(object sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog
            {
                Filter = "File sao lưu SQL Server (*.bak)|*.bak",
                FileName = $"QuanLyKhachSan_{DateTime.Now:yyyyMMdd_HHmm}.bak"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                _service.SaoLuu(sfd.FileName);
                GhiNhatKy("Sao lưu thành công: " + sfd.FileName);
                ThongBao.ThanhCong("Sao lưu dữ liệu thành công.");
            }
            catch (Exception ex)
            {
                GhiNhatKy("Sao lưu thất bại: " + ex.GetBaseException().Message);
                ThongBao.XuLyLoi(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void btnPhucHoi_Click(object sender, EventArgs e)
        {
            using var ofd = new OpenFileDialog { Filter = "File sao lưu SQL Server (*.bak)|*.bak" };
            if (ofd.ShowDialog() != DialogResult.OK) return;
            if (!ThongBao.XacNhan("Toàn bộ dữ liệu hiện tại sẽ bị thay thế bằng dữ liệu trong file:\n" + ofd.FileName +
                                  "\n\nBạn có chắc chắn muốn phục hồi?")) return;
            try
            {
                Cursor = Cursors.WaitCursor;
                _service.PhucHoi(ofd.FileName);
                GhiNhatKy("Phục hồi thành công từ: " + ofd.FileName);
                ThongBao.ThanhCong("Phục hồi dữ liệu thành công. Vui lòng đăng nhập lại.");

                // Đăng xuất để nạp lại dữ liệu mới
                if (Parent?.FindForm() is FormMain main) main.DangXuatHeThong();
            }
            catch (Exception ex)
            {
                GhiNhatKy("Phục hồi thất bại: " + ex.GetBaseException().Message);
                ThongBao.XuLyLoi(ex);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }
    }
}
