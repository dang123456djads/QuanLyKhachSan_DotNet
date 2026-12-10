using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Thống kê theo loại phòng: lượt thuê, số đêm, doanh thu, công suất.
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
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }
    }
}
