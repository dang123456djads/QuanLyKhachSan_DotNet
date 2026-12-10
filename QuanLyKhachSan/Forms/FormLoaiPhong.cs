using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Quản lý loại phòng. Phụ trách: Nguyên</summary>
    public partial class FormLoaiPhong : Form
    {
        private readonly LoaiPhongService _service = new();
        private int _maDangChon;   // 0 = chưa chọn dòng nào

        public FormLoaiPhong()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvLoaiPhong);
        }

        private void FormLoaiPhong_Load(object sender, EventArgs e)
        {
            LamMoiForm();
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                dgvLoaiPhong.DataSource = _service.LayDanhSach(txtTimKiem.Text);
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void LamMoiForm()
        {
            _maDangChon = 0;
            txtTenLoai.Clear();
            numGia.Value = 500000;
            numSoNguoi.Value = 2;
            txtMoTa.Clear();
            dgvLoaiPhong.ClearSelection();
            txtTenLoai.Focus();
        }

        private ItemLoaiPhong DocForm()
        {
            ItemLoaiPhong loai = new ItemLoaiPhong();
            loai.MaLoaiPhong = _maDangChon;
            loai.TenLoai = txtTenLoai.Text;
            loai.GiaTheoDem = numGia.Value;
            loai.SoNguoiToiDa = (int)numSoNguoi.Value;
            if (txtMoTa.Text.Trim() != "") loai.MoTa = txtMoTa.Text.Trim();
            return loai;
        }

        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            LoaiPhongDTO? dong = null;
            if (dgvLoaiPhong.CurrentRow != null) dong = dgvLoaiPhong.CurrentRow.DataBoundItem as LoaiPhongDTO;
            if (dong == null) return;
            _maDangChon = dong.MaLoaiPhong;
            txtTenLoai.Text = dong.TenLoai;
            numGia.Value = Math.Min(dong.GiaTheoDem, numGia.Maximum);
            numSoNguoi.Value = dong.SoNguoiToiDa;
            txtMoTa.Text = dong.MoTa;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var loai = DocForm();
                loai.MaLoaiPhong = 0;
                _service.Them(loai);
                ThongBao.ThanhCong("Thêm loại phòng thành công.");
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
                ThongBao.CanhBao("Vui lòng chọn loại phòng cần sửa trong bảng.");
                return;
            }
            try
            {
                _service.Sua(DocForm());
                ThongBao.ThanhCong("Cập nhật loại phòng thành công.\n(Giá mới chỉ áp dụng cho các lần đặt phòng sau.)");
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
                ThongBao.CanhBao("Vui lòng chọn loại phòng cần xóa trong bảng.");
                return;
            }
            if (!ThongBao.XacNhan($"Bạn có chắc muốn xóa loại phòng \"{txtTenLoai.Text}\"?")) return;
            try
            {
                _service.Xoa(_maDangChon);
                ThongBao.ThanhCong("Đã xóa loại phòng.");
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
            txtTimKiem.Clear();
            LamMoiForm();
            TaiDuLieu();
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
