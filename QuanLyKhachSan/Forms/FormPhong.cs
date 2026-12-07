using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Quản lý phòng (dữ liệu chính): thêm/sửa/xóa, lọc, sắp xếp, phân trang.
    /// Phụ trách: Nguyên
    /// </summary>
    public partial class FormPhong : Form
    {
        private readonly PhongService _phongService = new();
        private readonly LoaiPhongService _loaiService = new();
        private int _maDangChon;
        private int _trang = 1;
        private int _tongTrang = 1;

        public FormPhong()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvPhong);
        }

        private void FormPhong_Load(object sender, EventArgs e)
        {
            try
            {
                var dsLoai = _loaiService.LayTatCa();
                cboLoaiPhong.DisplayMember = "TenLoai";
                cboLoaiPhong.ValueMember = "MaLoaiPhong";
                cboLoaiPhong.DataSource = dsLoai;

                var dsLoc = new List<ItemLoaiPhong> { new() { MaLoaiPhong = 0, TenLoai = "-- Tất cả loại --" } };
                dsLoc.AddRange(dsLoai);
                cboLocLoai.DisplayMember = "TenLoai";
                cboLocLoai.ValueMember = "MaLoaiPhong";
                cboLocLoai.DataSource = dsLoc;

                HienThi.DoVaoCombo(cboTrangThai, HienThi.TrangThaiPhong);
                HienThi.DoVaoCombo(cboLocTrangThai, HienThi.TrangThaiPhong, "-- Tất cả trạng thái --");

                cboSapXep.DisplayMember = "Value";
                cboSapXep.ValueMember = "Key";
                cboSapXep.DataSource = new List<KeyValuePair<string, string>>
                {
                    new("SoPhong", "Sắp xếp: Số phòng"),
                    new("Tang", "Sắp xếp: Tầng"),
                    new("GiaTang", "Sắp xếp: Giá tăng dần"),
                    new("GiaGiam", "Sắp xếp: Giá giảm dần")
                };

                // Chỉ Quản lý được thêm/sửa/xóa phòng
                btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = Session.LaAdmin;

                LamMoiForm();
                TaiDuLieu();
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
                var loc = new LocPhong
                {
                    TuKhoa = txtTimKiem.Text,
                    MaLoaiPhong = cboLocLoai.SelectedValue is int ma && ma > 0 ? ma : (int?)null,
                    TrangThai = cboLocTrangThai.SelectedValue as string,
                    SapXep = cboSapXep.SelectedValue as string ?? "SoPhong",
                    Trang = _trang
                };
                var kq = _phongService.LayDanhSach(loc);

                _tongTrang = Math.Max(1, (int)Math.Ceiling(kq.TongSo / (double)loc.KichThuocTrang));
                if (_trang > _tongTrang)
                {
                    _trang = _tongTrang;
                    TaiDuLieu();
                    return;
                }

                dgvPhong.DataSource = kq.DanhSach;
                lblTrang.Text = $"Trang {_trang}/{_tongTrang}";
                lblTongSo.Text = $"Tổng: {kq.TongSo} phòng";
                btnTruoc.Enabled = _trang > 1;
                btnSau.Enabled = _trang < _tongTrang;
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void LamMoiForm()
        {
            _maDangChon = 0;
            txtSoPhong.Clear();
            numTang.Value = 1;
            if (cboLoaiPhong.Items.Count > 0) cboLoaiPhong.SelectedIndex = 0;
            cboTrangThai.SelectedValue = TTPhong.Trong;
            txtGhiChu.Clear();
            dgvPhong.ClearSelection();
            txtSoPhong.Focus();
        }

        private ItemPhong DocForm() => new()
        {
            MaPhong = _maDangChon,
            SoPhong = txtSoPhong.Text,
            Tang = (int)numTang.Value,
            MaLoaiPhong = cboLoaiPhong.SelectedValue is int ma ? ma : 0,
            TrangThai = cboTrangThai.SelectedValue as string ?? TTPhong.Trong,
            GhiChu = string.IsNullOrWhiteSpace(txtGhiChu.Text) ? null : txtGhiChu.Text.Trim()
        };

        private void dgvPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var p = GiaoDien.DongDangChon<PhongDTO>(dgvPhong);
            if (p == null) return;
            _maDangChon = p.MaPhong;
            txtSoPhong.Text = p.SoPhong;
            numTang.Value = p.Tang;
            cboLoaiPhong.SelectedValue = p.MaLoaiPhong;
            cboTrangThai.SelectedValue = p.TrangThaiMa;
            txtGhiChu.Text = p.GhiChu;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var phong = DocForm();
                phong.MaPhong = 0;
                _phongService.Them(phong);
                ThongBao.ThanhCong($"Thêm phòng {phong.SoPhong} thành công.");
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
                ThongBao.CanhBao("Vui lòng chọn phòng cần sửa trong bảng.");
                return;
            }
            try
            {
                _phongService.Sua(DocForm());
                ThongBao.ThanhCong("Cập nhật phòng thành công.");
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
                ThongBao.CanhBao("Vui lòng chọn phòng cần xóa trong bảng.");
                return;
            }
            if (!ThongBao.XacNhan($"Bạn có chắc muốn xóa phòng {txtSoPhong.Text}?")) return;
            try
            {
                _phongService.Xoa(_maDangChon);
                ThongBao.ThanhCong("Đã xóa phòng.");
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

        private void btnTim_Click(object sender, EventArgs e)
        {
            _trang = 1;
            TaiDuLieu();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { btnTim_Click(sender, e); e.SuppressKeyPress = true; }
        }

        private void btnTruoc_Click(object sender, EventArgs e)
        {
            if (_trang > 1) { _trang--; TaiDuLieu(); }
        }

        private void btnSau_Click(object sender, EventArgs e)
        {
            if (_trang < _tongTrang) { _trang++; TaiDuLieu(); }
        }

        private void btnXuatExcel_Click(object sender, EventArgs e) => XuatExcel.TuLuoi(dgvPhong, "DanhSachPhong");
    }
}
