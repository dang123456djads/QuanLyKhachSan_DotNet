namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Định dạng giao diện dùng chung cho các DataGridView để bố cục nhất quán.
    /// Phụ trách: Nguyên
    /// </summary>
    public static class GiaoDien
    {
        public static readonly Color MauChinh = Color.FromArgb(37, 99, 235);
        public static readonly Color MauNen = Color.FromArgb(243, 246, 252);

        /// <summary>Thiết lập kiểu hiển thị chuẩn cho bảng: chọn cả dòng, chỉ đọc, header màu xanh...</summary>
        public static void DinhDangLuoi(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = MauChinh;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = MauChinh;   // ô tiêu đề không đổi màu khi được chọn
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;
            dgv.DefaultCellStyle.BackColor = Color.White;                      // mọi dòng cùng một màu nền
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.RowTemplate.Height = 30;
            dgv.DataBindingComplete += Dgv_DataBindingComplete;
        }

        // Mỗi lần bảng được gán dữ liệu mới thì định dạng lại các cột
        private static void Dgv_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            DataGridView? dgv = sender as DataGridView;
            if (dgv != null) DinhDangCot(dgv);
        }

        /// <summary>Định dạng cột theo kiểu dữ liệu: tiền có dấu phân cách, ngày dd/MM/yyyy.</summary>
        public static void DinhDangCot(DataGridView dgv)
        {
            foreach (DataGridViewColumn cot in dgv.Columns)
            {
                if (cot.ValueType == null) continue;
                Type kieu = cot.ValueType;
                // Cột kiểu decimal? / DateTime? thì lấy kiểu bên trong (decimal / DateTime)
                Type? kieuBenTrong = Nullable.GetUnderlyingType(kieu);
                if (kieuBenTrong != null) kieu = kieuBenTrong;

                if (kieu == typeof(decimal))
                {
                    cot.DefaultCellStyle.Format = "N0";
                    cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (kieu == typeof(double))
                {
                    cot.DefaultCellStyle.Format = "N1";
                    cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (kieu == typeof(int))
                {
                    cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
                else if (kieu == typeof(DateTime))
                {
                    // Quy ước: thuộc tính bắt đầu bằng "ThoiGian" thì hiện cả giờ
                    cot.DefaultCellStyle.Format = cot.DataPropertyName.StartsWith("ThoiGian") ? "dd/MM/yyyy HH:mm" : "dd/MM/yyyy";
                    cot.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                }
            }
        }
    }
}
