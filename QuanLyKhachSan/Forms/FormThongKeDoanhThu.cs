using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Thống kê doanh thu theo tháng và dịch vụ bán chạy. Phụ trách: Đăng</summary>
    public partial class FormThongKeDoanhThu : Form
    {
        private readonly ThongKeDoanhThuService _service = new();

        public FormThongKeDoanhThu()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvThang);
            GiaoDien.DinhDangLuoi(dgvDichVu);
        }

        private void FormThongKeDoanhThu_Load(object sender, EventArgs e)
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
                var theoThang = _service.DoanhThuTheoThang(nam);
                dgvThang.DataSource = theoThang;
                bieuDoThang.DatDuLieu(theoThang.Select(x => ("T" + x.Thang, (double)x.DoanhThu)), $"Doanh thu theo tháng năm {nam}");

                var topDV = _service.TopDichVu(nam, 10);
                dgvDichVu.DataSource = topDV;
                bieuDoDichVu.DatDuLieu(topDV.Select(x => (x.TenDV, (double)x.DoanhThu)), $"Top dịch vụ theo doanh thu năm {nam}", Color.FromArgb(139, 92, 246));

                // [LINQ - Tổng hợp trong bộ nhớ]
                lblTongNam.Text = $"Năm {nam}: {theoThang.Sum(x => x.SoHoaDon):N0} hóa đơn  |  Doanh thu: {theoThang.Sum(x => x.DoanhThu):N0} đ";
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (tabThongKe.SelectedTab == tabThang) XuatExcel.TuLuoi(dgvThang, "DoanhThuTheoThang");
            else XuatExcel.TuLuoi(dgvDichVu, "TopDichVu");
        }
    }
}
