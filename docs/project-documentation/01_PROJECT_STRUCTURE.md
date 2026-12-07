# 01 – Cấu trúc dự án

## 1. Cây thư mục (đã lược bỏ `bin/`, `obj/`)

```
D:\BTL_DotNet\QuanLyKhachSan\
├── QuanLyKhachSan.sln              Solution (1 project)
├── README.md                       Hướng dẫn chạy nhanh + kiến trúc tóm tắt
├── Database\
│   └── QuanLyKhachSan.sql          Script tạo CSDL, 9 bảng, ràng buộc, dữ liệu mẫu 12 tháng
├── HuongDan\                       Hướng dẫn nội bộ cho từng thành viên (00..04 .md + Word)
├── TaiLieu\                        Tài liệu đặc tả nộp thầy (.docx, .pdf, hình)
├── docs\project-documentation\     Bộ tài liệu này
└── QuanLyKhachSan\                 Project WinForms
    ├── Program.cs                  Entry point: vòng lặp Đăng nhập → Màn hình chính
    ├── QuanLyKhachSan.csproj       net10.0-windows, EF Core 9.0.23, ClosedXML
    ├── appsettings.json            Chuỗi kết nối (copy ra thư mục chạy)
    ├── Forms\                      Tầng giao diện (19 màn hình)
    ├── Services\                   Tầng nghiệp vụ + LINQ (11 service + TinhTien)
    ├── Models\                     MyDbContext + 9 entity Item*
    ├── DTO\                        21 lớp dữ liệu hiển thị
    └── Utils\                      11 tiện ích dùng chung
```

## 2. Sơ đồ phụ thuộc giữa các tầng

```mermaid
flowchart TD
    P["Program.cs"] --> FL["Forms/FormLogin"]
    P --> FM["Forms/FormMain"]
    FM -->|"MoManHinh(new FormX())"| F["Forms/* (15 màn hình nhúng + 2 hộp thoại)"]
    FL --> S["Services/*Service"]
    F -->|"new XxxService()"| S
    S -->|"using var db = new MyDbContext()"| M["Models/MyDbContext + Item*"]
    M -->|"EF Core UseSqlServer"| DB[("SQL Server: QuanLyKhachSan")]
    S --> D["DTO/*"]
    F --> D
    F --> U["Utils/*"]
    S --> U
    M --> U
```

Quy tắc phụ thuộc thực tế:
- **Forms** chỉ gọi **Services** (không Form nào tạo `MyDbContext`). Đã kiểm tra: `grep "new MyDbContext" Forms/` không có kết quả.
- **Services** dùng `MyDbContext` trực tiếp, trả về DTO hoặc entity `Item*`.
- **Models** chỉ phụ thuộc `Utils/CauHinh` (đọc chuỗi kết nối) và `Utils/HangSo` (giá trị mặc định trạng thái).
- **Utils** không gọi Services (trừ việc `ThongBao` tham chiếu kiểu `SqlException`, `DbUpdateException`).

## 3. Chi tiết từng thư mục

### 3.1 `Program.cs`
| Thành phần | Trách nhiệm |
|---|---|
| `Program.Main()` | `ApplicationConfiguration.Initialize()`, đăng ký bắt lỗi toàn cục, vòng lặp `FormLogin` → `FormMain`, xóa `Session.NhanVien` khi thoát/đăng xuất |

### 3.2 `Models/` – Tầng truy cập dữ liệu (EF Core)
| File | Bảng SQL | Ghi chú |
|---|---|---|
| `MyDbContext.cs` | – | 9 `DbSet`, `OnConfiguring` → `UseSqlServer(CauHinh.ChuoiKetNoi)` |
| `ItemNhanVien.cs` | `NhanVien` | `MatKhauHash` lưu chuỗi PBKDF2 |
| `ItemLoaiPhong.cs` | `LoaiPhong` | `GiaTheoDem` `decimal(18,0)` |
| `ItemPhong.cs` | `Phong` | `TrangThai` mặc định `TTPhong.Trong` |
| `ItemKhachHang.cs` | `KhachHang` | `QuocTich` mặc định "Việt Nam" |
| `ItemDatPhong.cs` | `DatPhong` | Phiếu đặt; `TrangThai` mặc định `TTDatPhong.DaDat` |
| `ItemChiTietDatPhong.cs` | `ChiTietDatPhong` | 1 dòng / 1 phòng trong phiếu, lưu `DonGia`, ngày nhận/trả thực tế |
| `ItemDichVu.cs` | `DichVu` | `TrangThai` bool = đang kinh doanh |
| `ItemSuDungDichVu.cs` | `SuDungDichVu` | Gắn vào `MaCTDP` (từng phòng), lưu `DonGia` lúc gọi |
| `ItemHoaDon.cs` | `HoaDon` | Mỗi phiếu tối đa 1 hóa đơn |

Tất cả entity dùng `[Table("TenBang")]` + `[Key]`, theo mẫu `ItemPhongBan` (Lab6) của giảng viên. Không có navigation property.

### 3.3 `Services/` – Tầng nghiệp vụ
| File | Người phụ trách | Phương thức public chính |
|---|---|---|
| `NhanVienService.cs` | Đăng | `DangNhap`, `DoiMatKhau`, `LayDanhSach`, `Them`, `Sua`, `Xoa` |
| `DichVuService.cs` | Đăng | `LayDanhSach`, `LayDangKinhDoanh`, `Them`, `Sua`, `Xoa`, `LayPhongDangO`, `LayDichVuDaDung`, `ThemSuDung`, `XoaSuDung` |
| `ThanhToanService.cs` | Đăng | `TinhHoaDon`, `ThanhToan` |
| `ThongKeDoanhThuService.cs` | Đăng | `DoanhThuTheoThang`, `TopDichVu`, `LayCacNam` |
| `TinhTien.cs` | Đăng | `SoDem` (static) |
| `LoaiPhongService.cs` | Nguyên | `LayDanhSach`, `LayTatCa`, `Them`, `Sua`, `Xoa` |
| `PhongService.cs` | Nguyên | `LayDanhSach(LocPhong)`, `TimPhongTrong` (public + internal static), `LaySoDoPhong`, `DemTheoTrangThai`, `Them`, `Sua`, `Xoa`, `CapNhatTrangThai` |
| `ThongKePhongService.cs` | Nguyên | `ThongKeTheoLoaiPhong` |
| `KhachHangService.cs` | Khánh | `LayDanhSach`, `LayDanhSachQuocTich`, `LayChoCombo`, `LayTheoMa`, `Them`, `Sua`, `Xoa` |
| `DatPhongService.cs` | Khánh | `LayDanhSach`, `LayDangO`, `TaoDatPhong`, `NhanPhong`, `HuyDatPhong`, `LichSuKhach` |
| `ThongKeKhachHangService.cs` | Khánh | `TopKhachHang`, `LuotDatTheoThang`, `LayCacNam` |
| `SaoLuuService.cs` | Khánh | `SaoLuu`, `PhucHoi` |

**Gọi chéo giữa các service (có trong code):**
- `DatPhongService.TaoDatPhong` → `PhongService.TimPhongTrong(db, tu, den)` (bản `internal static` dùng chung DbContext/transaction).
- `ThanhToanService.TinhHoaDon` và `ThongKePhongService.ThongKeTheoLoaiPhong` → `TinhTien.SoDem`.

### 3.4 `Forms/` – Tầng giao diện
| Form | Service sử dụng | Mở từ |
|---|---|---|
| `FormLogin` | `NhanVienService` | `Program.Main` |
| `FormMain` | (không) – dùng `Session`, `HienThi` | `Program.Main` |
| `UcSoDoPhong` (UserControl) | `PhongService` | `FormMain_Load`, menu Trang chủ |
| `FormLoaiPhong` | `LoaiPhongService` | menu Danh mục |
| `FormPhong` | `PhongService`, `LoaiPhongService` | menu Danh mục |
| `FormDichVu` | `DichVuService` | menu Danh mục |
| `FormNhanVien` | `NhanVienService` | menu Danh mục |
| `FormKhachHang` | `KhachHangService` | menu Danh mục; **hoặc** hộp thoại từ `FormDatPhong.btnKhachMoi_Click` |
| `FormLichSuKhach` | `DatPhongService.LichSuKhach` | `FormKhachHang.btnLichSu_Click` (hộp thoại) |
| `FormTimPhong` | `PhongService`, `LoaiPhongService` | menu Nghiệp vụ |
| `FormDatPhong` | `DatPhongService`, `PhongService`, `KhachHangService`, `LoaiPhongService` | menu Nghiệp vụ |
| `FormNhanPhong` | `DatPhongService` | menu Nghiệp vụ |
| `FormGoiDichVu` | `DichVuService` | menu Nghiệp vụ |
| `FormTraPhong` | `ThanhToanService`, `DatPhongService.LayDangO` | menu Nghiệp vụ |
| `FormThongKeDoanhThu` | `ThongKeDoanhThuService` | menu Thống kê |
| `FormThongKePhong` | `ThongKePhongService` | menu Thống kê |
| `FormThongKeKhachHang` | `ThongKeKhachHangService` | menu Thống kê |
| `FormSaoLuu` | `SaoLuuService` | menu Hệ thống |
| `FormDoiMatKhau` | `NhanVienService.DoiMatKhau` | menu Hệ thống (hộp thoại) |

Mỗi form gồm `X.cs` (code xử lý sự kiện, viết tay) và `X.Designer.cs` (do Visual Studio sinh, chứa `InitializeComponent()` và việc gắn sự kiện `+=`).

### 3.5 `DTO/`
| File | Lớp |
|---|---|
| `PhongDTO.cs` | `LoaiPhongDTO`, `PhongDTO`, `PhongTrongDTO` (có cột `Chon`), `PhongSoDoDTO`, `LocPhong` (tham số lọc, `KichThuocTrang = 12`), `KetQuaTrang<T>` (generic) |
| `KhachHangDTO.cs` | `KhachHangDTO`, `KhachHangChonDTO`, `DatPhongDTO`, `LichSuDTO` |
| `DichVuDTO.cs` | `NhanVienDTO`, `DichVuDTO`, `PhongDangODTO`, `SuDungDichVuDTO`, `DongHoaDonDTO`, `HoaDonDTO` (thuộc tính tính toán `ConPhaiTra => TongTien - TienCoc`) |
| `ThongKeDTO.cs` | `DoanhThuThangDTO`, `TopDichVuDTO`, `ThongKeLoaiPhongDTO`, `TopKhachHangDTO`, `LuotDatThangDTO` |

DTO dùng `[DisplayName("...")]` để đặt tiêu đề cột và `[Browsable(false)]` để ẩn cột khi gán `DataGridView.DataSource`.

### 3.6 `Utils/`
| File | Loại | Trách nhiệm |
|---|---|---|
| `CauHinh.cs` | static class | Đọc lazy `ConnectionStrings:QuanLyKhachSan` từ `appsettings.json` |
| `Session.cs` | static class | `NhanVien` đang đăng nhập, `MaNV`, `LaAdmin`, `CoQuyen(params string[])` |
| `HangSo.cs` | 3 static class | `TTPhong`, `TTDatPhong`, `VaiTroNV` – hằng `const string` |
| `HienThi.cs` | static class | Từ điển mã → tên tiếng Việt, `PhuongThucThanhToan`, `Ten()`, `DoVaoCombo()` |
| `NghiepVuException.cs` | class kế thừa `Exception` | Lỗi nghiệp vụ |
| `ThongBao.cs` | static class | `ThanhCong`, `CanhBao`, `Loi`, `XacNhan`, `XuLyLoi(Exception)` |
| `KiemTra.cs` | static class | `BatBuoc`, `DoDaiToiDa`, regex `LaCCCD`, `LaHoChieu`, `LaSDTVietNam`, `LaSDTQuocTe`, `LaEmail` |
| `MaHoa.cs` | static class | `BamMatKhau`, `KiemTraMatKhau` (PBKDF2-SHA256) |
| `GiaoDien.cs` | static class | `DinhDangLuoi`, `DinhDangCot`, `DongDangChon<T>` |
| `XuatExcel.cs` | static class | `TuLuoi(dgv, tenFile)` bằng ClosedXML |
| `BieuDoCot.cs` | class kế thừa `Control` | Biểu đồ cột tự vẽ, override `OnPaint` |

## 4. Quy ước đặt tên trong code

| Quy ước | Ví dụ | Ý nghĩa |
|---|---|---|
| Entity có tiền tố `Item` | `ItemDatPhong` | Theo mẫu `ItemPhongBan` của thầy |
| Service hậu tố `Service` | `DatPhongService` | Lớp nghiệp vụ |
| DTO hậu tố `DTO` | `HoaDonDTO` | Dữ liệu hiển thị |
| Control theo tiền tố Hungarian | `dgv`, `btn`, `cbo`, `txt`, `num`, `dtp`, `lbl`, `mnu`, `tsb`, `chk` | Kiểu control |
| Trường private `_camelCase` | `_service`, `_phieuChon` | |
| Thuộc tính `...Ma` trong DTO | `TrangThaiMa` | Mã gốc lưu CSDL, ẩn khỏi lưới; thuộc tính `TrangThai` là tên hiển thị |
| Thuộc tính bắt đầu `ThoiGian` | `ThoiGianDat` | `GiaoDien.DinhDangCot` hiển thị kèm giờ |
| Chú thích `[LINQ - ...]` | `// [LINQ - Truy vấn 3 bảng]` | Đánh dấu chỗ minh họa yêu cầu LINQ |
