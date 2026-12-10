using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Quản lý khách hàng: thêm/sửa/xóa, tìm theo tên/CCCD/SĐT + quốc tịch, sắp xếp.
    /// Form này cũng được mở dạng hộp thoại từ màn hình Đặt phòng (nút "Khách mới").
    /// Phụ trách: Khánh
    /// </summary>
    public partial class FormKhachHang : Form
    {
        private readonly KhachHangService _service = new();
        private int _maDangChon;
        private int _maKHVuaThem;

        /// <summary>Mã khách vừa thêm (để màn hình Đặt phòng tự chọn khách đó).</summary>
        public int MaKHVuaThem
        {
            get { return _maKHVuaThem; }
        }

        public FormKhachHang()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvKhachHang);
        }

        private void FormKhachHang_Load(object sender, EventArgs e)
        {
            cboSapXep.DisplayMember = "Value";
            cboSapXep.ValueMember = "Key";
            cboSapXep.DataSource = new List<KeyValuePair<string, string>>
            {
                new("MoiNhat", "Sắp xếp: Mới thêm"),
                new("TenAZ", "Sắp xếp: Tên A-Z"),
                new("LuuTruNhieu", "Sắp xếp: Lưu trú nhiều")
            };
            TaiQuocTich();
            LamMoiForm();
            TaiDuLieu();
        }

        private void TaiQuocTich()
        {
            try
            {
                var ds = _service.LayDanhSachQuocTich();
                if (!ds.Contains("Việt Nam")) ds.Insert(0, "Việt Nam");

                cboQuocTich.Items.Clear();
                foreach (string qt in ds) cboQuocTich.Items.Add(qt);

                var dsLoc = new List<string> { "-- Tất cả quốc tịch --" };
                dsLoc.AddRange(ds);
                cboLocQuocTich.DataSource = dsLoc;
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void TaiDuLieu()
        {
            try
            {
                string? quocTich = cboLocQuocTich.SelectedIndex > 0 ? cboLocQuocTich.Text : null;
                string sapXep = "MoiNhat";
                if (cboSapXep.SelectedValue != null) sapXep = (string)cboSapXep.SelectedValue;
                dgvKhachHang.DataSource = _service.LayDanhSach(txtTimKiem.Text, quocTich, sapXep);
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
            txtCCCD.Clear();
            txtSDT.Clear();
            txtEmail.Clear();
            cboQuocTich.Text = "Việt Nam";
            dtpNgaySinh.Value = new DateTime(1995, 1, 1);
            dtpNgaySinh.Checked = false;
            cboGioiTinh.SelectedIndex = 0;
            dgvKhachHang.ClearSelection();
            txtHoTen.Focus();
        }

        private ItemKhachHang DocForm()
        {
            ItemKhachHang kh = new ItemKhachHang();
            kh.MaKH = _maDangChon;
            kh.HoTen = txtHoTen.Text;
            kh.CCCD = txtCCCD.Text;
            kh.SDT = txtSDT.Text;
            kh.Email = txtEmail.Text;
            if (dtpNgaySinh.Checked) kh.NgaySinh = dtpNgaySinh.Value.Date;
            if (cboGioiTinh.Text != "") kh.GioiTinh = cboGioiTinh.Text;
            kh.QuocTich = cboQuocTich.Text;
            return kh;
        }

        private void dgvKhachHang_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            KhachHangDTO? kh = null;
            if (dgvKhachHang.CurrentRow != null) kh = dgvKhachHang.CurrentRow.DataBoundItem as KhachHangDTO;
            if (kh == null) return;
            _maDangChon = kh.MaKH;
            txtHoTen.Text = kh.HoTen;
            txtCCCD.Text = kh.CCCD;
            txtSDT.Text = kh.SDT;
            txtEmail.Text = kh.Email;
            cboQuocTich.Text = kh.QuocTich;
            dtpNgaySinh.Checked = kh.NgaySinh.HasValue;
            if (kh.NgaySinh.HasValue) dtpNgaySinh.Value = kh.NgaySinh.Value;
            if (kh.GioiTinh == null) cboGioiTinh.SelectedItem = "";
            else cboGioiTinh.SelectedItem = kh.GioiTinh;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var kh = DocForm();
                kh.MaKH = 0;
                _maKHVuaThem = _service.Them(kh);
                ThongBao.ThanhCong($"Thêm khách hàng {kh.HoTen} thành công.");

                // Nếu đang mở dạng hộp thoại từ màn hình Đặt phòng thì đóng lại luôn
                if (Modal)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                    return;
                }
                LamMoiForm();
                TaiQuocTich();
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
                ThongBao.CanhBao("Vui lòng chọn khách hàng cần sửa trong bảng.");
                return;
            }
            try
            {
                _service.Sua(DocForm());
                ThongBao.ThanhCong("Cập nhật thông tin khách hàng thành công.");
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
                ThongBao.CanhBao("Vui lòng chọn khách hàng cần xóa trong bảng.");
                return;
            }
            if (!ThongBao.XacNhan($"Bạn có chắc muốn xóa khách hàng \"{txtHoTen.Text}\"?")) return;
            try
            {
                _service.Xoa(_maDangChon);
                ThongBao.ThanhCong("Đã xóa khách hàng.");
                LamMoiForm();
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void btnLichSu_Click(object sender, EventArgs e)
        {
            if (_maDangChon == 0)
            {
                ThongBao.CanhBao("Vui lòng chọn khách hàng trong bảng.");
                return;
            }
            using var f = new FormLichSuKhach(_maDangChon, txtHoTen.Text);
            f.ShowDialog(this);
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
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
