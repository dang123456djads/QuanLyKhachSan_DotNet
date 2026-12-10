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

        /// <summary>Màu của ô phòng theo trạng thái.</summary>
        private Color LayMau(string trangThai)
        {
            if (trangThai == TTPhong.Trong) return Color.FromArgb(34, 197, 94);     // xanh lá
            if (trangThai == TTPhong.DangO) return Color.FromArgb(239, 68, 68);     // đỏ
            if (trangThai == TTPhong.DonDep) return Color.FromArgb(245, 158, 11);   // cam
            return Color.FromArgb(107, 114, 128);                                    // xám: bảo trì
        }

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

                lblTrong.Text = "Trống: " + _service.DemTheoTrangThai(TTPhong.Trong);
                lblDangO.Text = "Đang ở: " + _service.DemTheoTrangThai(TTPhong.DangO);
                lblDonDep.Text = "Đang dọn: " + _service.DemTheoTrangThai(TTPhong.DonDep);
                lblBaoTri.Text = "Bảo trì: " + _service.DemTheoTrangThai(TTPhong.BaoTri);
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
            // Xóa các ô cũ trước khi vẽ lại
            for (int i = pnlSoDo.Controls.Count - 1; i >= 0; i--)
            {
                pnlSoDo.Controls[i].Dispose();
            }
            pnlSoDo.Controls.Clear();

            List<PhongSoDoDTO> ds = _dsPhong;
            if (cboTang.SelectedIndex > 0)
                ds = _dsPhong.Where(p => "Tầng " + p.Tang == cboTang.Text).ToList();

            int rongToiDa = pnlSoDo.ClientSize.Width - 2 * LE;
            if (rongToiDa < O_RONG) rongToiDa = O_RONG;
            int y = 8;

            // [LINQ - Nhóm] nhóm các phòng theo tầng
            foreach (var nhomTang in ds.GroupBy(p => p.Tang).OrderBy(g => g.Key))
            {
                Label lblTang = new Label();
                lblTang.Text = "TẦNG " + nhomTang.Key;
                lblTang.Location = new Point(LE, y);
                lblTang.Size = new Size(300, 28);
                lblTang.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                lblTang.ForeColor = Color.FromArgb(55, 65, 81);
                lblTang.TextAlign = ContentAlignment.MiddleLeft;
                pnlSoDo.Controls.Add(lblTang);
                y += 32;

                int x = LE;
                foreach (var phong in nhomTang)
                {
                    if (x + O_RONG > LE + rongToiDa)
                    {
                        x = LE;
                        y += O_CAO + KHOANG_CACH;
                    }
                    Button o = TaoOPhong(phong);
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
            // Dòng cuối của ô: tên khách nếu đang có khách, không thì ghi trạng thái
            string dongCuoi = HienThi.Ten(HienThi.TrangThaiPhong, phong.TrangThai);
            if (phong.TenKhach != null) dongCuoi = phong.TenKhach;

            Button btn = new Button();
            btn.Size = new Size(O_RONG, O_CAO);
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = LayMau(phong.TrangThai);
            btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9.5F);
            btn.Cursor = Cursors.Hand;
            btn.Text = phong.SoPhong + "\n" + phong.TenLoai + "\n" + dongCuoi;
            btn.Tag = phong;   // gắn dữ liệu phòng vào nút để lúc bấm biết là phòng nào
            btn.FlatAppearance.BorderSize = 0;
            btn.Click += OPhong_Click;
            return btn;
        }

        private void OPhong_Click(object? sender, EventArgs e)
        {
            Button? btn = sender as Button;
            if (btn == null) return;
            PhongSoDoDTO? phong = btn.Tag as PhongSoDoDTO;
            if (phong == null) return;
            _phongDangChon = phong;

            bool duocSua = Session.LaAdmin || Session.LaLeTan;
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

        private void mnuDonXong_Click(object sender, EventArgs e)

        {

            DoiTrangThai(TTPhong.Trong);

        }

        private void mnuBaoTri_Click(object sender, EventArgs e)
        {
            if (_phongDangChon != null && ThongBao.XacNhan($"Chuyển phòng {_phongDangChon.SoPhong} sang Bảo trì?"))
                DoiTrangThai(TTPhong.BaoTri);
        }

        private void mnuHetBaoTri_Click(object sender, EventArgs e)

        {

            DoiTrangThai(TTPhong.Trong);

        }

        private void cboTang_SelectedIndexChanged(object sender, EventArgs e)

        {

            VeSoDo();

        }

        private void btnLamMoi_Click(object sender, EventArgs e)

        {

            TaiDuLieu();

        }
    }
}
