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
                bieuDoTopKhach.DatDuLieu(top.Select(x => (x.HoTen, (double)x.TongChiTieu)), $"Top khách hàng chi tiêu năm {nam}");

                var luot = _service.LuotDatTheoThang(nam);
                dgvLuotDat.DataSource = luot;
                bieuDoLuotDat.DatDuLieu(luot.Select(x => ("T" + x.Thang, (double)x.TongLuot)), $"Số lượt đặt phòng theo tháng năm {nam}", Color.FromArgb(34, 197, 94));
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e)
        {
            if (tabThongKe.SelectedTab == tabTopKhach) XuatExcel.TuLuoi(dgvTopKhach, "TopKhachHang");
            else XuatExcel.TuLuoi(dgvLuotDat, "LuotDatTheoThang");
        }
    }
}
