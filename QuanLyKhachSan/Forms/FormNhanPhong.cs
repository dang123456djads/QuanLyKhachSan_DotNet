using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Theo dõi phiếu đặt phòng theo trạng thái; nhận phòng (check-in) và hủy phiếu.
    /// Phụ trách: Khánh
    /// </summary>
    public partial class FormNhanPhong : Form
    {
        private readonly DatPhongService _service = new();

        public FormNhanPhong()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvDatPhong);
        }

        private void FormNhanPhong_Load(object sender, EventArgs e)
        {
            HienThi.DoVaoCombo(cboTrangThai, HienThi.TrangThaiDatPhong, "-- Tất cả --");
            cboTrangThai.SelectedValue = TTDatPhong.DaDat;
            dtpTu.Value = DateTime.Today.AddDays(-7);
            dtpDen.Value = DateTime.Today.AddDays(30);
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                var ds = _service.LayDanhSach(
                    cboTrangThai.SelectedValue as string,
                    txtTimKiem.Text,
                    chkLocNgay.Checked ? dtpTu.Value : null,
                    chkLocNgay.Checked ? dtpDen.Value : null);
                dgvDatPhong.DataSource = ds;
                lblSoPhieu.Text = $"{ds.Count} phiếu";
                dgvDatPhong_SelectionChanged(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        /// <summary>Chỉ bật nút phù hợp với trạng thái phiếu đang chọn.</summary>
        private void dgvDatPhong_SelectionChanged(object sender, EventArgs e)
        {
            DatPhongDTO? phieu = null;
            if (dgvDatPhong.CurrentRow != null) phieu = dgvDatPhong.CurrentRow.DataBoundItem as DatPhongDTO;
            bool daDat = phieu != null && phieu.TrangThaiMa == TTDatPhong.DaDat;
            btnNhanPhong.Enabled = daDat;
            btnHuyPhieu.Enabled = daDat;
        }

        /// <summary>Tô màu chữ cột trạng thái cho dễ nhìn.</summary>
        private void dgvDatPhong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvDatPhong.Columns[e.ColumnIndex].DataPropertyName != "TrangThai") return;
            DatPhongDTO? phieu = dgvDatPhong.Rows[e.RowIndex].DataBoundItem as DatPhongDTO;
            if (phieu == null || e.CellStyle == null) return;

            if (phieu.TrangThaiMa == TTDatPhong.DaDat)
                e.CellStyle.ForeColor = Color.FromArgb(37, 99, 235);    // xanh dương
            else if (phieu.TrangThaiMa == TTDatPhong.DaNhan)
                e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);    // đỏ
            else if (phieu.TrangThaiMa == TTDatPhong.DaTra)
                e.CellStyle.ForeColor = Color.FromArgb(22, 163, 74);    // xanh lá
            else
                e.CellStyle.ForeColor = Color.Gray;
            e.CellStyle.Font = new Font(dgvDatPhong.Font, FontStyle.Bold);
        }

        private void btnNhanPhong_Click(object sender, EventArgs e)
        {
            DatPhongDTO? phieu = null;
            if (dgvDatPhong.CurrentRow != null) phieu = dgvDatPhong.CurrentRow.DataBoundItem as DatPhongDTO;
            if (phieu == null)
            {
                ThongBao.CanhBao("Vui lòng chọn phiếu đặt phòng.");
                return;
            }
            if (!ThongBao.XacNhan($"Nhận phòng {phieu.DanhSachPhong} cho khách {phieu.KhachHang}?")) return;
            try
            {
                _service.NhanPhong(phieu.MaDatPhong);
                ThongBao.ThanhCong($"Đã nhận phòng {phieu.DanhSachPhong} cho khách {phieu.KhachHang}.");
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnHuyPhieu_Click(object sender, EventArgs e)
        {
            DatPhongDTO? phieu = null;
            if (dgvDatPhong.CurrentRow != null) phieu = dgvDatPhong.CurrentRow.DataBoundItem as DatPhongDTO;
            if (phieu == null)
            {
                ThongBao.CanhBao("Vui lòng chọn phiếu đặt phòng.");
                return;
            }
            if (string.IsNullOrWhiteSpace(txtLyDo.Text))
            {
                ThongBao.CanhBao("Vui lòng nhập lý do hủy.");
                txtLyDo.Focus();
                return;
            }
            if (!ThongBao.XacNhan($"Hủy phiếu {phieu.MaDatPhong} của khách {phieu.KhachHang}?\nThao tác này không thể hoàn tác.")) return;
            try
            {
                _service.HuyDatPhong(phieu.MaDatPhong, txtLyDo.Text.Trim());
                ThongBao.ThanhCong("Đã hủy phiếu đặt phòng.");
                txtLyDo.Clear();
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnTim_Click(object sender, EventArgs e)

        {

            TaiDuLieu();

        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { TaiDuLieu(); e.SuppressKeyPress = true; }
        }
    }
}
