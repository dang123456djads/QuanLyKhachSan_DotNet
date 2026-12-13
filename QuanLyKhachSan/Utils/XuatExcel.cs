using ClosedXML.Excel;

namespace QuanLyKhachSan.Utils
{
    /// <summary>Xuất dữ liệu đang hiện trên DataGridView ra file Excel (.xlsx).</summary>
    public static class XuatExcel
    {
        public static void TuLuoi(DataGridView luoi, string tenSheet, string duongDan)
        {
            // Chỉ lấy các cột đang hiển thị, theo đúng thứ tự trên lưới
            var cacCot = luoi.Columns.Cast<DataGridViewColumn>()
                             .Where(c => c.Visible)
                             .OrderBy(c => c.DisplayIndex)
                             .ToList();

            using var wb = new XLWorkbook();
            var ws = wb.Worksheets.Add(tenSheet);

            // Dòng 1: tiêu đề cột
            for (int j = 0; j < cacCot.Count; j++)
                ws.Cell(1, j + 1).Value = cacCot[j].HeaderText;
            ws.Row(1).Style.Font.Bold = true;
            ws.Row(1).Style.Fill.BackgroundColor = XLColor.LightSteelBlue;

            // Từ dòng 2: dữ liệu
            int dong = 2;
            foreach (DataGridViewRow r in luoi.Rows)
            {
                if (r.IsNewRow) continue;
                for (int j = 0; j < cacCot.Count; j++)
                {
                    object? giaTri = r.Cells[cacCot[j].Index].Value;
                    var o = ws.Cell(dong, j + 1);
                    if (giaTri is decimal so) { o.Value = so; o.Style.NumberFormat.Format = "#,##0"; }
                    else if (giaTri is int n) o.Value = n;
                    else if (giaTri is double d) o.Value = d;
                    else if (giaTri is DateTime t) { o.Value = t; o.Style.DateFormat.Format = "dd/MM/yyyy HH:mm"; }
                    else if (giaTri is bool b) o.Value = b ? "Có" : "Không";
                    else o.Value = giaTri?.ToString() ?? "";
                }
                dong++;
            }

            ws.Columns().AdjustToContents();
            wb.SaveAs(duongDan);
        }

        /// <summary>Hỏi nơi lưu rồi xuất; trả về true nếu đã lưu.</summary>
        public static bool HoiVaXuat(DataGridView luoi, string tenSheet, string tenFileGoiY)
        {
            using var dlg = new SaveFileDialog();
            dlg.Filter = "Excel (*.xlsx)|*.xlsx";
            dlg.FileName = tenFileGoiY;
            if (dlg.ShowDialog() != DialogResult.OK) return false;
            TuLuoi(luoi, tenSheet, dlg.FileName);
            return true;
        }
    }
}
