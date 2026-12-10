using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Thống kê khách hàng: top chi tiêu, lượt đặt/hủy theo tháng. Phụ trách: Khánh</summary>
    public partial class FormThongKeKhachHang : Form
    {
        private readonly ThongKeKhachHangService _service = new();

        public FormThongKeKhachHang()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvTopKhach);
            GiaoDien.DinhDangLuoi(dgvLuotDat);
        }

        private void FormThongKeKhachHang_Load(object sender, EventArgs e)
        {
            try
            {
                cboNam.DataSource = _service.LayCacNam();
                btnXem_Click(sender, e);
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (cboNam.SelectedItem is not int nam) return;
            try
            {
                var top = _service.TopKhachHang(nam, (int)numTop.Value);
                dgvTopKhach.DataSource = top;

                var luot = _service.LuotDatTheoThang(nam);
                dgvLuotDat.DataSource = luot;
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }
    }
}
