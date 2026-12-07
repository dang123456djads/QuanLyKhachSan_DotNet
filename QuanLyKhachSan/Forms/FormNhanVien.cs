using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Quản lý nhân viên / tài khoản (chỉ Quản lý). Phụ trách: Đăng</summary>
    public partial class FormNhanVien : Form
    {
        private readonly NhanVienService _service = new();
        private int _maDangChon;

        public FormNhanVien()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvNhanVien);
        }

        private void FormNhanVien_Load(object sender, EventArgs e)
        {
            HienThi.DoVaoCombo(cboVaiTro, HienThi.VaiTro);
            HienThi.DoVaoCombo(cboLocVaiTro, HienThi.VaiTro, "-- Tất cả vai trò --");
            LamMoiForm();
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                dgvNhanVien.DataSource = _service.LayDanhSach(txtTimKiem.Text, cboLocVaiTro.SelectedValue as string);
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void LamMoiForm()
        {
            _maDangChon = 0;
            txtHoTen.Clear();
            txtTenDangNhap.Clear();
            txtMatKhau.Clear();
            txtSDT.Clear();
            cboVaiTro.SelectedValue = VaiTroNV.LeTan;
            chkDangLam.Checked = true;
            dgvNhanVien.ClearSelection();
            txtHoTen.Focus();
        }

        private ItemNhanVien DocForm() => new()
        {
            MaNV = _maDangChon,
            HoTen = txtHoTen.Text,
            TenDangNhap = txtTenDangNhap.Text,
            VaiTro = cboVaiTro.SelectedValue as string ?? "",
            SDT = txtSDT.Text,
            TrangThai = chkDangLam.Checked
        };

        private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var nv = GiaoDien.DongDangChon<NhanVienDTO>(dgvNhanVien);
            if (nv == null) return;
            _maDangChon = nv.MaNV;
            txtHoTen.Text = nv.HoTen;
            txtTenDangNhap.Text = nv.TenDangNhap;
            txtMatKhau.Clear();
            cboVaiTro.SelectedValue = nv.VaiTroMa;
            txtSDT.Text = nv.SDT;
            chkDangLam.Checked = nv.TrangThai;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var nv = DocForm();
                nv.MaNV = 0;
                _service.Them(nv, txtMatKhau.Text);
                ThongBao.ThanhCong($"Thêm nhân viên {nv.HoTen} thành công.");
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
                ThongBao.CanhBao("Vui lòng chọn nhân viên cần sửa trong bảng.");
                return;
            }
            try
            {
                _service.Sua(DocForm(), txtMatKhau.Text, Session.MaNV);
                ThongBao.ThanhCong("Cập nhật nhân viên thành công.");
                txtMatKhau.Clear();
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
                ThongBao.CanhBao("Vui lòng chọn nhân viên cần xóa trong bảng.");
                return;
            }
            if (!ThongBao.XacNhan($"Bạn có chắc muốn xóa nhân viên \"{txtHoTen.Text}\"?")) return;
            try
            {
                _service.Xoa(_maDangChon, Session.MaNV);
                ThongBao.ThanhCong("Đã xóa nhân viên.");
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

        private void btnXuatExcel_Click(object sender, EventArgs e) => XuatExcel.TuLuoi(dgvNhanVien, "NhanVien");
    }
}
