using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Quản lý danh mục dịch vụ. Phụ trách: Đăng</summary>
    public partial class FormDichVu : Form
    {
        private readonly DichVuService _service = new();
        private int _maDangChon;

        public FormDichVu()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvDichVu);
        }

        private void FormDichVu_Load(object sender, EventArgs e)
        {
            LamMoiForm();
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                dgvDichVu.DataSource = _service.LayDanhSach(txtTimKiem.Text, chkChiDangKD.Checked);
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void LamMoiForm()
        {
            _maDangChon = 0;
            txtTenDV.Clear();
            txtDonViTinh.Clear();
            numDonGia.Value = 0;
            chkKinhDoanh.Checked = true;
            dgvDichVu.ClearSelection();
            txtTenDV.Focus();
        }

        private ItemDichVu DocForm() => new()
        {
            MaDV = _maDangChon,
            TenDV = txtTenDV.Text,
            DonViTinh = txtDonViTinh.Text,
            DonGia = numDonGia.Value,
            TrangThai = chkKinhDoanh.Checked
        };

        private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var dv = GiaoDien.DongDangChon<DichVuDTO>(dgvDichVu);
            if (dv == null) return;
            _maDangChon = dv.MaDV;
            txtTenDV.Text = dv.TenDV;
            txtDonViTinh.Text = dv.DonViTinh;
            numDonGia.Value = Math.Min(dv.DonGia, numDonGia.Maximum);
            chkKinhDoanh.Checked = dv.TrangThai;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var dv = DocForm();
                dv.MaDV = 0;
                _service.Them(dv);
                ThongBao.ThanhCong($"Thêm dịch vụ {dv.TenDV} thành công.");
                LamMoiForm();
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (_maDangChon == 0)
            {
                ThongBao.CanhBao("Vui lòng chọn dịch vụ cần sửa trong bảng.");
                return;
            }
            try
            {
                _service.Sua(DocForm());
                ThongBao.ThanhCong("Cập nhật dịch vụ thành công.");
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_maDangChon == 0)
            {
                ThongBao.CanhBao("Vui lòng chọn dịch vụ cần xóa trong bảng.");
                return;
            }
            if (!ThongBao.XacNhan($"Bạn có chắc muốn xóa dịch vụ \"{txtTenDV.Text}\"?")) return;
            try
            {
                _service.Xoa(_maDangChon);
                ThongBao.ThanhCong("Đã xóa dịch vụ.");
                LamMoiForm();
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LamMoiForm();
            TaiDuLieu();
        }

        private void btnTim_Click(object sender, EventArgs e) => TaiDuLieu();

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { TaiDuLieu(); e.SuppressKeyPress = true; }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e) => XuatExcel.TuLuoi(dgvDichVu, "DichVu");
    }
}
