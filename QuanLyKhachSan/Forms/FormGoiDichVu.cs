using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Ghi nhận dịch vụ khách sử dụng trong thời gian ở. Phụ trách: Đăng</summary>
    public partial class FormGoiDichVu : Form
    {
        private readonly DichVuService _service = new();
        private PhongDangODTO? _phongChon;

        public FormGoiDichVu()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvPhongDangO);
            GiaoDien.DinhDangLuoi(dgvDaDung);
        }

        private void FormGoiDichVu_Load(object sender, EventArgs e)
        {
            try
            {
                cboDichVu.DisplayMember = "TenDV";
                cboDichVu.ValueMember = "MaDV";
                cboDichVu.DataSource = _service.LayTatCa();
                dgvPhongDangO.DataSource = _service.LayPhongDangO();
                dgvPhongDangO.ClearSelection();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void dgvPhongDangO_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            _phongChon = null;
            if (dgvPhongDangO.CurrentRow != null) _phongChon = dgvPhongDangO.CurrentRow.DataBoundItem as PhongDangODTO;
            if (_phongChon == null) return;
            lblPhongChon.Text = $"Phòng {_phongChon.SoPhong} - {_phongChon.KhachHang}";
            TaiDichVuDaDung();
        }

        private void TaiDichVuDaDung()
        {
            if (_phongChon == null) return;
            try
            {
                var ds = _service.LayDichVuDaDung(_phongChon.MaCTDP);
                dgvDaDung.DataSource = ds;
                lblTongDV.Text = $"Tổng dịch vụ: {ds.Sum(x => x.ThanhTien):N0} đ";
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void cboDichVu_SelectedIndexChanged(object sender, EventArgs e)
        {
            ItemDichVu? dv = cboDichVu.SelectedItem as ItemDichVu;
            if (dv != null)
                lblDonGia.Text = $"Đơn giá: {dv.DonGia:N0} đ / {dv.DonViTinh}";
        }

        private void btnThemDV_Click(object sender, EventArgs e)
        {
            if (_phongChon == null)
            {
                ThongBao.CanhBao("Vui lòng chọn phòng ở bảng bên trái.");
                return;
            }
            if (cboDichVu.SelectedValue is not int maDV)
            {
                ThongBao.CanhBao("Vui lòng chọn dịch vụ.");
                return;
            }
            try
            {
                _service.ThemSuDung(_phongChon.MaCTDP, maDV, (int)numSoLuong.Value);
                numSoLuong.Value = 1;
                TaiDichVuDaDung();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnXoaDV_Click(object sender, EventArgs e)
        {
            SuDungDichVuDTO? dong = null;
            if (dgvDaDung.CurrentRow != null) dong = dgvDaDung.CurrentRow.DataBoundItem as SuDungDichVuDTO;
            if (dong == null)
            {
                ThongBao.CanhBao("Vui lòng chọn dòng dịch vụ cần xóa.");
                return;
            }
            if (!ThongBao.XacNhan($"Xóa \"{dong.TenDV}\" x{dong.SoLuong} khỏi phòng?")) return;
            try
            {
                _service.XoaSuDung(dong.MaSDDV);
                TaiDichVuDaDung();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }
    }
}
