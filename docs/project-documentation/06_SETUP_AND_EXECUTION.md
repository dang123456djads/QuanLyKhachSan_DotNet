# 06 – Cài đặt và chạy dự án

## 1. Yêu cầu môi trường

| Thành phần | Yêu cầu | Căn cứ |
|---|---|---|
| Hệ điều hành | Windows (WinForms chỉ chạy trên Windows) | `TargetFramework = net10.0-windows` |
| SDK | .NET 10 SDK (máy khảo sát: 10.0.400) | `.csproj` |
| IDE | **Visual Studio 2026** + workload *.NET desktop development* (VS 2022 không build được .NET 10) | ghi chú trong `.csproj`, `README.md` |
| CSDL | SQL Server (mặc định **SQL Server Express**, instance `SQLEXPRESS`) | `appsettings.json` |
| Công cụ CSDL | SQL Server Management Studio (SSMS) để chạy script | `Database/QuanLyKhachSan.sql` |
| Gói NuGet | Tự khôi phục khi build: EF Core 9.0.23, EF Core SqlServer 9.0.23, ClosedXML 0.104.2 | `.csproj` |
| Quyền SQL | Tài khoản Windows phải tạo/xóa được CSDL (chạy script) và `BACKUP/RESTORE` (chức năng sao lưu) | `Integrated Security=True` |

## 2. Các bước cài đặt

### Bước 1 – Tạo cơ sở dữ liệu
1. Mở SSMS, kết nối tới SQL Server trên máy (ví dụ `.\SQLEXPRESS`).
2. *File → Open → File...* → chọn `Database/QuanLyKhachSan.sql`.
3. Bấm **F5**. Script sẽ:
   - Xóa CSDL `QuanLyKhachSan` nếu đã có (`SET SINGLE_USER WITH ROLLBACK IMMEDIATE` + `DROP DATABASE`).
   - Tạo lại 9 bảng với đầy đủ ràng buộc.
   - Chèn dữ liệu mẫu và lịch sử 12 tháng gần nhất.
   - In bảng đếm số dòng từng bảng để kiểm tra.

> ⚠ Chạy lại script = **mất toàn bộ dữ liệu hiện có**. Muốn giữ dữ liệu thì dùng chức năng Sao lưu trước.

### Bước 2 – Cấu hình chuỗi kết nối
File `QuanLyKhachSan/appsettings.json`:
```json
{
  "ConnectionStrings": {
    "QuanLyKhachSan": "Data Source=.\\SQLEXPRESS;Initial Catalog=QuanLyKhachSan;Integrated Security=True;TrustServerCertificate=true;"
  }
}
```
Chỉ sửa `Data Source` cho đúng máy:

| Máy dùng | `Data Source` |
|---|---|
| SQL Express mặc định | `.\\SQLEXPRESS` |
| SQL Express tên instance khác | `.\\<ten-instance>` |
| SQL Server bản đầy đủ, instance mặc định | `.` hoặc `localhost` |
| Máy phòng lab (theo mẫu của giảng viên) | `GV709` |
| LocalDB | `(localdb)\\MSSQLLocalDB` |

`TrustServerCertificate=true` cần vì `Microsoft.Data.SqlClient` mặc định bật mã hóa kết nối và SQL Express dùng chứng chỉ tự ký.

File này được copy ra thư mục chạy (`bin/Debug/net10.0-windows/`) nhờ `CopyToOutputDirectory = PreserveNewest`. **Sửa file trong thư mục project rồi build lại** (sửa trong `bin` sẽ bị ghi đè lần build sau nếu file nguồn mới hơn).

### Bước 3 – Mở và chạy
**Visual Studio:** *File → Open → Project/Solution* → chọn `QuanLyKhachSan.sln` → **F5**. Không dùng *Open Folder* (VS sẽ không nạp project).

**Dòng lệnh (PowerShell, tại thư mục gốc solution):**
```powershell
dotnet build QuanLyKhachSan.sln
```
```powershell
dotnet run --project QuanLyKhachSan
```

### Bước 4 – Đăng nhập
| Tài khoản | Mật khẩu | Vai trò | Dùng để thử |
|---|---|---|---|
| `admin` | `123456` | Quản lý | Mọi chức năng |
| `letan1`, `letan2` | `123456` | Lễ tân | Khách hàng, đặt/nhận/trả phòng, gọi dịch vụ |
| `ketoan` | `123456` | Kế toán | Trả phòng, thống kê |
| `letan3` | `123456` | Lễ tân (đã khóa) | Thông báo "Tài khoản đã bị khóa" |

## 3. Kiểm tra nhanh sau cài đặt (smoke test)

| # | Thao tác | Kết quả mong đợi |
|---|---|---|
| 1 | Đăng nhập `admin/123456` | Vào màn hình chính, Sơ đồ phòng hiển thị 30 phòng, 4 nhãn đếm trạng thái |
| 2 | Đăng nhập `admin/sai` | "Sai tên đăng nhập hoặc mật khẩu." |
| 3 | Đăng nhập `ketoan` | Chỉ thấy Trả phòng và Thống kê (cùng Sơ đồ phòng, Hệ thống) |
| 4 | *Danh mục → Phòng*, bấm *Sau* | Phân trang 12 phòng/trang, "Trang 2/3" |
| 5 | *Thống kê → Doanh thu* | 12 cột tháng có số liệu (dữ liệu mẫu) |
| 6 | *Nghiệp vụ → Trả phòng*, chọn 1 khách | Hóa đơn tạm tính có tiền phòng + dịch vụ |

## 4. Kịch bản demo đầy đủ (gợi ý khi bảo vệ)

1. `letan1` → *Khách hàng* → thêm khách mới (thử CCCD 11 số để thấy lỗi, rồi sửa đúng 12 số).
2. *Đặt phòng* → chọn khách, ngày nhận hôm nay, trả ngày mai → *Tìm phòng* → tick 2 phòng → nhập cọc → *Đặt phòng* → ghi lại mã phiếu.
3. *Nhận phòng* → chọn phiếu vừa đặt → *Nhận phòng* → Sơ đồ phòng chuyển đỏ "Đang ở" với tên khách.
4. *Gọi dịch vụ* → chọn phòng → thêm 2 "Nước suối".
5. *Trả phòng* → chọn khách → nhập giảm giá → *Thanh toán* → *In hóa đơn* (xem trước).
6. Sơ đồ phòng → phòng vừa trả màu cam "Đang dọn" → click → *Dọn xong* → xanh "Trống".
7. `admin` → *Khách hàng* → chọn khách → *Lịch sử* → thấy phiếu vừa thanh toán và tổng chi tiêu.
8. *Thống kê* → doanh thu tháng hiện tại tăng; *Xuất Excel*.
9. (Tùy chọn) Mở 2 cửa sổ app, đặt cùng 1 phòng cùng lúc → cửa sổ sau báo "Có phòng vừa được người khác đặt".

## 5. Xử lý sự cố thường gặp

| Hiện tượng | Nguyên nhân | Cách xử lý |
|---|---|---|
| "Không kết nối hoặc truy vấn được cơ sở dữ liệu..." khi đăng nhập | SQL Server chưa chạy / sai `Data Source` / chưa chạy script | Bật dịch vụ `SQL Server (SQLEXPRESS)` trong *services.msc*; sửa `appsettings.json`; chạy lại script |
| "Không tìm thấy file appsettings.json cạnh file chạy chương trình." | File không được copy ra `bin` | Kiểm tra `.csproj` còn mục `CopyToOutputDirectory`; Rebuild |
| Lỗi chứng chỉ SSL khi kết nối | Thiếu `TrustServerCertificate=true` | Thêm vào chuỗi kết nối |
| VS báo không hỗ trợ `net10.0-windows` | Dùng VS 2022 / thiếu .NET 10 SDK | Cài VS 2026 hoặc .NET 10 SDK |
| Build lỗi "file is being used by another process" | App đang chạy giữ file `.exe` | Đóng app (hoặc dừng tiến trình `QuanLyKhachSan`) rồi build lại |
| Sao lưu lỗi "Access is denied" / "Operating system error 5" | Tài khoản dịch vụ SQL Server không có quyền ghi thư mục đã chọn | Chọn thư mục SQL có quyền (ví dụ thư mục `Backup` của SQL Server) hoặc cấp quyền thư mục |
| Phục hồi lỗi "Exclusive access could not be obtained" | Còn kết nối khác (SSMS) đang mở CSDL | Đóng cửa sổ truy vấn trong SSMS rồi thử lại (code đã dùng `ROLLBACK IMMEDIATE`) |
| Đăng nhập đúng `123456` vẫn báo sai | CSDL tạo từ script phiên bản trước khi chuyển sang PBKDF2 (chuỗi băm khác định dạng) | Chạy lại `Database/QuanLyKhachSan.sql` bản hiện tại (cột `VARCHAR(100)`, chuỗi `PBKDF2$...`) |
| "Hệ thống đang bận xử lý đặt phòng khác" | Một giao dịch khác giữ `sp_getapplock 'DatPhong'` quá 10 giây | Thử lại sau; kiểm tra không có transaction treo trong SSMS |
| Xuất Excel lỗi "Không ghi được file..." | File cùng tên đang mở trong Excel | Đóng file Excel, xuất lại |

## 6. Cấu trúc đầu ra sau khi build

```
QuanLyKhachSan/bin/Debug/net10.0-windows/
├── QuanLyKhachSan.exe
├── QuanLyKhachSan.dll
├── appsettings.json
├── Microsoft.EntityFrameworkCore*.dll
├── Microsoft.Data.SqlClient.dll
├── ClosedXML.dll, DocumentFormat.OpenXml.dll ...
└── (các dll phụ thuộc khác)
```

Không có bước publish/installer trong dự án; muốn chạy trên máy khác cần cài .NET 10 Desktop Runtime và có SQL Server truy cập được.
