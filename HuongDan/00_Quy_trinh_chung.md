# Tài liệu 0 – Quy trình chung cho cả nhóm

> Đề tài: **Quản lý khách sạn** – C# WinForms (.NET 10) + Entity Framework Core 9.0.23 + SQL Server + LINQ
> Nhóm: **Đăng** (trưởng nhóm) · **Nguyên** · **Khánh**
> Mục tiêu: cả nhóm **tự làm lại project từ đầu trên Git**, từng bước nhỏ, mỗi bước chạy được, để hiểu code và bảo vệ được.

Project final (bản mẫu để đối chiếu) nằm ở `D:\BTL_DotNet\QuanLyKhachSan`. Khi làm lại, mọi tên file, lớp, hàm phải **giống y** bản final để tài liệu hướng dẫn khớp với code.

---

## Mục lục

1. [Đọc trước: đề bài, mẫu của thầy, project final](#1-đọc-trước-đề-bài-mẫu-của-thầy-project-final)
2. [Bảng đối chiếu phân công ↔ tên file thật](#2-bảng-đối-chiếu-phân-công--tên-file-thật)
3. [Chuẩn bị môi trường](#3-chuẩn-bị-môi-trường)
4. [Kiến trúc 3 lớp và luồng dữ liệu](#4-kiến-trúc-3-lớp-và-luồng-dữ-liệu)
5. [Quy ước Git](#5-quy-ước-git)
6. [Các giai đoạn 0 → 4](#6-các-giai-đoạn-0--4)
7. [Định nghĩa "xong một bước"](#7-định-nghĩa-xong-một-bước)
8. [Phụ lục: cây thư mục project final](#8-phụ-lục-cây-thư-mục-project-final)

---

## 1. Đọc trước: đề bài, mẫu của thầy, project final

### 1.1. Đề bài (file `Yeu_cau_bai_tap_lon_Lap_trinh_DotNet_WinForms_LINQ.docx`)

| Yêu cầu | Tối thiểu | Project final đáp ứng bằng |
|---|---|---|
| Nhóm chức năng | 5 nhóm: dữ liệu chính, dữ liệu liên quan, tìm kiếm/lọc/sắp xếp, nghiệp vụ giao dịch, thống kê | Phòng; Loại phòng, Khách hàng, Dịch vụ, Nhân viên; Tìm phòng trống + lọc; Đặt → Nhận → Trả phòng; 3 màn hình thống kê |
| Bảng CSDL có quan hệ | 3 bảng | 9 bảng, 9 khóa ngoại |
| LINQ trong chức năng thật | 5 tình huống: lọc, sắp xếp, select, join ≥ 2 bảng, group + thống kê | Khoảng 20 truy vấn, đánh dấu `// [LINQ - ...]` trong code |
| Kỹ thuật | Kiểm tra dữ liệu, xử lý ngoại lệ, OOP tách lớp, đặt tên nhất quán | `NghiepVuException`, `ThongBao.XuLyLoi`, thư mục Forms / Services / Models |
| Giao diện | WinForms, DataGridView, thông báo / cảnh báo / xác nhận | 19 màn hình, `MessageBox` qua lớp `ThongBao` |
| Nộp | Code + script SQL + bản Publish/Release + tài liệu 10–15 trang + hướng dẫn cài đặt | Xem Giai đoạn 4 |

### 1.2. Mẫu của thầy (`D:\BTL_DotNet\WebApplication2`)

Thầy dạy **ASP.NET Core MVC (.NET 9)** kết nối dữ liệu bằng **Entity Framework Core 9.0.23**, không dùng ADO.NET hay DataSet:

- `Models/ItemPhongBan.cs`: lớp `Item…` gắn `[Table("PhongBan")]`, khóa chính gắn `[Key]`.
- `Models/MyDbContext.cs`: kế thừa `DbContext`, khai báo `DbSet<ItemPhongBan> PhongBan`, chuỗi kết nối viết thẳng trong `OnConfiguring(... UseSqlServer("Data Source=GV709;..."))`.
- `HomeController.Lab6()`: `MyDbContext db = new MyDbContext(); List<ItemPhongBan> rows = db.PhongBan.ToList(); return View(rows);`
- View `Lab6.cshtml`: `@foreach (var item in Model)` để in từng dòng ra HTML.

### 1.3. Cầu nối từ mẫu của thầy sang project của nhóm

Đề bài bắt buộc **WinForms**, nên nhóm giữ nguyên **cách kết nối dữ liệu** của thầy và chỉ đổi phần giao diện:

| Mẫu của thầy (Web MVC) | Project nhóm (WinForms) | Khác gì, vì sao |
|---|---|---|
| `ItemPhongBan` + `[Table]` + `[Key]` | `Models/ItemPhong.cs`, `ItemDatPhong.cs`… (9 lớp) | **Giống hệt cách viết** |
| `MyDbContext` + `OnConfiguring` + `UseSqlServer` | `Models/MyDbContext.cs` | Giống. Khác 1 chỗ: chuỗi kết nối đọc từ `appsettings.json` qua `Utils/CauHinh.cs` để mỗi máy tự sửa tên SQL Server |
| `internal class` | `public class` | Để Form, Service và DataGridView dùng thoải mái |
| Controller: `db.PhongBan.ToList()` | Service: `db.Phong.Where(...).OrderBy(...).Select(...).ToList()` | Viết thêm LINQ (lọc, sắp xếp, join, group) theo yêu cầu đề bài; đặt trong lớp Service để tách khỏi giao diện |
| `return View(rows)` + `@foreach` | `dgvPhong.DataSource = service.LayDanhSach(...)` | DataGridView tự vẽ bảng từ `List<DTO>` |
| Action method (`Lab6()`) | Sự kiện (`btnThem_Click`, `FormPhong_Load`) | Web chạy theo URL, WinForms chạy theo sự kiện |
| Không có xử lý lỗi | `try/catch` → `ThongBao.XuLyLoi(ex)` | Đề bài yêu cầu không để chương trình dừng đột ngột |
| .NET 9 | **.NET 10** | Máy trong nhóm dùng Visual Studio 2026 (chỉ có .NET 10). EF Core vẫn giữ **9.0.23** như thầy |

**Câu nói khi bảo vệ:** "Bọn em kết nối CSDL đúng theo mẫu `MyDbContext` của thầy. Lớp `Item…` gắn `[Table]`/`[Key]`, `DbSet` cho từng bảng. Bọn em chỉ thay View bằng Form và DataGridView, rồi chuyển phần truy vấn từ Controller sang lớp Service để tách giao diện khỏi nghiệp vụ."

---

## 2. Bảng đối chiếu phân công ↔ tên file thật

Phân công trong tài liệu này là **phân công mới** của nhóm. Có 3 lưu ý:

- Đầu các file trong project final có dòng `// Phụ trách: …` ghi theo **phân công cũ**. Khi làm lại, mỗi người ghi **tên mình** vào file mình tạo.
- Một số tên gọi trong kế hoạch không có trong project final. Bảng 2.1 ánh xạ sang tên thật.
- Một số file kế hoạch chưa giao cho ai. Mình đề xuất người làm và đánh dấu **[ĐỀ XUẤT]**; nhóm có thể đổi.

### 2.1. Tên trong kế hoạch → tên thật

| Tên trong kế hoạch | Tên thật trong project final | Ghi chú |
|---|---|---|
| `AppDbContext` | `Models/MyDbContext.cs` | Giữ tên giống mẫu của thầy |
| Entities | `Models/Item*.cs` (9 file) | Đặt tên `Item…` giống `ItemPhongBan` của thầy |
| `FrmLogin`, `FrmMain`… | `Forms/FormLogin.cs`, `Forms/FormMain.cs`… | Tiền tố `Form`, không phải `Frm` |
| `AuthService` | `Services/NhanVienService.cs` (`DangNhap`, `DoiMatKhau`) + `Utils/Session.cs` + `FormMain.PhanQuyen()` | Không có file AuthService riêng |
| `HoaDonService` | `Services/ThanhToanService.cs` (`TinhHoaDon`, `ThanhToan`) + `Services/TinhTien.cs` | |
| Nhận phòng / trả phòng | `DatPhongService.NhanPhong()` + `Forms/FormNhanPhong.cs`; `ThanhToanService.ThanhToan()` + `Forms/FormTraPhong.cs` | |
| In hóa đơn | `FormTraPhong.InHoaDon()` + `FormTraPhong.VeHoaDon()` (PrintDocument) | Không có file riêng |
| `FrmTimPhongTrong` | `Forms/FormTimPhong.cs` | |
| `TimKiemService` | **Không có.** Tìm phòng trống là `PhongService.TimPhongTrong()`; mỗi Service tự có hàm `LayDanhSach(...)` có lọc | |
| `SuDungDichVuService` | **Không có file riêng.** Nằm trong `Services/DichVuService.cs` (`LayPhongDangO`, `LayDichVuDaDung`, `ThemSuDung`, `XoaSuDung`) | |
| `ThongKeService` + `FrmThongKe` | 3 cặp: `ThongKeDoanhThuService` + `FormThongKeDoanhThu`; `ThongKePhongService` + `FormThongKePhong`; `ThongKeKhachHangService` + `FormThongKeKhachHang` | |
| Biểu đồ | `Utils/BieuDoCot.cs` (vẽ bằng GDI+, không cần thư viện) | |
| Xuất Excel | `Utils/XuatExcel.cs` (thư viện ClosedXML) | |
| Kiến trúc DAL/BLL/GUI | DAL = `Models/` (MyDbContext + Item*), BLL = `Services/` (+ `DTO/`), GUI = `Forms/` | **Không có lớp Repository riêng**: Service truy vấn thẳng `MyDbContext` như Controller của thầy |

### 2.2. Ai làm file nào

| Người | Giai đoạn 0 (nền tảng) | Chức năng |
|---|---|---|
| **ĐĂNG** | `.gitignore`, `QuanLyKhachSan.sln`, `QuanLyKhachSan.csproj`, `appsettings.json`, `Program.cs`; `Database/QuanLyKhachSan.sql` (tạo 9 bảng + dữ liệu danh mục); 9 file `Models/Item*.cs` + `MyDbContext.cs`; Utils nền: `HangSo`, `CauHinh`, `NghiepVuException`, `ThongBao`, `Session`, `MaHoa`, `KiemTra`, `HienThi`, `GiaoDien`; khung 4 file `DTO/*.cs` | `FormLogin`, `FormMain`, `FormDoiMatKhau`, `FormNhanVien` **[ĐỀ XUẤT]**, `NhanVienService`; `DatPhongService`, `FormDatPhong`, `FormNhanPhong`; `ThanhToanService`, `TinhTien`, `FormTraPhong` (in hóa đơn) |
| **NGUYÊN** | – | `LoaiPhongService`, `FormLoaiPhong`; `PhongService`, `FormPhong`, `UcSoDoPhong` **[ĐỀ XUẤT]**; `KhachHangService`, `FormKhachHang`, `FormLichSuKhach` **[ĐỀ XUẤT]**; `FormTimPhong`; `SaoLuuService`, `FormSaoLuu` **[ĐỀ XUẤT – cân bằng khối lượng]** |
| **KHÁNH** | – | `Utils/XuatExcel.cs`, `Utils/BieuDoCot.cs`; `DichVuService`, `FormDichVu`, `FormGoiDichVu`; 3 Service + 3 Form thống kê; khối dữ liệu mẫu 12 tháng trong `Database/QuanLyKhachSan.sql` |

**Lớp DTO.** Bốn file trong `DTO/` chứa lớp của nhiều người. Ở Giai đoạn 0, Đăng tạo sẵn 4 file, mỗi file chia vùng theo người (mục 5.6). Mỗi người chỉ thêm lớp vào **vùng của mình**:

| File | Vùng Đăng | Vùng Nguyên | Vùng Khánh |
|---|---|---|---|
| `DTO/PhongDTO.cs` | – | `LoaiPhongDTO`, `PhongDTO`, `PhongTrongDTO`, `PhongSoDoDTO`, `LocPhong`, `KetQuaTrang<T>` | – |
| `DTO/KhachHangDTO.cs` | `DatPhongDTO`, `LichSuDTO` | `KhachHangDTO`, `KhachHangChonDTO` | – |
| `DTO/DichVuDTO.cs` | `NhanVienDTO`, `DongHoaDonDTO`, `HoaDonDTO` | – | `DichVuDTO`, `PhongDangODTO`, `SuDungDichVuDTO` |
| `DTO/ThongKeDTO.cs` | – | – | `DoanhThuThangDTO`, `TopDichVuDTO`, `ThongKeLoaiPhongDTO`, `TopKhachHangDTO`, `LuotDatThangDTO` |

### 2.3. Phần tài liệu đặc tả (10–15 trang)

| Người | Mục phải viết |
|---|---|
| Đăng | Mục 1 – Giới thiệu; Mục 2 – Kiến trúc; flowchart Đặt phòng + Trả phòng – thanh toán; ghép toàn bộ tài liệu |
| Nguyên | Mục 4 – Thiết kế CSDL (ERD, danh sách bảng, khóa, ràng buộc) |
| Khánh | Mục 3 – Chức năng, ảnh giao diện, mô tả LINQ; Hướng dẫn cài đặt / chạy |

Bản đặc tả hoàn chỉnh để tham khảo bố cục: `TaiLieu/TaiLieuDacTa_QuanLyKhachSan.docx`.

---

## 3. Chuẩn bị môi trường

Cả 3 người làm giống nhau, xong trước khi Đăng bắt đầu Giai đoạn 0.

### 3.1. Phần mềm

| Phần mềm | Phiên bản | Ghi chú |
|---|---|---|
| Visual Studio | **2026** (máy Đăng: 18.9.1) | Khi cài tick workload **.NET desktop development**. VS 2022 **không** build được project .NET 10 |
| .NET SDK | **10.x** (máy Đăng: 10.0.400) | Đi kèm VS 2026. Kiểm tra: `dotnet --list-sdks` |
| SQL Server | **SQL Server Express** (đề bài yêu cầu; máy Đăng: Express 2025) | Cài với tên instance mặc định **`SQLEXPRESS`** để cả nhóm dùng chung chuỗi kết nối `.\SQLEXPRESS` |
| SSMS | bản mới nhất | Chạy script SQL, kiểm tra dữ liệu bằng SELECT |
| Git | bản mới nhất | Kiểm tra: `git --version` |
| Tài khoản GitHub | – | Đăng tạo repo, mời 2 bạn |

Kiểm tra nhanh (PowerShell):

```powershell
dotnet --list-sdks
```

```powershell
Get-Service 'MSSQL$SQLEXPRESS'
```

```powershell
git --version
```

Lệnh `Get-Service 'MSSQL$SQLEXPRESS'` phải in ra `Running`. Nếu báo không tìm thấy, cài SQL Server Express (PowerShell, bấm **Yes** khi Windows hỏi quyền quản trị):

```powershell
winget install --id Microsoft.SQLServer.2025.Express --source winget
```

Khi trình cài hỏi tên instance, giữ mặc định **`SQLEXPRESS`**. Nếu dịch vụ đang `Stopped`: mở *Services* (services.msc) → **SQL Server (SQLEXPRESS)** → Start.

**[CẦN KIỂM TRA]** EF Core 9 dịch `List.Contains(...)` sang SQL dùng hàm `OPENJSON`, nên cần SQL Server **2016 trở lên** (compatibility level ≥ 130). SQL Express bản mới (2019, 2022, 2025) đều đạt. Nếu máy phòng lab dùng SQL Server cũ hơn, chạy thử màn hình Đặt phòng trước buổi bảo vệ.

### 3.2. Gói NuGet (đúng tên và phiên bản trong `QuanLyKhachSan.csproj` của project final)

| Gói | Phiên bản | Dùng ở đâu |
|---|---|---|
| `Microsoft.EntityFrameworkCore` | **9.0.23** | `MyDbContext`, mọi Service (giống mẫu của thầy) |
| `Microsoft.EntityFrameworkCore.SqlServer` | **9.0.23** | `UseSqlServer(...)` |
| `ClosedXML` | **0.104.2** | `Utils/XuatExcel.cs` |

Chỉ **Đăng** thêm gói, ở Giai đoạn 0, để file `.csproj` không bị sửa chồng chéo. Lệnh tương đương (chạy trong thư mục chứa `QuanLyKhachSan.csproj`):

```powershell
dotnet add package Microsoft.EntityFrameworkCore --version 9.0.23
```

```powershell
dotnet add package Microsoft.EntityFrameworkCore.SqlServer --version 9.0.23
```

```powershell
dotnet add package ClosedXML --version 0.104.2
```

### 3.3. Chuỗi kết nối (`QuanLyKhachSan/appsettings.json`)

```json
{
  "ConnectionStrings": {
    "QuanLyKhachSan": "Data Source=.\\SQLEXPRESS;Initial Catalog=QuanLyKhachSan;Integrated Security=True;TrustServerCertificate=true;"
  }
}
```

- `.\SQLEXPRESS` nghĩa là "instance tên SQLEXPRESS trên chính máy này". Cả nhóm cài Express với tên instance mặc định thì **không ai phải sửa** file này.
- Nếu máy bạn đặt tên instance khác (hoặc dùng máy phòng lab, ví dụ `Data Source=GV709`), sửa `Data Source` cho đúng. Để **không lỡ commit** thay đổi đó lên Git, chạy một lần:

```powershell
git update-index --skip-worktree QuanLyKhachSan/appsettings.json
```

- Muốn bỏ chế độ này (khi Đăng cần sửa file thật):

```powershell
git update-index --no-skip-worktree QuanLyKhachSan/appsettings.json
```

### 3.4. Mở project đúng cách

- Luôn mở bằng **File → Open → Project/Solution → `QuanLyKhachSan.sln`**.
- **Không** dùng *Open Folder*. Mở kiểu thư mục thì VS không nạp project C#: không có Solution Explorer, không build hay chạy được (máy Đăng đã gặp lỗi này).
- Sau mỗi lần `git pull` có thay đổi trong `Database/QuanLyKhachSan.sql`: mở script trong SSMS và chạy lại (F5). Script **xóa và tạo lại** CSDL.

---

## 4. Kiến trúc 3 lớp và luồng dữ liệu

### 4.1. Sơ đồ kiến trúc

```mermaid
flowchart TB
    U["Người dùng<br/>Quản lý · Lễ tân · Kế toán"]
    subgraph GUI["GUI – Forms/ (WinForms)"]
        F["FormLogin · FormMain · UcSoDoPhong<br/>FormPhong · FormKhachHang · FormDatPhong<br/>FormTraPhong · FormThongKe… (19 màn hình)"]
    end
    subgraph BLL["BLL – Services/ (+ DTO/)"]
        S["PhongService · KhachHangService · DatPhongService<br/>ThanhToanService · DichVuService · ThongKe…Service<br/>Kiểm tra dữ liệu · LINQ · Transaction"]
    end
    subgraph DAL["DAL – Models/ (EF Core 9.0.23)"]
        D["MyDbContext (9 DbSet)<br/>Item… gắn [Table], [Key]"]
    end
    DB[("SQL Server<br/>CSDL QuanLyKhachSan – 9 bảng")]
    UT["Utils/ dùng chung<br/>ThongBao · KiemTra · Session · CauHinh<br/>GiaoDien · HienThi · XuatExcel · BieuDoCot"]
    CFG["appsettings.json"]

    U -->|thao tác| F
    F -->|gọi hàm Service| S
    S -->|"List&lt;DTO&gt; / NghiepVuException"| F
    S -->|truy vấn LINQ| D
    D -->|SQL do EF dịch| DB
    DB -->|dữ liệu| D
    F -.-> UT
    S -.-> UT
    CFG -.->|chuỗi kết nối| D
```

**Quy tắc tách lớp (bắt buộc khi review PR):**

1. **Form không được `new MyDbContext()`.** Form chỉ đọc control, gọi Service, hiển thị kết quả.
2. **Service không được gọi `MessageBox`.** Gặp lỗi nghiệp vụ thì `throw new NghiepVuException("…")`; Form bắt lỗi và gọi `ThongBao.XuLyLoi(ex)`.
3. Mỗi hàm Service tự mở và đóng kết nối: `using var db = new MyDbContext();`, giống `MyDbContext db = new MyDbContext();` trong Lab6 của thầy, thêm `using` để tự giải phóng.
4. Service trả **DTO** cho bảng hiển thị. `[DisplayName("…")]` đặt tiêu đề cột, `[Browsable(false)]` ẩn cột mã.

### 4.2. Luồng dữ liệu một thao tác (ví dụ: Đặt phòng)

```mermaid
sequenceDiagram
    actor LT as Lễ tân
    participant F as FormDatPhong (GUI)
    participant S as DatPhongService / PhongService (BLL)
    participant C as MyDbContext (DAL)
    participant DB as SQL Server
    LT->>F: Chọn khách, ngày, tick phòng, bấm "Xác nhận đặt phòng"
    F->>F: ThongBao.XacNhan(...)
    F->>S: TaoDatPhong(Session.MaNV, maKH, tuNgay, denNgay, dsMaPhong, tienCoc, ghiChu)
    S->>S: Kiểm tra ngày, tiền cọc (sai thì throw NghiepVuException)
    S->>C: BeginTransaction · sp_getapplock 'DatPhong' (2 lễ tân đặt cùng lúc thì người sau chờ)
    S->>C: LINQ TimPhongTrong(db, ...): Phong join LoaiPhong, !Any(lịch trùng)
    C->>DB: SELECT ... WHERE NOT EXISTS (...)
    DB-->>S: Danh sách phòng còn trống
    S->>C: Add(DatPhong) · SaveChanges · Add(ChiTietDatPhong) · SaveChanges · Commit
    C->>DB: INSERT ...
    S-->>F: Mã phiếu (hoặc NghiepVuException)
    F-->>LT: ThongBao.ThanhCong / CanhBao
```

### 4.3. Ba loại hộp thoại (dùng thống nhất qua `Utils/ThongBao.cs`)

| Hàm | Khi nào | Ví dụ |
|---|---|---|
| `ThongBao.ThanhCong(...)` | Thao tác thành công | "Thêm phòng 101 thành công." |
| `ThongBao.CanhBao(...)` | Dữ liệu sai, vi phạm nghiệp vụ | "CCCD của khách Việt Nam phải gồm đúng 12 chữ số." |
| `ThongBao.Loi(...)` | Lỗi hệ thống, mất kết nối CSDL | "Không kết nối được tới cơ sở dữ liệu…" |
| `ThongBao.XacNhan(...)` | Trước thao tác quan trọng: xóa, thanh toán, hủy phiếu, phục hồi | "Bạn có chắc muốn xóa phòng 101?" |
| `ThongBao.XuLyLoi(ex)` | Trong mọi khối `catch` | Tự chọn CanhBao hay Loi theo loại ngoại lệ |

---

## 5. Quy ước Git

### 5.1. Mô hình nhánh

```mermaid
gitGraph
    commit id: "init"
    branch develop
    checkout develop
    commit id: "GĐ0: solution, SQL, Models, Utils"
    commit id: "GĐ0: FormLogin, FormMain" tag: "v0.1-nen-tang"
    branch feature/nguyen-phong
    checkout feature/nguyen-phong
    commit id: "feat(phong): CRUD"
    checkout develop
    branch feature/khanh-dichvu
    checkout feature/khanh-dichvu
    commit id: "feat(dichvu): CRUD"
    checkout develop
    merge feature/nguyen-phong
    merge feature/khanh-dichvu
    checkout main
    merge develop tag: "v1.0"
```

| Nhánh | Ai được đẩy code | Mục đích |
|---|---|---|
| `main` | Chỉ Đăng merge từ `develop` | Bản nộp, bản bảo vệ. Gắn tag `v1.0` |
| `develop` | Chỉ qua **Pull Request** đã được duyệt | Bản tích hợp, luôn build được |
| `feature/<ten>-<chuc-nang>` | Chủ nhánh | Ví dụ `feature/dang-login`, `feature/nguyen-phong`, `feature/khanh-thongke` |

Đăng bật **Branch protection** trên GitHub cho `main` và `develop`: *Settings → Branches → Add rule*, tick **Require a pull request before merging** và **Require approvals: 1**.

### 5.2. Quy trình một tính năng (ai cũng làm theo)

```powershell
git checkout develop
```

```powershell
git pull origin develop
```

```powershell
git checkout -b feature/nguyen-phong
```

Code, chạy thử, rồi commit từng phần nhỏ:

```powershell
git add QuanLyKhachSan/Services/PhongService.cs QuanLyKhachSan/DTO/PhongDTO.cs
```

```powershell
git commit -m "feat(phong): them PhongService.LayDanhSach co loc va phan trang"
```

Trước khi tạo PR, cập nhật code mới nhất từ `develop` rồi build lại:

```powershell
git fetch origin
```

```powershell
git merge origin/develop
```

```powershell
git push -u origin feature/nguyen-phong
```

Lên GitHub bấm **Compare & pull request**, chọn base `develop`. Nếu có cài GitHub CLI:

```powershell
gh pr create --base develop --title "feat(phong): Quan ly phong" --body-file .github/pull_request_template.md
```

### 5.3. Quy ước commit

Mẫu: `<loại>(<phạm vi>): <mô tả ngắn, tiếng Việt không dấu hoặc có dấu đều được>`

| Loại | Dùng khi | Ví dụ |
|---|---|---|
| `feat` | Thêm chức năng | `feat(datphong): them TaoDatPhong co transaction` |
| `fix` | Sửa lỗi | `fix(phong): chan xoa phong da co lich su dat` |
| `db` | Sửa script SQL / dữ liệu mẫu | `db: them du lieu mau 12 thang cho thong ke` |
| `ui` | Chỉnh giao diện | `ui(khachhang): them cot so lan luu tru` |
| `refactor` | Sửa cấu trúc, không đổi chức năng | `refactor(thongke): tach ham LayCacNam` |
| `docs` | Tài liệu | `docs: viet muc 4 thiet ke CSDL` |
| `chore` | Cấu hình, gói NuGet, .gitignore | `chore: them ClosedXML 0.104.2` |

Mỗi commit chỉ làm **một việc** và phải **build được**.

### 5.4. Pull Request và review chéo

Đăng tạo file `.github/pull_request_template.md` ở Giai đoạn 0:

```markdown
## Làm gì
- 

## Cách kiểm tra
1. Chạy lại Database/QuanLyKhachSan.sql (nếu có đổi)
2. Đăng nhập admin / 123456
3. ...

## Ảnh chụp màn hình

## Checklist
- [ ] Build không lỗi, không cảnh báo mới
- [ ] Form không gọi MyDbContext trực tiếp
- [ ] Mọi sự kiện có try/catch → ThongBao.XuLyLoi
- [ ] Đã thử dữ liệu rỗng / sai định dạng / trùng / xóa dữ liệu đang được tham chiếu
- [ ] Không sửa file của người khác (MyDbContext.cs, FormMain.* chỉ Đăng sửa)
```

**Ai review ai:**

| Người tạo PR | Người review | Người bấm Merge |
|---|---|---|
| Nguyên | Khánh | Đăng |
| Khánh | Nguyên | Đăng |
| Đăng | Nguyên hoặc Khánh | Đăng (sau khi có 1 approve) |

Người review phải **checkout nhánh về máy, chạy thử** theo mục "Cách kiểm tra", rồi mới approve:

```powershell
git fetch origin
```

```powershell
git checkout feature/nguyen-phong
```

### 5.5. File có chủ (chỉ chủ được sửa)

| File | Chủ | Người khác cần thay đổi thì |
|---|---|---|
| `QuanLyKhachSan/Models/MyDbContext.cs` | Đăng | Không cần: Đăng khai báo đủ 9 `DbSet` ở Giai đoạn 0 |
| `QuanLyKhachSan/Forms/FormMain.cs`, `FormMain.Designer.cs` | Đăng | Ghi trong mô tả PR: "Đăng nối menu `mnuPhong` → `FormPhong`". Đăng sửa 1 dòng sau khi merge |
| `QuanLyKhachSan/QuanLyKhachSan.csproj` | Đăng | Đăng đã thêm đủ 3 gói NuGet ở Giai đoạn 0 |
| `Program.cs`, `appsettings.json`, `.gitignore`, `QuanLyKhachSan.sln` | Đăng | Báo Đăng |
| `Database/QuanLyKhachSan.sql` | Đăng (phần tạo bảng + danh mục), Khánh (vùng dữ liệu 12 tháng) | Chỉ sửa trong vùng có chú thích tên mình |
| `Models/Item*.cs` | Đăng | Muốn thêm cột thì báo Đăng sửa cả SQL lẫn Item |

**Vì sao thêm file mới không gây conflict:** `QuanLyKhachSan.csproj` là kiểu SDK, tự nhận mọi file `.cs` trong thư mục, nên thêm Form hay Service mới **không làm thay đổi** file `.csproj`.

### 5.6. Giảm và giải quyết conflict

**Phòng tránh:**

- File DTO dùng chung đã chia vùng sẵn. Mỗi người chỉ thêm code **bên dưới dòng chú thích tên mình**:

```csharp
namespace QuanLyKhachSan.DTO
{
    // ===== Vùng của Đăng =====

    // ===== Vùng của Nguyên =====

    // ===== Vùng của Khánh =====
}
```

- Không bao giờ hai người cùng sửa một `*.Designer.cs`.
- Pull `develop` **mỗi sáng** và trước khi tạo PR.

**Khi `git merge origin/develop` báo conflict:**

1. Trong Visual Studio mở **Git → Git Changes**, mục *Unmerged Changes*, nhấp đúp file bị conflict để mở **Merge Editor**.
2. Xử lý theo loại file:

| Loại file | Cách xử lý |
|---|---|
| `DTO/*.cs`, `Database/QuanLyKhachSan.sql` | Thường là hai người cùng thêm code, nên **giữ cả hai phía** (tick cả Incoming và Current) |
| `*.Designer.cs` | **Không sửa tay.** Lấy một phía (`git checkout --theirs <file>`), mở Designer làm lại thao tác kéo thả của mình |
| `FormMain.*`, `MyDbContext.cs` | Lấy bản của `develop` (bản của Đăng): `git checkout --theirs <file>` |

3. Build lại (Ctrl+Shift+B), chạy thử, rồi:

```powershell
git add .
```

```powershell
git commit -m "chore: giai quyet conflict voi develop"
```

---

## 6. Các giai đoạn 0 → 4

Ước lượng 7 tuần. Mỗi giai đoạn có **điều kiện chuyển** rõ ràng: chưa đạt thì giai đoạn sau chưa bắt đầu.

### 6.1. Bảng tổng quan

| Giai đoạn | Tuần | Đăng | Nguyên | Khánh | Điều kiện để sang giai đoạn sau |
|---|---|---|---|---|---|
| **0 – Nền tảng** | 1 | Repo, solution, gói NuGet, `.gitignore`, `appsettings.json`; script SQL (9 bảng + danh mục); 9 `Item*` + `MyDbContext`; Utils nền; khung DTO; `FormLogin` + `FormMain` (menu đủ, chưa nối Form) | Cài môi trường; clone repo; đọc mục 1, 4 của tài liệu này; vẽ ERD nháp | Cài môi trường; clone repo; đọc tài liệu; phác giao diện thống kê | `develop` có tag **`v0.1-nen-tang`**; cả 3 máy chạy được script SQL và đăng nhập `admin/123456` vào FormMain |
| **1 – Danh mục (song song)** | 2–3 | `NhanVienService` + `FormNhanVien`, `FormDoiMatKhau`, phân quyền `PhanQuyen()`; nối menu cho Form đã merge | `LoaiPhong`, `Phong` (lọc, sắp xếp, phân trang), **`TimPhongTrong()` + `FormTimPhong`**, `KhachHang`, `UcSoDoPhong` | **`XuatExcel` (làm đầu tiên)**, `BieuDoCot`, **khối dữ liệu 12 tháng + khách đang ở trong SQL**, `DichVuService` CRUD + `FormDichVu` | Đã merge vào `develop`: `PhongService.TimPhongTrong`, `KhachHangService.LayChoCombo`, `FormKhachHang`, `XuatExcel`, dữ liệu mẫu của Khánh |
| **2 – Nghiệp vụ** | 3–4 | `DatPhongService` (đặt, nhận, hủy, lịch sử), `FormDatPhong`, `FormNhanPhong`; `TinhTien`, `ThanhToanService`, `FormTraPhong` + in hóa đơn; **tích hợp** | `FormLichSuKhach` (cần `DatPhongService.LichSuKhach` của Đăng); `SaoLuuService` + `FormSaoLuu` | Phần gọi dịch vụ của `DichVuService` + `FormGoiDichVu` | Luồng **đặt → nhận → gọi dịch vụ → trả phòng** chạy trọn trên `develop`; có hóa đơn mới trong bảng `HoaDon` |
| **3 – Thống kê & hoàn thiện** | 5 | Rà soát kiểm tra dữ liệu và ngoại lệ toàn chương trình; sửa lỗi tích hợp | Tìm kiếm nâng cao, phân trang, Excel cho Form của mình; kiểm thử chéo phần Khánh | `ThongKeDoanhThuService`, `ThongKePhongService` (cần `TinhTien`), `ThongKeKhachHangService` + 3 Form; đối chiếu kết quả LINQ với SQL | Đủ 5 nhóm chức năng, ≥ 5 tình huống LINQ chạy trong chương trình; không còn lỗi mức nghiêm trọng |
| **4 – Tài liệu, nộp, bảo vệ** | 6–7 | Mục 1, 2, 2 flowchart; ghép tài liệu; merge `develop → main`, tag **`v1.0`**, Publish | Mục 4 (ERD, bảng, khóa, ràng buộc) | Mục 3 (chức năng, ảnh, LINQ), hướng dẫn cài đặt | Tài liệu 10–15 trang; thư mục nộp đủ 4 phần (6.3); mỗi người tự trả lời được câu hỏi trong tài liệu cá nhân |

### 6.2. Chuỗi phụ thuộc (ai phải chờ ai)

```mermaid
flowchart LR
    G0["Đăng – GĐ0<br/>SQL, Models, MyDbContext,<br/>Utils, DTO, Login, Main"]
    NP["Nguyên<br/>PhongService.TimPhongTrong"]
    NK["Nguyên<br/>KhachHangService + FormKhachHang"]
    KX["Khánh<br/>XuatExcel"]
    KD["Khánh<br/>DichVuService CRUD"]
    DP["Đăng<br/>DatPhongService + FormDatPhong"]
    NH["Đăng<br/>NhanPhong"]
    TT["Đăng<br/>TinhTien + ThanhToanService"]
    LS["Nguyên<br/>FormLichSuKhach"]
    KS["Khánh<br/>Dữ liệu 12 tháng + khách đang ở"]
    GD["Khánh<br/>FormGoiDichVu"]
    TK["Khánh<br/>3 màn hình thống kê"]

    G0 --> NP & NK & KX & KD
    NP --> DP
    NK --> DP
    DP --> NH --> TT
    DP --> LS
    KD --> GD
    KS --> GD
    KS --> TK
    TT --> TK
    KX -.->|nút Xuất Excel| NK
```

Những chỗ cần chờ người khác, và cách **không bị chặn** trong lúc chờ:

| Người chờ | Chờ cái gì | Trong lúc chờ làm gì |
|---|---|---|
| Nguyên, Khánh | Tag `v0.1-nen-tang` của Đăng | Cài môi trường, đọc tài liệu, phác giao diện |
| Đăng (FormDatPhong) | `PhongService.TimPhongTrong`, `KhachHangService.LayChoCombo`, `FormKhachHang` của Nguyên | Làm `FormNhanPhong`, `ThanhToanService`, `FormTraPhong` trước, vì chúng chỉ cần dữ liệu "khách đang ở" có sẵn trong SQL |
| Nguyên (FormLichSuKhach) | `DatPhongService.LichSuKhach` của Đăng | Làm `SaoLuu`; dữ liệu lịch sử đã có sẵn trong bảng `DatPhong` |
| Khánh (FormGoiDichVu) | Phiếu đang ở trạng thái `DaNhan` | Tự chèn bằng khối "Tình trạng hiện tại" trong SQL, không cần chờ Đăng |
| Khánh (thống kê) | Bảng `HoaDon` có dữ liệu; `TinhTien` cho thống kê phòng | Làm thống kê doanh thu và khách hàng trước (chỉ cần dữ liệu SQL); `ThongKePhongService` làm sau khi `TinhTien` có trên `develop` |
| Nguyên, Đăng (nút Xuất Excel) | `XuatExcel` của Khánh | Đặt sẵn nút `btnXuatExcel` trên Form, nối sự kiện sau |

### 6.3. Hồ sơ nộp (Giai đoạn 4)

```
NopBai_QuanLyKhachSan/
├── 1_MaNguon/         # clone sạch từ tag v1.0 (không có bin, obj, .vs)
├── 2_Database/        # QuanLyKhachSan.sql
├── 3_Publish/         # bản chạy được (lệnh publish bên dưới)
└── 4_TaiLieu/         # TaiLieuDacTa.docx + .pdf, HuongDanCaiDat
```

Lệnh publish (Đăng chạy trên `main` sau khi gắn tag):

```powershell
dotnet publish QuanLyKhachSan/QuanLyKhachSan.csproj -c Release -o ..\NopBai_QuanLyKhachSan\3_Publish
```

**[CẦN KIỂM TRA]** Bản publish mặc định cần máy chấm có **.NET 10 Desktop Runtime**. Nếu không chắc máy chấm có, publish kèm runtime (thêm `--self-contained true -r win-x64`) rồi chạy thử trên máy chưa cài .NET.

---

## 7. Định nghĩa "xong một bước"

Một bước chỉ được tính là **xong** khi đạt cả 6 điều:

1. **Chạy được:** F5 mở được màn hình của bước, thao tác chính cho kết quả đúng.
2. **Không lỗi:** build 0 lỗi; không có cảnh báo mới do mình gây ra; không có ngoại lệ chưa bắt (mọi sự kiện có `try/catch` → `ThongBao.XuLyLoi`).
3. **Đã thử ca lỗi:** để trống, sai định dạng, trùng dữ liệu, xóa dữ liệu đang được tham chiếu → đều hiện cảnh báo dễ hiểu, chương trình không dừng.
4. **Đã kiểm tra trong SQL Server:** chạy câu SELECT ghi trong tài liệu cá nhân, dữ liệu khớp với màn hình.
5. **Đã commit** với thông điệp đúng quy ước (5.3), chỉ chứa file của mình.
6. **Đã PR** vào `develop`, có 1 người review đã chạy thử và approve, Đăng đã merge.

---

## 8. Phụ lục: cây thư mục project final

```
QuanLyKhachSan/
├── .gitignore                         (bin/, obj/, .vs/, *.user, *.bak)
├── QuanLyKhachSan.sln
├── README.md
├── Database/
│   └── QuanLyKhachSan.sql             9 bảng + dữ liệu mẫu 12 tháng
├── TaiLieu/                           tài liệu đặc tả mẫu (.docx, .pdf, hinh/)
└── QuanLyKhachSan/
    ├── QuanLyKhachSan.csproj          net10.0-windows; EF Core 9.0.23; ClosedXML 0.104.2
    ├── appsettings.json               chuỗi kết nối
    ├── Program.cs                     bắt lỗi toàn cục; vòng Login → Main → Đăng xuất
    ├── Models/                        DAL
    │   ├── MyDbContext.cs             9 DbSet; OnConfiguring → CauHinh.ChuoiKetNoi
    │   ├── ItemLoaiPhong.cs  ItemPhong.cs  ItemKhachHang.cs
    │   ├── ItemDatPhong.cs   ItemChiTietDatPhong.cs
    │   ├── ItemDichVu.cs     ItemSuDungDichVu.cs
    │   └── ItemHoaDon.cs     ItemNhanVien.cs
    ├── DTO/
    │   ├── PhongDTO.cs                LoaiPhongDTO, PhongDTO, PhongTrongDTO, PhongSoDoDTO, LocPhong, KetQuaTrang<T>
    │   ├── KhachHangDTO.cs            KhachHangDTO, KhachHangChonDTO, DatPhongDTO, LichSuDTO
    │   ├── DichVuDTO.cs               NhanVienDTO, DichVuDTO, PhongDangODTO, SuDungDichVuDTO, DongHoaDonDTO, HoaDonDTO
    │   └── ThongKeDTO.cs              DoanhThuThangDTO, TopDichVuDTO, ThongKeLoaiPhongDTO, TopKhachHangDTO, LuotDatThangDTO
    ├── Services/                      BLL
    │   ├── LoaiPhongService.cs        LayDanhSach, LayTatCa, Them, Sua, Xoa
    │   ├── PhongService.cs            LayDanhSach(LocPhong), TimPhongTrong, LaySoDoPhong, DemTheoTrangThai, Them, Sua, Xoa, CapNhatTrangThai
    │   ├── KhachHangService.cs        LayDanhSach, LayDanhSachQuocTich, LayChoCombo, LayTheoMa, Them, Sua, Xoa
    │   ├── DatPhongService.cs         LayDanhSach, LayDangO, TaoDatPhong, NhanPhong, HuyDatPhong, LichSuKhach
    │   ├── DichVuService.cs           LayDanhSach, LayDangKinhDoanh, Them, Sua, Xoa, LayPhongDangO, LayDichVuDaDung, ThemSuDung, XoaSuDung
    │   ├── ThanhToanService.cs        TinhHoaDon, ThanhToan
    │   ├── TinhTien.cs                SoDem
    │   ├── NhanVienService.cs         DangNhap, DoiMatKhau, LayDanhSach, Them, Sua, Xoa
    │   ├── ThongKeDoanhThuService.cs  DoanhThuTheoThang, TopDichVu, LayCacNam
    │   ├── ThongKePhongService.cs     ThongKeTheoLoaiPhong
    │   ├── ThongKeKhachHangService.cs TopKhachHang, LuotDatTheoThang, LayCacNam
    │   └── SaoLuuService.cs           SaoLuu, PhucHoi
    ├── Forms/                         GUI (mỗi Form gồm .cs + .Designer.cs)
    │   ├── FormLogin  FormMain  FormDoiMatKhau  FormNhanVien
    │   ├── FormLoaiPhong  FormPhong  UcSoDoPhong  FormTimPhong
    │   ├── FormKhachHang  FormLichSuKhach
    │   ├── FormDatPhong  FormNhanPhong  FormTraPhong
    │   ├── FormDichVu  FormGoiDichVu
    │   ├── FormThongKeDoanhThu  FormThongKePhong  FormThongKeKhachHang
    │   └── FormSaoLuu
    └── Utils/
        ├── HangSo.cs  CauHinh.cs  NghiepVuException.cs  ThongBao.cs  Session.cs  MaHoa.cs
        ├── KiemTra.cs  HienThi.cs  GiaoDien.cs
        └── XuatExcel.cs  BieuDoCot.cs
```

Tài khoản mẫu (mật khẩu đều là `123456`): `admin` (Quản lý), `letan1`, `letan2` (Lễ tân), `ketoan` (Kế toán), `letan3` (đã khóa, dùng để thử chặn đăng nhập).

---

## Bảng theo dõi tiến độ chung

| Giai đoạn | Việc | Người | Nhánh | Commit message mẫu | PR | Xong |
|---|---|---|---|---|---|---|
| 0 | Khởi tạo repo, solution, gói NuGet | Đăng | `feature/dang-khoitao` | `chore: khoi tao solution WinForms net10 va goi NuGet` | → develop | ☐ |
| 0 | Script SQL 9 bảng + danh mục | Đăng | `feature/dang-csdl` | `db: tao 9 bang va du lieu danh muc` | → develop | ☐ |
| 0 | Models + MyDbContext + Utils + khung DTO | Đăng | `feature/dang-nentang` | `feat(nentang): Item*, MyDbContext, Utils, khung DTO` | → develop | ☐ |
| 0 | FormLogin + FormMain | Đăng | `feature/dang-login` | `feat(login): dang nhap va man hinh chinh` | → develop, tag `v0.1-nen-tang` | ☐ |
| 1 | Danh mục: chi tiết trong 01, 02, 03 | Cả nhóm | `feature/<ten>-<chuc-nang>` | xem tài liệu cá nhân | → develop | ☐ |
| 2 | Nghiệp vụ + tích hợp | Đăng chủ trì | – | – | → develop | ☐ |
| 3 | Thống kê + hoàn thiện | Khánh chủ trì | – | – | → develop | ☐ |
| 4 | develop → main, tag `v1.0`, Publish, nộp | Đăng | `main` | `release: v1.0` | develop → main | ☐ |
