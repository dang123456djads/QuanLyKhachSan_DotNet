using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Đặt phòng: chọn khách, khoảng ngày, tìm phòng trống (gọi PhongService của Nguyên),
    /// chọn 1 hoặc nhiều phòng, nhập tiền cọc rồi lưu phiếu.
    /// Phụ trách: Khánh
    /// </summary>
    public partial class FormDatPhong : Form
    {
        private readonly DatPhongService _datPhongService = new();
        private readonly PhongService _phongService = new();
        private readonly KhachHangService _khachService = new();
        private List<PhongTrongDTO> _dsPhongTrong = new();

        public FormDatPhong()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvPhongTrong);
            dgvPhongTrong.ReadOnly = false;   // cho phép tick cột "Chọn"
        }

        private void FormDatPhong_Load(object sender, EventArgs e)
        {
            dtpNgayNhan.MinDate = DateTime.Today;
            dtpNgayNhan.Value = DateTime.Today;
            dtpNgayTra.Value = DateTime.Today.AddDays(1);
            try
            {
                TaiKhachHang();
                var dsLoai = new List<ItemLoaiPhong> { new() { MaLoaiPhong = 0, TenLoai = "-- Tất cả loại --" } };
                dsLoai.AddRange(new LoaiPhongService().LayTatCa());
                cboLoaiPhong.DisplayMember = "TenLoai";
                cboLoaiPhong.ValueMember = "MaLoaiPhong";
                cboLoaiPhong.DataSource = dsLoai;
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void TaiKhachHang(int? chonMaKH = null)
        {
            cboKhachHang.DisplayMember = "HienThi";
            cboKhachHang.ValueMember = "MaKH";
            cboKhachHang.DataSource = _khachService.LayChoCombo();
            if (chonMaKH.HasValue) cboKhachHang.SelectedValue = chonMaKH.Value;
            else BoChonKhach();
        }

        /// <summary>
        /// Bỏ chọn khách để lần đặt sau lễ tân phải chọn lại, tránh đặt nhầm cho khách trước.
        /// ComboBox gắn DataSource có lỗi đã biết của WinForms: gán SelectedIndex = -1 một lần
        /// thì CurrencyManager vẫn giữ dòng cũ và ô lại nhảy về khách đầu danh sách,
        /// nên phải gán 2 lần và xóa chữ đang gõ trong ô.
        /// </summary>
        private void BoChonKhach()
        {
            cboKhachHang.SelectedIndex = -1;
            cboKhachHang.SelectedIndex = -1;
            cboKhachHang.Text = "";
        }

        private void btnKhachMoi_Click(object sender, EventArgs e)
        {
            using var f = new FormKhachHang();
            if (f.ShowDialog(this) == DialogResult.OK && f.MaKHVuaThem > 0)
            {
                try { TaiKhachHang(f.MaKHVuaThem); }
                catch (Exception ex) { ThongBao.XuLyLoi(ex); }
            }
        }

        private void btnTimPhong_Click(object sender, EventArgs e)
        {
            try
            {
                int? maLoai = cboLoaiPhong.SelectedValue is int ma && ma > 0 ? ma : null;

                // Gọi sang phần của Nguyên
                _dsPhongTrong = _phongService.TimPhongTrong(dtpNgayNhan.Value, dtpNgayTra.Value, maLoai, (int)numSoNguoi.Value);
                dgvPhongTrong.DataSource = _dsPhongTrong;

                // Chỉ cột "Chọn" được sửa
                foreach (DataGridViewColumn cot in dgvPhongTrong.Columns)
                    cot.ReadOnly = cot.DataPropertyName != "Chon";
                DataGridViewColumn? cotChon = dgvPhongTrong.Columns["Chon"];
                if (cotChon != null) cotChon.FillWeight = 40;

                if (_dsPhongTrong.Count == 0) ThongBao.CanhBao("Không còn phòng trống phù hợp trong khoảng ngày này.");
                CapNhatTamTinh();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        /// <summary>Đổi ngày thì kết quả tìm cũ không còn đúng -> xóa để tìm lại.</summary>
        private void dtpNgay_ValueChanged(object sender, EventArgs e)
        {
            if (_dsPhongTrong.Count == 0) return;
            _dsPhongTrong = new List<PhongTrongDTO>();
            dgvPhongTrong.DataSource = null;
            CapNhatTamTinh();
        }

        // Tick checkbox thì ghi nhận ngay (không cần rời ô)
        private void dgvPhongTrong_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dgvPhongTrong.IsCurrentCellDirty) dgvPhongTrong.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgvPhongTrong_CellValueChanged(object sender, DataGridViewCellEventArgs e)

        {

            CapNhatTamTinh();

        }

        private void CapNhatTamTinh()
        {
            // [LINQ - Lọc + Tổng hợp trong bộ nhớ] các phòng đang được tick
            var dsChon = _dsPhongTrong.Where(p => p.Chon).ToList();
            int soDem = Math.Max(0, (dtpNgayTra.Value.Date - dtpNgayNhan.Value.Date).Days);
            decimal tong = dsChon.Sum(p => p.GiaTheoDem) * soDem;

            lblTamTinh.Text = dsChon.Count == 0
                ? "Chưa chọn phòng"
                : $"Đã chọn {dsChon.Count} phòng: {string.Join(", ", dsChon.Select(p => p.SoPhong))}\n" +
                  $"Số đêm: {soDem}\n" +
                  $"Tạm tính: {tong:N0} đ";
        }

        private void btnDatPhong_Click(object sender, EventArgs e)
        {
            if (cboKhachHang.SelectedValue is not int maKH)
            {
                ThongBao.CanhBao("Vui lòng chọn khách hàng (hoặc bấm \"+ Khách mới\").");
                cboKhachHang.Focus();
                return;
            }
            var dsChon = _dsPhongTrong.Where(p => p.Chon).ToList();
            if (dsChon.Count == 0)
            {
                ThongBao.CanhBao("Vui lòng tìm và chọn ít nhất 1 phòng.");
                return;
            }

            string xacNhan = $"Đặt {dsChon.Count} phòng ({string.Join(", ", dsChon.Select(p => p.SoPhong))})\n" +
                             $"cho khách: {cboKhachHang.Text}\n" +
                             $"từ {dtpNgayNhan.Value:dd/MM/yyyy} đến {dtpNgayTra.Value:dd/MM/yyyy}\n" +
                             $"Tiền cọc: {numTienCoc.Value:N0} đ\n\nXác nhận đặt phòng?";
            if (!ThongBao.XacNhan(xacNhan)) return;

            try
            {
                int maPhieu = _datPhongService.TaoDatPhong(Session.MaNV, maKH, dtpNgayNhan.Value, dtpNgayTra.Value,
                    dsChon.Select(p => p.MaPhong).ToList(), numTienCoc.Value, txtGhiChu.Text);
                ThongBao.ThanhCong($"Đặt phòng thành công!\nMã phiếu: {maPhieu}");

                // Làm mới màn hình cho lần đặt tiếp theo
                _dsPhongTrong = new List<PhongTrongDTO>();
                dgvPhongTrong.DataSource = null;
                numTienCoc.Value = 0;
                txtGhiChu.Clear();
                BoChonKhach();
                CapNhatTamTinh();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void lblHuongDan_Click(object sender, EventArgs e)
        {

        }
    }
}
