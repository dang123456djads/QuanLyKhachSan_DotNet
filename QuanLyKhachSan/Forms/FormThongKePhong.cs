using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Thống kê theo loại phòng: lượt thuê, số đêm, doanh thu, công suất. Có biểu đồ.
    /// Phụ trách: Nguyên
    /// </summary>
    public partial class FormThongKePhong : Form
    {
        private readonly ThongKePhongService _service = new();
        private List<ThongKeLoaiPhongDTO> _ketQua = new();

        public FormThongKePhong()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvThongKe);
        }

        private void FormThongKePhong_Load(object sender, EventArgs e)
        {
            dtpTu.Value = new DateTime(DateTime.Today.Year, 1, 1);
            dtpDen.Value = DateTime.Today;
            cboBieuDo.SelectedIndex = 0;
            btnXem_Click(sender, e);
        }

        private void btnXem_Click(object sender, EventArgs e)
        {
            if (dtpDen.Value.Date < dtpTu.Value.Date)
            {
                ThongBao.CanhBao("\"Đến ngày\" phải sau hoặc bằng \"Từ ngày\".");
                return;
            }
            try
            {
                _ketQua = _service.ThongKeTheoLoaiPhong(dtpTu.Value, dtpDen.Value);
                dgvThongKe.DataSource = _ketQua;
                VeBieuDo();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void VeBieuDo()
        {
            string khoang = $"({dtpTu.Value:dd/MM/yyyy} - {dtpDen.Value:dd/MM/yyyy})";
            switch (cboBieuDo.SelectedIndex)
            {
                case 1:
                    bieuDo.DatDuLieu(_ketQua.Select(x => (x.TenLoai, x.CongSuat)), "Công suất phòng (%) " + khoang, Color.FromArgb(245, 158, 11));
                    break;
                case 2:
                    bieuDo.DatDuLieu(_ketQua.Select(x => (x.TenLoai, (double)x.SoLuotThue)), "Số lượt thuê " + khoang, Color.FromArgb(34, 197, 94));
                    break;
                default:
                    bieuDo.DatDuLieu(_ketQua.Select(x => (x.TenLoai, (double)x.DoanhThu)), "Doanh thu phòng " + khoang, Color.FromArgb(37, 99, 235));
                    break;
            }
        }

        private void cboBieuDo_SelectedIndexChanged(object sender, EventArgs e) => VeBieuDo();

        private void btnXuatExcel_Click(object sender, EventArgs e) => XuatExcel.TuLuoi(dgvThongKe, "ThongKeLoaiPhong");
    }
}
