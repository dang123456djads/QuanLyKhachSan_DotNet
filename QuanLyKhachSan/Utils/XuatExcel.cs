using System.Diagnostics;
using ClosedXML.Excel;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Xuất dữ liệu đang hiển thị trên DataGridView ra file Excel (.xlsx) bằng thư viện ClosedXML.
    /// Cả nhóm dùng chung. Phụ trách: Nguyên
    /// </summary>
    public static class XuatExcel
    {
        public static void TuLuoi(DataGridView dgv, string tenFile)
        {
            if (dgv.Rows.Count == 0)
            {
                ThongBao.CanhBao("Không có dữ liệu để xuất.");
                return;
            }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"{tenFile}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // Chỉ lấy các cột đang hiển thị, theo đúng thứ tự trên lưới
                var cacCot = dgv.Columns.Cast<DataGridViewColumn>()
                                .Where(c => c.Visible && c is not DataGridViewCheckBoxColumn)
                                .OrderBy(c => c.DisplayIndex)
                                .ToList();

                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("DuLieu");

                for (int i = 0; i < cacCot.Count; i++)
                    ws.Cell(1, i + 1).Value = cacCot[i].HeaderText;

                var tieuDe = ws.Range(1, 1, 1, cacCot.Count);
                tieuDe.Style.Font.Bold = true;
                tieuDe.Style.Fill.BackgroundColor = XLColor.FromArgb(37, 99, 235);
                tieuDe.Style.Font.FontColor = XLColor.White;

                for (int r = 0; r < dgv.Rows.Count; r++)
                {
                    for (int i = 0; i < cacCot.Count; i++)
                    {
                        object? giaTri = dgv.Rows[r].Cells[cacCot[i].Index].Value;
                        var o = ws.Cell(r + 2, i + 1);
                        switch (giaTri)
                        {
                            case null:
                                break;
                            case decimal d:
                                o.Value = d;
                                o.Style.NumberFormat.Format = "#,##0";
                                break;
                            case int n:
                                o.Value = n;
                                break;
                            case double db:
                                o.Value = db;
                                break;
                            case DateTime dt:
                                o.Value = dt;
                                o.Style.DateFormat.Format = "dd/MM/yyyy";
                                break;
                            case bool b:
                                o.Value = b ? "Có" : "Không";
                                break;
                            default:
                                o.Value = giaTri.ToString();
                                break;
                        }
                    }
                }

                ws.Columns().AdjustToContents();
                wb.SaveAs(sfd.FileName);

                if (ThongBao.XacNhan("Xuất Excel thành công. Bạn có muốn mở file không?"))
                    Process.Start(new ProcessStartInfo(sfd.FileName) { UseShellExecute = true });
            }
            catch (IOException)
            {
                ThongBao.Loi("Không ghi được file. Có thể file đang được mở trong Excel, hãy đóng lại rồi thử lại.");
            }
        }
    }
}
