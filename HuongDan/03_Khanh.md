# Tài liệu 3 – KHÁNH

> Đọc trước: [00_Quy_trinh_chung.md](00_Quy_trinh_chung.md). Project final để đối chiếu: `D:\BTL_DotNet\QuanLyKhachSan`.
> Phần của bạn: **dịch vụ, gọi dịch vụ, thống kê (LINQ group / sum / count), biểu đồ, xuất Excel, dữ liệu mẫu nhiều tháng**. Trong tài liệu đặc tả bạn viết **Mục 3 – Chức năng** và **Hướng dẫn cài đặt / chạy**.

## Tóm tắt công việc

| Bước | Việc | File chính | Thời gian | Cần chờ |
|---|---|---|---|---|
| 1 | Lấy code, chạy SQL | – | 1 giờ | Tag `v0.1-nen-tang` của Đăng |
| 2 | **Xuất Excel** (cả nhóm dùng, làm đầu tiên) | `Utils/XuatExcel.cs` | 2 giờ | – |
| 3 | Biểu đồ cột | `Utils/BieuDoCot.cs` | 3 giờ | – |
| 4 | **Dữ liệu mẫu 12 tháng + khách đang ở** (cả nhóm cần để test) | `Database/QuanLyKhachSan.sql` (vùng của Khánh) | 4 giờ | – |
| 5 | Service dịch vụ | `DTO/DichVuDTO.cs` (`DichVuDTO`), `Services/DichVuService.cs` (CRUD) | 2 giờ | – |
| 6 | Form dịch vụ | `Forms/FormDichVu.*` | 3 giờ | Bước 2, 5 |
| 7 | Gọi dịch vụ cho phòng đang ở | `PhongDangODTO`, `SuDungDichVuDTO`, `DichVuService` (4 hàm), `Forms/FormGoiDichVu.*` | 4 giờ | Bước 4 (có khách đang ở) |
| 8 | Thống kê doanh thu | `DTO/ThongKeDTO.cs`, `ThongKeDoanhThuService`, `Forms/FormThongKeDoanhThu.*` | 4 giờ | Bước 3, 4 |
| 9 | Thống kê khách hàng | `ThongKeKhachHangService`, `Forms/FormThongKeKhachHang.*` | 3 giờ | Bước 3, 4 |
| 10 | Thống kê theo loại phòng | `ThongKePhongService`, `Forms/FormThongKePhong.*` | 3 giờ | `TinhTien` của Đăng (Bước 12 của Đăng) |

**Bạn không bị chặn bởi Đăng:** dịch vụ dùng được ngay sau GĐ0. Thống kê cần dữ liệu hóa đơn, nhưng vùng dữ liệu mẫu ở **Bước 4** do chính bạn viết sinh sẵn khoảng 900 hóa đơn trải 12 tháng, nên bạn test thống kê được trước khi Đăng làm xong chức năng thanh toán.

**Bước 2 và Bước 4 phải lên `develop` sớm:** Nguyên và Đăng gắn nút Xuất Excel vào Form của họ; Đăng cần phiếu "đã đặt / đang ở" để test nhận phòng, trả phòng.

---

## Bước 1 – Lấy code, chạy SQL

**Mục tiêu:** máy bạn chạy được bản nền tảng. **Phụ thuộc:** tag `v0.1-nen-tang`.

```powershell
git clone https://github.com/<tai-khoan-dang>/QuanLyKhachSan.git D:\BTL\QuanLyKhachSan
```

```powershell
cd D:\BTL\QuanLyKhachSan
```

```powershell
git checkout develop
```

SSMS → `.\SQLEXPRESS` (tick *Trust server certificate*) → mở `Database\QuanLyKhachSan.sql` → F5. VS → **File → Open → Project/Solution → `QuanLyKhachSan.sln`** → F5 → `admin / 123456`.

```sql
USE QuanLyKhachSan;
SELECT COUNT(*) FROM DichVu;     -- 9 (Karaoke đã ngừng kinh doanh)
SELECT COUNT(*) FROM HoaDon;     -- 0: chưa có dữ liệu lịch sử, Bước 4 sẽ sinh
```

**Lỗi thường gặp:** mở bằng *Open Folder* (xem mục 3.4 Tài liệu 0); `Cannot open database` (chưa chạy script).
**Điểm dừng:** không commit.

---

## Bước 2 – Xuất Excel (làm đầu tiên)

**Mục tiêu:** hàm dùng chung `XuatExcel.TuLuoi(dgv, tenFile)` xuất **đúng những gì đang hiện trên lưới** ra `.xlsx`.
**Phụ thuộc:** Bước 1. Gói `ClosedXML 0.104.2` Đăng đã cài ở GĐ0.

```powershell
git checkout -b feature/khanh-excel develop
```

### Code – `Utils/XuatExcel.cs`

```csharp
using System.Diagnostics;
using ClosedXML.Excel;

namespace QuanLyKhachSan.Utils
{
    /// <summary>Xuất dữ liệu đang hiển thị trên DataGridView ra file Excel. Phụ trách: Khánh</summary>
    public static class XuatExcel
    {
        public static void TuLuoi(DataGridView dgv, string tenFile)
        {
            if (dgv.Rows.Count == 0) { ThongBao.CanhBao("Không có dữ liệu để xuất."); return; }

            using var sfd = new SaveFileDialog
            {
                Filter = "Excel (*.xlsx)|*.xlsx",
                FileName = $"{tenFile}_{DateTime.Now:yyyyMMdd_HHmm}.xlsx"   // tên gợi ý có ngày giờ
            };
            if (sfd.ShowDialog() != DialogResult.OK) return;               // người dùng bấm Cancel

            try
            {
                // [LINQ - Lọc + Sắp xếp] chỉ lấy cột đang hiển thị, đúng thứ tự trên lưới
                var cacCot = dgv.Columns.Cast<DataGridViewColumn>()
                                .Where(c => c.Visible && c is not DataGridViewCheckBoxColumn)
                                .OrderBy(c => c.DisplayIndex)
                                .ToList();

                using var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("DuLieu");

                for (int i = 0; i < cacCot.Count; i++)
                    ws.Cell(1, i + 1).Value = cacCot[i].HeaderText;          // dòng 1 = tiêu đề tiếng Việt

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
                        switch (giaTri)                  // giữ đúng kiểu để Excel tính toán được
                        {
                            case null: break;
                            case decimal d: o.Value = d; o.Style.NumberFormat.Format = "#,##0"; break;
                            case int n: o.Value = n; break;
                            case double db: o.Value = db; break;
                            case DateTime dt: o.Value = dt; o.Style.DateFormat.Format = "dd/MM/yyyy"; break;
                            case bool b: o.Value = b ? "Có" : "Không"; break;
                            default: o.Value = giaTri.ToString(); break;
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
```

### Giải thích

- Hàm nhận `DataGridView` chứ không nhận `List<...>`, nên dùng được cho **mọi** màn hình mà không cần biết kiểu dữ liệu: xuất đúng những gì người dùng đang thấy, kể cả sau khi lọc.
- `switch (giaTri)` với *pattern matching*: số vẫn là số trong Excel (cộng, lọc được), không biến thành chữ.
- Bắt riêng `IOException`, lỗi hay gặp nhất là file đích đang mở.

### Kiểm tra (Form thử, **không commit**)

Tạm thêm vào `Program.cs` trước vòng đăng nhập:

```csharp
var f = new Form { Width = 800, Height = 400 };
var dgv = new DataGridView { Dock = DockStyle.Fill };
var btn = new Button { Text = "Xuất", Dock = DockStyle.Bottom };
f.Controls.Add(dgv); f.Controls.Add(btn);
dgv.DataSource = new List<object> { new { Ten = "Bia", Gia = 35000m, Ngay = DateTime.Today } };
btn.Click += (s, e) => QuanLyKhachSan.Utils.XuatExcel.TuLuoi(dgv, "Thu");
f.ShowDialog();
```

Mở file Excel: cột `Gia` là số có dấu phân cách; `Ngay` là ngày.

| Thử | Mong đợi |
|---|---|
| Lưới rỗng | "Không có dữ liệu để xuất." |
| Mở file trong Excel rồi xuất đè | "Không ghi được file…" |
| Bấm Cancel ở hộp thoại lưu | Không có gì xảy ra |

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| `CS0029 Cannot convert decimal? to XLCellValue` | Gán `o.Value` bằng giá trị đã ép kiểu trong từng `case`, không gán `object` |
| Excel có cột lạ `MaLoaiPhong` | Cột `[Browsable(false)]` không được tạo nên không lọt vào; nếu lọt, đó là cột tự thêm: kiểm tra `c.Visible` |

**Điểm dừng:** xóa Form thử, commit `feat(excel): XuatExcel dung chung`, PR → `develop` (review: Nguyên). Nhắn nhóm: "`XuatExcel.TuLuoi` đã có."

---

## Bước 3 – Biểu đồ cột

**Mục tiêu:** control `BieuDoCot` kéo thả được từ Toolbox, gọi `DatDuLieu(...)` là vẽ biểu đồ cột (không cần thư viện ngoài).
**Phụ thuộc:** Bước 1.

```powershell
git checkout -b feature/khanh-bieudo develop
```

### Code – `Utils/BieuDoCot.cs`

```csharp
using System.Drawing.Drawing2D;

namespace QuanLyKhachSan.Utils
{
    /// <summary>Control vẽ biểu đồ cột bằng GDI+. Kéo thả được từ Toolbox sau khi build.</summary>
    public class BieuDoCot : Control
    {
        // Dùng field private + hàm DatDuLieu, KHÔNG dùng thuộc tính public có set:
        // analyzer WFO1000 của WinForms (.NET 9+) cảnh báo thuộc tính public của control thiếu cấu hình Designer.
        private List<(string Nhan, double GiaTri)> _duLieu = new();
        private string _tieuDe = "";
        private Color _mauCot = Color.FromArgb(37, 99, 235);

        public BieuDoCot()
        {
            DoubleBuffered = true;     // vẽ không nhấp nháy
            ResizeRedraw = true;       // đổi kích thước thì vẽ lại
            BackColor = Color.White;
            Font = new Font("Segoe UI", 9F);
        }

        /// <summary>Gán dữ liệu (nhãn, giá trị) và tiêu đề rồi vẽ lại.</summary>
        public void DatDuLieu(IEnumerable<(string Nhan, double GiaTri)> duLieu, string tieuDe, Color? mauCot = null)
        {
            _duLieu = duLieu.ToList();
            _tieuDe = tieuDe;
            if (mauCot.HasValue) _mauCot = mauCot.Value;
            Invalidate();              // báo Windows vẽ lại -> gọi OnPaint
        }

        /// <summary>1.500.000 -> 1,5tr; 2.000.000.000 -> 2 tỷ.</summary>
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
            // 1. Vẽ tiêu đề; nếu không có dữ liệu thì vẽ "Chưa có dữ liệu" rồi return
            // 2. Vùng vẽ: chừa lề trái 60 (nhãn trục Y), trên 45, dưới 45 (nhãn trục X)
            // 3. max = giá trị lớn nhất; vẽ 5 đường lưới ngang + nhãn RutGon(max * i / 5)
            // 4. Mỗi cột: cao = vùng.Height * giaTri / max; rộng = min(60% ô, 60px); vẽ giá trị trên đầu, nhãn dưới chân
            // -> chép đầy đủ thân hàm từ final (khoảng 50 dòng)
        }
    }
}
```

### Thao tác trong Visual Studio

Build (Ctrl+Shift+B) → mở một Form bất kỳ trong Designer → Toolbox có nhóm **QuanLyKhachSan Components** chứa `BieuDoCot` → kéo vào được như control thường.

### Giải thích

- Kế thừa `Control` và ghi đè `OnPaint`: tính đa hình trong OOP. Windows gọi `OnPaint` mỗi khi cần vẽ, ta chỉ mô tả cách vẽ.
- Tham số là tuple `(string Nhan, double GiaTri)`: mọi màn hình thống kê chỉ cần `Select` dữ liệu của mình thành dạng này. Ví dụ `theoThang.Select(x => ("T" + x.Thang, (double)x.DoanhThu))`.

### Kiểm tra (Form thử, không commit)

```csharp
var f = new Form { Width = 800, Height = 400 };
var bd = new QuanLyKhachSan.Utils.BieuDoCot { Dock = DockStyle.Fill };
f.Controls.Add(bd);
bd.DatDuLieu(new[] { ("T1", 235370000d), ("T2", 223830000d), ("T3", 0d) }, "Thử biểu đồ");
f.ShowDialog();
```

Cột T1 cao hơn T2, T3 không có cột; nhãn trên đầu cột là `235.4tr`; kéo giãn cửa sổ thì biểu đồ co giãn theo.
**Lỗi thường gặp:** biểu đồ nhấp nháy khi kéo (thiếu `DoubleBuffered`); chữ to gấp đôi trên màn hình 150% (dùng `Font` của control, không tạo `Font` theo pixel cứng); không thấy trong Toolbox (chưa build, hoặc lớp không `public`).
**Điểm dừng:** PR `feat(bieudo): control BieuDoCot ve bang GDI+`.

---

## Bước 4 – Dữ liệu mẫu 12 tháng + khách đang ở

**Mục tiêu:** sinh dữ liệu lịch sử thật (khoảng 950 phiếu, 900 hóa đơn, 1.300 lượt gọi dịch vụ trải 12 tháng) để thống kê có số liệu, và một số **phiếu đang ở / đã đặt** để cả nhóm test nhận phòng, gọi dịch vụ, trả phòng.
**Phụ thuộc:** bảng và danh mục của Đăng (GĐ0).

```powershell
git checkout -b feature/khanh-dulieu develop
```

### File cần sửa

`Database/QuanLyKhachSan.sql`: **chỉ** viết bên dưới dòng `VÙNG CỦA KHÁNH` mà Đăng để sẵn, trước câu `GO` cuối.

### Code – phần 1: lịch sử 12 tháng

```sql
/* ---- Lịch sử 12 tháng: sinh ngẫu nhiên các lượt thuê đã trả phòng (có hóa đơn) ---- */
DECLARE @homNay DATE = CAST(GETDATE() AS DATE);
DECLARE @maPhong INT, @gia DECIMAL(18,0), @ngay DATE, @soDem INT, @maKH INT, @maNV INT,
        @huy BIT, @coc DECIMAL(18,0), @maDP INT, @maCT INT, @k INT,
        @tienPhong DECIMAL(18,0), @tienDV DECIMAL(18,0), @giam DECIMAL(18,0), @pt NVARCHAR(30), @r INT;

-- Duyệt từng phòng (trừ phòng bảo trì). Với mỗi phòng, đi dọc thời gian từ 365 ngày trước đến 3 ngày trước:
-- mỗi lượt thuê 1-4 đêm, nghỉ 2-15 ngày giữa hai lượt -> một phòng không bao giờ bị đặt chồng.
DECLARE curPhong CURSOR LOCAL FAST_FORWARD FOR
    SELECT p.MaPhong, l.GiaTheoDem FROM Phong p JOIN LoaiPhong l ON p.MaLoaiPhong = l.MaLoaiPhong
    WHERE p.TrangThai <> 'BaoTri';
OPEN curPhong;
FETCH NEXT FROM curPhong INTO @maPhong, @gia;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @ngay = DATEADD(DAY, -365 + ABS(CHECKSUM(NEWID())) % 10, @homNay);
    WHILE 1 = 1
    BEGIN
        SET @soDem = 1 + ABS(CHECKSUM(NEWID())) % 4;                    -- ABS(CHECKSUM(NEWID())) % n = số ngẫu nhiên 0..n-1
        IF DATEADD(DAY, @soDem, @ngay) >= DATEADD(DAY, -3, @homNay) BREAK;   -- chừa 3 ngày gần nhất cho "hiện tại"

        SET @maKH = (SELECT TOP 1 MaKH FROM KhachHang ORDER BY NEWID());
        SET @maNV = (SELECT TOP 1 MaNV FROM NhanVien WHERE VaiTro = 'LeTan' ORDER BY NEWID());
        SET @huy  = CASE WHEN ABS(CHECKSUM(NEWID())) % 100 < 8 THEN 1 ELSE 0 END;   -- khoảng 8% bị hủy
        SET @coc  = CASE WHEN ABS(CHECKSUM(NEWID())) % 2 = 0 THEN 0 ELSE @gia END;

        INSERT DatPhong (MaKH, MaNV, NgayDat, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai)
        VALUES (@maKH, @maNV, DATEADD(DAY, -(1 + ABS(CHECKSUM(NEWID())) % 14), CAST(@ngay AS DATETIME)),
                @ngay, DATEADD(DAY, @soDem, @ngay), @coc, CASE WHEN @huy = 1 THEN 'DaHuy' ELSE 'DaTra' END);
        SET @maDP = SCOPE_IDENTITY();                                    -- mã phiếu vừa thêm

        INSERT ChiTietDatPhong (MaDatPhong, MaPhong, DonGia, NgayNhanThucTe, NgayTraThucTe)
        VALUES (@maDP, @maPhong, @gia,
                CASE WHEN @huy = 1 THEN NULL ELSE DATEADD(HOUR, 14, CAST(@ngay AS DATETIME)) END,
                CASE WHEN @huy = 1 THEN NULL ELSE DATEADD(HOUR, 11, CAST(DATEADD(DAY, @soDem, @ngay) AS DATETIME)) END);
        SET @maCT = SCOPE_IDENTITY();

        IF @huy = 0
        BEGIN
            SET @k = ABS(CHECKSUM(NEWID())) % 4;                         -- 0..3 lần gọi dịch vụ
            WHILE @k > 0
            BEGIN
                INSERT SuDungDichVu (MaCTDP, MaDV, SoLuong, DonGia, NgaySuDung)
                SELECT TOP 1 @maCT, MaDV, 1 + ABS(CHECKSUM(NEWID())) % 3, DonGia, DATEADD(HOUR, 19, CAST(@ngay AS DATETIME))
                FROM DichVu WHERE TrangThai = 1 ORDER BY NEWID();
                SET @k -= 1;
            END

            -- Hóa đơn tính đúng công thức của ThanhToanService: phòng + dịch vụ - giảm giá
            SET @tienPhong = @soDem * @gia;
            SET @tienDV = ISNULL((SELECT SUM(SoLuong * DonGia) FROM SuDungDichVu WHERE MaCTDP = @maCT), 0);
            SET @giam = CASE WHEN ABS(CHECKSUM(NEWID())) % 10 = 0 THEN ROUND(@tienPhong * 0.1, -3) ELSE 0 END;
            SET @r = ABS(CHECKSUM(NEWID())) % 3;                          -- tính trước, KHÔNG đặt NEWID() trong CASE/CHOOSE
            SET @pt = CASE @r WHEN 0 THEN N'Tiền mặt' WHEN 1 THEN N'Chuyển khoản' ELSE N'Thẻ' END;

            INSERT HoaDon (MaDatPhong, MaNV, NgayLap, TienPhong, TienDichVu, GiamGia, TongTien, PhuongThucTT)
            VALUES (@maDP, @maNV, DATEADD(HOUR, 11, CAST(DATEADD(DAY, @soDem, @ngay) AS DATETIME)),
                    @tienPhong, @tienDV, @giam, @tienPhong + @tienDV - @giam, @pt);
        END

        SET @ngay = DATEADD(DAY, @soDem + 2 + ABS(CHECKSUM(NEWID())) % 14, @ngay);   -- sang lượt thuê tiếp theo
    END
    FETCH NEXT FROM curPhong INTO @maPhong, @gia;
END
CLOSE curPhong;
DEALLOCATE curPhong;
```

### Code – phần 2: tình trạng hiện tại

```sql
/* ---- Tình trạng hiện tại: 6 khách đang ở (DaNhan) và 6 phiếu đặt sắp tới (DaDat) ---- */
DECLARE @HienTai TABLE (Id INT IDENTITY, SoPhong VARCHAR(10), MaKH INT, LechNhan INT, SoDem INT, TrangThai VARCHAR(20));
INSERT @HienTai (SoPhong, MaKH, LechNhan, SoDem, TrangThai) VALUES
('102',  1, -2, 4, 'DaNhan'), ('203',  3, -1, 3, 'DaNhan'), ('204', 21, -1, 2, 'DaNhan'),
('301',  7,  0, 2, 'DaNhan'), ('402',  9, -2, 5, 'DaNhan'), ('501', 23, -1, 3, 'DaNhan'),
('105',  2,  0, 2, 'DaDat'),  ('206',  4,  1, 3, 'DaDat'),  ('303',  6,  2, 2, 'DaDat'),
('404',  8,  3, 4, 'DaDat'),  ('502', 10,  5, 2, 'DaDat'),  ('101', 12,  7, 3, 'DaDat');
-- LechNhan: ngày nhận so với hôm nay (-2 = nhận từ 2 hôm trước; 0 = hôm nay; 7 = tuần sau)

DECLARE @i INT = 1, @n INT = (SELECT COUNT(*) FROM @HienTai), @tt VARCHAR(20), @lech INT, @soPhong VARCHAR(10);
WHILE @i <= @n
BEGIN
    SELECT @soPhong = SoPhong, @maKH = MaKH, @lech = LechNhan, @soDem = SoDem, @tt = TrangThai FROM @HienTai WHERE Id = @i;
    SELECT @maPhong = p.MaPhong, @gia = l.GiaTheoDem
    FROM Phong p JOIN LoaiPhong l ON p.MaLoaiPhong = l.MaLoaiPhong WHERE p.SoPhong = @soPhong;
    SET @ngay = DATEADD(DAY, @lech, @homNay);

    INSERT DatPhong (MaKH, MaNV, NgayDat, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai)
    VALUES (@maKH, 2, DATEADD(DAY, -5, GETDATE()), @ngay, DATEADD(DAY, @soDem, @ngay), @gia, @tt);
    SET @maDP = SCOPE_IDENTITY();

    INSERT ChiTietDatPhong (MaDatPhong, MaPhong, DonGia, NgayNhanThucTe)
    VALUES (@maDP, @maPhong, @gia, CASE WHEN @tt = 'DaNhan' THEN DATEADD(HOUR, 14, CAST(@ngay AS DATETIME)) END);
    SET @maCT = SCOPE_IDENTITY();

    IF @tt = 'DaNhan'
    BEGIN
        UPDATE Phong SET TrangThai = 'DangO' WHERE MaPhong = @maPhong;       -- giữ nhất quán với phiếu
        INSERT SuDungDichVu (MaCTDP, MaDV, SoLuong, DonGia, NgaySuDung)
        SELECT @maCT, MaDV, 2, DonGia, DATEADD(HOUR, 20, CAST(@ngay AS DATETIME)) FROM DichVu WHERE MaDV IN (1, 3);
    END
    SET @i += 1;
END

-- Phiếu đặt phòng 206 đặt thêm phòng 205 (ví dụ 1 phiếu nhiều phòng)
INSERT ChiTietDatPhong (MaDatPhong, MaPhong, DonGia)
SELECT d.MaDatPhong, p.MaPhong, l.GiaTheoDem
FROM DatPhong d
JOIN ChiTietDatPhong c ON c.MaDatPhong = d.MaDatPhong
JOIN Phong p0 ON p0.MaPhong = c.MaPhong AND p0.SoPhong = '206'
CROSS JOIN Phong p JOIN LoaiPhong l ON l.MaLoaiPhong = p.MaLoaiPhong
WHERE p.SoPhong = '205' AND d.TrangThai = 'DaDat';

UPDATE Phong SET TrangThai = 'DonDep' WHERE SoPhong IN ('106', '302');   -- 2 phòng chờ dọn để test sơ đồ phòng
```

### Giải thích

- Dữ liệu **tính từ hôm nay** (`GETDATE()`), nên chạy script ngày nào thì thống kê "năm nay", "tháng này" cũng có số liệu.
- Mỗi phòng đi dọc thời gian và nghỉ giữa các lượt, nên dữ liệu không bao giờ có hai phiếu chồng lịch trên một phòng: `TimPhongTrong` của Nguyên và thống kê công suất đều đúng.
- Hóa đơn tính **đúng công thức** của `ThanhToanService`, nên số liệu mẫu và số liệu tạo từ chương trình nhất quán khi thống kê.
- `NEWID()` trong `CASE`/`CHOOSE` có thể bị tính **nhiều lần** và trả `NULL`; luôn tính ra biến `@r` trước (lỗi kinh điển).

### Kiểm tra

```sql
SELECT TrangThai, COUNT(*) FROM DatPhong GROUP BY TrangThai;
-- khoảng: DaTra ~870-900, DaHuy ~60-80, DaNhan 6, DaDat 6 (số ngẫu nhiên, mỗi lần chạy khác nhau)

SELECT COUNT(*) FROM HoaDon WHERE TongTien <> TienPhong + TienDichVu - GiamGia;   -- phải = 0

-- Không phòng nào bị đặt chồng lịch (phải = 0 dòng)
SELECT a.MaPhong FROM ChiTietDatPhong a JOIN DatPhong da ON da.MaDatPhong = a.MaDatPhong
JOIN ChiTietDatPhong b ON b.MaPhong = a.MaPhong AND b.MaCTDP > a.MaCTDP
JOIN DatPhong db ON db.MaDatPhong = b.MaDatPhong
WHERE da.TrangThai <> 'DaHuy' AND db.TrangThai <> 'DaHuy'
  AND da.NgayNhanDuKien < db.NgayTraDuKien AND da.NgayTraDuKien > db.NgayNhanDuKien;

SELECT SoPhong, TrangThai FROM Phong WHERE TrangThai <> 'Trong';   -- 6 DangO, 2 DonDep, 1 BaoTri
```

Chạy script **2 lần liên tiếp** không lỗi.

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| `Cannot insert NULL into PhuongThucTT` | Đặt `NEWID()` trong `CASE`/`CHOOSE`; tính ra biến trước |
| `The INSERT statement conflicted with CK_DatPhong_Ngay` | `@soDem = 0`; phải `1 + ... % 4` |
| Script chạy rất lâu | Quên điều kiện `BREAK` hoặc quên cộng `@ngay` cuối vòng (lặp vô hạn) |
| `Must declare the scalar variable` | Có `GO` chen giữa phần 1 và phần 2; biến mất sau `GO`, bỏ `GO` thừa |

**Điểm dừng:** PR `db: du lieu mau 12 thang va khach dang o` (review: Đăng). Nhắn nhóm: "chạy lại script SQL là có dữ liệu lịch sử và khách đang ở".

---

## Bước 5 – Service dịch vụ

**Mục tiêu:** CRUD dịch vụ; lọc theo từ khóa + "chỉ đang kinh doanh"; chặn xóa dịch vụ đã từng được gọi.
**Phụ thuộc:** Bước 1.

```powershell
git checkout -b feature/khanh-dichvu develop
```

### Code – DTO (vùng Khánh, `DTO/DichVuDTO.cs`)

```csharp
// ===== Vùng của Khánh =====
public class DichVuDTO
{
    [DisplayName("Mã")] public int MaDV { get; set; }
    [DisplayName("Tên dịch vụ")] public string TenDV { get; set; } = "";
    [DisplayName("Đơn vị tính")] public string DonViTinh { get; set; } = "";
    [DisplayName("Đơn giá")] public decimal DonGia { get; set; }
    [DisplayName("Đang kinh doanh")] public bool TrangThai { get; set; }      // DataGridView tự hiện checkbox
    [DisplayName("Số lần được gọi")] public int SoLanSuDung { get; set; }
}
```

### Code – `Services/DichVuService.cs` (phần danh mục)

```csharp
using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>Quản lý dịch vụ và ghi nhận khách gọi dịch vụ. Phụ trách: Khánh</summary>
    public class DichVuService
    {
        public List<DichVuDTO> LayDanhSach(string tuKhoa, bool chiDangKinhDoanh)
        {
            tuKhoa = tuKhoa.Trim();
            using var db = new MyDbContext();

            // [LINQ - Lọc 2 tiêu chí]
            var q = db.DichVu.AsQueryable();
            if (tuKhoa != "") q = q.Where(d => d.TenDV.Contains(tuKhoa) || d.DonViTinh.Contains(tuKhoa));
            if (chiDangKinhDoanh) q = q.Where(d => d.TrangThai);

            // [LINQ - Sắp xếp + Chuyển đổi + Truy vấn 2 bảng]
            return q.OrderBy(d => d.TenDV)
                    .Select(d => new DichVuDTO
                    {
                        MaDV = d.MaDV, TenDV = d.TenDV, DonViTinh = d.DonViTinh, DonGia = d.DonGia, TrangThai = d.TrangThai,
                        SoLanSuDung = db.SuDungDichVu.Count(s => s.MaDV == d.MaDV)
                    })
                    .ToList();
        }

        /// <summary>Dịch vụ đang kinh doanh, để chọn khi khách gọi.</summary>
        public List<ItemDichVu> LayDangKinhDoanh()
        {
            using var db = new MyDbContext();
            return db.DichVu.Where(d => d.TrangThai).OrderBy(d => d.TenDV).ToList();
        }

        public void Xoa(int maDV)
        {
            using var db = new MyDbContext();
            var dv = db.DichVu.Find(maDV) ?? throw new NghiepVuException("Dịch vụ không còn tồn tại.");
            if (db.SuDungDichVu.Any(s => s.MaDV == maDV))           // ràng buộc FK_SDDV_DichVu
                throw new NghiepVuException("Dịch vụ đã từng được sử dụng, không thể xóa.\nHãy bỏ chọn \"Đang kinh doanh\" để ngừng bán.");
            db.DichVu.Remove(dv);
            db.SaveChanges();
        }

        private static void KiemTraHopLe(ItemDichVu dv)
        {
            dv.TenDV = dv.TenDV.Trim();
            dv.DonViTinh = dv.DonViTinh.Trim();
            KiemTra.BatBuoc(dv.TenDV, "tên dịch vụ");
            KiemTra.DoDaiToiDa(dv.TenDV, 100, "Tên dịch vụ");
            KiemTra.BatBuoc(dv.DonViTinh, "đơn vị tính");
            KiemTra.DoDaiToiDa(dv.DonViTinh, 20, "Đơn vị tính");
            if (dv.DonGia < 0) throw new NghiepVuException("Đơn giá không được âm.");
        }
        // Them (chặn trùng TenDV bằng Any), Sua (chặn trùng trừ chính nó): chép từ final.
    }
}
```

### Giải thích

- Dịch vụ đã từng bán thì **không xóa**, chỉ "ngừng kinh doanh" (`TrangThai = false`): hóa đơn cũ vẫn cần tên dịch vụ để hiển thị, đây là *xóa mềm*.
- `LayDangKinhDoanh` trả `ItemDichVu` (không phải DTO) vì chỉ dùng đổ ComboBox, cần đủ `DonGia`, `DonViTinh` để hiện giá.

### LINQ trong bước – câu hỏi bảo vệ

| Câu | Loại | Hỏi → Trả lời |
|---|---|---|
| `if (chiDangKinhDoanh) q = q.Where(d => d.TrangThai)` | Lọc theo tiêu chí thứ 2 | Bỏ tick thì không thêm điều kiện → lấy tất cả |
| `db.SuDungDichVu.Count(s => s.MaDV == d.MaDV)` | Truy vấn 2 bảng | Truy vấn con `COUNT` |
| **Sửa tại chỗ:** "Chỉ hiện dịch vụ giá trên 100.000" | – | `q = q.Where(d => d.DonGia > 100000);` |

**Kiểm tra / Lỗi thường gặp:** làm cùng Bước 6.
**Điểm dừng:** commit `feat(dichvu): DichVuService CRUD`.

---

## Bước 6 – Form dịch vụ

**Mục tiêu:** màn hình CRUD dịch vụ, theo đúng khuôn của `FormNhanVien` (Đăng) / `FormLoaiPhong` (Nguyên).
**Phụ thuộc:** Bước 2, 5.

### Thao tác trong Visual Studio – `Forms/FormDichVu`

Form: Text `Quản lý dịch vụ`, Font Segoe UI 10, BackColor 243; 246; 252, sự kiện Load. Kéo `grpThongTin` → `pnlTimKiem` → `dgvDichVu`.

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| GroupBox | `grpThongTin` | Text `Thông tin dịch vụ`, Dock Top, Height 165 | – |
| TextBox | `txtTenDV` | MaxLength 100 | – |
| TextBox | `txtDonViTinh` | MaxLength 20 | – |
| NumericUpDown | `numDonGia` | Max 100000000, Increment 5000, ThousandsSeparator | – |
| CheckBox | `chkKinhDoanh` | Text `Đang kinh doanh`, Checked True | – |
| Button ×4 | `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi` | 110×40 | Click |
| Panel | `pnlTimKiem` | Dock Top, Height 56 | – |
| TextBox | `txtTimKiem` | PlaceholderText `Tên dịch vụ, đơn vị tính...` | KeyDown |
| CheckBox | `chkChiDangKD` | Text `Chỉ dịch vụ đang kinh doanh` | – |
| Button | `btnTim`, `btnXuatExcel` | | Click |
| DataGridView | `dgvDichVu` | Dock Fill | CellClick |

### Code – `Forms/FormDichVu.cs` (phần chính)

```csharp
private readonly DichVuService _service = new();
private int _maDangChon;

public FormDichVu() { InitializeComponent(); GiaoDien.DinhDangLuoi(dgvDichVu); }

private void TaiDuLieu()
{
    try { dgvDichVu.DataSource = _service.LayDanhSach(txtTimKiem.Text, chkChiDangKD.Checked); }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private ItemDichVu DocForm() => new()
{
    MaDV = _maDangChon, TenDV = txtTenDV.Text, DonViTinh = txtDonViTinh.Text,
    DonGia = numDonGia.Value, TrangThai = chkKinhDoanh.Checked
};

private void dgvDichVu_CellClick(object sender, DataGridViewCellEventArgs e)
{
    var dv = GiaoDien.DongDangChon<DichVuDTO>(dgvDichVu);
    if (dv == null) return;
    _maDangChon = dv.MaDV;
    txtTenDV.Text = dv.TenDV;
    txtDonViTinh.Text = dv.DonViTinh;
    numDonGia.Value = Math.Min(dv.DonGia, numDonGia.Maximum);
    chkKinhDoanh.Checked = dv.TrangThai;
}

private void btnXuatExcel_Click(object sender, EventArgs e) => XuatExcel.TuLuoi(dgvDichVu, "DichVu");
// FormDichVu_Load, LamMoiForm, btnThem/Sua/Xoa/LamMoi/Tim, txtTimKiem_KeyDown: cùng khuôn CRUD, chép từ final.
```

Ghi trong PR: "Đăng nối `mnuDichVu` → `new FormDichVu()`".

### Kiểm tra

| Thao tác | Mong đợi |
|---|---|
| Thêm `Nước suối` | "Dịch vụ "Nước suối" đã tồn tại." |
| Đơn vị tính trống | "Vui lòng nhập đơn vị tính." |
| Thêm `Giặt khô`, Bộ, 80.000 → xóa ngay | Cả hai thành công |
| Xóa `Spa - Massage` | "Dịch vụ đã từng được sử dụng…" (cần Bước 4) |
| Tick "Chỉ dịch vụ đang kinh doanh" | Mất dòng Karaoke |
| Xuất Excel | File có 6 cột; cột "Đang kinh doanh" ghi Có/Không |

```sql
SELECT d.TenDV, COUNT(s.MaSDDV) SoLan FROM DichVu d LEFT JOIN SuDungDichVu s ON s.MaDV = d.MaDV
GROUP BY d.TenDV ORDER BY d.TenDV;      -- khớp cột "Số lần được gọi"
```

**Lỗi thường gặp:** cột "Đang kinh doanh" hiện True/False dạng chữ (đúng ra DataGridView tự vẽ checkbox cho `bool`; kiểm tra kiểu trong DTO là `bool`, không phải `string`); `numDonGia` báo lỗi khi đơn giá > Maximum (dùng `Math.Min`).
**Điểm dừng:** PR `feat(dichvu): quan ly dich vu`.

---

## Bước 7 – Gọi dịch vụ cho phòng đang ở

**Mục tiêu:** chọn phòng đang có khách → thêm dịch vụ khách dùng (lưu đơn giá lúc gọi) → xem danh sách và tổng tiền dịch vụ → xóa dòng gọi nhầm.
**Phụ thuộc:** Bước 4 (có 6 phiếu `DaNhan`), Bước 5. **Không cần chờ Đăng.**

```powershell
git checkout -b feature/khanh-goidichvu develop
```

### Code – DTO (vùng Khánh)

```csharp
/// <summary>Phòng đang có khách ở (để ghi dịch vụ).</summary>
public class PhongDangODTO
{
    [Browsable(false)] public int MaCTDP { get; set; }      // dịch vụ gắn với ChiTietDatPhong (biết đúng phòng nào)
    [DisplayName("Phòng")] public string SoPhong { get; set; } = "";
    [DisplayName("Khách hàng")] public string KhachHang { get; set; } = "";
    [DisplayName("Mã phiếu")] public int MaDatPhong { get; set; }
    [DisplayName("Thời gian nhận")] public DateTime? ThoiGianNhan { get; set; }   // tên bắt đầu "ThoiGian" -> GiaoDien hiện cả giờ
    [DisplayName("Trả dự kiến")] public DateTime NgayTraDuKien { get; set; }
}

public class SuDungDichVuDTO
{
    [Browsable(false)] public int MaSDDV { get; set; }
    [DisplayName("Dịch vụ")] public string TenDV { get; set; } = "";
    [DisplayName("ĐVT")] public string DonViTinh { get; set; } = "";
    [DisplayName("SL")] public int SoLuong { get; set; }
    [DisplayName("Đơn giá")] public decimal DonGia { get; set; }
    [DisplayName("Thành tiền")] public decimal ThanhTien { get; set; }
    [DisplayName("Thời gian gọi")] public DateTime ThoiGianDung { get; set; }
}
```

### Code – thêm vào `DichVuService`

```csharp
/// <summary>[LINQ - Truy vấn 4 bảng] Các phòng đang có khách (ChiTietDatPhong + DatPhong + Phong + KhachHang).</summary>
public List<PhongDangODTO> LayPhongDangO()
{
    using var db = new MyDbContext();
    var q = from ct in db.ChiTietDatPhong
            join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
            join p in db.Phong on ct.MaPhong equals p.MaPhong
            join kh in db.KhachHang on dp.MaKH equals kh.MaKH
            where dp.TrangThai == TTDatPhong.DaNhan
            orderby p.SoPhong
            select new PhongDangODTO
            {
                MaCTDP = ct.MaCTDP, SoPhong = p.SoPhong, KhachHang = kh.HoTen, MaDatPhong = dp.MaDatPhong,
                ThoiGianNhan = ct.NgayNhanThucTe, NgayTraDuKien = dp.NgayTraDuKien
            };
    return q.ToList();
}

/// <summary>[LINQ - Truy vấn 2 bảng] Dịch vụ phòng đã dùng (SuDungDichVu + DichVu).</summary>
public List<SuDungDichVuDTO> LayDichVuDaDung(int maCTDP)
{
    using var db = new MyDbContext();
    var q = from s in db.SuDungDichVu
            join d in db.DichVu on s.MaDV equals d.MaDV
            where s.MaCTDP == maCTDP
            orderby s.NgaySuDung descending
            select new SuDungDichVuDTO
            {
                MaSDDV = s.MaSDDV, TenDV = d.TenDV, DonViTinh = d.DonViTinh, SoLuong = s.SoLuong,
                DonGia = s.DonGia, ThanhTien = s.SoLuong * s.DonGia, ThoiGianDung = s.NgaySuDung
            };
    return q.ToList();
}

public void ThemSuDung(int maCTDP, int maDV, int soLuong)
{
    if (soLuong < 1 || soLuong > 100) throw new NghiepVuException("Số lượng phải từ 1 đến 100.");
    using var db = new MyDbContext();
    KiemTraPhongDangO(db, maCTDP);
    var dv = db.DichVu.Find(maDV);
    if (dv == null || !dv.TrangThai) throw new NghiepVuException("Dịch vụ không tồn tại hoặc đã ngừng kinh doanh.");

    db.SuDungDichVu.Add(new ItemSuDungDichVu
    {
        MaCTDP = maCTDP, MaDV = maDV, SoLuong = soLuong,
        DonGia = dv.DonGia,          // lưu giá tại thời điểm gọi
        NgaySuDung = DateTime.Now
    });
    db.SaveChanges();
}

/// <summary>Chỉ được thêm/xóa dịch vụ khi khách còn đang ở (chưa thanh toán).</summary>
private static void KiemTraPhongDangO(MyDbContext db, int maCTDP)
{
    string? trangThai = (from ct in db.ChiTietDatPhong
                         join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
                         where ct.MaCTDP == maCTDP
                         select dp.TrangThai).FirstOrDefault();
    if (trangThai != TTDatPhong.DaNhan)
        throw new NghiepVuException("Phòng này không còn khách ở (đã trả phòng), không thể thay đổi dịch vụ.");
}
// XoaSuDung(int maSDDV): Find -> KiemTraPhongDangO(db, s.MaCTDP) -> Remove -> SaveChanges. Chép từ final.
```

### Thao tác trong Visual Studio – `Forms/FormGoiDichVu`

Kéo `grpPhong` (Dock **Left**, Width 480, Text `Phòng đang có khách`) chứa `dgvPhongDangO` (Dock Fill, **CellClick**). Sau đó `pnlPhai` (Dock Fill, Padding trái 10) chứa theo thứ tự: `grpThem` (Dock Top, Height 140, Text `Ghi dịch vụ cho phòng`) → `pnlTong` (Dock **Bottom**, Height 55) → `dgvDaDung` (Dock Fill).

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| Label | `lblPhongChon` | Font 11 Bold, ForeColor đỏ, Text `Chọn 1 phòng ở bảng bên trái` | – |
| ComboBox | `cboDichVu` | DropDownList, Width 230 | **SelectedIndexChanged** |
| NumericUpDown | `numSoLuong` | Min 1, Value 1 | – |
| Button | `btnThemDV` | Text `Thêm dịch vụ`, BackColor xanh | Click |
| Label | `lblDonGia` | ForeColor Gray, Text `Đơn giá: -` | – |
| Button (trong `pnlTong`) | `btnXoaDV` | Text `Xóa dòng đã chọn` | Click |
| Label (trong `pnlTong`) | `lblTongDV` | Font 11 Bold, TextAlign MiddleRight, Text `Tổng dịch vụ: 0 đ` | – |

### Code – `Forms/FormGoiDichVu.cs`

```csharp
private readonly DichVuService _service = new();
private PhongDangODTO? _phongChon;

public FormGoiDichVu()
{
    InitializeComponent();
    GiaoDien.DinhDangLuoi(dgvPhongDangO);
    GiaoDien.DinhDangLuoi(dgvDaDung);
}

private void FormGoiDichVu_Load(object sender, EventArgs e)
{
    try
    {
        cboDichVu.DisplayMember = "TenDV";
        cboDichVu.ValueMember = "MaDV";
        cboDichVu.DataSource = _service.LayDangKinhDoanh();     // chỉ dịch vụ đang bán
        dgvPhongDangO.DataSource = _service.LayPhongDangO();
        dgvPhongDangO.ClearSelection();
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void dgvPhongDangO_CellClick(object sender, DataGridViewCellEventArgs e)
{
    _phongChon = GiaoDien.DongDangChon<PhongDangODTO>(dgvPhongDangO);
    if (_phongChon == null) return;
    lblPhongChon.Text = $"Phòng {_phongChon.SoPhong} - {_phongChon.KhachHang}";
    TaiDichVuDaDung();
}

private void TaiDichVuDaDung()
{
    if (_phongChon == null) return;
    try
    {
        var ds = _service.LayDichVuDaDung(_phongChon.MaCTDP);
        dgvDaDung.DataSource = ds;
        lblTongDV.Text = $"Tổng dịch vụ: {ds.Sum(x => x.ThanhTien):N0} đ";   // [LINQ - Sum trong bộ nhớ]
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void cboDichVu_SelectedIndexChanged(object sender, EventArgs e)
{
    if (cboDichVu.SelectedItem is ItemDichVu dv) lblDonGia.Text = $"Đơn giá: {dv.DonGia:N0} đ / {dv.DonViTinh}";
}

private void btnThemDV_Click(object sender, EventArgs e)
{
    if (_phongChon == null) { ThongBao.CanhBao("Vui lòng chọn phòng ở bảng bên trái."); return; }
    if (cboDichVu.SelectedValue is not int maDV) { ThongBao.CanhBao("Vui lòng chọn dịch vụ."); return; }
    try
    {
        _service.ThemSuDung(_phongChon.MaCTDP, maDV, (int)numSoLuong.Value);
        numSoLuong.Value = 1;
        TaiDichVuDaDung();
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}
// btnXoaDV_Click: chưa chọn dòng -> cảnh báo; XacNhan "Xóa "...” xN khỏi phòng?" -> XoaSuDung -> TaiDichVuDaDung. Chép từ final.
```

### Giải thích

- Dịch vụ gắn với `ChiTietDatPhong` (từng phòng) chứ không gắn với `DatPhong` (cả phiếu): một phiếu nhiều phòng vẫn biết phòng nào gọi gì.
- `KiemTraPhongDangO` chặn sửa dịch vụ sau khi đã trả phòng, vì hóa đơn đã chốt.

### LINQ trong bước – câu hỏi bảo vệ

- "Join 4 bảng ở đâu?" → `LayPhongDangO`: ChiTietDatPhong ⨝ DatPhong ⨝ Phong ⨝ KhachHang.
- "Thành tiền tính ở đâu?" → trong `select`: `ThanhTien = s.SoLuong * s.DonGia`, EF dịch thành phép nhân trong SQL.
- **Sửa tại chỗ:** "Danh sách dịch vụ đã dùng xếp theo thành tiền giảm dần" → đổi `orderby s.NgaySuDung descending` thành `orderby s.SoLuong * s.DonGia descending`.

### Kiểm tra

| Thao tác | Mong đợi |
|---|---|
| Mở form | Bên trái 6 phòng: 102, 203, 204, 301, 402, 501 |
| Bấm Thêm khi chưa chọn phòng | "Vui lòng chọn phòng ở bảng bên trái." |
| Chọn 102 | Đã có Nước suối ×2, Ăn sáng buffet ×2; tổng 330.000 đ |
| Thêm Bia ×3 | Thêm dòng 105.000; tổng 435.000 đ |
| Xóa dòng Bia → Yes | Tổng về 330.000 đ |

```sql
SELECT d.TenDV, s.SoLuong, s.DonGia, s.SoLuong * s.DonGia ThanhTien
FROM SuDungDichVu s JOIN DichVu d ON d.MaDV = s.MaDV
JOIN ChiTietDatPhong ct ON ct.MaCTDP = s.MaCTDP JOIN Phong p ON p.MaPhong = ct.MaPhong
JOIN DatPhong dp ON dp.MaDatPhong = ct.MaDatPhong
WHERE p.SoPhong = '102' AND dp.TrangThai = 'DaNhan';
```

Ca lỗi: dùng SSMS đổi phiếu phòng 102 thành `DaTra` rồi bấm Thêm → "Phòng này không còn khách ở…". Chạy lại script để trả dữ liệu.

**Lỗi thường gặp:** danh sách trái rỗng (chưa chạy lại script sau khi merge Bước 4); `cboDichVu.SelectedValue` là `ItemDichVu` thay vì `int` (đặt `ValueMember` sau `DataSource`; phải đặt **trước**).
**Điểm dừng:** PR `feat(goidichvu): goi dich vu cho phong dang o`; nhắn Đăng nối `mnuGoiDichVu`.

---

## Bước 8 – Thống kê doanh thu

**Mục tiêu:** chọn năm → bảng doanh thu 12 tháng + biểu đồ; tab thứ hai: top 10 dịch vụ theo doanh thu; tổng năm.
**Phụ thuộc:** Bước 3, 4.

```powershell
git checkout -b feature/khanh-thongke develop
```

### Code – DTO (`DTO/ThongKeDTO.cs`, vùng Khánh)

```csharp
public class DoanhThuThangDTO
{
    [DisplayName("Tháng")] public int Thang { get; set; }
    [DisplayName("Số hóa đơn")] public int SoHoaDon { get; set; }
    [DisplayName("Tiền phòng")] public decimal TienPhong { get; set; }
    [DisplayName("Tiền dịch vụ")] public decimal TienDichVu { get; set; }
    [DisplayName("Giảm giá")] public decimal GiamGia { get; set; }
    [DisplayName("Doanh thu")] public decimal DoanhThu { get; set; }
}

public class TopDichVuDTO
{
    [DisplayName("Dịch vụ")] public string TenDV { get; set; } = "";
    [DisplayName("Số lượng bán")] public int SoLuong { get; set; }
    [DisplayName("Doanh thu")] public decimal DoanhThu { get; set; }
}
// ThongKeLoaiPhongDTO (Bước 10), TopKhachHangDTO, LuotDatThangDTO (Bước 9): thêm vào cùng vùng.
```

### Code – `Services/ThongKeDoanhThuService.cs`

```csharp
public class ThongKeDoanhThuService
{
    /// <summary>[LINQ - Nhóm theo tháng + Tổng hợp Sum/Count] Doanh thu 12 tháng của 1 năm.</summary>
    public List<DoanhThuThangDTO> DoanhThuTheoThang(int nam)
    {
        using var db = new MyDbContext();
        var theoThang = db.HoaDon
            .Where(h => h.NgayLap.Year == nam)                 // lọc năm
            .GroupBy(h => h.NgayLap.Month)                     // nhóm theo tháng
            .Select(g => new DoanhThuThangDTO
            {
                Thang = g.Key,                                 // khóa nhóm = số tháng
                SoHoaDon = g.Count(),
                TienPhong = g.Sum(x => x.TienPhong),
                TienDichVu = g.Sum(x => x.TienDichVu),
                GiamGia = g.Sum(x => x.GiamGia),
                DoanhThu = g.Sum(x => x.TongTien)
            })
            .ToList();

        // Bổ sung các tháng không có hóa đơn để biểu đồ luôn đủ 12 cột
        return Enumerable.Range(1, 12)
            .Select(t => theoThang.FirstOrDefault(x => x.Thang == t) ?? new DoanhThuThangDTO { Thang = t })
            .ToList();
    }

    /// <summary>[LINQ - Truy vấn 2 bảng + Nhóm + Sắp xếp] Dịch vụ có doanh thu cao nhất trong năm.</summary>
    public List<TopDichVuDTO> TopDichVu(int nam, int soLuong)
    {
        using var db = new MyDbContext();
        var q = from s in db.SuDungDichVu
                join d in db.DichVu on s.MaDV equals d.MaDV
                where s.NgaySuDung.Year == nam
                group s by d.TenDV into g
                select new TopDichVuDTO
                {
                    TenDV = g.Key,
                    SoLuong = g.Sum(x => x.SoLuong),
                    DoanhThu = g.Sum(x => x.SoLuong * x.DonGia)
                };
        return q.OrderByDescending(x => x.DoanhThu).Take(soLuong).ToList();
    }

    /// <summary>Các năm có hóa đơn (để chọn trong ComboBox); luôn có năm hiện tại.</summary>
    public List<int> LayCacNam()
    {
        using var db = new MyDbContext();
        var ds = db.HoaDon.Select(h => h.NgayLap.Year).Distinct().OrderByDescending(n => n).ToList();
        if (!ds.Contains(DateTime.Today.Year)) ds.Insert(0, DateTime.Today.Year);
        return ds;
    }
}
```

### Thao tác trong Visual Studio – `Forms/FormThongKeDoanhThu`

`pnlLoc` (Dock Top, Height 60, BackColor White) → `tabThongKe` (TabControl, Dock Fill) gồm 2 TabPage:

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| ComboBox | `cboNam` | DropDownList, Width 110 | – |
| Button | `btnXem` | Text `Thống kê`, BackColor xanh | Click |
| Button | `btnXuatExcel` | Text `Xuất Excel` | Click |
| Label | `lblTongNam` | Font 11 Bold, ForeColor xanh, Size 640×28 | – |
| TabPage | `tabThang` | Text `Doanh thu theo tháng` | – |
| DataGridView (trong `tabThang`) | `dgvThang` | **Dock Top, Height 220** | – |
| BieuDoCot (trong `tabThang`) | `bieuDoThang` | **Dock Fill** (kéo từ Toolbox) | – |
| TabPage | `tabDichVu` | Text `Dịch vụ bán chạy` | – |
| DataGridView / BieuDoCot | `dgvDichVu`, `bieuDoDichVu` | như trên | – |

Trong mỗi TabPage kéo **DataGridView trước, BieuDoCot sau**, rồi kiểm tra Document Outline: `BieuDoCot` (Fill) nằm trên `DataGridView` (Top).

### Code – `Forms/FormThongKeDoanhThu.cs`

```csharp
private readonly ThongKeDoanhThuService _service = new();

public FormThongKeDoanhThu()
{
    InitializeComponent();
    GiaoDien.DinhDangLuoi(dgvThang);
    GiaoDien.DinhDangLuoi(dgvDichVu);
}

private void FormThongKeDoanhThu_Load(object sender, EventArgs e)
{
    try
    {
        cboNam.DataSource = _service.LayCacNam();
        btnXem_Click(sender, e);            // mở form là thống kê luôn năm mới nhất
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void btnXem_Click(object sender, EventArgs e)
{
    if (cboNam.SelectedItem is not int nam) return;
    try
    {
        var theoThang = _service.DoanhThuTheoThang(nam);
        dgvThang.DataSource = theoThang;
        // [LINQ - Select] chuyển dữ liệu sang dạng (nhãn, giá trị) cho biểu đồ
        bieuDoThang.DatDuLieu(theoThang.Select(x => ("T" + x.Thang, (double)x.DoanhThu)), $"Doanh thu theo tháng năm {nam}");

        var topDV = _service.TopDichVu(nam, 10);
        dgvDichVu.DataSource = topDV;
        bieuDoDichVu.DatDuLieu(topDV.Select(x => (x.TenDV, (double)x.DoanhThu)), $"Top dịch vụ theo doanh thu năm {nam}", Color.FromArgb(139, 92, 246));

        // [LINQ - Tổng hợp trong bộ nhớ]
        lblTongNam.Text = $"Năm {nam}: {theoThang.Sum(x => x.SoHoaDon):N0} hóa đơn  |  Doanh thu: {theoThang.Sum(x => x.DoanhThu):N0} đ";
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void btnXuatExcel_Click(object sender, EventArgs e)
{
    if (tabThongKe.SelectedTab == tabThang) XuatExcel.TuLuoi(dgvThang, "DoanhThuTheoThang");
    else XuatExcel.TuLuoi(dgvDichVu, "TopDichVu");     // xuất tab đang mở
}
```

### Kiểm chứng LINQ bằng SQL tương đương (bắt buộc)

Chạy từng câu và so **từng con số** với bảng trên màn hình:

```sql
-- = DoanhThuTheoThang(2026)
SELECT MONTH(NgayLap) Thang, COUNT(*) SoHoaDon, SUM(TienPhong) TienPhong, SUM(TienDichVu) TienDichVu,
       SUM(GiamGia) GiamGia, SUM(TongTien) DoanhThu
FROM HoaDon WHERE YEAR(NgayLap) = 2026
GROUP BY MONTH(NgayLap) ORDER BY Thang;

-- = TopDichVu(2026, 10)
SELECT TOP 10 d.TenDV, SUM(s.SoLuong) SoLuong, SUM(s.SoLuong * s.DonGia) DoanhThu
FROM SuDungDichVu s JOIN DichVu d ON d.MaDV = s.MaDV
WHERE YEAR(s.NgaySuDung) = 2026
GROUP BY d.TenDV ORDER BY DoanhThu DESC;
```

| LINQ | SQL tương ứng |
|---|---|
| `.Where(h => h.NgayLap.Year == nam)` | `WHERE YEAR(NgayLap) = @nam` |
| `.GroupBy(h => h.NgayLap.Month)` | `GROUP BY MONTH(NgayLap)` |
| `g.Key` | cột `MONTH(NgayLap)` |
| `g.Count()` / `g.Sum(x => ...)` | `COUNT(*)` / `SUM(...)` |
| `.OrderByDescending(...).Take(10)` | `ORDER BY ... DESC` + `TOP 10` |

Muốn xem câu SQL thật EF sinh ra: tạm thêm `Console.WriteLine(db.HoaDon.Where(...).GroupBy(...).Select(...).ToQueryString());` rồi xem cửa sổ Output.

### Kiểm tra trên giao diện

- Tháng hiện tại có ít hóa đơn hơn các tháng khác (dữ liệu mẫu chừa 3 ngày gần nhất); các tháng chưa tới (nếu có) bằng 0 và không có cột.
- Chọn năm trước: chỉ có các tháng từ thời điểm 12 tháng trước.
- Đổi sang tab Dịch vụ → Xuất Excel → file là top dịch vụ.

**Lỗi thường gặp:** biểu đồ chỉ có vài cột (quên bổ sung tháng trống bằng `Enumerable.Range(1, 12)`); `InvalidCastException` ở `cboNam.SelectedItem` (DataSource là `List<int>` nên dùng `is not int nam`); thống kê doanh thu cộng cả tiền cọc (sai: doanh thu là `TongTien` của hóa đơn, cọc chỉ là tiền khách trả trước).
**Điểm dừng:** commit `feat(thongke): thong ke doanh thu theo thang va top dich vu`.

---

## Bước 9 – Thống kê khách hàng

**Mục tiêu:** top N khách chi tiêu nhiều nhất trong năm; số lượt đặt, hoàn thành, hủy và tỷ lệ hủy theo tháng.
**Phụ thuộc:** Bước 3, 4 (cùng nhánh `feature/khanh-thongke`).

### Code – DTO

```csharp
public class TopKhachHangDTO
{
    [DisplayName("Họ tên")] public string HoTen { get; set; } = "";
    [DisplayName("CCCD/Hộ chiếu")] public string CCCD { get; set; } = "";
    [DisplayName("Quốc tịch")] public string QuocTich { get; set; } = "";
    [DisplayName("Số lần lưu trú")] public int SoLanLuuTru { get; set; }
    [DisplayName("Tổng chi tiêu")] public decimal TongChiTieu { get; set; }
}

public class LuotDatThangDTO
{
    [DisplayName("Tháng")] public int Thang { get; set; }
    [DisplayName("Tổng lượt đặt")] public int TongLuot { get; set; }
    [DisplayName("Hoàn thành")] public int HoanThanh { get; set; }
    [DisplayName("Đã hủy")] public int DaHuy { get; set; }
    [DisplayName("Tỷ lệ hủy (%)")] public double TyLeHuy { get; set; }
}
```

### Code – `Services/ThongKeKhachHangService.cs`

Đầu file cần `using QuanLyKhachSan.Utils;` để dùng hằng số trạng thái `TTDatPhong` (file `Utils/HangSo.cs` của Đăng).

```csharp
/// <summary>[LINQ - Truy vấn 3 bảng + Nhóm + Tổng hợp + Sắp xếp] Top khách chi tiêu nhiều nhất trong năm.</summary>
public List<TopKhachHangDTO> TopKhachHang(int nam, int soLuong)
{
    using var db = new MyDbContext();
    var q = from hd in db.HoaDon
            join dp in db.DatPhong on hd.MaDatPhong equals dp.MaDatPhong
            join kh in db.KhachHang on dp.MaKH equals kh.MaKH
            where hd.NgayLap.Year == nam
            group hd by new { kh.MaKH, kh.HoTen, kh.CCCD, kh.QuocTich } into g   // khóa nhóm nhiều cột
            select new TopKhachHangDTO
            {
                HoTen = g.Key.HoTen, CCCD = g.Key.CCCD, QuocTich = g.Key.QuocTich,
                SoLanLuuTru = g.Count(),
                TongChiTieu = g.Sum(x => x.TongTien)
            };
    return q.OrderByDescending(x => x.TongChiTieu).Take(soLuong).ToList();
}

/// <summary>[LINQ - Nhóm theo tháng + Đếm có điều kiện] Lượt đặt, hoàn thành, hủy theo từng tháng.</summary>
public List<LuotDatThangDTO> LuotDatTheoThang(int nam)
{
    using var db = new MyDbContext();
    var theoThang = db.DatPhong
        .Where(d => d.NgayDat.Year == nam)
        .GroupBy(d => d.NgayDat.Month)
        .Select(g => new
        {
            Thang = g.Key,
            Tong = g.Count(),
            HoanThanh = g.Count(x => x.TrangThai == TTDatPhong.DaTra),    // Count có điều kiện
            Huy = g.Count(x => x.TrangThai == TTDatPhong.DaHuy)
        })
        .ToList();

    // Đủ 12 tháng; tỷ lệ hủy tính trong bộ nhớ (tránh chia cho 0)
    return Enumerable.Range(1, 12).Select(t =>
    {
        var x = theoThang.FirstOrDefault(r => r.Thang == t);
        int tong = x?.Tong ?? 0, huy = x?.Huy ?? 0;
        return new LuotDatThangDTO
        {
            Thang = t, TongLuot = tong, HoanThanh = x?.HoanThanh ?? 0, DaHuy = huy,
            TyLeHuy = tong == 0 ? 0 : Math.Round(100.0 * huy / tong, 1)
        };
    }).ToList();
}
// LayCacNam(): giống ThongKeDoanhThuService nhưng đọc từ DatPhong.NgayDat. Chép từ final.
```

### Thao tác trong Visual Studio – `Forms/FormThongKeKhachHang`

Giống Bước 8, thêm `lblTop` + `numTop` (NumericUpDown, Min 3, Max 50, Value 10). Hai TabPage: `tabTopKhach` (`Top khách hàng chi tiêu`: `dgvTopKhach` + `bieuDoTopKhach`), `tabLuotDat` (`Lượt đặt / hủy theo tháng`: `dgvLuotDat` + `bieuDoLuotDat`).

```csharp
private void btnXem_Click(object sender, EventArgs e)
{
    if (cboNam.SelectedItem is not int nam) return;
    try
    {
        var top = _service.TopKhachHang(nam, (int)numTop.Value);
        dgvTopKhach.DataSource = top;
        bieuDoTopKhach.DatDuLieu(top.Select(x => (x.HoTen, (double)x.TongChiTieu)), $"Top khách hàng chi tiêu năm {nam}");

        var luot = _service.LuotDatTheoThang(nam);
        dgvLuotDat.DataSource = luot;
        bieuDoLuotDat.DatDuLieu(luot.Select(x => ("T" + x.Thang, (double)x.TongLuot)), $"Số lượt đặt phòng theo tháng năm {nam}", Color.FromArgb(34, 197, 94));
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}
// Load, btnXuatExcel_Click (theo tab đang mở): như Bước 8.
```

### Kiểm chứng bằng SQL

```sql
-- = TopKhachHang(2026, 10)
SELECT TOP 10 kh.HoTen, kh.CCCD, COUNT(*) SoLan, SUM(hd.TongTien) TongChi
FROM HoaDon hd JOIN DatPhong dp ON dp.MaDatPhong = hd.MaDatPhong JOIN KhachHang kh ON kh.MaKH = dp.MaKH
WHERE YEAR(hd.NgayLap) = 2026
GROUP BY kh.MaKH, kh.HoTen, kh.CCCD
ORDER BY TongChi DESC;

-- = LuotDatTheoThang(2026)
SELECT MONTH(NgayDat) Thang, COUNT(*) Tong,
       SUM(CASE WHEN TrangThai = 'DaTra' THEN 1 ELSE 0 END) HoanThanh,
       SUM(CASE WHEN TrangThai = 'DaHuy' THEN 1 ELSE 0 END) Huy
FROM DatPhong WHERE YEAR(NgayDat) = 2026
GROUP BY MONTH(NgayDat) ORDER BY Thang;
```

`g.Count(x => x.TrangThai == TTDatPhong.DaHuy)` tương đương `SUM(CASE WHEN ... THEN 1 ELSE 0 END)`.

**Lỗi thường gặp:** hai khách trùng tên bị gộp làm một (nhóm theo `HoTen` thay vì có cả `MaKH` trong khóa nhóm); `DivideByZeroException` / `NaN` ở tỷ lệ hủy (thiếu `tong == 0 ? 0 : ...`); tháng có phiếu đặt nhưng không có hóa đơn (bình thường: thống kê lượt đặt theo `NgayDat`, doanh thu theo `NgayLap`).
**Điểm dừng:** commit `feat(thongke): thong ke khach hang`.

---

## Bước 10 – Thống kê theo loại phòng

**Mục tiêu:** chọn khoảng ngày → với mỗi loại phòng: số phòng, lượt thuê, số đêm đã bán, doanh thu phòng, **công suất (%)**; biểu đồ đổi được 3 chỉ số.
**Phụ thuộc:** `TinhTien.SoDem` của Đăng đã có trên `develop` (`git merge origin/develop`).

### Code – DTO

```csharp
public class ThongKeLoaiPhongDTO
{
    [DisplayName("Loại phòng")] public string TenLoai { get; set; } = "";
    [DisplayName("Số phòng")] public int SoPhong { get; set; }
    [DisplayName("Lượt thuê")] public int SoLuotThue { get; set; }
    [DisplayName("Số đêm đã bán")] public int SoDemDaBan { get; set; }
    [DisplayName("Doanh thu phòng")] public decimal DoanhThu { get; set; }
    [DisplayName("Công suất (%)")] public double CongSuat { get; set; }
}
```

### Code – `Services/ThongKePhongService.cs`

Đầu file cần `using QuanLyKhachSan.Utils;` để dùng hằng số trạng thái `TTDatPhong` (file `Utils/HangSo.cs` của Đăng).

```csharp
public List<ThongKeLoaiPhongDTO> ThongKeTheoLoaiPhong(DateTime tuNgay, DateTime denNgay)
{
    DateTime tu = tuNgay.Date;
    DateTime denCuoi = denNgay.Date.AddDays(1);          // lấy trọn ngày cuối: < (đến ngày + 1)
    int soNgay = (denCuoi - tu).Days;

    using var db = new MyDbContext();

    // [LINQ - Truy vấn 4 bảng] Các lượt thuê đã trả phòng trong khoảng thời gian (chạy trên SQL)
    var luotThue = (from ct in db.ChiTietDatPhong
                    join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
                    join p in db.Phong on ct.MaPhong equals p.MaPhong
                    join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
                    where dp.TrangThai == TTDatPhong.DaTra && ct.NgayTraThucTe >= tu && ct.NgayTraThucTe < denCuoi
                    select new { l.MaLoaiPhong, ct.DonGia, ct.NgayNhanThucTe, ct.NgayTraThucTe })
                   .ToList();

    // [LINQ - Nhóm trên CSDL] Số phòng của từng loại
    var soPhongTheoLoai = db.Phong.GroupBy(p => p.MaLoaiPhong)
                                  .Select(g => new { MaLoai = g.Key, SoPhong = g.Count() })
                                  .ToDictionary(x => x.MaLoai, x => x.SoPhong);

    var cacLoai = db.LoaiPhong.OrderBy(l => l.GiaTheoDem).ToList();

    // [LINQ - Nhóm (group join) + Tổng hợp] trong bộ nhớ: mỗi loại phòng 1 dòng, kể cả loại không có lượt thuê
    var ketQua = from l in cacLoai
                 join x in luotThue on l.MaLoaiPhong equals x.MaLoaiPhong into nhom
                 let soDem = nhom.Sum(x => TinhTien.SoDem(x.NgayNhanThucTe!.Value, x.NgayTraThucTe!.Value))
                 let soPhong = soPhongTheoLoai.GetValueOrDefault(l.MaLoaiPhong)
                 select new ThongKeLoaiPhongDTO
                 {
                     TenLoai = l.TenLoai,
                     SoPhong = soPhong,
                     SoLuotThue = nhom.Count(),
                     SoDemDaBan = soDem,
                     DoanhThu = nhom.Sum(x => x.DonGia * TinhTien.SoDem(x.NgayNhanThucTe!.Value, x.NgayTraThucTe!.Value)),
                     CongSuat = soPhong == 0 ? 0 : Math.Round(100.0 * soDem / (soPhong * soNgay), 1)
                 };
    return ketQua.ToList();
}
```

**Vì sao làm 2 giai đoạn (SQL rồi bộ nhớ)?** `TinhTien.SoDem` là hàm C# (tối thiểu 1 đêm), EF không dịch sang SQL được. Nên lấy các dòng cần thiết bằng LINQ to Entities trước (`ToList()`), rồi nhóm và tính bằng **LINQ to Objects**. Cả hai đều là LINQ, cùng cú pháp.

**Công suất** = số đêm đã bán ÷ (số phòng × số ngày trong kỳ) × 100.

### Thao tác trong Visual Studio – `Forms/FormThongKePhong`

`pnlLoc` (Dock Top, 60) → `dgvThongKe` (**Dock Top, Height 220**) → `bieuDo` (BieuDoCot, Dock Fill).

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| DateTimePicker | `dtpTu`, `dtpDen` | Custom `dd/MM/yyyy` | – |
| ComboBox | `cboBieuDo` | DropDownList, Items: `Doanh thu phòng`, `Công suất (%)`, `Lượt thuê` | **SelectedIndexChanged** |
| Button | `btnXem`, `btnXuatExcel` | | Click |

```csharp
private void FormThongKePhong_Load(object sender, EventArgs e)
{
    dtpTu.Value = new DateTime(DateTime.Today.Year, 1, 1);   // mặc định từ đầu năm
    dtpDen.Value = DateTime.Today;
    cboBieuDo.SelectedIndex = 0;
    btnXem_Click(sender, e);
}

private void btnXem_Click(object sender, EventArgs e)
{
    if (dtpDen.Value.Date < dtpTu.Value.Date) { ThongBao.CanhBao("\"Đến ngày\" phải sau hoặc bằng \"Từ ngày\"."); return; }
    try
    {
        _ketQua = _service.ThongKeTheoLoaiPhong(dtpTu.Value, dtpDen.Value);
        dgvThongKe.DataSource = _ketQua;
        VeBieuDo();
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void VeBieuDo()
{
    string khoang = $"({dtpTu.Value:dd/MM/yyyy} - {dtpDen.Value:dd/MM/yyyy})";
    switch (cboBieuDo.SelectedIndex)           // đổi chỉ số không cần truy vấn lại CSDL
    {
        case 1: bieuDo.DatDuLieu(_ketQua.Select(x => (x.TenLoai, x.CongSuat)), "Công suất phòng (%) " + khoang, Color.FromArgb(245, 158, 11)); break;
        case 2: bieuDo.DatDuLieu(_ketQua.Select(x => (x.TenLoai, (double)x.SoLuotThue)), "Số lượt thuê " + khoang, Color.FromArgb(34, 197, 94)); break;
        default: bieuDo.DatDuLieu(_ketQua.Select(x => (x.TenLoai, (double)x.DoanhThu)), "Doanh thu phòng " + khoang, Color.FromArgb(37, 99, 235)); break;
    }
}
```

### Kiểm chứng bằng SQL

```sql
DECLARE @tu DATETIME = '2026-01-01', @denCuoi DATETIME = DATEADD(DAY, 1, CAST(GETDATE() AS DATE));
SELECT l.TenLoai, COUNT(x.MaCTDP) LuotThue, ISNULL(SUM(x.SoDem), 0) SoDem, ISNULL(SUM(x.DonGia * x.SoDem), 0) DoanhThu
FROM LoaiPhong l
LEFT JOIN (   -- các lượt thuê đã trả phòng trong kỳ, kèm số đêm (tối thiểu 1)
    SELECT p.MaLoaiPhong, ct.MaCTDP, ct.DonGia,
           CASE WHEN DATEDIFF(DAY, ct.NgayNhanThucTe, ct.NgayTraThucTe) < 1 THEN 1
                ELSE DATEDIFF(DAY, ct.NgayNhanThucTe, ct.NgayTraThucTe) END SoDem
    FROM ChiTietDatPhong ct
    JOIN DatPhong dp ON dp.MaDatPhong = ct.MaDatPhong
    JOIN Phong p ON p.MaPhong = ct.MaPhong
    WHERE dp.TrangThai = 'DaTra' AND ct.NgayTraThucTe >= @tu AND ct.NgayTraThucTe < @denCuoi
) x ON x.MaLoaiPhong = l.MaLoaiPhong
GROUP BY l.TenLoai, l.GiaTheoDem ORDER BY l.GiaTheoDem;
```

`DATEDIFF(DAY, ...)` đếm số lần qua nửa đêm, cho kết quả bằng `(tra.Date - nhan.Date).Days` trong C#. "Doanh thu phòng" ở đây **chưa trừ giảm giá**, nên tổng có thể lớn hơn tổng `TienPhong − GiamGia` của Bước 8; ghi chú điều này khi bảo vệ.

**Lỗi thường gặp:** loại phòng không có lượt thuê bị mất khỏi bảng (dùng `join` thường thay vì `join ... into nhom` (group join)); `InvalidOperationException: Nullable object must have a value` (lượt thuê bị hủy có `NgayNhanThucTe = null`; đã lọc `dp.TrangThai == TTDatPhong.DaTra`); công suất > 100% khi chọn khoảng quá ngắn (lượt thuê trả trong kỳ nhưng nhận từ trước kỳ; nêu đây là giới hạn của cách tính).
**Điểm dừng:** commit `feat(thongke): thong ke theo loai phong va cong suat`; push, PR `feat(thongke): 3 man hinh thong ke` (review: Nguyên); nhắn Đăng nối `mnuTKDoanhThu`, `mnuTKPhong`, `mnuTKKhachHang`.

---

## Phần tài liệu đặc tả em phải viết

### Mục 3 – Chức năng và luồng xử lý (4–5 trang)

Tham khảo `TaiLieu/TaiLieuDacTa_QuanLyKhachSan.docx`, mục 3.

| Mục | Nội dung | Hình / bảng |
|---|---|---|
| 3.1 Danh sách chức năng | Mỗi nhóm: mục đích, đầu vào, xử lý, đầu ra (đăng nhập, phòng, danh mục liên quan, tìm kiếm, đặt phòng, nhận/hủy, gọi dịch vụ, trả phòng, thống kê, sao lưu) | Bảng 4 cột, khoảng 10 dòng |
| 3.2 Giao diện tiêu biểu | 5–6 ảnh: màn hình chính (sơ đồ phòng), quản lý phòng, đặt phòng, trả phòng, thống kê doanh thu; mỗi ảnh 1 câu chú thích | Ảnh chụp (Win+Shift+S) |
| 3.3 Sơ đồ luồng | **Chèn 2 flowchart của Đăng** (đặt phòng, trả phòng) + sơ đồ trạng thái phiếu/phòng | 3 hình |
| 3.4 Sử dụng LINQ | Bảng đối chiếu 5 tình huống bắt buộc → chức năng → vị trí code → toán tử; 2 truy vấn tiêu biểu kèm mục đích, kết quả | Bảng + 2 đoạn code ngắn |

Gom danh sách LINQ của cả nhóm: **Edit → Find and Replace → Find in Files** (Ctrl+Shift+F), tìm `[LINQ`, phạm vi *Entire Solution*.

Đoạn mẫu cho 3.4:

> *Truy vấn "Doanh thu theo tháng" (`ThongKeDoanhThuService.DoanhThuTheoThang`) lọc hóa đơn theo năm bằng `Where`, nhóm theo tháng lập bằng `GroupBy(h => h.NgayLap.Month)`, rồi dùng `Count` và `Sum` tính số hóa đơn, tiền phòng, tiền dịch vụ, giảm giá và doanh thu của từng nhóm. EF Core dịch thành câu `SELECT MONTH(NgayLap), COUNT(*), SUM(...) ... GROUP BY MONTH(NgayLap)`; nhóm kiểm tra lại bằng chính câu SQL này trong SSMS và kết quả khớp từng con số. Các tháng không có hóa đơn được bổ sung giá trị 0 để biểu đồ luôn đủ 12 cột.*

### Mục 5 – Hướng dẫn cài đặt và chạy (½–1 trang)

1. **Yêu cầu:** Windows 10/11; Visual Studio 2026 (workload *.NET desktop development*, có .NET 10 SDK); SQL Server Express 2016 trở lên (instance `SQLEXPRESS`); SSMS.
2. **Tạo CSDL:** mở `Database/QuanLyKhachSan.sql` trong SSMS → F5.
3. **Cấu hình:** sửa `Data Source` trong `QuanLyKhachSan/appsettings.json` (hoặc trong thư mục Publish).
4. **Chạy mã nguồn:** File → Open → Project/Solution → `QuanLyKhachSan.sln` → F5. **Chạy bản Publish:** `3_Publish\QuanLyKhachSan.exe`.
5. **Tài khoản mẫu:** `admin` / `letan1` / `ketoan`, mật khẩu `123456`; `letan3` đã khóa.
6. **Sự cố thường gặp:** không kết nối được CSDL (kiểm tra `Data Source=.\SQLEXPRESS`; trong *Services* bật **SQL Server (SQLEXPRESS)**); mở bằng Open Folder thì không chạy (phải mở file `.sln`).

Trước khi viết, **tự làm thử đúng các bước này trên máy của Nguyên** (máy chưa từng chạy project), ghi lại mọi chỗ vướng.

---

## Chuẩn bị bảo vệ

| # | Câu hỏi | Gợi ý trả lời | Chỉ vào code |
|---|---|---|---|
| 1 | LINQ nhóm và thống kê ở đâu? | `DoanhThuTheoThang` (GroupBy tháng + Sum/Count), `TopDichVu` (join + group + OrderByDescending + Take), `TopKhachHang` (join 3 bảng + group nhiều khóa), `LuotDatTheoThang` (Count có điều kiện) | `Services/ThongKe*Service.cs` |
| 2 | Kết quả thống kê có đúng không, kiểm chứng thế nào? | Viết câu SQL `GROUP BY` tương đương chạy trong SSMS, so từng số; giải thích từng toán tử LINQ tương ứng mệnh đề SQL nào | Bảng đối chiếu Bước 8 |
| 3 | `GroupBy` trả về gì? `g.Key` là gì? | Tập các nhóm; mỗi nhóm có `Key` (giá trị nhóm, ví dụ số tháng) và các phần tử để `Sum/Count` | `DoanhThuTheoThang` |
| 4 | Vì sao tháng không có hóa đơn vẫn hiện? | `Enumerable.Range(1, 12)` + `FirstOrDefault(...) ?? new DTO { Thang = t }` | `DoanhThuTheoThang` |
| 5 | Vì sao top khách nhóm theo cả `MaKH`? | Hai khách trùng tên sẽ bị gộp nếu chỉ nhóm theo `HoTen` | `TopKhachHang` |
| 6 | Công suất phòng tính thế nào? Vì sao có đoạn chạy trong bộ nhớ? | Số đêm bán ÷ (số phòng × số ngày); `TinhTien.SoDem` là hàm C# nên tính bằng LINQ to Objects sau `ToList()`; group join giữ cả loại phòng không có lượt thuê | `ThongKePhongService` |
| 7 | Dịch vụ gắn vào bảng nào, vì sao? | `SuDungDichVu.MaCTDP → ChiTietDatPhong`: biết đúng phòng nào gọi; `DonGia` lưu giá lúc gọi | `DichVuService.ThemSuDung`, ERD |
| 8 | Sao không xóa được dịch vụ Spa? | Đã có `SuDungDichVu` tham chiếu (`Any`) → chỉ cho ngừng kinh doanh (xóa mềm) | `DichVuService.Xoa` |
| 9 | Dữ liệu mẫu sinh thế nào, có bị chồng lịch không? | Cursor duyệt từng phòng, đi dọc thời gian, nghỉ 2–15 ngày giữa các lượt → không chồng; đã kiểm bằng câu SQL tự join | Script SQL vùng Khánh, Bước 4 |
| 10 | **Sửa tại chỗ:** thống kê doanh thu theo **quý** thay vì tháng? | `GroupBy(h => (h.NgayLap.Month - 1) / 3 + 1)` và `Enumerable.Range(1, 4)`; nhãn biểu đồ `"Q" + x.Thang` | `DoanhThuTheoThang` |
| 11 | **Sửa tại chỗ:** top dịch vụ theo **số lượng** thay vì doanh thu? | `q.OrderByDescending(x => x.SoLuong)` | `TopDichVu` |

---

## Checklist hoàn thành

| Yêu cầu đề bài | Phần của Khánh | ☐ |
|---|---|---|
| Thống kê ≥ 1 chức năng, dùng LINQ nhóm / tổng hợp, hiện bảng hoặc biểu đồ | 3 màn hình, 5 truy vấn thống kê, bảng + biểu đồ cột | ☐ |
| LINQ group / sum / count | `GroupBy`, `Sum`, `Count`, `Count(điều kiện)`, group join | ☐ |
| LINQ join ≥ 2 bảng | `TopDichVu` (2), `TopKhachHang` (3), `ThongKeTheoLoaiPhong` (4), `LayPhongDangO` (4) | ☐ |
| LINQ lọc, sắp xếp, select | `DichVuService.LayDanhSach`, `OrderByDescending(...).Take(...)`, `Select` sang tuple cho biểu đồ | ☐ |
| Quản lý dữ liệu liên quan | Dịch vụ: thêm/sửa/xóa, ngừng kinh doanh | ☐ |
| Nghiệp vụ phát sinh có chi tiết | Gọi dịch vụ: lưu đơn giá, chặn sửa sau trả phòng | ☐ |
| Dữ liệu mẫu đủ thử nghiệm | Khoảng 950 phiếu, 900 hóa đơn trải 12 tháng; 6 khách đang ở, 6 phiếu đặt trước | ☐ |
| Kiểm tra dữ liệu, xử lý ngoại lệ | Bắt buộc, độ dài, giá ≥ 0, số lượng 1–100, ngày hợp lệ; `IOException` khi xuất Excel | ☐ |
| Mở rộng | Xuất Excel (cả nhóm dùng), biểu đồ | ☐ |
| Tài liệu | Mục 3 (chức năng, ảnh, LINQ), Mục 5 (cài đặt) | ☐ |

---

## Bảng theo dõi: Bước → file → commit → PR

| Bước | File chính | Nhánh | Commit message | PR |
|---|---|---|---|---|
| 1 | – | `develop` | – | – |
| 2 | `Utils/XuatExcel.cs` | `feature/khanh-excel` | `feat(excel): XuatExcel dung chung` | → develop (**ưu tiên**), review: Nguyên |
| 3 | `Utils/BieuDoCot.cs` | `feature/khanh-bieudo` | `feat(bieudo): control BieuDoCot ve bang GDI+` | → develop |
| 4 | `Database/QuanLyKhachSan.sql` (vùng Khánh) | `feature/khanh-dulieu` | `db: du lieu mau 12 thang va khach dang o` | → develop (**ưu tiên**), review: Đăng |
| 5–6 | `DichVuDTO`, `DichVuService`, `FormDichVu` | `feature/khanh-dichvu` | `feat(dichvu): quan ly dich vu` | → develop |
| 7 | `PhongDangODTO`, `SuDungDichVuDTO`, `DichVuService`, `FormGoiDichVu` | `feature/khanh-goidichvu` | `feat(goidichvu): goi dich vu cho phong dang o` | → develop |
| 8–10 | `ThongKeDTO.cs`, 3 `ThongKe*Service`, 3 `FormThongKe*` | `feature/khanh-thongke` | `feat(thongke): 3 man hinh thong ke` | → develop, review: Nguyên |
| Tài liệu | Mục 3, Mục 5 | `feature/khanh-tailieu` | `docs: muc 3 chuc nang va huong dan cai dat` | → develop |
