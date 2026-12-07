using System.Drawing.Drawing2D;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Control vẽ biểu đồ cột đơn giản bằng GDI+ (không cần cài thêm thư viện).
    /// Kéo thả được từ Toolbox sau khi build. Gọi DatDuLieu(...) để vẽ.
    /// </summary>
    public class BieuDoCot : Control
    {
        private List<(string Nhan, double GiaTri)> _duLieu = new();
        private string _tieuDe = "";
        private Color _mauCot = Color.FromArgb(37, 99, 235);

        public BieuDoCot()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);
        }

        /// <summary>Gán dữ liệu (nhãn, giá trị) và tiêu đề rồi vẽ lại biểu đồ.</summary>
        public void DatDuLieu(IEnumerable<(string Nhan, double GiaTri)> duLieu, string tieuDe, Color? mauCot = null)
        {
            _duLieu = duLieu.ToList();
            _tieuDe = tieuDe;
            if (mauCot.HasValue) _mauCot = mauCot.Value;
            Invalidate();
        }

        /// <summary>Rút gọn số lớn: 1.500.000 -> 1,5tr; 2.000.000.000 -> 2 tỷ.</summary>
        private static string RutGon(double v)
        {
            if (Math.Abs(v) >= 1e9) return (v / 1e9).ToString("0.#") + " tỷ";
            if (Math.Abs(v) >= 1e6) return (v / 1e6).ToString("0.#") + "tr";
            if (Math.Abs(v) >= 1e3 && v % 1 == 0 && v >= 10000) return (v / 1e3).ToString("0.#") + "k";
            return v.ToString("0.#");
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using var fontTieuDe = new Font("Segoe UI", 11F, FontStyle.Bold);
            using var butChu = new SolidBrush(Color.FromArgb(55, 65, 81));
            using var butMo = new SolidBrush(Color.FromArgb(107, 114, 128));
            using var butLuoi = new Pen(Color.FromArgb(229, 231, 235));

            g.DrawString(_tieuDe, fontTieuDe, butChu, 10, 8);

            if (_duLieu.Count == 0)
            {
                g.DrawString("Chưa có dữ liệu", Font, butMo, Width / 2f - 45, Height / 2f);
                return;
            }

            // Vùng vẽ
            int trai = 60, tren = 45, phai = 15, duoi = 45;
            var vung = new Rectangle(trai, tren, Width - trai - phai, Height - tren - duoi);
            if (vung.Width <= 10 || vung.Height <= 10) return;

            double max = Math.Max(_duLieu.Max(d => d.GiaTri), 1);

            // 5 đường lưới ngang + nhãn trục Y
            for (int i = 0; i <= 5; i++)
            {
                float y = vung.Bottom - vung.Height * i / 5f;
                g.DrawLine(butLuoi, vung.Left, y, vung.Right, y);
                string nhan = RutGon(max * i / 5);
                var kt = g.MeasureString(nhan, Font);
                g.DrawString(nhan, Font, butMo, vung.Left - kt.Width - 4, y - kt.Height / 2);
            }

            // Các cột
            float oRong = vung.Width / (float)_duLieu.Count;
            float cotRong = Math.Min(oRong * 0.6f, 60);
            using var butCot = new SolidBrush(_mauCot);
            var canGiua = new StringFormat { Alignment = StringAlignment.Center };

            for (int i = 0; i < _duLieu.Count; i++)
            {
                var (nhan, giaTri) = _duLieu[i];
                float cao = (float)(vung.Height * giaTri / max);
                float x = vung.Left + oRong * i + (oRong - cotRong) / 2;
                float y = vung.Bottom - cao;
                g.FillRectangle(butCot, x, y, cotRong, cao);

                // Giá trị trên đầu cột
                if (giaTri > 0)
                    g.DrawString(RutGon(giaTri), Font, butChu, new RectangleF(x - 20, y - 18, cotRong + 40, 18), canGiua);

                // Nhãn dưới cột
                g.DrawString(nhan, Font, butChu, new RectangleF(vung.Left + oRong * i, vung.Bottom + 4, oRong, duoi - 6), canGiua);
            }
        }
    }
}
