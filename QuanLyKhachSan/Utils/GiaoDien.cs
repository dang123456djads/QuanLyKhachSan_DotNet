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
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 36;
            dgv.AlternatingRowsDefaultCellStyle.BackColor = MauNen;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
            dgv.DefaultCellStyle.SelectionForeColor = Color.Black;
            dgv.RowTemplate.Height = 30;
            dgv.DataBindingComplete += (s, e) => DinhDangCot(dgv);
        }

        /// <summary>Định dạng cột theo kiểu dữ liệu: tiền có dấu phân cách, ngày dd/MM/yyyy.</summary>
        public static void DinhDangCot(DataGridView dgv)
        {
            foreach (DataGridViewColumn cot in dgv.Columns)
            {
                if (cot.ValueType == null) continue;
                Type kieu = Nullable.GetUnderlyingType(cot.ValueType) ?? cot.ValueType;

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

        /// <summary>Lấy đối tượng DTO của dòng đang chọn trong bảng (null nếu chưa chọn).</summary>
        public static T? DongDangChon<T>(DataGridView dgv) where T : class
            => dgv.CurrentRow?.DataBoundItem as T;
    }
}
