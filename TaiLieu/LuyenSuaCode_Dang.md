# Luyện tiêu chí 6 – Sửa chức năng trực tiếp (phần của Đăng)

> Tiêu chí 6 (2,0 điểm): *"Chỉnh sửa hoặc bổ sung một chức năng nhỏ theo yêu cầu của giảng viên. Chạy thử và kiểm tra kết quả sau khi sửa."*
>
> File này có 10 bài, xếp từ dễ đến khó, tất cả trên module của bạn: **Nhân viên, Dịch vụ, Trả phòng, Thống kê doanh thu**.
> Mỗi bài đã được build thử và chạy trên CSDL thật (trên một bản sao, code thật **chưa bị sửa**).

---

## 0. Quy trình 5 bước – dùng cho mọi yêu cầu của thầy

1. **Hỏi lại cho rõ.** Ví dụ: "Dạ thầy muốn chặn ở lúc *thêm* hay cả lúc *sửa* ạ?"
2. **Tìm đúng chỗ.** Hệ thống chia lớp như sau, nên biết yêu cầu thuộc loại nào là biết mở file nào:

   | Loại yêu cầu | Sửa ở đâu |
   |---|---|
   | Kiểm tra dữ liệu, quy tắc nghiệp vụ (cấm, bắt buộc, giới hạn) | `Services/…Service.cs`, hàm `KiemTraHopLe` / `Them` / `Sua` / `Xoa` |
   | Lọc, tìm kiếm, sắp xếp, thêm số liệu (LINQ) | `Services/…Service.cs`, hàm `LayDanhSach` / thống kê |
   | Thêm cột vào lưới | `DTO/…DTO.cs` (thêm thuộc tính) **và** Service (gán giá trị trong `Select`) |
   | Đổi chữ hiển thị, thêm nút/ô chọn | `Forms/FormX.cs` + thiết kế giao diện (Designer) |
   | Cách tính tiền | `Services/TinhTien.cs`, `Services/ThanhToanService.cs` |

3. **Sửa ít nhất có thể.** Bắt chước dòng code bên cạnh. Ví dụ đã có `if (...) throw new Exception("...")` thì viết thêm 1 dòng y như vậy.
4. **Chạy (F5) và thử cả hai trường hợp:** một trường hợp **phải bị chặn hoặc thay đổi**, một trường hợp **vẫn chạy bình thường**.
5. **Nói cho thầy nghe:** "Em sửa ở file …, hàm …, thêm điều kiện …; em thử nhập … thì báo lỗi, nhập … thì lưu được."

**Phím tắt Visual Studio nên nhớ:**
- `Ctrl+Shift+F`: tìm chữ trong cả project. Ví dụ tìm câu thông báo đang hiện trên màn hình để ra đúng dòng code.
- `F12`: nhảy tới nơi định nghĩa hàm.
- `Shift+F12`: xem hàm này được gọi ở những đâu.
- `Ctrl+.`: tự thêm `using` khi bị gạch đỏ.
- `Ctrl+Shift+B`: build. `F5`: chạy.
- `Ctrl+Z`: hoàn tác.

> ⚠️ **Luyện xong nhớ hoàn tác bằng Ctrl+Z.** Không dùng `git restore`/`git checkout .`: project đang có nhiều thay đổi chưa commit (của cả nhóm), các lệnh đó sẽ xóa mất.

---

## Bài 1 – Thống kê chỉ hiện Top 5 dịch vụ (dễ)

**Thầy yêu cầu:** "Màn hình thống kê doanh thu, bảng dịch vụ bán chạy chỉ hiện 5 dịch vụ thôi."

**Gợi ý:** mở `Forms/FormThongKeDoanhThu.cs`, tìm chỗ gọi `TopDichVu`.

<details><summary>Lời giải</summary>

```csharp
var topDV = _service.TopDichVu(nam, 5);   // trước là 10
```
**Giải thích:** tham số `soLuong` được truyền vào `.Take(soLuong)` trong `ThongKeDoanhThuService.TopDichVu`. `Take(n)` lấy n dòng đầu sau khi đã sắp xếp doanh thu giảm dần.

**Thử:** mở Thống kê doanh thu → bảng bên phải chỉ còn 5 dòng.
</details>

---

## Bài 2 – Đơn giá dịch vụ phải từ 1.000 đ (dễ)

**Thầy yêu cầu:** "Không cho nhập dịch vụ có giá dưới 1.000 đồng."

**Gợi ý:** `Services/DichVuService.cs`, hàm `KiemTraHopLe` ở cuối file. Hàm này được cả `Them` và `Sua` gọi, nên sửa một chỗ là chặn được cả hai.

<details><summary>Lời giải</summary>

```csharp
if (dv.DonGia < 1000) throw new Exception("Đơn giá phải từ 1.000 đ trở lên.");
// thay cho dòng: if (dv.DonGia < 0) throw new Exception("Đơn giá không được âm.");
```
**Giải thích:** `throw` dừng hàm ngay, nên không chạy tới `SaveChanges()`. Ở Form, khối `catch` gọi `ThongBao.XuLyLoi(ex)`, hàm này hiện `ex.Message` lên hộp cảnh báo.

**Thử:** thêm dịch vụ giá 500 → báo lỗi. Giá 5.000 → thêm được.
</details>

---

## Bài 3 – Mật khẩu ít nhất 8 ký tự và có chữ số (dễ)

**Thầy yêu cầu:** "Mật khẩu nhân viên phải dài ít nhất 8 ký tự và có ít nhất 1 chữ số."

**Gợi ý:** `Services/NhanVienService.cs`, hàm `KiemTraMatKhau` (cuối file). Hàm này được gọi ở `Them`, `Sua` (khi có nhập mật khẩu mới) và `DoiMatKhau`.

<details><summary>Lời giải</summary>

```csharp
private static void KiemTraMatKhau(string matKhau)
{
    if (string.IsNullOrEmpty(matKhau) || matKhau.Length < 8)
        throw new Exception("Mật khẩu phải có ít nhất 8 ký tự.");
    if (!matKhau.Any(char.IsDigit))
        throw new Exception("Mật khẩu phải có ít nhất 1 chữ số.");
}
```
**Giải thích:** một chuỗi (`string`) cũng là một dãy ký tự, nên dùng được LINQ. `Any(char.IsDigit)` trả `true` nếu có ít nhất 1 ký tự là chữ số.

**Thử:** thêm nhân viên mật khẩu `abc12` → báo "ít nhất 8 ký tự". `abcdefgh` → báo "ít nhất 1 chữ số". `abcdefg1` → thêm được.
</details>

---

## Bài 4 – Tìm nhân viên theo số điện thoại (trung bình)

**Thầy yêu cầu:** "Ô tìm kiếm nhân viên tìm được cả theo số điện thoại."

**Gợi ý:** `NhanVienService.LayDanhSach`, dòng `q = q.Where(...)` đầu tiên.

<details><summary>Lời giải</summary>

```csharp
if (tuKhoa != "") q = q.Where(x => x.HoTen.Contains(tuKhoa)
                                || x.TenDangNhap.Contains(tuKhoa)
                                || (x.SDT != null && x.SDT.Contains(tuKhoa)));
```
**Giải thích:**
- `SDT` có kiểu `string?`, tức là có thể null, nên phải kiểm tra `!= null` trước.
- `||` nghĩa là "hoặc".
- EF Core dịch đoạn này thành `WHERE HoTen LIKE N'%…%' OR … OR (SDT IS NOT NULL AND SDT LIKE N'%…%')`.

Nên sửa thêm chữ gợi ý trong ô tìm kiếm cho khớp (thuộc tính `PlaceholderText` của `txtTimKiem` trong Designer).

**Thử:** gõ `09` rồi Enter → ra các nhân viên có SĐT chứa "09". Đã chạy thử trên CSDL: ra 5 nhân viên.
</details>

---

## Bài 5 – Danh sách dịch vụ sắp xếp theo giá giảm dần (dễ)

**Thầy yêu cầu:** "Danh sách dịch vụ xếp dịch vụ đắt nhất lên đầu."

**Gợi ý:** `DichVuService.LayDanhSach`, chỗ `OrderBy`.

<details><summary>Lời giải</summary>

```csharp
return q.OrderByDescending(d => d.DonGia).ThenBy(d => d.TenDV)
```
**Giải thích:**
- `OrderBy` sắp tăng dần, `OrderByDescending` sắp giảm dần.
- `ThenBy` là tiêu chí phụ: các dịch vụ cùng giá thì xếp theo tên.
- Tương ứng SQL là `ORDER BY DonGia DESC, TenDV`.

**Thử:** mở Dịch vụ → dòng đầu là dịch vụ giá cao nhất. Đã chạy thử: dòng đầu là Spa – Massage, 400.000 đ.
</details>

---

## Bài 6 – Thêm cột "Tổng doanh thu" vào lưới dịch vụ (trung bình – khó)

**Thầy yêu cầu:** "Lưới dịch vụ thêm một cột cho biết mỗi dịch vụ đã thu được bao nhiêu tiền."

**Gợi ý:** cần sửa **2 file**:
1. `DTO/DichVuDTO.cs`: thêm thuộc tính vào lớp `DichVuDTO`. Lưới tự tạo cột từ các thuộc tính, `[DisplayName]` là tên cột.
2. `DichVuService.LayDanhSach`: gán giá trị trong `Select`, bắt chước dòng `SoLanSuDung`.

<details><summary>Lời giải</summary>

```csharp
// DichVuDTO
[DisplayName("Tổng doanh thu")] public decimal TongDoanhThu { get; set; }

// DichVuService.LayDanhSach, trong new DichVuDTO { ... }
SoLanSuDung = db.SuDungDichVu.Count(s => s.MaDV == d.MaDV),
TongDoanhThu = db.SuDungDichVu.Where(s => s.MaDV == d.MaDV).Sum(s => s.SoLuong * s.DonGia)
```
**Giải thích:**
- Đây là truy vấn con trên bảng `SuDungDichVu`: lọc các lần gọi của dịch vụ đó, rồi cộng `SoLuong × DonGia`.
- Dùng `s.DonGia`, tức giá lúc gọi đã lưu trong SuDungDichVu, chứ không dùng `d.DonGia`. Lý do: giá dịch vụ có thể đổi sau đó.
- Nhớ thêm dấu **phẩy** sau dòng `SoLanSuDung`.

**Thử:** mở Dịch vụ → có cột mới. Đã chạy thử: Spa – Massage 123.200.000 đ, còn Karaoke chưa ai gọi thì ra 0.
</details>

---

## Bài 7 – Không cho xóa tài khoản Quản lý (dễ)

**Thầy yêu cầu:** "Không được xóa nhân viên có vai trò Quản lý."

**Gợi ý:** `NhanVienService.Xoa`, ngay sau dòng kiểm tra `nv == null`.

<details><summary>Lời giải</summary>

```csharp
if (nv.VaiTro == VaiTroNV.Admin) throw new Exception("Không được xóa tài khoản Quản lý.");
```
**Giải thích:**
- `VaiTroNV.Admin` là hằng số `"Admin"` khai báo trong `Utils/HienThi.cs`. Dùng hằng số thì tránh gõ sai chuỗi.
- Phải đặt **sau** dòng kiểm tra null, vì nếu `nv` là null thì truy cập `nv.VaiTro` sẽ bị lỗi.

**Thử:** chọn một nhân viên vai trò Quản lý (không phải chính mình) → Xóa → báo lỗi. Bài này mình chỉ build thử, không chạy, vì chạy sẽ đụng tới việc xóa dữ liệu.
</details>

---

## Bài 8 – Thống kê: hiện tháng có doanh thu cao nhất (trung bình)

**Thầy yêu cầu:** "Dòng tổng kết năm cho biết thêm tháng nào doanh thu cao nhất."

**Gợi ý:** `FormThongKeDoanhThu.btnXem_Click`, dòng `lblTongNam.Text = ...`. Danh sách `theoThang` đã có đủ 12 tháng.

<details><summary>Lời giải</summary>

```csharp
var thangCao = theoThang.OrderByDescending(x => x.DoanhThu).First();
lblTongNam.Text = $"Năm {nam}: {theoThang.Sum(x => x.SoHoaDon):N0} hóa đơn  |  Doanh thu: {theoThang.Sum(x => x.DoanhThu):N0} đ"
                + $"  |  Cao nhất: tháng {thangCao.Thang} ({thangCao.DoanhThu:N0} đ)";
```
**Giải thích:**
- Đây là LINQ chạy **trong bộ nhớ** (trên `List`), không truy vấn lại CSDL.
- Sắp giảm dần rồi lấy phần tử đầu (`First`). Dùng `First` an toàn vì danh sách luôn có 12 phần tử.
- `:N0` định dạng số có dấu phân cách hàng nghìn.

**Thử:** đã chạy thử: năm 2026 cao nhất là tháng 1 (261.350.000 đ).
</details>

---

## Bài 9 – Trả phòng sau 12 giờ trưa tính thêm 1 đêm (trung bình)

**Thầy yêu cầu:** "Khách trả phòng sau 12 giờ trưa thì tính thêm một đêm."

**Gợi ý:** cách đếm số đêm nằm ở `Services/TinhTien.cs`, hàm `SoDem`. Hàm này được gọi ở 2 nơi (bấm `Shift+F12` để xem):
- `ThanhToanService`: tính tiền hóa đơn;
- `ThongKePhongService`: "Số đêm đã bán" trong thống kê của Nguyên.

Sửa ở đây thì cả hai chỗ đều đổi theo. Nên nói điều này với thầy, vì đó là ưu điểm của việc gom quy tắc vào một hàm dùng chung.

<details><summary>Lời giải</summary>

```csharp
int soDem = (ngayTra.Date - ngayNhan.Date).Days;
if (ngayTra.Hour >= 12) soDem = soDem + 1;
if (soDem < 1) soDem = 1;
```
**Giải thích:**
- `.Date` bỏ phần giờ, nên phép trừ ra số ngày chênh lệch.
- `.Hour` là giờ trả phòng (0–23).
- Dòng `soDem < 1` vẫn giữ để bảo đảm tối thiểu 1 đêm.

**Thử:** đã chạy thử hàm: nhận 10/1 lúc 14h, trả 12/1 lúc 11h → 2 đêm; trả 12/1 lúc 13h → 3 đêm. Trên chương trình: mở Trả phòng, xem hóa đơn tạm. Nếu lúc thử đã quá 12h trưa thì số đêm sẽ tăng thêm 1.
</details>

---

## Bài 10 – Thêm ô chọn "Chỉ nhân viên đang làm" (khó – có sửa giao diện)

**Thầy yêu cầu:** "Thêm một ô tick để lọc chỉ hiện nhân viên còn đang làm."

**Các bước trong Visual Studio:**
1. Mở `FormNhanVien.cs` ở chế độ thiết kế: nhấp đúp vào file, hoặc bấm `Shift+F7`.
2. Toolbox → kéo **CheckBox** thả vào thanh tìm kiếm, bên phải nút **Tìm**.
3. Cửa sổ Properties: `(Name)` = `chkChiDangLam`, `Text` = `Chỉ nhân viên đang làm`.
4. **Nhấp đúp** vào CheckBox → VS tự tạo hàm `chkChiDangLam_CheckedChanged`.
5. Sửa Service và Form như lời giải.

<details><summary>Lời giải</summary>

```csharp
// FormNhanVien.cs
private void chkChiDangLam_CheckedChanged(object sender, EventArgs e)
{
    TaiDuLieu();
}
// trong TaiDuLieu():
dgvNhanVien.DataSource = _service.LayDanhSach(txtTimKiem.Text, cboLocVaiTro.SelectedValue as string, chkChiDangLam.Checked);

// NhanVienService.cs
public List<NhanVienDTO> LayDanhSach(string tuKhoa, string? vaiTro, bool chiDangLam)
...
if (!string.IsNullOrEmpty(vaiTro)) q = q.Where(x => x.VaiTro == vaiTro);
if (chiDangLam) q = q.Where(x => x.TrangThai);
```
**Giải thích:**
- Thêm tham số `bool` cho hàm Service. Form đọc `Checked` của ô tick rồi truyền vào.
- Cách lọc nối tiếp nhiều `Where` giống như với vai trò: điều kiện nào có thì mới thêm vào câu truy vấn.
- Đổi chữ ký (danh sách tham số) của hàm thì mọi chỗ gọi hàm đều phải sửa theo. Dùng `Shift+F12` để tìm các chỗ đó (ở đây chỉ có 1 chỗ).

**Thử:** tick ô → danh sách bớt các tài khoản đã khóa. Đã chạy thử: 4/5 nhân viên.
</details>

---

## Bài 11 – Xuất bảng thống kê ra file Excel (khó – thêm thư viện)

> ✅ **Chức năng này đã được đưa vào project thật** (màn hình Thống kê doanh thu). Muốn luyện thì làm lại cho màn hình khác, ví dụ xuất danh sách Nhân viên. Lúc đó chỉ cần làm Bước 3 với `dgvNhanVien`, vì `XuatExcel.cs` và ClosedXML đã có sẵn.

**Thầy yêu cầu:** "Thêm nút xuất bảng thống kê doanh thu ra Excel."

**Ý tưởng:** .NET không có sẵn hàm ghi file `.xlsx`, nên cần thư viện **ClosedXML** (miễn phí, cài qua NuGet). Viết một hàm dùng chung nhận vào một `DataGridView`. Hàm này lấy tiêu đề cột làm dòng 1, mỗi dòng của lưới thành một dòng Excel. Nhờ vậy form nào có lưới cũng xuất được.

**Bước 1 – Cài thư viện:**
- chuột phải project → **Manage NuGet Packages** → **Browse**;
- gõ `ClosedXML` → **Install**.

File `.csproj` sẽ có thêm dòng `<PackageReference Include="ClosedXML" ... />`.

**Bước 2 – Tạo file `Utils/XuatExcel.cs`** (chuột phải thư mục Utils → Add → Class):

<details><summary>Code XuatExcel.cs</summary>

```csharp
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
```
</details>

**Bước 3 – Thêm nút trên `FormThongKeDoanhThu`:**
- mở Designer, kéo một **Button** vào thanh trên, cạnh nút "Thống kê";
- `(Name)` = `btnXuatExcel`, `Text` = `Xuất Excel`;
- nhấp đúp vào nút để tạo hàm `btnXuatExcel_Click`.

<details><summary>Code nút Xuất Excel</summary>

```csharp
private void btnXuatExcel_Click(object sender, EventArgs e)
{
    // Xuất bảng của tab đang mở
    DataGridView luoi = dgvThang;
    string ten = "DoanhThuTheoThang";
    if (tabThongKe.SelectedTab == tabDichVu)
    {
        luoi = dgvDichVu;
        ten = "TopDichVu";
    }
    if (luoi.Rows.Count == 0)
    {
        ThongBao.CanhBao("Chưa có dữ liệu để xuất.");
        return;
    }
    try
    {
        if (XuatExcel.HoiVaXuat(luoi, ten, $"{ten}_{cboNam.SelectedItem}.xlsx"))
            ThongBao.ThanhCong("Đã xuất file Excel.");
    }
    catch (Exception ex)
    {
        ThongBao.XuLyLoi(ex);   // ví dụ: file đang mở trong Excel nên không ghi đè được
    }
}
```
</details>

**Giải thích khi thầy hỏi:**
- **Vì sao lấy dữ liệu từ lưới chứ không truy vấn lại CSDL:** file Excel ra **đúng như những gì người dùng đang thấy**, kể cả sau khi đã lọc hay chọn năm. Tên cột lấy từ `HeaderText`, tức là từ `[DisplayName]` trong DTO.
- **`Cast<DataGridViewColumn>()`:** `luoi.Columns` là kiểu collection cũ, chưa dùng LINQ được. `Cast` đổi nó sang dạng dùng được `Where`/`OrderBy`.
- **`is decimal so`:** kiểm tra kiểu của ô, đúng kiểu thì gán luôn vào biến `so`. Ghi số dưới dạng số thật, không phải chữ, thì trong Excel vẫn tính tổng (SUM) được.
- **`using var wb`:** giải phóng file và bộ nhớ khi hàm kết thúc, giống `using var db` trong Service.
- **`try/catch`:** lỗi hay gặp nhất là file cùng tên đang mở trong Excel nên không ghi đè được. Có `catch` thì chương trình hiện thông báo thay vì bị dừng.

**Thử:** mở Thống kê doanh thu → Xuất Excel → lưu → mở file. Đã chạy thử trên bản sao: file có dòng tiêu đề và 12 dòng tháng, ví dụ tháng 1 là 71 hóa đơn, 261.350.000 đ.

**Dùng cho form khác:** chỉ cần thêm nút và gọi `XuatExcel.HoiVaXuat(dgvNhanVien, "NhanVien", "NhanVien.xlsx")`.

---

## Tự luyện thêm (không có lời giải – tự làm rồi hỏi lại)

- Dịch vụ: tên dịch vụ phải dài ít nhất 3 ký tự.
- Gọi dịch vụ: số lượng tối đa mỗi lần là 20 thay vì 100 (`DichVuService.ThemSuDung`).
- Trả phòng: giảm giá không được quá 50% tổng tiền (`ThanhToanService.TinhHoaDon`).
- Nhân viên: lưới thêm cột "Số hóa đơn đã lập" (đếm trong bảng `HoaDon`, bắt chước `SoPhieuDaLap`).
- Thống kê: thêm dòng "Trung bình mỗi tháng: … đ" vào `lblTongNam` (gợi ý: `Average`).
