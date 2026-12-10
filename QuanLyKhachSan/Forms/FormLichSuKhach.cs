using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Lịch sử đặt phòng / lưu trú của 1 khách. Phụ trách: Khánh</summary>
    public partial class FormLichSuKhach : Form
    {
        private readonly int _maKH;

        public FormLichSuKhach(int maKH, string tenKhach)
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvLichSu);
            _maKH = maKH;
            lblKhach.Text = "Lịch sử lưu trú: " + tenKhach;
        }

        private void FormLichSuKhach_Load(object sender, EventArgs e)
        {
            try
            {
                var ds = new DatPhongService().LichSuKhach(_maKH);
                dgvLichSu.DataSource = ds;

                // [LINQ - Tổng hợp trong bộ nhớ]
                int soLanO = ds.Count(x => x.TrangThaiMa == TTDatPhong.DaTra);
                int soLanHuy = ds.Count(x => x.TrangThaiMa == TTDatPhong.DaHuy);
                decimal tongChi = 0;
                foreach (var x in ds)
                {
                    if (x.TongTien != null) tongChi += x.TongTien.Value;
                }
                lblTongKet.Text = $"Tổng: {ds.Count} phiếu  |  Đã lưu trú: {soLanO} lần  |  Đã hủy: {soLanHuy}  |  Tổng chi tiêu: {tongChi:N0} đ";
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }
    }
}
