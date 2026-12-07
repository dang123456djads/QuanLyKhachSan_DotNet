# 00 – Tổng quan dự án

## 1. Dự án là gì?

**Quản lý khách sạn** là ứng dụng desktop **C# WinForms** dùng nội bộ cho nhân viên khách sạn (quản lý, lễ tân, kế toán). Ứng dụng quản lý toàn bộ vòng đời lưu trú của khách:

```
Khách hàng → Tìm phòng trống → Đặt phòng → Nhận phòng → Gọi dịch vụ → Trả phòng & thanh toán → Thống kê
```

Đây là bài tập lớn môn *Lập trình .NET* (yêu cầu: WinForms + LINQ + CSDL). Nhóm 3 thành viên: **Đăng** (nhóm trưởng), **Nguyên**, **Khánh**. Mỗi file mã nguồn có dòng `Phụ trách: ...` ghi người viết chính.

## 2. Bài toán nghiệp vụ được giải quyết

| Vấn đề thực tế | Cách ứng dụng giải quyết | Code tương ứng |
|---|---|---|
| Biết phòng nào trống/đang ở/đang dọn | Sơ đồ phòng tô màu theo trạng thái | `Forms/UcSoDoPhong.cs` → `PhongService.LaySoDoPhong()` |
| Đặt trùng phòng cùng khoảng ngày | Kiểm tra giao khoảng ngày + khóa `sp_getapplock` trong transaction | `DatPhongService.TaoDatPhong()` |
| 1 khách đặt nhiều phòng | 1 phiếu `DatPhong` – nhiều dòng `ChiTietDatPhong` | `DatPhongService.TaoDatPhong()` |
| Đổi giá phòng/dịch vụ làm sai hóa đơn cũ | Lưu đơn giá tại thời điểm đặt/gọi | `ChiTietDatPhong.DonGia`, `SuDungDichVu.DonGia` |
| Tính tiền khi trả phòng | Số đêm thực tế × đơn giá + dịch vụ − giảm giá − tiền cọc | `ThanhToanService.TinhHoaDon()` |
| Phân quyền theo vị trí công việc | Ẩn menu theo vai trò | `FormMain.PhanQuyen()` |
| Báo cáo cho quản lý | 3 màn hình thống kê + biểu đồ + xuất Excel | `ThongKe*Service`, `Utils/BieuDoCot.cs`, `Utils/XuatExcel.cs` |
| Mất dữ liệu | Sao lưu/phục hồi bằng `BACKUP/RESTORE DATABASE` | `SaoLuuService` |

## 3. Công nghệ sử dụng (đã xác minh trong `QuanLyKhachSan.csproj`)

| Thành phần | Công nghệ | Phiên bản |
|---|---|---|
| Ngôn ngữ | C# (Nullable + ImplicitUsings bật) | theo SDK .NET 10 |
| Nền tảng | .NET `net10.0-windows`, WinForms | .NET 10 |
| ORM | Entity Framework Core + provider SQL Server | 9.0.23 |
| CSDL | Microsoft SQL Server (mặc định SQL Express) | – |
| Excel | ClosedXML | 0.104.2 |
| In ấn | `System.Drawing.Printing.PrintDocument` + `PrintPreviewDialog` | có sẵn trong .NET |
| Biểu đồ | Control tự vẽ bằng GDI+ (`BieuDoCot : Control`) | tự viết |
| Băm mật khẩu | `Rfc2898DeriveBytes.Pbkdf2` (PBKDF2-SHA256) | có sẵn trong .NET |
| Đọc cấu hình | `System.Text.Json.JsonDocument` đọc `appsettings.json` | có sẵn trong .NET |

**Không dùng:** ASP.NET, Web API, DI container, Repository pattern, interface, async/await, EF Migrations, thư viện biểu đồ bên ngoài.

## 4. Người dùng và vai trò

| Vai trò (mã trong CSDL) | Tên hiển thị | Chức năng thấy được (theo `FormMain.PhanQuyen`) |
|---|---|---|
| `Admin` | Quản lý | Tất cả |
| `LeTan` | Lễ tân | Khách hàng, Tìm phòng, Đặt phòng, Nhận phòng, Gọi dịch vụ, Trả phòng |
| `KeToan` | Kế toán | Trả phòng – thanh toán, Thống kê |

Mọi vai trò đều thấy Sơ đồ phòng, Đổi mật khẩu, Đăng xuất, Thoát.

Tài khoản mẫu (mật khẩu `123456`, từ `Database/QuanLyKhachSan.sql`): `admin`, `letan1`, `letan2`, `ketoan`; `letan3` đã bị khóa (`TrangThai = 0`).

## 5. Phạm vi chức năng

### Đã cài đặt (Implemented)
- Đăng nhập (PBKDF2), đăng xuất, đổi mật khẩu, chặn tài khoản bị khóa.
- CRUD: loại phòng, phòng, dịch vụ, nhân viên, khách hàng.
- Lọc + sắp xếp + **phân trang** (danh sách phòng); lọc nhiều tiêu chí (khách hàng, nhân viên, phiếu đặt).
- Sơ đồ phòng theo tầng, đổi trạng thái Đang dọn → Trống, Bảo trì.
- Tìm phòng trống theo khoảng ngày, loại, số người, giá tối đa.
- Đặt phòng nhiều phòng/phiếu, tiền cọc, chống đặt trùng.
- Nhận phòng, hủy phiếu có lý do.
- Gọi dịch vụ / xóa dịch vụ gọi nhầm.
- Trả phòng: hóa đơn tạm tính, giảm giá, 3 phương thức thanh toán, in/xem trước hóa đơn.
- Lịch sử lưu trú của 1 khách.
- Thống kê doanh thu theo tháng, top dịch vụ, theo loại phòng (công suất), top khách hàng, lượt đặt/hủy theo tháng; biểu đồ cột.
- Xuất Excel từ lưới dữ liệu.
- Sao lưu/phục hồi CSDL.

### Chưa cài đặt (Not implemented)
- Đặt phòng online, khách tự tạo tài khoản.
- Đổi phòng / gia hạn phiếu đang ở, trả từng phòng riêng lẻ trong phiếu nhiều phòng.
- Phân quyền ở tầng Service, nhật ký thao tác (audit log).
- Khóa tài khoản sau nhiều lần đăng nhập sai.
- Unit test.

### Có thể cải tiến (Possible improvements)
- Tách interface + DI để test được Service; chuyển truy vấn sang `async`.
- Kiểm tra quá hạn trả phòng khi tìm phòng trống (xem `ANALYSIS_REPORT.md` mục 7).

## 6. Đọc tiếp
- Cấu trúc thư mục: [01_PROJECT_STRUCTURE.md](01_PROJECT_STRUCTURE.md)
- Luồng hệ thống từ lúc khởi động: [02_SYSTEM_FLOW.md](02_SYSTEM_FLOW.md)
