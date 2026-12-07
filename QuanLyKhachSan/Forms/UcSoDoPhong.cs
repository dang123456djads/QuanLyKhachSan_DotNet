using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>
    /// Sơ đồ phòng (trang chủ): mỗi phòng là 1 ô màu theo trạng thái.
    /// Bấm vào ô để đổi trạng thái (dọn xong, bảo trì).
    /// Phụ trách: Nguyên
    /// </summary>
    public partial class UcSoDoPhong : UserControl
    {
        private readonly PhongService _service = new();
        private List<PhongSoDoDTO> _dsPhong = new();
        private PhongSoDoDTO? _phongDangChon;

        private static readonly Dictionary<string, Color> MauTrangThai = new()
        {
            [TTPhong.Trong] = Color.FromArgb(34, 197, 94),
            [TTPhong.DangO] = Color.FromArgb(239, 68, 68),
            [TTPhong.DonDep] = Color.FromArgb(245, 158, 11),
            [TTPhong.BaoTri] = Color.FromArgb(107, 114, 128)
        };

        public UcSoDoPhong()
        {
            InitializeComponent();
        }

        private void UcSoDoPhong_Load(object sender, EventArgs e)
        {
            if (DesignMode) return;
            TaiDuLieu();
        }

        private void TaiDuLieu()
        {
            try
            {
                _dsPhong = _service.LaySoDoPhong();

                // Lần đầu: đổ danh sách tầng vào ComboBox
                if (cboTang.Items.Count == 0)
                {
                    cboTang.Items.Add("Tất cả tầng");
                    foreach (int tang in _dsPhong.Select(p => p.Tang).Distinct().OrderBy(t => t))
                        cboTang.Items.Add("Tầng " + tang);
                    cboTang.SelectedIndex = 0;   // sẽ gọi VeSoDo() qua sự kiện SelectedIndexChanged
                }
                else
                {
                    VeSoDo();
                }

                var dem = _service.DemTheoTrangThai();
                lblTrong.Text = $"Trống: {dem.GetValueOrDefault(TTPhong.Trong)}";
                lblDangO.Text = $"Đang ở: {dem.GetValueOrDefault(TTPhong.DangO)}";
                lblDonDep.Text = $"Đang dọn: {dem.GetValueOrDefault(TTPhong.DonDep)}";
                lblBaoTri.Text = $"Bảo trì: {dem.GetValueOrDefault(TTPhong.BaoTri)}";
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private const int O_RONG = 160, O_CAO = 92, KHOANG_CACH = 12, LE = 16;

        /// <summary>Vẽ lại các ô phòng: mỗi tầng 1 tiêu đề + các ô xếp hàng ngang, hết chỗ thì xuống dòng.</summary>
        private void VeSoDo()
        {
            pnlSoDo.SuspendLayout();
            pnlSoDo.AutoScrollPosition = new Point(0, 0);
            foreach (Control c in pnlSoDo.Controls.Cast<Control>().ToList()) c.Dispose();
            pnlSoDo.Controls.Clear();

            var ds = cboTang.SelectedIndex <= 0
                ? _dsPhong
                : _dsPhong.Where(p => "Tầng " + p.Tang == cboTang.Text).ToList();

            int rongToiDa = Math.Max(pnlSoDo.ClientSize.Width - 2 * LE, O_RONG);
            int y = 8;

            // [LINQ - Nhóm] nhóm các phòng theo tầng
            foreach (var nhomTang in ds.GroupBy(p => p.Tang).OrderBy(g => g.Key))
            {
                pnlSoDo.Controls.Add(new Label
                {
                    Text = "TẦNG " + nhomTang.Key,
                    Location = new Point(LE, y),
                    Size = new Size(300, 28),
                    Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                    ForeColor = Color.FromArgb(55, 65, 81),
                    TextAlign = ContentAlignment.MiddleLeft
                });
                y += 32;

                int x = LE;
                foreach (var phong in nhomTang)
                {
                    if (x + O_RONG > LE + rongToiDa)
                    {
                        x = LE;
                        y += O_CAO + KHOANG_CACH;
                    }
                    var o = TaoOPhong(phong);
                    o.Location = new Point(x, y);
                    pnlSoDo.Controls.Add(o);
                    x += O_RONG + KHOANG_CACH;
                }
                y += O_CAO + 20;
            }
            pnlSoDo.ResumeLayout();
        }

        private void pnlSoDo_Resize(object? sender, EventArgs e)
        {
            if (_dsPhong.Count > 0) VeSoDo();
        }

        private Button TaoOPhong(PhongSoDoDTO phong)
        {
            string dongCuoi = phong.TenKhach ?? HienThi.Ten(HienThi.TrangThaiPhong, phong.TrangThai);
            var btn = new Button
            {
                Size = new Size(O_RONG, O_CAO),
                FlatStyle = FlatStyle.Flat,
                BackColor = MauTrangThai.GetValueOrDefault(phong.TrangThai, Color.Gray),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F),
                Cursor = Cursors.Hand,
                Text = $"{phong.SoPhong}\n{phong.TenLoai}\n{dongCuoi}",
                Tag = phong
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += OPhong_Click;
            return btn;
        }

        private void OPhong_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not PhongSoDoDTO phong) return;
            _phongDangChon = phong;

            bool duocSua = Session.CoQuyen(VaiTroNV.Admin, VaiTroNV.LeTan);
            mnuTenPhong.Text = $"Phòng {phong.SoPhong} - {HienThi.Ten(HienThi.TrangThaiPhong, phong.TrangThai)}";
            mnuDonXong.Enabled = duocSua && phong.TrangThai == TTPhong.DonDep;
            mnuBaoTri.Enabled = duocSua && (phong.TrangThai == TTPhong.Trong || phong.TrangThai == TTPhong.DonDep);
            mnuHetBaoTri.Enabled = duocSua && phong.TrangThai == TTPhong.BaoTri;
            cmsPhong.Show(btn, new Point(0, btn.Height));
        }

        private void DoiTrangThai(string trangThaiMoi)
        {
            if (_phongDangChon == null) return;
            try
            {
                _service.CapNhatTrangThai(_phongDangChon.MaPhong, trangThaiMoi);
                TaiDuLieu();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
            }
        }

        private void mnuDonXong_Click(object sender, EventArgs e) => DoiTrangThai(TTPhong.Trong);

        private void mnuBaoTri_Click(object sender, EventArgs e)
        {
            if (_phongDangChon != null && ThongBao.XacNhan($"Chuyển phòng {_phongDangChon.SoPhong} sang Bảo trì?"))
                DoiTrangThai(TTPhong.BaoTri);
        }

        private void mnuHetBaoTri_Click(object sender, EventArgs e) => DoiTrangThai(TTPhong.Trong);

        private void cboTang_SelectedIndexChanged(object sender, EventArgs e) => VeSoDo();

        private void btnLamMoi_Click(object sender, EventArgs e) => TaiDuLieu();
    }
}
