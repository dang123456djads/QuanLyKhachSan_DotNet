using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Thống kê doanh thu theo tháng và dịch vụ bán chạy.</summary>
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

                var topDV = _service.TopDichVu(nam, 10);
                dgvDichVu.DataSource = topDV;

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
            // Xuất bảng của tab đang mở
            DataGridView luoi = dgvThang;
            string ten = "DoanhThuTheoThang";
            if (tabThongKe.SelectedTab == tabDichVu)
            {
                luoi = dgvDichVu;
                ten = "TopDichVu";
            }
            if (luoi.Rows.Count == 0)
            {
                ThongBao.CanhBao("Chưa có dữ liệu để xuất.");
                return;
            }
            try
            {
                if (XuatExcel.HoiVaXuat(luoi, ten, $"{ten}_{cboNam.SelectedItem}.xlsx"))
                    ThongBao.ThanhCong("Đã xuất file Excel.");
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }
    }
}
