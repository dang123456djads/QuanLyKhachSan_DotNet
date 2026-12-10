using QuanLyKhachSan.Models;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Tìm phòng trống theo khoảng ngày, loại phòng, số người, giá tối đa.
    /// Phụ trách: Nguyên
    /// </summary>
    public partial class FormTimPhong : Form
    {
        private readonly PhongService _service = new();

        public FormTimPhong()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvKetQua);
        }

        private void FormTimPhong_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Today;
            dtpDenNgay.Value = DateTime.Today.AddDays(1);
            try
            {
                var ds = new List<ItemLoaiPhong> { new() { MaLoaiPhong = 0, TenLoai = "-- Tất cả loại --" } };
                ds.AddRange(new LoaiPhongService().LayTatCa());
                cboLoaiPhong.DisplayMember = "TenLoai";
                cboLoaiPhong.ValueMember = "MaLoaiPhong";
                cboLoaiPhong.DataSource = ds;
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                int? maLoai = cboLoaiPhong.SelectedValue is int ma && ma > 0 ? ma : null;
                decimal? giaToiDa = numGiaToiDa.Value > 0 ? numGiaToiDa.Value : null;

                var ds = _service.TimPhongTrong(dtpTuNgay.Value, dtpDenNgay.Value, maLoai, (int)numSoNguoi.Value, giaToiDa);
                dgvKetQua.DataSource = ds;
                DataGridViewColumn? cotChon = dgvKetQua.Columns["Chon"];
                if (cotChon != null) cotChon.Visible = false;

                int soDem = (dtpDenNgay.Value.Date - dtpTuNgay.Value.Date).Days;
                lblKetQua.Text = $"Tìm thấy {ds.Count} phòng trống\ncho {soDem} đêm.";
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }
    }
}
