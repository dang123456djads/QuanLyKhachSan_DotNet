# ANALYSIS REPORT – Khảo sát mã nguồn dự án Quản lý khách sạn

> Giai đoạn 1 của bộ tài liệu. Mọi nhận định dưới đây được rút ra từ việc **đọc trực tiếp mã nguồn** trong thư mục `QuanLyKhachSan/` và script `Database/QuanLyKhachSan.sql` (ngày khảo sát: 07/12/2026).
> Quy ước đường dẫn: tính từ thư mục gốc solution `D:\BTL_DotNet\QuanLyKhachSan\`.

---

## 1. Thông tin nhận diện

| Mục | Giá trị thực tế | Nguồn |
|---|---|---|
| Loại ứng dụng | Desktop WinForms (`OutputType = WinExe`) | `QuanLyKhachSan/QuanLyKhachSan.csproj` |
| Target framework | `net10.0-windows`, `Nullable=enable`, `ImplicitUsings=enable` | `.csproj` |
| ORM | `Microsoft.EntityFrameworkCore` + `.SqlServer` **9.0.23** | `.csproj` |
| Thư viện khác | `ClosedXML` **0.104.2** (xuất Excel) | `.csproj` |
| CSDL | SQL Server, database `QuanLyKhachSan`, mặc định instance `.\SQLEXPRESS` | `QuanLyKhachSan/appsettings.json` |
| Entry point | `Program.Main()` | `QuanLyKhachSan/Program.cs` |
| Solution | `QuanLyKhachSan.sln` (1 project, **không có** project test) | thư mục gốc |
| SDK trên máy khảo sát | .NET SDK 10.0.400 | `dotnet --version` |

## 2. Thống kê mã nguồn

| Thư mục | Số file `.cs` | Vai trò |
|---|---|---|
| `Forms/` | 19 form/usercontrol (mỗi cái gồm `.cs` + `.Designer.cs`) | Tầng giao diện (GUI) |
| `Services/` | 12 (11 lớp service + `TinhTien`) | Tầng nghiệp vụ (BLL) + truy vấn LINQ |
| `Models/` | 10 (`MyDbContext` + 9 entity `Item*`) | Tầng truy cập dữ liệu (DAL) – EF Core |
| `DTO/` | 4 file, 21 lớp DTO | Dữ liệu hiển thị lên `DataGridView` |
| `Utils/` | 11 | Tiện ích dùng chung |
| Tổng | ~4.788 dòng code tự viết + ~4.563 dòng Designer | `wc -l` |

- Có **39 chú thích `[LINQ - ...]`** đánh dấu các truy vấn minh họa yêu cầu LINQ (đếm bằng `grep "\[LINQ"`).
- CSDL có **9 bảng**, toàn bộ khóa/ràng buộc được đặt tên (`PK_`, `FK_`, `UQ_`, `CK_`, `DF_`).

## 3. Kiến trúc thực tế phát hiện được

```
Program.Main ──► FormLogin ──► FormMain ──(MoManHinh)──► Form/UserControl chức năng
                                                            │  new XxxService()
                                                            ▼
                                                   Services (BLL) ──new MyDbContext()──► SQL Server
                                                            │
                                                     DTO (trả về cho Form)
```

**Có trong code:**
- Phân tầng theo thư mục: Forms → Services → Models (`MyDbContext`), cộng DTO và Utils.
- Mỗi phương thức service tự tạo `using var db = new MyDbContext();` (DbContext ngắn hạn, mỗi thao tác một context).
- Transaction tường minh (`db.Database.BeginTransaction()`) ở 3 nghiệp vụ: `DatPhongService.TaoDatPhong`, `DatPhongService.NhanPhong`, `ThanhToanService.ThanhToan`.
- Khóa ứng dụng SQL Server `sp_getapplock` trong `TaoDatPhong` để chống đặt trùng phòng.
- Exception nghiệp vụ riêng `NghiepVuException` (`Utils/NghiepVuException.cs`), xử lý tập trung bởi `ThongBao.XuLyLoi` (`Utils/ThongBao.cs`).
- Bắt lỗi toàn cục: `Application.ThreadException` và `AppDomain.CurrentDomain.UnhandledException` trong `Program.Main`.
- Băm mật khẩu PBKDF2-SHA256 có salt (`Utils/MaHoa.cs`).
- Hằng số trạng thái/vai trò (`Utils/HangSo.cs`) khớp ràng buộc `CHECK` trong SQL.
- Phân quyền theo vai trò ở **tầng giao diện** (`FormMain.PhanQuyen`, `Session.CoQuyen`).

**KHÔNG có trong code (khẳng định để tránh trình bày sai khi bảo vệ):**

| Khái niệm | Trạng thái | Ghi chú |
|---|---|---|
| Dependency Injection container | Không có | Form tạo service bằng `new`, service tạo `MyDbContext` bằng `new` |
| Interface (`IXxxService`, `IRepository`) | Không có | Không file nào khai báo `interface` |
| Repository / Unit of Work pattern | Không có | Service dùng thẳng `DbSet` của `MyDbContext` |
| Middleware, routing, controller, API | Không có | Đây là ứng dụng desktop, không phải ASP.NET |
| `async/await` | Không có | Mọi truy vấn chạy đồng bộ trên UI thread |
| EF Core Migrations | Không có | Schema tạo bằng script SQL viết tay |
| Navigation property (`virtual`, `ICollection`) | Không có | Quan hệ được nối bằng `join` LINQ tường minh |
| Fluent API (`OnModelCreating`) | Không có | Chỉ dùng Data Annotation `[Table]`, `[Key]`, `[Column(TypeName)]` |
| Unit test | Không có | Solution chỉ có 1 project |
| Logging framework | Không có | Chỉ có nhật ký hiển thị trong `FormSaoLuu.GhiNhatKy` (TextBox, không ghi file) |
| Kiểm tra quyền trong Service | Không có | Service không đọc `Session`; quyền chỉ chặn ở UI |
| Đặt phòng online / khách tự đăng ký | Không có | Chỉ nhân viên thao tác trên desktop |

## 4. Danh sách chức năng phát hiện được (theo màn hình)

| # | Chức năng | Form | Service chính | Vai trò được thấy menu |
|---|---|---|---|---|
| 1 | Đăng nhập / đăng xuất | `FormLogin`, `FormMain` | `NhanVienService.DangNhap` | Tất cả |
| 2 | Đổi mật khẩu | `FormDoiMatKhau` | `NhanVienService.DoiMatKhau` | Tất cả |
| 3 | Sơ đồ phòng + đổi trạng thái | `UcSoDoPhong` | `PhongService.LaySoDoPhong`, `DemTheoTrangThai`, `CapNhatTrangThai` | Tất cả xem; Admin/Lễ tân đổi trạng thái |
| 4 | Quản lý loại phòng | `FormLoaiPhong` | `LoaiPhongService` | Admin |
| 5 | Quản lý phòng (lọc, sắp xếp, phân trang) | `FormPhong` | `PhongService.LayDanhSach/Them/Sua/Xoa` | Admin |
| 6 | Quản lý dịch vụ | `FormDichVu` | `DichVuService` | Admin |
| 7 | Quản lý nhân viên | `FormNhanVien` | `NhanVienService` | Admin |
| 8 | Quản lý khách hàng + lịch sử lưu trú | `FormKhachHang`, `FormLichSuKhach` | `KhachHangService`, `DatPhongService.LichSuKhach` | Admin, Lễ tân |
| 9 | Tìm phòng trống | `FormTimPhong` | `PhongService.TimPhongTrong` | Admin, Lễ tân |
| 10 | Đặt phòng (1 phiếu nhiều phòng) | `FormDatPhong` | `DatPhongService.TaoDatPhong` | Admin, Lễ tân |
| 11 | Nhận phòng / hủy phiếu | `FormNhanPhong` | `DatPhongService.NhanPhong`, `HuyDatPhong` | Admin, Lễ tân |
| 12 | Gọi dịch vụ | `FormGoiDichVu` | `DichVuService.ThemSuDung/XoaSuDung` | Admin, Lễ tân |
| 13 | Trả phòng – thanh toán – in hóa đơn | `FormTraPhong` | `ThanhToanService.TinhHoaDon/ThanhToan` | Admin, Lễ tân, Kế toán |
| 14 | Thống kê doanh thu | `FormThongKeDoanhThu` | `ThongKeDoanhThuService` | Admin, Kế toán |
| 15 | Thống kê theo loại phòng | `FormThongKePhong` | `ThongKePhongService` | Admin, Kế toán |
| 16 | Thống kê khách hàng | `FormThongKeKhachHang` | `ThongKeKhachHangService` | Admin, Kế toán |
| 17 | Sao lưu / phục hồi CSDL | `FormSaoLuu` | `SaoLuuService` | Admin |
| 18 | Xuất Excel | nhiều form | `Utils/XuatExcel.TuLuoi` | theo form chứa nút |

## 5. Vòng đời dữ liệu cốt lõi (state machine)

- `DatPhong.TrangThai`: `DaDat` → `DaNhan` (nhận phòng) → `DaTra` (thanh toán); hoặc `DaDat` → `DaHuy`.
- `Phong.TrangThai`: `Trong` → `DangO` (nhận phòng) → `DonDep` (thanh toán) → `Trong` (dọn xong, thao tác tay trên sơ đồ); `Trong/DonDep` ↔ `BaoTri`.
- `DangO` **chỉ** được đặt/bỏ qua nghiệp vụ (chặn trong `PhongService.KiemTraDoiTrangThai`).

## 6. Điểm mạnh kỹ thuật quan sát được

1. Giá được **chụp lại tại thời điểm phát sinh**: `ChiTietDatPhong.DonGia` (lúc đặt), `SuDungDichVu.DonGia` (lúc gọi) → đổi bảng giá không làm sai hóa đơn cũ.
2. Kiểm tra phòng trống được thực hiện **lại** bên trong transaction + applock (`TaoDatPhong`), không tin kết quả tìm kiếm trên form.
3. Ràng buộc trùng lặp ở cả 2 tầng: service kiểm tra trước (thông báo thân thiện) + `UNIQUE`/`CHECK` trong SQL (chốt chặn cuối).
4. Không cho xóa dữ liệu đã có lịch sử (phòng, khách, nhân viên, dịch vụ, loại phòng) – chỉ khóa/ngừng.
5. Thông báo lỗi đăng nhập chung chung ("Sai tên đăng nhập hoặc mật khẩu") để không lộ tài khoản tồn tại.

## 7. Rủi ro / giới hạn phát hiện được (ghi nhận trung thực)

| # | Giới hạn | Vị trí | Mức độ |
|---|---|---|---|
| 1 | Phân quyền chỉ ở UI; Service không kiểm tra vai trò | `FormMain.PhanQuyen`, mọi Service | Trung bình (chấp nhận được với app desktop nội bộ) |
| 2 | Truy vấn đồng bộ trên UI thread → form "đứng" khi CSDL chậm | Mọi Form | Thấp với dữ liệu BTL |
| 3 | Không giới hạn số lần đăng nhập sai | `NhanVienService.DangNhap` | Thấp |
| 4 | `NhanPhong`/`ThanhToan` dựa vào kiểm tra trạng thái trong transaction mặc định (READ COMMITTED), không dùng applock; hóa đơn trùng bị chặn cuối bởi `UQ_HoaDon_DatPhong` | `DatPhongService.NhanPhong`, `ThanhToanService.ThanhToan` | Thấp |
| 5 | Khách ở quá ngày trả dự kiến: `TimPhongTrong` chỉ xét `NgayTraDuKien`, nên phòng có thể được đặt cho người khác; khi đó `NhanPhong` sẽ chặn vì phòng chưa `Trong` | `PhongService.TimPhongTrong`, `DatPhongService.NhanPhong` | Trung bình (nghiệp vụ) |
| 6 | Sao lưu ghi file `.bak` ở **máy chạy SQL Server** (đường dẫn phía server), cần quyền ghi của tài khoản dịch vụ SQL | `SaoLuuService.SaoLuu` | Lưu ý vận hành |
| 7 | Không có unit test, không có log ra file | Toàn solution | Trung bình |

## 8. Kế hoạch các giai đoạn tiếp theo

| Giai đoạn | Sản phẩm |
|---|---|
| 2 – Trace từng chức năng | Ghi nhận trong `03_FEATURE_FLOWS.md` |
| 3 – Viết tài liệu | `00` → `08` |
| 4 – QA | Kiểm tra đường dẫn, tên lớp/phương thức, cú pháp Mermaid, tính nhất quán |
| 5 – Chỉ mục | `README.md` |
