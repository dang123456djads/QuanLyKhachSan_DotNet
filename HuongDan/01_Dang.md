# Tài liệu 1 – ĐĂNG (trưởng nhóm)

> Đọc trước: [00_Quy_trinh_chung.md](00_Quy_trinh_chung.md) (môi trường, Git, kiến trúc, giai đoạn).
> Project final để đối chiếu: `D:\BTL_DotNet\QuanLyKhachSan`. Tên file, lớp, hàm, control trong tài liệu này giống y bản final.

## Tóm tắt công việc

| Bước | Việc | File chính | Thời gian | Cần chờ |
|---|---|---|---|---|
| **GĐ0** | | | | |
| 1 | Tạo repo, solution, project WinForms .NET 10, gói NuGet | `.gitignore`, `QuanLyKhachSan.sln`, `QuanLyKhachSan.csproj`, `appsettings.json` | 2 giờ | – |
| 2 | Script SQL: 9 bảng + dữ liệu danh mục | `Database/QuanLyKhachSan.sql` | 4 giờ | – |
| 3 | 9 entity + `MyDbContext` + đọc cấu hình | `Models/*.cs`, `Utils/CauHinh.cs`, `Utils/NghiepVuException.cs` | 3 giờ | Bước 2 |
| 4 | Utils nền + khung DTO | `Utils/ThongBao.cs`, `Session.cs`, `MaHoa.cs`, `KiemTra.cs`, `HienThi.cs`, `GiaoDien.cs`, `DTO/*.cs` | 3 giờ | Bước 3 |
| 5 | Đăng nhập | `Services/NhanVienService.cs` (`DangNhap`), `Forms/FormLogin.*` | 3 giờ | Bước 4 |
| 6 | Màn hình chính, phân quyền, tag `v0.1-nen-tang` | `Forms/FormMain.*`, `Program.cs` | 4 giờ | Bước 5 |
| **GĐ1** | | | | |
| 7 | Quản lý nhân viên | `NhanVienService` (CRUD), `Forms/FormNhanVien.*`, `NhanVienDTO` | 5 giờ | – |
| 8 | Đổi mật khẩu | `NhanVienService.DoiMatKhau`, `Forms/FormDoiMatKhau.*` | 1,5 giờ | – |
| 9 | Nối menu cho Form của Nguyên, Khánh | `Forms/FormMain.cs` | 15 phút/lần | PR của bạn |
| **GĐ2** | | | | |
| 10 | Đọc danh sách phiếu đặt | `DatPhongService` (`LayDanhSach`, `LayDangO`, `LichSuKhach`), `DatPhongDTO`, `LichSuDTO` | 3 giờ | – |
| 11 | Nhận phòng, hủy phiếu | `DatPhongService` (`NhanPhong`, `HuyDatPhong`), `Forms/FormNhanPhong.*` | 4 giờ | Dữ liệu "đang ở/đã đặt" (Bước 4 của Khánh hoặc tự chèn) |
| 12 | Tính hóa đơn tạm | `Services/TinhTien.cs`, `ThanhToanService.TinhHoaDon`, `DongHoaDonDTO`, `HoaDonDTO` | 3 giờ | – |
| 13 | Thanh toán + trả phòng (transaction) | `ThanhToanService.ThanhToan`, `Forms/FormTraPhong.*` | 4 giờ | Bước 12 |
| 14 | In hóa đơn | `FormTraPhong.InHoaDon`, `VeHoaDon` | 2 giờ | Bước 13 |
| 15 | Đặt phòng (transaction, chặn trùng lịch) | `DatPhongService.TaoDatPhong`, `Forms/FormDatPhong.*` | 5 giờ | `PhongService.TimPhongTrong` + `FormKhachHang` của Nguyên |
| 16 | Tích hợp toàn luồng | – | 3 giờ | Mọi PR GĐ2 |
| **GĐ4** | | | | |
| 17 | Merge `develop → main`, tag `v1.0`, Publish, nộp | – | 2 giờ | Cả nhóm xong GĐ3 |

**Những lúc bạn phải push để hai bạn kia bắt đầu được:**

- Sau Bước 3: Nguyên, Khánh có thể chạy SQL và đọc Model.
- **Sau Bước 6, gắn tag `v0.1-nen-tang`**: đây là mốc chính để Nguyên và Khánh tạo nhánh và bắt đầu code.
- Sau Bước 10: Nguyên làm được `FormLichSuKhach` (gọi `DatPhongService.LichSuKhach`).
- Sau Bước 12: Khánh làm được `ThongKePhongService` (dùng `TinhTien.SoDem`).

---

# GIAI ĐOẠN 0 – NỀN TẢNG

## Bước 1 – Tạo repo, solution, project, gói NuGet

**Mục tiêu:** có repo GitHub với nhánh `main`, `develop`; solution mở được bằng Visual Studio 2026 và build được.
**Phụ thuộc:** không.

### Git

Tạo repo **private** trên GitHub tên `QuanLyKhachSan` (không tick README). *Settings → Collaborators* → mời Nguyên và Khánh.

```powershell
mkdir D:\BTL\QuanLyKhachSan
```

```powershell
cd D:\BTL\QuanLyKhachSan
```

```powershell
git init -b main
```

### Thao tác trong Visual Studio

1. **File → New → Project** → chọn **Windows Forms App** (C#, *không phải* ".NET Framework") → Next.
2. Project name: `QuanLyKhachSan`; Location: `D:\BTL\QuanLyKhachSan`; **bỏ tick** *Place solution and project in the same directory* → Next.
3. Framework: **.NET 10.0** → Create.
4. Xóa `Form1.cs` (chuột phải → Delete).
5. Chuột phải project → **Manage NuGet Packages** → tab Browse, cài đúng phiên bản:
   - `Microsoft.EntityFrameworkCore` **9.0.23**
   - `Microsoft.EntityFrameworkCore.SqlServer` **9.0.23**
   - `ClosedXML` **0.104.2**
6. Chuột phải project → **Add → New Item → JSON File** → tên `appsettings.json`. Trong cửa sổ Properties của file: **Copy to Output Directory = Copy if newer**.
7. Tạo thư mục (chuột phải project → Add → New Folder): `Models`, `DTO`, `Services`, `Utils`, `Forms`. Ở thư mục gốc solution (cùng cấp `.sln`) tạo `Database` và `.github`.

### File cần tạo / sửa

`QuanLyKhachSan/QuanLyKhachSan.csproj`: mở bằng nhấp đúp tên project, sửa thành:

```xml
<Project Sdk="Microsoft.NET.Sdk">

  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <!-- .NET 10: cần Visual Studio 2026 (hoặc .NET 10 SDK) -->
    <TargetFramework>net10.0-windows</TargetFramework>
    <Nullable>enable</Nullable>
    <UseWindowsForms>true</UseWindowsForms>
    <ImplicitUsings>enable</ImplicitUsings>
    <RootNamespace>QuanLyKhachSan</RootNamespace>
    <!-- Bỏ cảnh báo null cho các control do Designer sinh ra -->
    <NoWarn>$(NoWarn);CS8618;CS8625</NoWarn>
  </PropertyGroup>

  <ItemGroup>
    <!-- Cùng phiên bản EF Core với project mẫu của thầy (chạy tốt trên .NET 10) -->
    <PackageReference Include="Microsoft.EntityFrameworkCore" Version="9.0.23" />
    <PackageReference Include="Microsoft.EntityFrameworkCore.SqlServer" Version="9.0.23" />
    <!-- Xuất Excel -->
    <PackageReference Include="ClosedXML" Version="0.104.2" />
  </ItemGroup>

  <ItemGroup>
    <None Update="appsettings.json">
      <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
    </None>
  </ItemGroup>

</Project>
```

`QuanLyKhachSan/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "QuanLyKhachSan": "Data Source=.\\SQLEXPRESS;Initial Catalog=QuanLyKhachSan;Integrated Security=True;TrustServerCertificate=true;"
  }
}
```

`.gitignore` (cùng cấp `.sln`):

```gitignore
bin/
obj/
.vs/
*.user
*.bak
```

`.github/pull_request_template.md`: chép mẫu ở mục 5.4 của Tài liệu 0.

### Giải thích

- `NoWarn CS8618;CS8625`: Designer khai báo control kiểu `private Button btnThem;` không khởi tạo, nên khi bật `Nullable` sẽ sinh hàng loạt cảnh báo. Tắt riêng 2 mã này để danh sách cảnh báo sạch.
- Chỉ trưởng nhóm thêm gói NuGet, để file `.csproj` không bị 3 người sửa chồng chéo.
- `.gitignore` loại `bin/obj/.vs`: các thư mục này do máy tự sinh, nếu commit sẽ conflict liên tục.

### Kiểm tra

- **Build → Build Solution** (Ctrl+Shift+B): `Build succeeded`. Lúc này `Program.cs` vẫn gọi `Form1` đã xóa nên sẽ lỗi; tạm sửa dòng `Application.Run(new Form1());` thành `Application.Run(new Form());` để build qua. Bước 6 sẽ viết lại `Program.cs`.
- Mở `bin\Debug\net10.0-windows\`: phải có `appsettings.json`.

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| Không thấy .NET 10 trong danh sách Framework | Đang dùng VS 2022, hoặc thiếu workload *.NET desktop development*. Cài VS 2026 / Modify thêm workload |
| `NU1102 Unable to find package ... 9.0.23` | Kiểm tra mạng; *Tools → Options → NuGet Package Manager → Package Sources* phải có `nuget.org` |
| Chọn nhầm *Windows Forms App (.NET Framework)* | Tạo lại project; bản .NET Framework không có .NET 10 và không dùng được EF Core 9 |

### Commit, push, tạo `develop`

```powershell
git add .
```

```powershell
git commit -m "chore: khoi tao solution WinForms net10 va goi NuGet"
```

```powershell
git remote add origin https://github.com/<tai-khoan>/QuanLyKhachSan.git
```

```powershell
git push -u origin main
```

```powershell
git checkout -b develop
```

```powershell
git push -u origin develop
```

Bật Branch protection cho `main` và `develop` (mục 5.1 Tài liệu 0).

**Điểm dừng:** commit khi solution build được và `.gitignore` đã loại `bin/obj/.vs`.

---

## Bước 2 – Script SQL: 9 bảng + dữ liệu danh mục

**Mục tiêu:** chạy một file SQL là có đủ CSDL `QuanLyKhachSan` với 9 bảng, khóa và dữ liệu danh mục để cả nhóm test.
**Phụ thuộc:** Bước 1.

```powershell
git checkout develop
```

```powershell
git pull
```

```powershell
git checkout -b feature/dang-csdl
```

### File cần tạo

`Database/QuanLyKhachSan.sql`. **Lưu ý mã hóa:** trong VS chọn **File → Save As → mũi tên cạnh nút Save → Save with Encoding → Unicode (UTF-8 with signature)**. Thiếu "signature" (BOM) thì SSMS đọc sai tiếng Việt.

### Code

**Phần 1 – xóa và tạo lại CSDL** (để ai cũng chạy lại được nhiều lần):

```sql
USE master;
GO
IF DB_ID('QuanLyKhachSan') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyKhachSan SET SINGLE_USER WITH ROLLBACK IMMEDIATE; -- ngắt mọi kết nối đang mở
    DROP DATABASE QuanLyKhachSan;
END
GO
CREATE DATABASE QuanLyKhachSan;
GO
USE QuanLyKhachSan;
GO
```

**Phần 2 – tạo bảng.** Thứ tự: bảng không có khóa ngoại trước, bảng tham chiếu sau. Mỗi ràng buộc được **đặt tên** (`PK_…`, `FK_…`, `CK_…`, `UQ_…`) để khi lỗi, thông báo của SQL Server chỉ rõ ràng buộc nào bị vi phạm.

```sql
-- Nhân viên / tài khoản đăng nhập
CREATE TABLE NhanVien (
    MaNV        INT IDENTITY(1,1) CONSTRAINT PK_NhanVien PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    TenDangNhap VARCHAR(50)   NOT NULL CONSTRAINT UQ_NhanVien_TenDangNhap UNIQUE,
    MatKhauHash VARCHAR(100)  NOT NULL,              -- PBKDF2$vòng lặp$salt$hash, không lưu mật khẩu gốc
    VaiTro      VARCHAR(20)   NOT NULL CONSTRAINT CK_NhanVien_VaiTro CHECK (VaiTro IN ('Admin', 'LeTan', 'KeToan')),
    SDT         VARCHAR(15)   NULL,
    TrangThai   BIT           NOT NULL CONSTRAINT DF_NhanVien_TrangThai DEFAULT 1   -- 1: đang làm, 0: đã khóa
);

CREATE TABLE LoaiPhong (
    MaLoaiPhong  INT IDENTITY(1,1) CONSTRAINT PK_LoaiPhong PRIMARY KEY,
    TenLoai      NVARCHAR(50)  NOT NULL CONSTRAINT UQ_LoaiPhong_TenLoai UNIQUE,
    GiaTheoDem   DECIMAL(18,0) NOT NULL CONSTRAINT CK_LoaiPhong_Gia CHECK (GiaTheoDem > 0),
    SoNguoiToiDa INT           NOT NULL CONSTRAINT CK_LoaiPhong_SoNguoi CHECK (SoNguoiToiDa BETWEEN 1 AND 10),
    MoTa         NVARCHAR(255) NULL
);

CREATE TABLE Phong (
    MaPhong     INT IDENTITY(1,1) CONSTRAINT PK_Phong PRIMARY KEY,
    SoPhong     VARCHAR(10)   NOT NULL CONSTRAINT UQ_Phong_SoPhong UNIQUE,
    Tang        INT           NOT NULL CONSTRAINT CK_Phong_Tang CHECK (Tang BETWEEN 1 AND 50),
    MaLoaiPhong INT           NOT NULL CONSTRAINT FK_Phong_LoaiPhong REFERENCES LoaiPhong(MaLoaiPhong),
    TrangThai   VARCHAR(20)   NOT NULL CONSTRAINT DF_Phong_TrangThai DEFAULT 'Trong'
                CONSTRAINT CK_Phong_TrangThai CHECK (TrangThai IN ('Trong', 'DangO', 'DonDep', 'BaoTri')),
    GhiChu      NVARCHAR(255) NULL
);

CREATE TABLE KhachHang (
    MaKH     INT IDENTITY(1,1) CONSTRAINT PK_KhachHang PRIMARY KEY,
    HoTen    NVARCHAR(100) NOT NULL,
    CCCD     VARCHAR(12)   NOT NULL CONSTRAINT UQ_KhachHang_CCCD UNIQUE,   -- CCCD (VN) hoặc số hộ chiếu
    SDT      VARCHAR(15)   NOT NULL,
    Email    VARCHAR(100)  NULL,
    NgaySinh DATE          NULL,
    GioiTinh NVARCHAR(5)   NULL CONSTRAINT CK_KhachHang_GioiTinh CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    QuocTich NVARCHAR(50)  NOT NULL CONSTRAINT DF_KhachHang_QuocTich DEFAULT N'Việt Nam'
);

-- Phiếu đặt phòng (nghiệp vụ chính)
CREATE TABLE DatPhong (
    MaDatPhong     INT IDENTITY(1,1) CONSTRAINT PK_DatPhong PRIMARY KEY,
    MaKH           INT           NOT NULL CONSTRAINT FK_DatPhong_KhachHang REFERENCES KhachHang(MaKH),
    MaNV           INT           NOT NULL CONSTRAINT FK_DatPhong_NhanVien  REFERENCES NhanVien(MaNV),
    NgayDat        DATETIME      NOT NULL CONSTRAINT DF_DatPhong_NgayDat DEFAULT GETDATE(),
    NgayNhanDuKien DATE          NOT NULL,
    NgayTraDuKien  DATE          NOT NULL,
    TienCoc        DECIMAL(18,0) NOT NULL CONSTRAINT DF_DatPhong_TienCoc DEFAULT 0 CONSTRAINT CK_DatPhong_TienCoc CHECK (TienCoc >= 0),
    TrangThai      VARCHAR(20)   NOT NULL CONSTRAINT DF_DatPhong_TrangThai DEFAULT 'DaDat'
                   CONSTRAINT CK_DatPhong_TrangThai CHECK (TrangThai IN ('DaDat', 'DaNhan', 'DaTra', 'DaHuy')),
    GhiChu         NVARCHAR(255) NULL,
    CONSTRAINT CK_DatPhong_Ngay CHECK (NgayTraDuKien > NgayNhanDuKien)
);

-- 1 phiếu có thể đặt nhiều phòng
CREATE TABLE ChiTietDatPhong (
    MaCTDP         INT IDENTITY(1,1) CONSTRAINT PK_ChiTietDatPhong PRIMARY KEY,
    MaDatPhong     INT           NOT NULL CONSTRAINT FK_CTDP_DatPhong REFERENCES DatPhong(MaDatPhong),
    MaPhong        INT           NOT NULL CONSTRAINT FK_CTDP_Phong    REFERENCES Phong(MaPhong),
    DonGia         DECIMAL(18,0) NOT NULL CONSTRAINT CK_CTDP_DonGia CHECK (DonGia > 0),   -- giá tại thời điểm đặt
    NgayNhanThucTe DATETIME      NULL,
    NgayTraThucTe  DATETIME      NULL,
    CONSTRAINT UQ_CTDP_DatPhong_Phong UNIQUE (MaDatPhong, MaPhong)
);

CREATE TABLE DichVu (
    MaDV      INT IDENTITY(1,1) CONSTRAINT PK_DichVu PRIMARY KEY,
    TenDV     NVARCHAR(100) NOT NULL CONSTRAINT UQ_DichVu_TenDV UNIQUE,
    DonViTinh NVARCHAR(20)  NOT NULL,
    DonGia    DECIMAL(18,0) NOT NULL CONSTRAINT CK_DichVu_DonGia CHECK (DonGia >= 0),
    TrangThai BIT           NOT NULL CONSTRAINT DF_DichVu_TrangThai DEFAULT 1   -- 1: đang kinh doanh
);

CREATE TABLE SuDungDichVu (
    MaSDDV     INT IDENTITY(1,1) CONSTRAINT PK_SuDungDichVu PRIMARY KEY,
    MaCTDP     INT           NOT NULL CONSTRAINT FK_SDDV_CTDP   REFERENCES ChiTietDatPhong(MaCTDP),
    MaDV       INT           NOT NULL CONSTRAINT FK_SDDV_DichVu REFERENCES DichVu(MaDV),
    SoLuong    INT           NOT NULL CONSTRAINT CK_SDDV_SoLuong CHECK (SoLuong > 0),
    DonGia     DECIMAL(18,0) NOT NULL,                                        -- giá tại thời điểm dùng
    NgaySuDung DATETIME      NOT NULL CONSTRAINT DF_SDDV_NgaySuDung DEFAULT GETDATE()
);

-- Mỗi phiếu đặt phòng có tối đa 1 hóa đơn (UNIQUE MaDatPhong)
CREATE TABLE HoaDon (
    MaHD         INT IDENTITY(1,1) CONSTRAINT PK_HoaDon PRIMARY KEY,
    MaDatPhong   INT           NOT NULL CONSTRAINT FK_HoaDon_DatPhong REFERENCES DatPhong(MaDatPhong)
                 CONSTRAINT UQ_HoaDon_DatPhong UNIQUE,
    MaNV         INT           NOT NULL CONSTRAINT FK_HoaDon_NhanVien REFERENCES NhanVien(MaNV),
    NgayLap      DATETIME      NOT NULL CONSTRAINT DF_HoaDon_NgayLap DEFAULT GETDATE(),
    TienPhong    DECIMAL(18,0) NOT NULL,
    TienDichVu   DECIMAL(18,0) NOT NULL,
    GiamGia      DECIMAL(18,0) NOT NULL CONSTRAINT DF_HoaDon_GiamGia DEFAULT 0 CONSTRAINT CK_HoaDon_GiamGia CHECK (GiamGia >= 0),
    TongTien     DECIMAL(18,0) NOT NULL,
    PhuongThucTT NVARCHAR(30)  NOT NULL CONSTRAINT CK_HoaDon_PhuongThuc CHECK (PhuongThucTT IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ'))
);
GO
```

**Phần 3 – dữ liệu danh mục** (chép nguyên khối từ file final, đoạn từ `SET NOCOUNT ON;` đến hết lệnh `INSERT DichVu ... TrangThai ... 0`). Các ý chính:

```sql
SET NOCOUNT ON;
-- Mật khẩu của cả 5 tài khoản đều là 123456, băm bằng PBKDF2-SHA256 (khớp MaHoa.BamMatKhau trong C#).
-- Mỗi tài khoản có salt riêng nên chuỗi băm khác nhau. SQL Server không có hàm PBKDF2 nên chuỗi được tính trước bằng C#.
INSERT NhanVien (HoTen, TenDangNhap, MatKhauHash, VaiTro, SDT) VALUES
(N'Đặng Hải Đăng',    'admin',  'PBKDF2$100000$DhiZOmkZqHYtddx6U8dVYg==$sB2lmgWSlKgei2lMbv0dzoo5aWvNxhM39rmmJhF6ZeU=', 'Admin',  '0912345678'),
(N'Trần Thị Nguyên',  'letan1', 'PBKDF2$100000$aSijbDNmqgkE+NqJJCQ60g==$HwsIzaFWGgeawXwi/otMUhreOlppueYo/Bx6di3M+CU=', 'LeTan',  '0987654321'),
(N'Lê Minh Khánh',    'letan2', 'PBKDF2$100000$gvtiYyVM+TpjVMUgXWOKPw==$nij5u27ZWYvUQ6koes6goUNWwXK3kc8G26n8gy9lVTY=', 'LeTan',  '0934567890'),
(N'Phạm Thu Hà',      'ketoan', 'PBKDF2$100000$0fWD0mhJ0TYGrI2SFO6Nxw==$Uz1CMG2XIlpwEbxjTWtXo9vHf2d/zpzETSfjfnrZJEY=', 'KeToan', '0905123456'),
(N'Vũ Văn Nam',       'letan3', 'PBKDF2$100000$M+NSGbwhuE51zj/jWwLL2Q==$P85wBk9cAcu7/S/YQPtdp/NcjVhVdplw0HEri5rkGr4=', 'LeTan',  '0977111222');
UPDATE NhanVien SET TrangThai = 0 WHERE TenDangNhap = 'letan3';   -- tài khoản đã khóa để test

-- 5 loại phòng (Standard Đơn 450.000 ... Suite 2.200.000)
INSERT LoaiPhong (TenLoai, GiaTheoDem, SoNguoiToiDa, MoTa) VALUES (N'Standard Đơn', 450000, 1, N'1 giường đơn, 18m2'), /* ... 4 loại còn lại ... */;

-- 5 tầng x 6 phòng: tầng t dùng loại phòng có mã t
DECLARE @t INT = 1, @s INT;
WHILE @t <= 5
BEGIN
    SET @s = 1;
    WHILE @s <= 6
    BEGIN
        INSERT Phong (SoPhong, Tang, MaLoaiPhong) VALUES (CAST(@t * 100 + @s AS VARCHAR(10)), @t, @t);
        SET @s += 1;
    END
    SET @t += 1;
END
UPDATE Phong SET TrangThai = 'BaoTri', GhiChu = N'Hỏng điều hòa' WHERE SoPhong = '305';

-- 25 khách (20 người Việt + 5 khách nước ngoài dùng hộ chiếu) và 9 dịch vụ (1 dịch vụ đã ngừng kinh doanh)
```

**Đánh tên tác giả** đầu file: `Đăng: NhanVien, LoaiPhong, Phong, KhachHang, DichVu (cấu trúc + danh mục); Khánh: vùng dữ liệu 12 tháng`. Cuối file, **để sẵn vùng cho Khánh**:

```sql
/* ===================== VÙNG CỦA KHÁNH =====================
   Dữ liệu lịch sử 12 tháng + khách đang ở / đã đặt (Khánh viết ở GĐ1).
   ========================================================== */
GO
```

### Giải thích

- Mật khẩu lưu dạng `PBKDF2$100000$salt$hash` (giải thích ở `Utils/MaHoa.cs`, Bước 4). Chuỗi trong script được sinh bằng chính thuật toán của `MaHoa.BamMatKhau` nên đăng nhập được ngay bằng `admin / 123456`. Cột rộng `VARCHAR(100)` vì chuỗi dài 83 ký tự.
- `DonGia` có ở cả `ChiTietDatPhong` và `SuDungDichVu`: lưu giá **tại thời điểm** đặt/gọi, nên đổi bảng giá sau này không làm sai hóa đơn cũ.
- `UQ_HoaDon_DatPhong`: ràng buộc ở tầng CSDL bảo đảm một phiếu không thể thanh toán hai lần, kể cả khi code có lỗi.

### Kiểm tra (SSMS, kết nối `.\SQLEXPRESS`, F5)

```sql
USE QuanLyKhachSan;
SELECT 'NhanVien' Bang, COUNT(*) SoDong FROM NhanVien
UNION ALL SELECT 'LoaiPhong', COUNT(*) FROM LoaiPhong
UNION ALL SELECT 'Phong', COUNT(*) FROM Phong
UNION ALL SELECT 'KhachHang', COUNT(*) FROM KhachHang
UNION ALL SELECT 'DichVu', COUNT(*) FROM DichVu;
-- Mong đợi: 5, 5, 30, 25, 9

SELECT HoTen, QuocTich FROM KhachHang WHERE QuocTich <> N'Việt Nam';   -- tiếng Việt phải hiện đúng dấu
```

Thử vi phạm ràng buộc (phải báo lỗi):

```sql
INSERT Phong (SoPhong, Tang, MaLoaiPhong) VALUES ('101', 1, 1);   -- trùng UQ_Phong_SoPhong
INSERT Phong (SoPhong, Tang, MaLoaiPhong) VALUES ('999', 1, 99);  -- vi phạm FK_Phong_LoaiPhong
DELETE LoaiPhong WHERE MaLoaiPhong = 1;                           -- đang có phòng tham chiếu
```

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| Tiếng Việt thành `Nguy?n` | File chưa lưu UTF-8 *with signature*; hoặc quên tiền tố `N'...'` trước chuỗi tiếng Việt |
| `Cannot drop database because it is currently in use` | Đóng các tab query khác đang `USE QuanLyKhachSan`; đoạn `SET SINGLE_USER WITH ROLLBACK IMMEDIATE` xử lý phần lớn trường hợp |
| `Foreign key ... references invalid table` | Tạo bảng sai thứ tự; bảng được tham chiếu phải tạo trước |

### Commit / PR

```powershell
git add Database/QuanLyKhachSan.sql
```

```powershell
git commit -m "db: tao 9 bang va du lieu danh muc"
```

```powershell
git push -u origin feature/dang-csdl
```

Tạo PR → `develop`, nhờ Nguyên review (Nguyên viết mục CSDL nên cần đọc kỹ).
**Điểm dừng:** PR khi script chạy lại 2 lần liên tiếp không lỗi và các câu SELECT ra đúng số dòng.

---

## Bước 3 – 9 entity, `MyDbContext`, đọc cấu hình

**Mục tiêu:** C# đọc được dữ liệu từ SQL Server theo đúng cách mẫu Lab6 của thầy.
**Phụ thuộc:** Bước 2 đã merge.

```powershell
git checkout -b feature/dang-nentang develop
```

### File cần tạo

`Models/ItemNhanVien.cs`, `ItemLoaiPhong.cs`, `ItemPhong.cs`, `ItemKhachHang.cs`, `ItemDatPhong.cs`, `ItemChiTietDatPhong.cs`, `ItemDichVu.cs`, `ItemSuDungDichVu.cs`, `ItemHoaDon.cs`, `MyDbContext.cs`; `Utils/HangSo.cs`, `Utils/CauHinh.cs`, `Utils/NghiepVuException.cs`.

### Code

**Tạo `Utils/HangSo.cs` trước**: các mã trạng thái / vai trò lưu trong CSDL (khớp ràng buộc `CHECK` trong script SQL). Cả nhóm dùng hằng số này, **không gõ chuỗi `"DaDat"`, `"Trong"`… trực tiếp**: gõ sai tên hằng thì trình biên dịch báo lỗi ngay, còn gõ sai chuỗi thì chương trình vẫn chạy nhưng lọc ra kết quả sai.

```csharp
namespace QuanLyKhachSan.Utils
{
    /// <summary>Trạng thái phòng (cột Phong.TrangThai).</summary>
    public static class TTPhong
    {
        public const string Trong = "Trong";
        public const string DangO = "DangO";
        public const string DonDep = "DonDep";
        public const string BaoTri = "BaoTri";
    }

    /// <summary>Trạng thái phiếu đặt phòng (cột DatPhong.TrangThai).</summary>
    public static class TTDatPhong
    {
        public const string DaDat = "DaDat";
        public const string DaNhan = "DaNhan";
        public const string DaTra = "DaTra";
        public const string DaHuy = "DaHuy";
    }

    /// <summary>Vai trò nhân viên (cột NhanVien.VaiTro).</summary>
    public static class VaiTroNV
    {
        public const string Admin = "Admin";
        public const string LeTan = "LeTan";
        public const string KeToan = "KeToan";
    }
}
```

Mỗi entity viết **giống `ItemPhongBan` của thầy**: `[Table]` trùng tên bảng, `[Key]` trên khóa chính, tên thuộc tính trùng tên cột. Ví dụ `Models/ItemPhong.cs`:

```csharp
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Models
{
    [Table("Phong")] //Tên trùng với tên table trong csdl (giống mẫu ItemPhongBan của thầy)
    public class ItemPhong
    {
        [Key]
        public int MaPhong { get; set; }
        public string SoPhong { get; set; } = "";
        public int Tang { get; set; }
        public int MaLoaiPhong { get; set; }                // FK -> LoaiPhong
        public string TrangThai { get; set; } = TTPhong.Trong;    // Trong | DangO | DonDep | BaoTri
        public string? GhiChu { get; set; }
    }
}
```

Quy tắc ánh xạ kiểu khi viết 8 lớp còn lại:

| SQL | C# | Ví dụ |
|---|---|---|
| `INT NOT NULL` | `int` | `MaKH` |
| `NVARCHAR/VARCHAR NOT NULL` | `string ... = "";` | `HoTen` |
| cột cho phép `NULL` | thêm `?` | `string? Email`, `DateTime? NgaySinh`, `DateTime? NgayNhanThucTe` |
| `DECIMAL(18,0)` | `decimal` + `[Column(TypeName = "decimal(18,0)")]` | `GiaTheoDem`, `DonGia`, `TongTien`, `TienCoc`… |
| `BIT` | `bool` | `TrangThai` của NhanVien, DichVu |
| `DATE`, `DATETIME` | `DateTime` | `NgayNhanDuKien`, `NgayLap` |

`Utils/NghiepVuException.cs`:

```csharp
namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Lỗi do dữ liệu nhập sai hoặc vi phạm quy tắc nghiệp vụ.
    /// Tầng Service ném ra, tầng giao diện bắt lại và hiện cảnh báo cho người dùng.
    /// </summary>
    public class NghiepVuException : Exception
    {
        public NghiepVuException(string message) : base(message) { }
    }
}
```

`Utils/CauHinh.cs`: đọc chuỗi kết nối từ `appsettings.json`, chỉ đọc file **một lần** rồi nhớ lại:

```csharp
using System.Text.Json;

namespace QuanLyKhachSan.Utils
{
    public static class CauHinh
    {
        private static string? _chuoiKetNoi;

        public static string ChuoiKetNoi
        {
            get
            {
                if (_chuoiKetNoi == null) _chuoiKetNoi = DocChuoiKetNoi();
                return _chuoiKetNoi;
            }
        }

        private static string DocChuoiKetNoi()
        {
            // File nằm cạnh .exe nhờ "Copy to Output Directory"
            string duongDan = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
            if (!File.Exists(duongDan))
                throw new NghiepVuException("Không tìm thấy file appsettings.json cạnh file chạy chương trình.");

            using JsonDocument doc = JsonDocument.Parse(File.ReadAllText(duongDan));
            string? chuoi = doc.RootElement.GetProperty("ConnectionStrings").GetProperty("QuanLyKhachSan").GetString();
            if (string.IsNullOrWhiteSpace(chuoi))
                throw new NghiepVuException("Chuỗi kết nối trong appsettings.json đang để trống.");
            return chuoi;
        }
    }
}
```

`Models/MyDbContext.cs` (**chỉ Đăng sửa**):

```csharp
using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Models
{
    /// <summary>Lớp kết nối CSDL, viết theo mẫu MyDbContext của thầy (Lab6).</summary>
    public class MyDbContext : DbContext
    {
        //Khai báo các bảng trong csdl
        public DbSet<ItemNhanVien> NhanVien { get; set; }
        public DbSet<ItemDichVu> DichVu { get; set; }
        public DbSet<ItemSuDungDichVu> SuDungDichVu { get; set; }
        public DbSet<ItemHoaDon> HoaDon { get; set; }
        public DbSet<ItemLoaiPhong> LoaiPhong { get; set; }
        public DbSet<ItemPhong> Phong { get; set; }
        public DbSet<ItemKhachHang> KhachHang { get; set; }
        public DbSet<ItemDatPhong> DatPhong { get; set; }
        public DbSet<ItemChiTietDatPhong> ChiTietDatPhong { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Thầy viết thẳng chuỗi kết nối ở đây. Nhóm đọc từ appsettings.json
            // để mỗi bạn chỉ cần sửa file đó cho đúng tên SQL Server trên máy mình.
            optionsBuilder.UseSqlServer(CauHinh.ChuoiKetNoi);
        }
    }
}
```

### Giải thích

- Đây đúng là mẫu Lab6 của thầy. Khác duy nhất: chuỗi kết nối không viết cứng tên máy `GV709` mà lấy từ `CauHinh`.
- Nhóm **không khai báo navigation property** (ví dụ `public ItemLoaiPhong LoaiPhong`), chỉ giữ cột khóa ngoại. Khi cần dữ liệu 2 bảng, ta viết `join` tường minh trong LINQ, vừa dễ đọc vừa dễ giải thích khi bảo vệ.

### Kiểm tra

Tạm thêm vào đầu `Main` trong `Program.cs` (**không commit dòng này**):

```csharp
MessageBox.Show("Số phòng: " + new QuanLyKhachSan.Models.MyDbContext().Phong.Count());   // mong đợi 30
```

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| `Invalid object name 'Phongs'` | Thiếu `[Table("Phong")]`, EF tự đoán tên bảng số nhiều |
| `Invalid column name 'X'` | Tên thuộc tính khác tên cột trong SQL; sửa cho trùng |
| `A network-related or instance-specific error` | SQL chưa chạy, hoặc sai `Data Source`. Mở *Services* (services.msc) → **SQL Server (SQLEXPRESS)** → Start; kiểm tra `Data Source=.\\SQLEXPRESS` |
| Cảnh báo `No store type was specified for the decimal property` | Thiếu `[Column(TypeName = "decimal(18,0)")]` |

**Điểm dừng:** commit `feat(nentang): them 9 entity, MyDbContext, CauHinh`. Tiếp Bước 4 trên cùng nhánh.

---

## Bước 4 – Utils nền + khung DTO

**Mục tiêu:** có sẵn các lớp dùng chung để mọi Form, Service viết theo cùng một kiểu.
**Phụ thuộc:** Bước 3.

### File cần tạo

`Utils/ThongBao.cs`, `Utils/Session.cs`, `Utils/MaHoa.cs`, `Utils/KiemTra.cs`, `Utils/HienThi.cs`, `Utils/GiaoDien.cs`; `DTO/PhongDTO.cs`, `DTO/KhachHangDTO.cs`, `DTO/DichVuDTO.cs`, `DTO/ThongKeDTO.cs` (khung).

### Code

`Utils/ThongBao.cs`: bốn hộp thoại + hàm phân loại lỗi:

```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace QuanLyKhachSan.Utils
{
    public static class ThongBao
    {
        public static void ThanhCong(string noiDung)
            => MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        public static void CanhBao(string noiDung)
            => MessageBox.Show(noiDung, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        public static void Loi(string noiDung)
            => MessageBox.Show(noiDung, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);

        /// <summary>Hỏi xác nhận trước các thao tác quan trọng (xóa, thanh toán...).</summary>
        public static bool XacNhan(string noiDung)
            => MessageBox.Show(noiDung, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

        /// <summary>Gọi trong mọi khối catch: chọn hộp thoại phù hợp với loại lỗi.</summary>
        public static void XuLyLoi(Exception ex)
        {
            if (ex is NghiepVuException) { CanhBao(ex.Message); return; }   // lỗi do người dùng nhập

            Exception goc = ex.GetBaseException();
            if (ex is DbUpdateException && goc is SqlException sqlLuu)
                Loi("Không lưu được dữ liệu vào CSDL.\n\nChi tiết: " + sqlLuu.Message);   // vi phạm ràng buộc
            else if (goc is SqlException sql)
                Loi("Không kết nối hoặc truy vấn được cơ sở dữ liệu.\n" +
                    "Hãy kiểm tra SQL Server đã chạy và chuỗi kết nối trong file appsettings.json.\n\n" +
                    "Chi tiết: " + sql.Message);
            else
                Loi("Đã xảy ra lỗi: " + ex.Message);
        }
    }
}
```

`Utils/Session.cs`:

```csharp
using QuanLyKhachSan.Models;

namespace QuanLyKhachSan.Utils
{
    public static class Session
    {
        public static ItemNhanVien? NhanVien { get; set; }      // người đang đăng nhập
        public static int MaNV => NhanVien?.MaNV ?? 0;
        public static bool LaAdmin => NhanVien?.VaiTro == VaiTroNV.Admin;

        /// <summary>Nhân viên hiện tại có thuộc một trong các vai trò được phép không.</summary>
        public static bool CoQuyen(params string[] vaiTro)
            => NhanVien != null && vaiTro.Contains(NhanVien.VaiTro);
    }
}
```

`Utils/MaHoa.cs`:

```csharp
using System.Security.Cryptography;

namespace QuanLyKhachSan.Utils
{
    /// <summary>
    /// Băm mật khẩu bằng PBKDF2-SHA256 có salt ngẫu nhiên.
    /// Chuỗi lưu trong NhanVien.MatKhauHash:  PBKDF2$số_vòng_lặp$salt_base64$hash_base64
    /// </summary>
    public static class MaHoa
    {
        private const int SoVongLap = 100_000;
        private const int DoDaiSalt = 16;   // byte
        private const int DoDaiHash = 32;   // byte

        /// <summary>Băm mật khẩu mới để lưu (mỗi lần gọi ra chuỗi khác vì salt ngẫu nhiên).</summary>
        public static string BamMatKhau(string matKhau)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(DoDaiSalt);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, SoVongLap, HashAlgorithmName.SHA256, DoDaiHash);
            return $"PBKDF2${SoVongLap}${Convert.ToBase64String(salt)}${Convert.ToBase64String(hash)}";
        }

        /// <summary>Lấy salt + số vòng lặp từ chuỗi đã lưu, băm mật khẩu nhập vào y như vậy rồi so sánh.</summary>
        public static bool KiemTraMatKhau(string matKhau, string chuoiDaLuu)
        {
            string[] phan = chuoiDaLuu.Split('$');
            if (phan.Length != 4 || phan[0] != "PBKDF2" || !int.TryParse(phan[1], out int soVongLap))
                return false;
            try
            {
                byte[] salt = Convert.FromBase64String(phan[2]);
                byte[] hashLuu = Convert.FromBase64String(phan[3]);
                byte[] hashNhap = Rfc2898DeriveBytes.Pbkdf2(matKhau, salt, soVongLap, HashAlgorithmName.SHA256, hashLuu.Length);
                return CryptographicOperations.FixedTimeEquals(hashNhap, hashLuu);   // so sánh thời gian cố định
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
```

Vì sao không dùng `SHA256` một lần: không có salt thì hai người cùng mật khẩu có cùng chuỗi băm, và kẻ lấy được CSDL tra ngược bằng bảng băm sẵn (rainbow table) được. **Salt ngẫu nhiên** chặn việc đó; **lặp 100.000 lần** làm mỗi lần đoán thử mật khẩu chậm đi rất nhiều.

`Utils/KiemTra.cs`: chép từ final các hàm `BatBuoc`, `DoDaiToiDa`, `LaCCCD` (`^\d{12}$`), `LaHoChieu` (`^[A-Za-z0-9]{6,12}$`), `LaSDTVietNam` (`^0\d{9}$`), `LaSDTQuocTe` (`^\+?\d{8,14}$`), `LaEmail`. Ví dụ:

```csharp
public static void BatBuoc(string? giaTri, string tenTruong)
{
    if (string.IsNullOrWhiteSpace(giaTri))
        throw new NghiepVuException($"Vui lòng nhập {tenTruong}.");
}
```

`Utils/HienThi.cs`: đổi mã trạng thái sang chữ tiếng Việt và đổ vào ComboBox. Chép nguyên từ final: các từ điển `TrangThaiPhong`, `TrangThaiDatPhong`, `VaiTro`, mảng `PhuongThucThanhToan`, hàm `Ten(...)`, `DoVaoCombo(...)`. Hàm quan trọng nhất:

```csharp
public static void DoVaoCombo(ComboBox cbo, Dictionary<string, string> bang, string? dongTatCa = null)
{
    var ds = bang.Select(x => new KeyValuePair<string, string>(x.Key, x.Value)).ToList();
    if (dongTatCa != null) ds.Insert(0, new KeyValuePair<string, string>("", dongTatCa)); // dòng "Tất cả" cho bộ lọc
    cbo.DisplayMember = "Value";   // chữ hiển thị
    cbo.ValueMember = "Key";       // mã lưu CSDL -> lấy bằng cbo.SelectedValue
    cbo.DataSource = ds;
}
```

`Utils/GiaoDien.cs`: chép nguyên từ final: `DinhDangLuoi(dgv)` (chọn cả dòng, chỉ đọc, header xanh), `DinhDangCot(dgv)` (tiền `N0`, ngày `dd/MM/yyyy`, thuộc tính bắt đầu bằng `ThoiGian` thì hiện cả giờ), `DongDangChon<T>(dgv)`.

**Khung 4 file DTO.** Mỗi file chỉ có `using`, `namespace` và 3 vùng (mục 5.6 của Tài liệu 0). Ví dụ `DTO/KhachHangDTO.cs`:

```csharp
using System.ComponentModel;

namespace QuanLyKhachSan.DTO
{
    // ===== Vùng của Đăng ===== (DatPhongDTO, LichSuDTO - Bước 10)

    // ===== Vùng của Nguyên ===== (KhachHangDTO, KhachHangChonDTO)

    // ===== Vùng của Khánh =====
}
```

### Giải thích

- `ThongBao.XuLyLoi` gom việc phân loại lỗi về một chỗ, Form chỉ cần một dòng `catch (Exception ex) { ThongBao.XuLyLoi(ex); }`. Đó là cách đáp ứng yêu cầu "thông báo dễ hiểu, không để chương trình dừng đột ngột".
- `Session` là lớp `static`: cả chương trình dùng chung một người đăng nhập.

### Kiểm tra

Build sạch. Tạm gọi thử (không commit): `ThongBao.XuLyLoi(new NghiepVuException("Thử"));` phải hiện hộp **Cảnh báo** màu vàng.

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| `The type or namespace 'SqlClient' could not be found` | Dùng `Microsoft.Data.SqlClient` (đi kèm EF Core SqlServer), **không** dùng `System.Data.SqlClient` |
| ComboBox hiện chữ `[Trong, Trống]` | Quên đặt `DisplayMember`/`ValueMember` trước `DataSource` |

**Điểm dừng:** commit `feat(nentang): Utils nen va khung DTO`; push, PR → `develop`.

---

## Bước 5 – Đăng nhập

**Mục tiêu:** nhập `admin / 123456` thì đăng nhập được; sai thì báo; tài khoản bị khóa thì chặn.
**Phụ thuộc:** Bước 4.

```powershell
git checkout -b feature/dang-login develop
```

### Code – `Services/NhanVienService.cs` (hàm đầu tiên)

```csharp
using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    public class NhanVienService
    {
        /// <summary>Kiểm tra tài khoản; đúng thì trả về nhân viên, sai thì ném NghiepVuException.</summary>
        public ItemNhanVien DangNhap(string tenDangNhap, string matKhau)
        {
            tenDangNhap = tenDangNhap.Trim();
            KiemTra.BatBuoc(tenDangNhap, "tên đăng nhập");
            KiemTra.BatBuoc(matKhau, "mật khẩu");

            using var db = new MyDbContext();

            // [LINQ - Lọc lấy 1 phần tử] FirstOrDefault theo tên đăng nhập.
            // Không lọc theo mật khẩu trong SQL được vì mỗi tài khoản có salt riêng:
            // lấy tài khoản ra trước, rồi mới băm mật khẩu nhập vào với salt của tài khoản đó để so.
            var nv = db.NhanVien.FirstOrDefault(x => x.TenDangNhap == tenDangNhap);
            // Sai tên hay sai mật khẩu đều báo cùng 1 câu, để không lộ tên đăng nhập nào có thật
            if (nv == null || !MaHoa.KiemTraMatKhau(matKhau, nv.MatKhauHash))
                throw new NghiepVuException("Sai tên đăng nhập hoặc mật khẩu.");
            if (!nv.TrangThai) throw new NghiepVuException("Tài khoản đã bị khóa. Vui lòng liên hệ quản lý.");
            return nv;
        }
    }
}
```

### Thao tác trong Visual Studio – `Forms/FormLogin`

Chuột phải thư mục `Forms` → **Add → Form (Windows Forms)** → `FormLogin.cs`. Thuộc tính Form:

| Thuộc tính | Giá trị |
|---|---|
| Text | `Đăng nhập - Quản lý khách sạn` |
| Font | Segoe UI, 10pt |
| ClientSize | 440; 410 |
| FormBorderStyle | FixedDialog |
| MaximizeBox / MinimizeBox | False |
| StartPosition | CenterScreen |
| BackColor | White |
| AutoScaleMode | Dpi |

Kéo control (Toolbox):

| Control | Name | Thuộc tính quan trọng | Sự kiện |
|---|---|---|---|
| Panel | `pnlTieuDe` | Dock Top, Height 100, BackColor 37; 99; 235 | – |
| Label (trong panel) | `lblTieuDe` | Text `QUẢN LÝ KHÁCH SẠN`, Font 18 Bold, ForeColor White, AutoSize False, TextAlign MiddleCenter | – |
| Label (trong panel) | `lblPhuDe` | Text `Đăng nhập hệ thống` | – |
| Label | `lblTenDangNhap` | Text `Tên đăng nhập` | – |
| TextBox | `txtTenDangNhap` | Width 360 | – |
| Label | `lblMatKhau` | Text `Mật khẩu` | – |
| TextBox | `txtMatKhau` | **UseSystemPasswordChar = True** | – |
| CheckBox | `chkHienMatKhau` | Text `Hiện mật khẩu` | **CheckedChanged** |
| Button | `btnDangNhap` | Text `Đăng nhập`, BackColor xanh, ForeColor White, FlatStyle Flat | **Click** |
| Button | `btnThoat` | Text `Thoát` | **Click** |
| Label | `lblGoiY` | Text `Tài khoản mẫu: admin / letan1 / ketoan` ↵ `Mật khẩu: 123456`, ForeColor Gray | – |

Sau đó chọn Form, đặt **AcceptButton = btnDangNhap** (Enter là đăng nhập), **CancelButton = btnThoat** (Esc là thoát). Gắn sự kiện: chọn control → cửa sổ Properties → biểu tượng tia sét ⚡ → nhấp đúp vào ô sự kiện.

### Code – `Forms/FormLogin.cs`

```csharp
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    public partial class FormLogin : Form
    {
        private readonly NhanVienService _service = new();

        public FormLogin() { InitializeComponent(); }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                Session.NhanVien = _service.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text);
                DialogResult = DialogResult.OK;   // Program.cs đọc giá trị này để mở FormMain
                Close();
            }
            catch (Exception ex)
            {
                ThongBao.XuLyLoi(ex);
                txtMatKhau.SelectAll();
                txtMatKhau.Focus();
            }
            finally { Cursor = Cursors.Default; }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
            => txtMatKhau.UseSystemPasswordChar = !chkHienMatKhau.Checked;
    }
}
```

### Giải thích

- Form **không** biết gì về SQL hay mật khẩu băm: chỉ gọi `DangNhap`. Toàn bộ quy tắc nằm ở Service (tách lớp).
- `FirstOrDefault` trả về `null` khi không có, nên ta biến `null` thành thông báo thân thiện thay vì để chương trình văng lỗi.

### LINQ trong bước

`db.NhanVien.FirstOrDefault(x => x.TenDangNhap == ... && x.MatKhauHash == hash)`: **lọc** (lấy một phần tử).
- *Thầy hỏi:* "Sao không dùng `First()`?" → `First()` ném ngoại lệ khi không có kết quả; `FirstOrDefault()` trả `null` để mình tự báo "Sai tên đăng nhập".
- *Thầy hỏi:* "Sao không lọc theo mật khẩu gốc?" → CSDL chỉ lưu bản băm SHA-256; mình băm mật khẩu nhập vào rồi so.

### Kiểm tra

Tạm sửa `Program.cs`: `Application.Run(new FormLogin());`

| Nhập | Kết quả mong đợi |
|---|---|
| Để trống, bấm Đăng nhập | Cảnh báo "Vui lòng nhập tên đăng nhập." |
| `admin` / `abc` | Cảnh báo "Sai tên đăng nhập hoặc mật khẩu." |
| `letan3` / `123456` | Cảnh báo "Tài khoản đã bị khóa…" |
| `admin` / `123456` + Enter | Form đóng |

```sql
SELECT TenDangNhap, MatKhauHash, TrangThai FROM NhanVien;
-- MatKhauHash của mọi tài khoản = 8D969EEF6ECAD3C29A3A629280E686CF0C3F5D5A86AFF3CA12020C923ADC6C92
```

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| Đúng mật khẩu vẫn báo sai | So sánh hash chữ thường/hoa: `Convert.ToHexString` ra in hoa, `CONVERT(..., 2)` cũng in hoa; không dùng `BitConverter` (có dấu `-`) |
| Nhấn Enter không đăng nhập | Chưa đặt `AcceptButton` |

**Điểm dừng:** commit `feat(login): DangNhap va FormLogin`.

---

## Bước 6 – Màn hình chính, phân quyền, tag `v0.1-nen-tang`

**Mục tiêu:** sau đăng nhập mở `FormMain` có đủ menu theo vai trò; các Form con nhúng vào giữa; đăng xuất quay lại đăng nhập.
**Phụ thuộc:** Bước 5 (cùng nhánh `feature/dang-login`).

### Thao tác trong Visual Studio – `Forms/FormMain`

Form: Text `Quản lý khách sạn`, Font Segoe UI 10, ClientSize 1280; 720, **WindowState Maximized**, MinimumSize 1100; 650, StartPosition CenterScreen.

Kéo theo **đúng thứ tự** sau (để Dock xếp đúng):

| Control | Name | Thuộc tính |
|---|---|---|
| StatusStrip | `ssTrangThai` | Items: `lblNguoiDung` (ToolStripStatusLabel, **Spring = True**, TextAlign MiddleLeft), `lblThoiGian` |
| MenuStrip | `mnuChinh` | (tạo menu như bảng dưới) |
| ToolStrip | `tsNhanh` | GripStyle Hidden, BackColor White. Items (ToolStripButton, DisplayStyle Text): `tsbSoDo`, `tsbDatPhong`, `tsbNhanPhong`, `tsbGoiDichVu`, `tsbTraPhong`, `tsbKhachHang` |
| Panel | `pnlTieuDe` | Dock Top, Height 46, BackColor 37; 99; 235 |
| Label (trong `pnlTieuDe`) | `lblTieuDe` | Dock Fill, Font 14 Bold, ForeColor White, Padding trái 14, TextAlign MiddleLeft |
| Panel | `pnlNoiDung` | **Dock Fill**, BackColor 243; 246; 252 |
| Timer | `tmrDongHo` | Interval 1000, sự kiện **Tick** |

Menu (gõ trực tiếp trên MenuStrip, đặt Name cho từng mục):

| Menu cha | Mục con (Name – Text) |
|---|---|
| `mnuHeThong` – Hệ thống | `mnuTrangChu` – Trang chủ - Sơ đồ phòng; `mnuDoiMatKhau` – Đổi mật khẩu; `mnuSaoLuu` – Sao lưu / Phục hồi dữ liệu; (Separator `mnuTach1`); `mnuDangXuat` – Đăng xuất; `mnuThoat` – Thoát |
| `mnuDanhMuc` – Danh mục | `mnuLoaiPhong`, `mnuPhong`, `mnuDichVu`, `mnuKhachHang`, `mnuNhanVien` |
| `mnuNghiepVu` – Nghiệp vụ | `mnuTimPhong` – Tìm phòng trống; `mnuDatPhong`; `mnuNhanPhong` – Nhận phòng / Theo dõi đặt phòng; `mnuGoiDichVu`; `mnuTraPhong` – Trả phòng - Thanh toán |
| `mnuThongKe` – Thống kê | `mnuTKDoanhThu` – Doanh thu; `mnuTKPhong` – Theo loại phòng; `mnuTKKhachHang` – Khách hàng |

Nhấp đúp từng mục để tạo sự kiện **Click**. Các nút toolbar: chọn sự kiện Click **dùng lại** hàm của menu tương ứng (ví dụ `tsbDatPhong` → `mnuDatPhong_Click`). Form: sự kiện **Load** và **FormClosing**.

### Code – `Forms/FormMain.cs`

```csharp
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    public partial class FormMain : Form
    {
        private Control? _manHinhHienTai;
        private bool _dangXuat;

        /// <summary>true nếu người dùng chọn Đăng xuất (Program sẽ mở lại màn hình đăng nhập).</summary>
        public bool DangXuat => _dangXuat;

        public FormMain() { InitializeComponent(); }

        private void FormMain_Load(object sender, EventArgs e)
        {
            var nv = Session.NhanVien!;
            lblNguoiDung.Text = $"Nhân viên: {nv.HoTen}  |  Vai trò: {HienThi.Ten(HienThi.VaiTro, nv.VaiTro)}";
            Text = $"Quản lý khách sạn - {nv.HoTen}";
            PhanQuyen();
            tmrDongHo_Tick(this, EventArgs.Empty);
            tmrDongHo.Start();
            // GĐ0: chưa có UcSoDoPhong (Nguyên). Khi có, đổi thành: MoManHinh(new UcSoDoPhong(), "SƠ ĐỒ PHÒNG");
        }

        /// <summary>Ẩn chức năng theo vai trò: Admin toàn quyền; Lễ tân: khách, đặt/nhận/trả, dịch vụ; Kế toán: trả phòng, thống kê.</summary>
        private void PhanQuyen()
        {
            bool admin = Session.LaAdmin;
            bool leTan = Session.CoQuyen(VaiTroNV.Admin, VaiTroNV.LeTan);
            bool keToan = Session.CoQuyen(VaiTroNV.Admin, VaiTroNV.KeToan);

            mnuSaoLuu.Visible = admin;
            mnuLoaiPhong.Visible = admin;
            mnuPhong.Visible = admin;
            mnuDichVu.Visible = admin;
            mnuNhanVien.Visible = admin;
            mnuKhachHang.Visible = leTan;
            mnuDanhMuc.Visible = admin || leTan;
            mnuTimPhong.Visible = leTan;
            mnuDatPhong.Visible = leTan;
            mnuNhanPhong.Visible = leTan;
            mnuGoiDichVu.Visible = leTan;
            mnuTraPhong.Visible = leTan || keToan;
            mnuThongKe.Visible = keToan;
            tsbDatPhong.Visible = leTan;
            tsbNhanPhong.Visible = leTan;
            tsbGoiDichVu.Visible = leTan;
            tsbKhachHang.Visible = leTan;
            tsbTraPhong.Visible = leTan || keToan;
        }

        /// <summary>Nhúng 1 Form hoặc UserControl vào vùng giữa, đóng màn hình cũ.</summary>
        private void MoManHinh(Control manHinh, string tieuDe)
        {
            try
            {
                _manHinhHienTai?.Dispose();
                pnlNoiDung.Controls.Clear();
                if (manHinh is Form f)
                {
                    f.TopLevel = false;                        // cho phép Form nằm trong Panel
                    f.FormBorderStyle = FormBorderStyle.None;
                }
                manHinh.Dock = DockStyle.Fill;
                pnlNoiDung.Controls.Add(manHinh);
                manHinh.Show();
                lblTieuDe.Text = tieuDe;
                _manHinhHienTai = manHinh;
            }
            catch (Exception ex) { ThongBao.XuLyLoi(ex); }
        }

        /// <summary>Dùng tạm cho menu chưa có Form; xóa dần khi các bạn merge.</summary>
        private static void ChuaCo() => ThongBao.CanhBao("Chức năng đang được xây dựng.");

        public void DangXuatHeThong() { _dangXuat = true; Close(); }   // FormSaoLuu cũng gọi hàm này

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            if (ThongBao.XacNhan("Bạn có muốn đăng xuất không?")) DangXuatHeThong();
        }

        private void mnuThoat_Click(object sender, EventArgs e) => Close();

        private void FormMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_dangXuat) return;
            if (!ThongBao.XacNhan("Bạn có chắc muốn thoát chương trình?")) e.Cancel = true;
        }

        // GĐ0: mọi menu chức năng gọi ChuaCo(). Ví dụ:
        private void mnuPhong_Click(object sender, EventArgs e) => ChuaCo();
        // ... tương tự cho mnuLoaiPhong, mnuDichVu, mnuKhachHang, mnuNhanVien, mnuTimPhong, mnuDatPhong,
        //     mnuNhanPhong, mnuGoiDichVu, mnuTraPhong, mnuTKDoanhThu, mnuTKPhong, mnuTKKhachHang,
        //     mnuTrangChu, mnuDoiMatKhau, mnuSaoLuu

        private void tmrDongHo_Tick(object sender, EventArgs e)
            => lblThoiGian.Text = DateTime.Now.ToString("dddd, dd/MM/yyyy  HH:mm:ss", new System.Globalization.CultureInfo("vi-VN"));
    }
}
```

### Code – `Program.cs`

```csharp
using QuanLyKhachSan.Forms;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Bắt mọi lỗi chưa xử lý để chương trình không bị dừng đột ngột
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ThongBao.XuLyLoi(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
                ThongBao.Loi("Lỗi nghiêm trọng: " + (e.ExceptionObject as Exception)?.Message);

            // Đăng nhập -> màn hình chính -> nếu đăng xuất thì quay lại màn hình đăng nhập
            while (true)
            {
                using (var frmLogin = new FormLogin())
                {
                    if (frmLogin.ShowDialog() != DialogResult.OK) break;
                }
                bool dangXuat;
                using (var frmMain = new FormMain())
                {
                    frmMain.ShowDialog();
                    dangXuat = frmMain.DangXuat;
                }
                Session.NhanVien = null;
                if (!dangXuat) break;
            }
        }
    }
}
```

### Giải thích

- **Phân quyền ở giao diện** bằng `Visible`: vai trò không có quyền thì không thấy menu. Các Service vẫn tự kiểm tra dữ liệu, nên dù có lọt cũng không làm sai dữ liệu.
- `MoManHinh` nhận `Control` nên nhúng được cả `Form` lẫn `UserControl` (`UcSoDoPhong` của Nguyên).
- `DangXuat` là thuộc tính **chỉ đọc** (`=>`). Thuộc tính public có `set` trên Form/Control có thể bị analyzer **WFO1000** của WinForms (.NET 9 trở lên) cảnh báo vì thiếu cấu hình cho Designer; chỉ đọc thì tránh được.

### Kiểm tra

| Tài khoản | Menu nhìn thấy |
|---|---|
| `admin` | Tất cả |
| `letan1` | Không có Sao lưu, Loại phòng, Phòng, Dịch vụ, Nhân viên, Thống kê |
| `ketoan` | Chỉ Hệ thống, Nghiệp vụ → Trả phòng, Thống kê |

- Bấm **Đăng xuất → Yes** thì quay lại FormLogin. Bấm **X → No** thì không thoát.
- Thanh trạng thái hiện tên, vai trò, đồng hồ chạy từng giây.

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| Form con bị ToolStrip che mất phần trên | Thứ tự Dock sai: mở *View → Other Windows → Document Outline*, kéo `pnlNoiDung` lên **trên cùng** danh sách (control Fill phải dock sau cùng) |
| `Top-level control cannot be added to a control` | Quên `f.TopLevel = false` trước khi `Controls.Add` |
| Đăng xuất xong chương trình thoát luôn | Quên `_dangXuat = true` trước `Close()` |

### Commit, PR, tag

```powershell
git add .
```

```powershell
git commit -m "feat(login): man hinh chinh, phan quyen, vong dang nhap - dang xuat"
```

```powershell
git push -u origin feature/dang-login
```

Sau khi PR được merge vào `develop`:

```powershell
git checkout develop
```

```powershell
git pull
```

```powershell
git tag v0.1-nen-tang
```

```powershell
git push origin v0.1-nen-tang
```

**Nhắn nhóm:** "Đã có `v0.1-nen-tang`. Nguyên và Khánh tạo nhánh từ `develop` được rồi."
**Điểm dừng:** tag khi cả 3 máy chạy SQL và đăng nhập `admin/123456` vào FormMain thành công.

---

# GIAI ĐOẠN 1 – DANH MỤC CỦA ĐĂNG

## Bước 7 – Quản lý nhân viên

**Mục tiêu:** Admin thêm/sửa/xóa/khóa tài khoản, lọc theo vai trò.
**Phụ thuộc:** `v0.1-nen-tang`. Nút Xuất Excel chờ `XuatExcel` của Khánh.

```powershell
git checkout -b feature/dang-nhanvien develop
```

### Code – DTO (vùng của Đăng trong `DTO/DichVuDTO.cs`)

```csharp
public class NhanVienDTO
{
    [DisplayName("Mã")] public int MaNV { get; set; }
    [DisplayName("Họ tên")] public string HoTen { get; set; } = "";
    [DisplayName("Tên đăng nhập")] public string TenDangNhap { get; set; } = "";
    [Browsable(false)] public string VaiTroMa { get; set; } = "";     // mã lưu CSDL, ẩn khỏi lưới
    [DisplayName("Vai trò")] public string VaiTro { get; set; } = "";  // chữ hiển thị
    [DisplayName("SĐT")] public string? SDT { get; set; }
    [DisplayName("Đang làm")] public bool TrangThai { get; set; }
    [DisplayName("Số phiếu đã lập")] public int SoPhieuDaLap { get; set; }
}
```

### Code – `NhanVienService` (thêm các hàm)

```csharp
public List<NhanVienDTO> LayDanhSach(string tuKhoa, string? vaiTro)
{
    tuKhoa = tuKhoa.Trim();
    using var db = new MyDbContext();

    // [LINQ - Lọc] ghép điều kiện dần, chỉ thêm Where khi người dùng có nhập
    var q = db.NhanVien.AsQueryable();
    if (tuKhoa != "") q = q.Where(x => x.HoTen.Contains(tuKhoa) || x.TenDangNhap.Contains(tuKhoa));
    if (!string.IsNullOrEmpty(vaiTro)) q = q.Where(x => x.VaiTro == vaiTro);

    // [LINQ - Sắp xếp + Chuyển đổi + Truy vấn 2 bảng (đếm phiếu ở bảng DatPhong)]
    var ds = q.OrderBy(x => x.VaiTro).ThenBy(x => x.HoTen)
              .Select(x => new NhanVienDTO
              {
                  MaNV = x.MaNV,
                  HoTen = x.HoTen,
                  TenDangNhap = x.TenDangNhap,
                  VaiTroMa = x.VaiTro,
                  SDT = x.SDT,
                  TrangThai = x.TrangThai,
                  SoPhieuDaLap = db.DatPhong.Count(d => d.MaNV == x.MaNV)
              })
              .ToList();
    foreach (var d in ds) d.VaiTro = HienThi.Ten(HienThi.VaiTro, d.VaiTroMa);   // đổi mã sang chữ sau khi lấy về
    return ds;
}

/// <summary>Xóa nhân viên chưa lập phiếu/hóa đơn; không cho xóa chính mình (maNVDangNhap do Form truyền vào).</summary>
public void Xoa(int maNV, int maNVDangNhap)
{
    if (maNV == maNVDangNhap) throw new NghiepVuException("Không thể xóa tài khoản đang đăng nhập.");
    using var db = new MyDbContext();
    var nv = db.NhanVien.Find(maNV) ?? throw new NghiepVuException("Nhân viên không còn tồn tại.");
    // Ràng buộc: nhân viên đã lập phiếu/hóa đơn thì chỉ được khóa, không được xóa
    if (db.DatPhong.Any(d => d.MaNV == maNV) || db.HoaDon.Any(h => h.MaNV == maNV))
        throw new NghiepVuException("Nhân viên đã lập phiếu đặt phòng/hóa đơn nên không thể xóa.\nHãy bỏ chọn \"Đang làm\" để khóa tài khoản.");
    db.NhanVien.Remove(nv);
    db.SaveChanges();
}
```

Chép tiếp từ final: `Them(ItemNhanVien nv, string matKhau)` (kiểm tra trùng `TenDangNhap` bằng `Any`, băm mật khẩu), `Sua(ItemNhanVien nv, string matKhauMoi, int maNVDangNhap)` (để trống mật khẩu thì giữ cũ; **không cho tự khóa hoặc tự hạ quyền tài khoản đang đăng nhập**). Băm mật khẩu bằng `MaHoa.BamMatKhau`.

**Service không đọc `Session`.** Người đang đăng nhập là trạng thái của giao diện, nên Form truyền `Session.MaNV` vào tham số (`Sua(..., Session.MaNV)`, `Xoa(..., Session.MaNV)`). Nhờ vậy tầng nghiệp vụ tách hẳn khỏi giao diện, đúng yêu cầu 5 của đề, `KiemTraHopLe` (tên đăng nhập theo regex `^[a-z0-9_.]{3,50}$`, SĐT 10 số), `KiemTraMatKhau` (≥ 6 ký tự).

### Thao tác trong Visual Studio – `Forms/FormNhanVien`

Bố cục chuẩn CRUD (Nguyên, Khánh dùng y hệt): **GroupBox trên** (Dock Top), **Panel tìm kiếm** (Dock Top), **DataGridView** (Dock Fill). Thứ tự kéo: `grpThongTin` → `pnlTimKiem` → `dgvNhanVien`, rồi kiểm tra Document Outline.

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| GroupBox | `grpThongTin` | Text `Thông tin nhân viên`, Dock Top, Height 165, BackColor White | – |
| TextBox | `txtHoTen` | MaxLength 100 | – |
| TextBox | `txtTenDangNhap` | MaxLength 50 | – |
| TextBox | `txtMatKhau` | UseSystemPasswordChar True, PlaceholderText `Khi sửa: để trống = giữ nguyên` | – |
| ComboBox | `cboVaiTro` | DropDownStyle **DropDownList** | – |
| TextBox | `txtSDT` | MaxLength 10 | – |
| CheckBox | `chkDangLam` | Text `Đang làm (bỏ chọn = khóa tài khoản)`, Checked True | – |
| Button ×4 | `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi` | Size 110×40 | Click |
| Panel | `pnlTimKiem` | Dock Top, Height 56 | – |
| TextBox | `txtTimKiem` | PlaceholderText `Họ tên hoặc tên đăng nhập...` | **KeyDown** |
| ComboBox | `cboLocVaiTro` | DropDownList | – |
| Button | `btnTim`, `btnXuatExcel` | Text `Tìm`, `Xuất Excel` | Click |
| DataGridView | `dgvNhanVien` | **Dock Fill** | **CellClick** |

Form: Text `Quản lý nhân viên`, Font Segoe UI 10, BackColor 243; 246; 252, sự kiện **Load**.

### Code – `Forms/FormNhanVien.cs` (khung chuẩn CRUD)

```csharp
public partial class FormNhanVien : Form
{
    private readonly NhanVienService _service = new();
    private int _maDangChon;   // 0 = chưa chọn dòng nào

    public FormNhanVien()
    {
        InitializeComponent();
        GiaoDien.DinhDangLuoi(dgvNhanVien);   // header xanh, chọn cả dòng, chỉ đọc
    }

    private void FormNhanVien_Load(object sender, EventArgs e)
    {
        HienThi.DoVaoCombo(cboVaiTro, HienThi.VaiTro);
        HienThi.DoVaoCombo(cboLocVaiTro, HienThi.VaiTro, "-- Tất cả vai trò --");
        LamMoiForm();
        TaiDuLieu();
    }

    private void TaiDuLieu()
    {
        try { dgvNhanVien.DataSource = _service.LayDanhSach(txtTimKiem.Text, cboLocVaiTro.SelectedValue as string); }
        catch (Exception ex) { ThongBao.XuLyLoi(ex); }
    }

    // Bấm 1 dòng -> đổ dữ liệu lên ô nhập
    private void dgvNhanVien_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        var nv = GiaoDien.DongDangChon<NhanVienDTO>(dgvNhanVien);
        if (nv == null) return;
        _maDangChon = nv.MaNV;
        txtHoTen.Text = nv.HoTen;
        txtTenDangNhap.Text = nv.TenDangNhap;
        txtMatKhau.Clear();
        cboVaiTro.SelectedValue = nv.VaiTroMa;
        txtSDT.Text = nv.SDT;
        chkDangLam.Checked = nv.TrangThai;
    }

    private void btnXoa_Click(object sender, EventArgs e)
    {
        if (_maDangChon == 0) { ThongBao.CanhBao("Vui lòng chọn nhân viên cần xóa trong bảng."); return; }
        if (!ThongBao.XacNhan($"Bạn có chắc muốn xóa nhân viên \"{txtHoTen.Text}\"?")) return;   // xác nhận
        try
        {
            _service.Xoa(_maDangChon, Session.MaNV);
            ThongBao.ThanhCong("Đã xóa nhân viên.");
            LamMoiForm();
            TaiDuLieu();
        }
        catch (Exception ex) { ThongBao.XuLyLoi(ex); }
    }
    // btnThem_Click, btnSua_Click, btnLamMoi_Click, btnTim_Click, txtTimKiem_KeyDown (Enter = tìm),
    // LamMoiForm(), DocForm(), btnXuatExcel_Click: chép từ final, cùng khuôn mẫu trên.
}
```

Tự nối menu (cách làm ở Bước 9): `private void mnuNhanVien_Click(object sender, EventArgs e) => MoManHinh(new FormNhanVien(), "QUẢN LÝ NHÂN VIÊN");`.

### Giải thích

- `_maDangChon = 0` nghĩa là "chưa chọn". Bấm Sửa/Xóa khi chưa chọn thì cảnh báo, không gọi Service.
- `VaiTroMa` (ẩn) và `VaiTro` (hiện): lưới hiện "Lễ tân" cho người dùng, code vẫn có mã `LeTan` để chọn lại ComboBox.

### LINQ trong bước

| Câu | Loại | Thầy hỏi → trả lời |
|---|---|---|
| `q.Where(x => x.HoTen.Contains(tuKhoa) ...)` | Lọc | "Contains dịch ra SQL gì?" → `LIKE N'%từ khóa%'` |
| `OrderBy(x => x.VaiTro).ThenBy(x => x.HoTen)` | Sắp xếp | "Muốn mới nhất lên đầu?" → `OrderByDescending(x => x.MaNV)` |
| `Select(x => new NhanVienDTO {...})` | Chuyển đổi | "Sao không trả thẳng ItemNhanVien?" → không lộ `MatKhauHash` ra lưới, thêm cột tính toán |
| `db.DatPhong.Count(d => d.MaNV == x.MaNV)` | Truy vấn 2 bảng | Dịch thành truy vấn con `SELECT COUNT(*)` |

### Kiểm tra

| Thao tác | Mong đợi |
|---|---|
| Thêm tên đăng nhập `admin` | "Tên đăng nhập "admin" đã được sử dụng." |
| Thêm mật khẩu `123` | "Mật khẩu phải có ít nhất 6 ký tự." |
| Xóa `letan1` | Chặn: đã lập phiếu |
| Sửa chính `admin` bỏ tick Đang làm | "Không thể tự khóa hoặc tự hạ quyền…" |
| Thêm `test01`, xóa ngay | Thành công |

```sql
SELECT nv.TenDangNhap, COUNT(dp.MaDatPhong) SoPhieu
FROM NhanVien nv LEFT JOIN DatPhong dp ON dp.MaNV = nv.MaNV
GROUP BY nv.TenDangNhap;    -- khớp cột "Số phiếu đã lập"
```

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| Cột `MatKhauHash` hiện trên lưới | Gán nhầm `List<ItemNhanVien>` thay vì `List<NhanVienDTO>` |
| Lưới hiện tên cột `TenDangNhap` không dấu | Thiếu `[DisplayName]` hoặc thiếu `using System.ComponentModel;` |

**Điểm dừng:** PR `feat(nhanvien): quan ly nhan vien va khoa tai khoan` khi 5 ca kiểm tra trên đúng.

---

## Bước 8 – Đổi mật khẩu

**Mục tiêu:** người đang đăng nhập tự đổi mật khẩu. **Phụ thuộc:** Bước 7.

Thêm vào `NhanVienService`:

```csharp
public void DoiMatKhau(int maNV, string matKhauCu, string matKhauMoi, string nhapLai)
{
    KiemTra.BatBuoc(matKhauCu, "mật khẩu hiện tại");
    KiemTraMatKhau(matKhauMoi);
    if (matKhauMoi != nhapLai) throw new NghiepVuException("Nhập lại mật khẩu mới không khớp.");

    using var db = new MyDbContext();
    var nv = db.NhanVien.Find(maNV) ?? throw new NghiepVuException("Tài khoản không còn tồn tại.");
    if (!MaHoa.KiemTraMatKhau(matKhauCu, nv.MatKhauHash)) throw new NghiepVuException("Mật khẩu hiện tại không đúng.");
    nv.MatKhauHash = MaHoa.BamMatKhau(matKhauMoi);   // băm lại với salt mới
    db.SaveChanges();     // EF tự sinh UPDATE vì nv đang được theo dõi (tracked)
}
```

`Forms/FormDoiMatKhau`: FixedDialog, StartPosition **CenterParent**, ShowInTaskbar False. Control: `txtMatKhauCu`, `txtMatKhauMoi`, `txtNhapLai` (đều UseSystemPasswordChar), `btnLuu` (Click), `btnHuy` (**DialogResult = Cancel**); AcceptButton = `btnLuu`, CancelButton = `btnHuy`.

```csharp
private void btnLuu_Click(object sender, EventArgs e)
{
    try
    {
        new NhanVienService().DoiMatKhau(Session.MaNV, txtMatKhauCu.Text, txtMatKhauMoi.Text, txtNhapLai.Text);
        ThongBao.ThanhCong("Đổi mật khẩu thành công.");
        DialogResult = DialogResult.OK;
        Close();
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}
```

Trong `FormMain`: `mnuDoiMatKhau_Click` → `using var f = new FormDoiMatKhau(); f.ShowDialog(this);` (mở dạng hộp thoại, **không** nhúng).

**Kiểm tra:** sai mật khẩu cũ thì báo; nhập lại không khớp thì báo; đổi xong đăng xuất, đăng nhập bằng mật khẩu mới được. Chạy lại script SQL để trả mật khẩu về `123456`.
**Lỗi thường gặp:** đổi xong không lưu do dùng `AsNoTracking()` hoặc `new MyDbContext()` hai lần (đối tượng không còn được theo dõi); quên `using` trước `var f` khiến hộp thoại không được giải phóng.
**Điểm dừng:** PR `feat(nhanvien): doi mat khau`.

---

## Bước 9 – Nối menu khi các bạn merge

**Mục tiêu:** mỗi khi PR của Nguyên hoặc Khánh vào `develop`, thay `ChuaCo()` bằng lệnh mở Form thật.
**Phụ thuộc:** PR tương ứng đã merge.

```powershell
git checkout -b feature/dang-noimenu develop
```

Bảng nối (đúng như `FormMain.cs` final):

```csharp
private void mnuTrangChu_Click(object sender, EventArgs e) => MoManHinh(new UcSoDoPhong(), "SƠ ĐỒ PHÒNG");
private void mnuSaoLuu_Click(object sender, EventArgs e) => MoManHinh(new FormSaoLuu(), "SAO LƯU / PHỤC HỒI DỮ LIỆU");
private void mnuLoaiPhong_Click(object sender, EventArgs e) => MoManHinh(new FormLoaiPhong(), "QUẢN LÝ LOẠI PHÒNG");
private void mnuPhong_Click(object sender, EventArgs e) => MoManHinh(new FormPhong(), "QUẢN LÝ PHÒNG");
private void mnuDichVu_Click(object sender, EventArgs e) => MoManHinh(new FormDichVu(), "QUẢN LÝ DỊCH VỤ");
private void mnuKhachHang_Click(object sender, EventArgs e) => MoManHinh(new FormKhachHang(), "QUẢN LÝ KHÁCH HÀNG");
private void mnuTimPhong_Click(object sender, EventArgs e) => MoManHinh(new FormTimPhong(), "TÌM PHÒNG TRỐNG");
private void mnuGoiDichVu_Click(object sender, EventArgs e) => MoManHinh(new FormGoiDichVu(), "GỌI DỊCH VỤ");
private void mnuTKDoanhThu_Click(object sender, EventArgs e) => MoManHinh(new FormThongKeDoanhThu(), "THỐNG KÊ DOANH THU");
private void mnuTKPhong_Click(object sender, EventArgs e) => MoManHinh(new FormThongKePhong(), "THỐNG KÊ THEO LOẠI PHÒNG");
private void mnuTKKhachHang_Click(object sender, EventArgs e) => MoManHinh(new FormThongKeKhachHang(), "THỐNG KÊ KHÁCH HÀNG");
```

Khi `UcSoDoPhong` có trên `develop`, thêm cuối `FormMain_Load`: `MoManHinh(new UcSoDoPhong(), "SƠ ĐỒ PHÒNG");`.

**Kiểm tra:** bấm menu vừa nối, Form hiện đúng ở giữa, tiêu đề xanh đổi theo.
**Lỗi thường gặp:** gõ sai tên lớp (`FrmPhong` thay vì `FormPhong`) báo `CS0246`; chưa `git pull` nên lớp của bạn chưa có trên máy cũng báo `CS0246`; Form bật ra thành cửa sổ rời do gọi nhầm `new FormPhong().Show()` thay vì `MoManHinh(...)`.
**Điểm dừng:** mỗi lần nối 1–3 menu thì commit `feat(main): noi menu <ten>` và PR nhỏ.

---

# GIAI ĐOẠN 2 – NGHIỆP VỤ ĐẶT / NHẬN / TRẢ PHÒNG

Dữ liệu để test GĐ2 khi chưa có chức năng đặt phòng: đợi Khánh merge **vùng dữ liệu 12 tháng + khách đang ở** (Bước 4 của Khánh). Nếu Khánh chưa xong, chèn tạm bằng tay trong SSMS (**không commit**):

```sql
USE QuanLyKhachSan;
DECLARE @dp INT, @ct INT;
-- 1 phiếu đang ở (đã nhận phòng 102 từ hôm qua)
INSERT DatPhong (MaKH, MaNV, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai)
VALUES (1, 2, DATEADD(DAY,-1,CAST(GETDATE() AS DATE)), DATEADD(DAY,2,CAST(GETDATE() AS DATE)), 450000, 'DaNhan');
SET @dp = SCOPE_IDENTITY();
INSERT ChiTietDatPhong (MaDatPhong, MaPhong, DonGia, NgayNhanThucTe) VALUES (@dp, 2, 450000, DATEADD(DAY,-1,GETDATE()));
UPDATE Phong SET TrangThai = 'DangO' WHERE MaPhong = 2;
-- 1 phiếu đã đặt, nhận hôm nay (phòng 105)
INSERT DatPhong (MaKH, MaNV, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai)
VALUES (2, 2, CAST(GETDATE() AS DATE), DATEADD(DAY,2,CAST(GETDATE() AS DATE)), 0, 'DaDat');
SET @dp = SCOPE_IDENTITY();
INSERT ChiTietDatPhong (MaDatPhong, MaPhong, DonGia) VALUES (@dp, 5, 450000);
```

## Bước 10 – Đọc danh sách phiếu đặt

**Mục tiêu:** `DatPhongService` trả danh sách phiếu (lọc theo trạng thái, khách, ngày), phiếu đang ở, lịch sử của một khách.
**Phụ thuộc:** `v0.1-nen-tang`.

```powershell
git checkout -b feature/dang-datphong develop
```

### Code – DTO (vùng Đăng trong `DTO/KhachHangDTO.cs`)

Chép `DatPhongDTO` (`MaDatPhong`, `MaKH` ẩn, `KhachHang`, `SDT`, `DanhSachPhong`, `NgayNhan`, `NgayTra`, `SoDem`, `TienCoc`, `TrangThaiMa` ẩn, `TrangThai`, `ThoiGianDat`, `GhiChu`) và `LichSuDTO` (`MaDatPhong`, `DanhSachPhong`, `NgayNhan`, `NgayTra`, `TrangThaiMa` ẩn, `TrangThai`, `decimal? TongTien`) từ final.

### Code – `Services/DatPhongService.cs`

```csharp
public List<DatPhongDTO> LayDanhSach(string? trangThai, string tuKhoa = "", DateTime? tuNgay = null, DateTime? denNgay = null)
{
    tuKhoa = tuKhoa.Trim();
    using var db = new MyDbContext();

    // [LINQ - Truy vấn 2 bảng] DatPhong + KhachHang
    var q = from dp in db.DatPhong
            join kh in db.KhachHang on dp.MaKH equals kh.MaKH
            select new { dp, kh };

    // [LINQ - Lọc] mỗi điều kiện chỉ thêm khi có giá trị
    if (!string.IsNullOrEmpty(trangThai)) q = q.Where(x => x.dp.TrangThai == trangThai);
    if (tuKhoa != "")
        q = q.Where(x => x.kh.HoTen.Contains(tuKhoa) || x.kh.SDT.Contains(tuKhoa) || x.kh.CCCD.Contains(tuKhoa));
    if (tuNgay.HasValue) q = q.Where(x => x.dp.NgayNhanDuKien >= tuNgay.Value.Date);
    if (denNgay.HasValue) q = q.Where(x => x.dp.NgayNhanDuKien <= denNgay.Value.Date);

    // [LINQ - Sắp xếp + Chuyển đổi]
    var ds = q.OrderByDescending(x => x.dp.NgayNhanDuKien).ThenByDescending(x => x.dp.MaDatPhong)
              .Select(x => new DatPhongDTO
              {
                  MaDatPhong = x.dp.MaDatPhong, MaKH = x.kh.MaKH, KhachHang = x.kh.HoTen, SDT = x.kh.SDT,
                  NgayNhan = x.dp.NgayNhanDuKien, NgayTra = x.dp.NgayTraDuKien, TienCoc = x.dp.TienCoc,
                  TrangThaiMa = x.dp.TrangThai, ThoiGianDat = x.dp.NgayDat, GhiChu = x.dp.GhiChu
              })
              .ToList();

    var phongTheoPhieu = LayPhongTheoPhieu(db, ds.Select(d => d.MaDatPhong).ToList());
    foreach (var d in ds)
    {
        d.DanhSachPhong = phongTheoPhieu.GetValueOrDefault(d.MaDatPhong, "");
        d.SoDem = (d.NgayTra - d.NgayNhan).Days;
        d.TrangThai = HienThi.Ten(HienThi.TrangThaiDatPhong, d.TrangThaiMa);
    }
    return ds;
}

/// <summary>Các phiếu đang có khách ở (FormTraPhong gọi hàm này).</summary>
public List<DatPhongDTO> LayDangO() => LayDanhSach(TTDatPhong.DaNhan);

/// <summary>Ghép số phòng của mỗi phiếu thành chuỗi "205, 206".
/// [LINQ - Truy vấn 2 bảng + Nhóm (GroupBy) trong bộ nhớ]</summary>
private static Dictionary<int, string> LayPhongTheoPhieu(MyDbContext db, List<int> dsMaPhieu)
{
    return (from ct in db.ChiTietDatPhong
            join p in db.Phong on ct.MaPhong equals p.MaPhong
            where dsMaPhieu.Contains(ct.MaDatPhong)          // SQL: IN (...) qua OPENJSON
            select new { ct.MaDatPhong, p.SoPhong })
           .AsEnumerable()                                 // từ đây chạy trong RAM
           .GroupBy(x => x.MaDatPhong)
           .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.SoPhong).OrderBy(s => s)));
}
```

`LichSuKhach(int maKH)`: chép từ final. Hai điểm chính: **left join** để phiếu bị hủy (không có hóa đơn) vẫn hiện, và **ngày nhận/trả lấy ngày thực tế** ở `ChiTietDatPhong` (khách trả sớm thì hiện đúng ngày trả), phiếu chưa nhận/đã hủy mới dùng ngày dự kiến:

```csharp
from dp in db.DatPhong
join hd in db.HoaDon on dp.MaDatPhong equals hd.MaDatPhong into g
from hd in g.DefaultIfEmpty()                      // left join
where dp.MaKH == maKH
orderby dp.NgayNhanDuKien descending
select new LichSuDTO
{
    ...,
    NgayNhan = db.ChiTietDatPhong.Where(ct => ct.MaDatPhong == dp.MaDatPhong)
                                 .Min(ct => ct.NgayNhanThucTe) ?? dp.NgayNhanDuKien,
    NgayTra  = db.ChiTietDatPhong.Where(ct => ct.MaDatPhong == dp.MaDatPhong)
                                 .Max(ct => ct.NgayTraThucTe) ?? dp.NgayTraDuKien,
    TongTien = hd != null ? hd.TongTien : (decimal?)null
}
```

### Giải thích

- Lấy danh sách phòng bằng **một** truy vấn cho tất cả phiếu, không phải mỗi phiếu một truy vấn (tránh N+1 truy vấn).
- `string.Join` không dịch được sang SQL, nên phải `AsEnumerable()` trước rồi mới `GroupBy` trong bộ nhớ.

### LINQ trong bước – câu hỏi bảo vệ

- "Join 2 bảng ở đâu?" → `from dp in db.DatPhong join kh in db.KhachHang on dp.MaKH equals kh.MaKH`.
- "Sửa tại chỗ: chỉ lấy phiếu đặt trong tháng này?" → thêm `q = q.Where(x => x.dp.NgayDat.Month == DateTime.Today.Month && x.dp.NgayDat.Year == DateTime.Today.Year);`.

### Kiểm tra

Tạm gọi trong một nút test (không commit): `new DatPhongService().LayDanhSach(TTDatPhong.DaDat).Count` phải bằng:

```sql
SELECT COUNT(*) FROM DatPhong WHERE TrangThai = 'DaDat';
```

**Lỗi thường gặp:** `The LINQ expression could not be translated` (gọi `string.Join` hoặc `HienThi.Ten` bên trong `Select` trước `ToList()`; chuyển ra sau `ToList()`); `SoDem` âm (đảo `NgayNhan`/`NgayTra`).
**Điểm dừng:** commit `feat(datphong): LayDanhSach, LayDangO, LichSuKhach`; push, PR → `develop` (Nguyên cần `LichSuKhach`).

---

## Bước 11 – Nhận phòng, hủy phiếu

**Mục tiêu:** lễ tân xem phiếu theo trạng thái, bấm Nhận phòng (check-in) hoặc Hủy phiếu.
**Phụ thuộc:** Bước 10 + dữ liệu `DaDat`.

### Code – `DatPhongService.NhanPhong` (transaction)

```csharp
public void NhanPhong(int maDatPhong)
{
    using var db = new MyDbContext();
    using var tran = db.Database.BeginTransaction();      // mọi thay đổi dưới đây thành 1 khối

    var phieu = db.DatPhong.Find(maDatPhong) ?? throw new NghiepVuException("Không tìm thấy phiếu đặt phòng.");
    if (phieu.TrangThai != TTDatPhong.DaDat)
        throw new NghiepVuException("Chỉ nhận phòng cho phiếu đang ở trạng thái \"Đã đặt\".");
    if (phieu.NgayNhanDuKien.Date > DateTime.Today)
        throw new NghiepVuException($"Chưa đến ngày nhận phòng ({phieu.NgayNhanDuKien:dd/MM/yyyy}).");
    if (phieu.NgayTraDuKien.Date <= DateTime.Today)
        throw new NghiepVuException("Phiếu đã quá ngày trả phòng dự kiến. Hãy hủy phiếu và đặt lại.");

    var chiTiet = db.ChiTietDatPhong.Where(ct => ct.MaDatPhong == maDatPhong).ToList();
    var dsMaPhong = chiTiet.Select(ct => ct.MaPhong).ToList();
    var cacPhong = db.Phong.Where(p => dsMaPhong.Contains(p.MaPhong)).ToList();

    // [LINQ - Lọc trong bộ nhớ] phòng chưa sẵn sàng (đang dọn, bảo trì, còn khách)
    var chuaSanSang = cacPhong.Where(p => p.TrangThai != TTPhong.Trong).ToList();
    if (chuaSanSang.Any())
        throw new NghiepVuException("Phòng chưa sẵn sàng: " +
            string.Join(", ", chuaSanSang.Select(p => $"{p.SoPhong} ({HienThi.Ten(HienThi.TrangThaiPhong, p.TrangThai)})")) +
            ".\nHãy cập nhật trạng thái phòng trên Sơ đồ phòng trước khi nhận.");

    DateTime bayGio = DateTime.Now;
    foreach (var ct in chiTiet) ct.NgayNhanThucTe = bayGio;   // bảng 1: ChiTietDatPhong
    foreach (var p in cacPhong) p.TrangThai = TTPhong.DangO;         // bảng 2: Phong
    phieu.TrangThai = TTDatPhong.DaNhan;                                 // bảng 3: DatPhong

    db.SaveChanges();   // gửi cả 3 nhóm UPDATE
    tran.Commit();      // xác nhận; nếu có throw trước dòng này, using tự Rollback
}
```

`HuyDatPhong(int maDatPhong, string lyDo)`: chép từ final. Chỉ hủy phiếu `DaDat`; nối lý do vào `GhiChu`; cắt còn 255 ký tự.

### Thao tác trong Visual Studio – `Forms/FormNhanPhong`

Thứ tự kéo: `grpLoc` (Dock Top, Height 120, Text `Lọc phiếu đặt phòng`) → `pnlLenh` (Dock **Bottom**, Height 60) → `dgvDatPhong` (Dock Fill).

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| ComboBox | `cboTrangThai` | DropDownList | – |
| TextBox | `txtTimKiem` | PlaceholderText `Tên, SĐT hoặc CCCD...` | KeyDown |
| CheckBox | `chkLocNgay` | Text `Ngày nhận từ:` | – |
| DateTimePicker ×2 | `dtpTu`, `dtpDen` | Format Custom, CustomFormat `dd/MM/yyyy` | – |
| Label | `lblDen` | Text `đến:` | – |
| Button | `btnTim` | Text `Lọc` | Click |
| Button (pnlLenh) | `btnNhanPhong` | Text `Nhận phòng`, BackColor 34; 197; 94 | Click |
| Label + TextBox | `lblLyDo`, `txtLyDo` | MaxLength 100 | – |
| Button | `btnHuyPhieu` | Text `Hủy phiếu` | Click |
| Label | `lblSoPhieu` | Text `0 phiếu` | – |
| DataGridView | `dgvDatPhong` | Dock Fill | **CellFormatting**, **SelectionChanged** |

### Code – `Forms/FormNhanPhong.cs` (phần chính)

```csharp
private void FormNhanPhong_Load(object sender, EventArgs e)
{
    HienThi.DoVaoCombo(cboTrangThai, HienThi.TrangThaiDatPhong, "-- Tất cả --");
    cboTrangThai.SelectedValue = TTDatPhong.DaDat;               // mặc định: phiếu chờ nhận phòng
    dtpTu.Value = DateTime.Today.AddDays(-7);
    dtpDen.Value = DateTime.Today.AddDays(30);
    TaiDuLieu();
}

/// <summary>Chỉ bật nút phù hợp với trạng thái phiếu đang chọn.</summary>
private void dgvDatPhong_SelectionChanged(object sender, EventArgs e)
{
    var phieu = GiaoDien.DongDangChon<DatPhongDTO>(dgvDatPhong);
    bool daDat = phieu?.TrangThaiMa == TTDatPhong.DaDat;
    btnNhanPhong.Enabled = daDat;
    btnHuyPhieu.Enabled = daDat;
}

/// <summary>Tô màu chữ cột trạng thái.</summary>
private void dgvDatPhong_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
{
    if (dgvDatPhong.Columns[e.ColumnIndex].DataPropertyName != nameof(DatPhongDTO.TrangThai)) return;
    if (dgvDatPhong.Rows[e.RowIndex].DataBoundItem is not DatPhongDTO phieu) return;
    e.CellStyle!.ForeColor = phieu.TrangThaiMa switch
    {
        TTDatPhong.DaDat => Color.FromArgb(37, 99, 235),
        TTDatPhong.DaNhan => Color.FromArgb(220, 38, 38),
        TTDatPhong.DaTra => Color.FromArgb(22, 163, 74),
        _ => Color.Gray
    };
}
// TaiDuLieu, btnNhanPhong_Click (XacNhan -> NhanPhong -> ThanhCong -> TaiDuLieu),
// btnHuyPhieu_Click (bắt buộc nhập lý do -> XacNhan "không thể hoàn tác" -> HuyDatPhong): chép từ final.
```

Nối menu `mnuNhanPhong` (Bước 9).

### Giải thích – vì sao cần transaction

Nhận phòng sửa **3 bảng**. Không có transaction mà lỗi giữa chừng (ví dụ mất kết nối sau khi đã sửa `Phong`) thì phòng hiện "Đang ở" nhưng phiếu vẫn "Đã đặt", tức dữ liệu mâu thuẫn. `BeginTransaction` + `Commit` bảo đảm **hoặc tất cả, hoặc không gì cả**: nếu có `throw` trước `Commit`, khi ra khỏi khối `using` transaction tự **Rollback**.

### Kiểm tra

| Thao tác | Mong đợi |
|---|---|
| Chọn phiếu "Đã đặt" nhận hôm nay → Nhận phòng → Yes | "Đã nhận phòng…"; phiếu biến khỏi lọc "Đã đặt" |
| Chọn phiếu nhận ngày mai | "Chưa đến ngày nhận phòng (dd/MM/yyyy)." |
| Phiếu có phòng "Đang dọn" | "Phòng chưa sẵn sàng: 106 (Đang dọn)…" |
| Hủy phiếu không nhập lý do | "Vui lòng nhập lý do hủy." |

```sql
SELECT dp.MaDatPhong, dp.TrangThai, p.SoPhong, p.TrangThai TrangThaiPhong, ct.NgayNhanThucTe
FROM DatPhong dp JOIN ChiTietDatPhong ct ON ct.MaDatPhong = dp.MaDatPhong JOIN Phong p ON p.MaPhong = ct.MaPhong
WHERE dp.MaDatPhong = <mã vừa nhận>;    -- DaNhan, DangO, có NgayNhanThucTe
```

**Lỗi thường gặp:** quên `tran.Commit()` thì mọi thứ báo thành công nhưng SQL không đổi gì (bị rollback khi dispose); nút Nhận phòng luôn tắt do chưa gọi `dgvDatPhong_SelectionChanged` sau khi gán `DataSource`.
**Điểm dừng:** PR `feat(nhanphong): nhan phong va huy phieu co transaction`.

---

## Bước 12 – Tính hóa đơn tạm

**Mục tiêu:** từ một phiếu đang ở, tính tiền phòng + dịch vụ − giảm giá − cọc (chưa lưu).
**Phụ thuộc:** Bước 10.

```powershell
git checkout -b feature/dang-thanhtoan develop
```

`Services/TinhTien.cs`:

```csharp
namespace QuanLyKhachSan.Services
{
    public static class TinhTien
    {
        /// <summary>Số đêm = chênh lệch ngày, tối thiểu 1 (nhận và trả cùng ngày vẫn tính 1 đêm).</summary>
        public static int SoDem(DateTime ngayNhan, DateTime ngayTra)
            => Math.Max(1, (ngayTra.Date - ngayNhan.Date).Days);
    }
}
```

DTO (vùng Đăng, `DTO/DichVuDTO.cs`): `DongHoaDonDTO` (`NoiDung`, `SoLuong`, `DonViTinh`, `DonGia`, `ThanhTien`) và `HoaDonDTO` (`MaHD`, `MaDatPhong`, `TenKhach`, `CCCD`, `SDT`, `NgayNhan`, `NgayTra`, `List<DongHoaDonDTO> CacDong`, `TienPhong`, `TienDichVu`, `GiamGia`, `TongTien`, `TienCoc`, `ConPhaiTra => TongTien - TienCoc`, `PhuongThucTT`, `NhanVienLap`, `NgayLap`). Chép từ final.

`Services/ThanhToanService.cs`, phần tính:

```csharp
public HoaDonDTO TinhHoaDon(int maDatPhong, decimal giamGia)
{
    using var db = new MyDbContext();
    return TinhHoaDon(db, maDatPhong, giamGia, DateTime.Now);
}

// Hàm private nhận db từ ngoài để ThanhToan() dùng lại trong CÙNG transaction
private static HoaDonDTO TinhHoaDon(MyDbContext db, int maDatPhong, decimal giamGia, DateTime thoiDiemTra)
{
    var phieu = db.DatPhong.Find(maDatPhong) ?? throw new NghiepVuException("Không tìm thấy phiếu đặt phòng.");
    var khach = db.KhachHang.Find(phieu.MaKH)!;

    // [LINQ - Truy vấn 3 bảng] các phòng trong phiếu
    var cacPhong = (from ct in db.ChiTietDatPhong
                    join p in db.Phong on ct.MaPhong equals p.MaPhong
                    join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
                    where ct.MaDatPhong == maDatPhong
                    orderby p.SoPhong
                    select new { p.SoPhong, l.TenLoai, ct.DonGia, ct.NgayNhanThucTe })
                   .ToList();

    var dongPhong = cacPhong.Select(p =>
    {
        int soDem = TinhTien.SoDem(p.NgayNhanThucTe ?? phieu.NgayNhanDuKien, thoiDiemTra);
        return new DongHoaDonDTO { NoiDung = $"Phòng {p.SoPhong} ({p.TenLoai})", SoLuong = soDem,
                                   DonViTinh = "Đêm", DonGia = p.DonGia, ThanhTien = soDem * p.DonGia };
    }).ToList();

    // [LINQ - Truy vấn 3 bảng + Nhóm + Tổng hợp] gộp các lần gọi cùng 1 dịch vụ, cùng đơn giá
    var dongDichVu = (from s in db.SuDungDichVu
                      join ct in db.ChiTietDatPhong on s.MaCTDP equals ct.MaCTDP
                      join d in db.DichVu on s.MaDV equals d.MaDV
                      where ct.MaDatPhong == maDatPhong
                      group s by new { d.TenDV, d.DonViTinh, s.DonGia } into g
                      select new DongHoaDonDTO
                      {
                          NoiDung = g.Key.TenDV, DonViTinh = g.Key.DonViTinh, DonGia = g.Key.DonGia,
                          SoLuong = g.Sum(x => x.SoLuong),
                          ThanhTien = g.Sum(x => x.SoLuong * x.DonGia)
                      })
                     .ToList();

    decimal tienPhong = dongPhong.Sum(d => d.ThanhTien);
    decimal tienDichVu = dongDichVu.Sum(d => d.ThanhTien);
    if (giamGia < 0 || giamGia > tienPhong + tienDichVu)
        throw new NghiepVuException("Số tiền giảm giá không hợp lệ (từ 0 đến tổng tiền).");

    return new HoaDonDTO { /* MaDatPhong, TenKhach, CCCD, SDT, NgayNhan, NgayTra, CacDong = dongPhong.Concat(dongDichVu),
                              TienPhong, TienDichVu, GiamGia, TongTien = tienPhong + tienDichVu - giamGia,
                              TienCoc = phieu.TienCoc, NgayLap = thoiDiemTra  -- chép đầy đủ từ final */ };
}
```

**LINQ – câu hỏi bảo vệ:** "Vì sao `group by` theo cả `DonGia`?" → cùng một dịch vụ có thể được gọi ở hai thời điểm khác giá; gộp theo cả giá thì mỗi dòng hóa đơn có đúng một đơn giá. "Đổi để gộp chỉ theo tên dịch vụ?" → `group s by d.TenDV into g`, bỏ `DonGia` khỏi `select` (hoặc lấy `g.Max(x => x.DonGia)`).

**Kiểm tra** (với phiếu đang ở từ Bước 11):

```sql
-- Tiền phòng
SELECT p.SoPhong, ct.DonGia,
       CASE WHEN DATEDIFF(DAY, ct.NgayNhanThucTe, GETDATE()) < 1 THEN 1 ELSE DATEDIFF(DAY, ct.NgayNhanThucTe, GETDATE()) END SoDem
FROM ChiTietDatPhong ct JOIN Phong p ON p.MaPhong = ct.MaPhong WHERE ct.MaDatPhong = <mã>;
-- Tiền dịch vụ
SELECT SUM(s.SoLuong * s.DonGia) FROM SuDungDichVu s JOIN ChiTietDatPhong ct ON ct.MaCTDP = s.MaCTDP WHERE ct.MaDatPhong = <mã>;
```

**Lỗi thường gặp:** `SoDem` lệch 1 khi so `DateTime` có giờ (luôn dùng `.Date`); `NullReferenceException` vì `NgayNhanThucTe` null với phiếu chưa nhận (đã dùng `?? phieu.NgayNhanDuKien`).
**Điểm dừng:** commit `feat(thanhtoan): TinhTien va TinhHoaDon`; push, PR (Khánh cần `TinhTien`).

---

## Bước 13 – Thanh toán, trả phòng (transaction)

**Mục tiêu:** bấm "Thanh toán & trả phòng" thì trong **một transaction**: ghi giờ trả, phòng → Đang dọn, phiếu → Đã trả, thêm hóa đơn.
**Phụ thuộc:** Bước 12.

### Code – `ThanhToanService.ThanhToan`

```csharp
// maNV: nhân viên thu ngân, Form truyền Session.MaNV vào (Service không đọc Session)
public HoaDonDTO ThanhToan(int maNV, int maDatPhong, decimal giamGia, string phuongThuc)
{
    if (!HienThi.PhuongThucThanhToan.Contains(phuongThuc))
        throw new NghiepVuException("Vui lòng chọn phương thức thanh toán.");

    using var db = new MyDbContext();
    using var tran = db.Database.BeginTransaction();

    var phieu = db.DatPhong.Find(maDatPhong) ?? throw new NghiepVuException("Không tìm thấy phiếu đặt phòng.");
    if (phieu.TrangThai != TTDatPhong.DaNhan)      // chặn thanh toán 2 lần ở tầng nghiệp vụ
        throw new NghiepVuException("Phiếu này không ở trạng thái đang ở nên không thể trả phòng.");

    DateTime bayGio = DateTime.Now;
    HoaDonDTO hd = TinhHoaDon(db, maDatPhong, giamGia, bayGio);   // dùng chung db => cùng transaction

    var chiTiet = db.ChiTietDatPhong.Where(ct => ct.MaDatPhong == maDatPhong).ToList();
    var dsMaPhong = chiTiet.Select(ct => ct.MaPhong).ToList();
    foreach (var ct in chiTiet) ct.NgayTraThucTe = bayGio;                                          // 1
    foreach (var p in db.Phong.Where(p => dsMaPhong.Contains(p.MaPhong)).ToList()) p.TrangThai = TTPhong.DonDep; // 2
    phieu.TrangThai = TTDatPhong.DaTra;                                                                       // 3

    var hoaDon = new ItemHoaDon                                                                      // 4
    {
        MaDatPhong = maDatPhong, MaNV = maNV, NgayLap = bayGio,
        TienPhong = hd.TienPhong, TienDichVu = hd.TienDichVu, GiamGia = hd.GiamGia,
        TongTien = hd.TongTien, PhuongThucTT = phuongThuc
    };
    db.HoaDon.Add(hoaDon);
    db.SaveChanges();
    tran.Commit();

    hd.MaHD = hoaDon.MaHD;          // EF điền khóa IDENTITY sau SaveChanges
    hd.PhuongThucTT = phuongThuc;
    hd.NhanVienLap = db.NhanVien.Find(maNV)?.HoTen ?? "";
    return hd;
}
```

### Thao tác trong Visual Studio – `Forms/FormTraPhong`

Kéo `grpDangO` (Dock **Left**, Width 470, Text `Khách đang ở`) chứa `dgvDangO` (Dock Fill, **CellClick**). Rồi `pnlPhai` (Dock Fill, Padding trái 10) chứa theo thứ tự: `lblThongTin` (Dock Top, Height 80, BackColor White) → `grpThanhToan` (Dock **Bottom**, Height 205, Text `Thanh toán`) → `dgvChiTiet` (Dock Fill).

Trong `grpThanhToan`:

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| NumericUpDown | `numGiamGia` | Maximum 1000000000, Increment 10000, ThousandsSeparator True | **ValueChanged** |
| ComboBox | `cboPhuongThuc` | DropDownList | – |
| Button | `btnThanhToan` | Text `Thanh toán && trả phòng` (hai dấu & để hiện một dấu &), BackColor xanh lá | Click |
| Button | `btnInHoaDon` | Text `In hóa đơn`, **Enabled False** | Click |
| Label ×6 | `lblTienPhong`, `lblTienDichVu`, `lblGiam`, `lblTongTien`, `lblTienCoc`, `lblConPhaiTra` | TextAlign MiddleRight; `lblConPhaiTra` Font 13 Bold, ForeColor đỏ | – |

### Code – `Forms/FormTraPhong.cs` (phần chính)

```csharp
private readonly ThanhToanService _service = new();
private DatPhongDTO? _phieuChon;
private HoaDonDTO? _hoaDonDaLap;   // hóa đơn vừa thanh toán (để in)

private void TaiDanhSach()
{
    try
    {
        dgvDangO.DataSource = new DatPhongService().LayDangO();
        foreach (var cot in new[] { "SDT", "NgayNhan", "SoDem", "TienCoc", "TrangThai", "ThoiGianDat", "GhiChu" })
            if (dgvDangO.Columns[cot] is DataGridViewColumn c) c.Visible = false;   // lưới hẹp: ẩn bớt cột
        dgvDangO.ClearSelection();
        XoaHoaDonTam();
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void TinhLai()
{
    if (_phieuChon == null) return;
    try
    {
        var hd = _service.TinhHoaDon(_phieuChon.MaDatPhong, numGiamGia.Value);
        lblThongTin.Text = $"Phiếu {hd.MaDatPhong}  |  Khách: {hd.TenKhach}  |  CCCD/HC: {hd.CCCD}  |  SĐT: {hd.SDT}\n" +
                           $"Nhận phòng: {hd.NgayNhan:dd/MM/yyyy HH:mm}   →   Trả phòng: {hd.NgayTra:dd/MM/yyyy HH:mm}";
        dgvChiTiet.DataSource = hd.CacDong;
        HienTien(hd);
    }
    catch (NghiepVuException ex) { ThongBao.CanhBao(ex.Message); numGiamGia.Value = 0; }  // giảm giá quá lớn
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void btnThanhToan_Click(object sender, EventArgs e)
{
    if (_phieuChon == null) { ThongBao.CanhBao("Vui lòng chọn khách cần trả phòng."); return; }
    string phuongThuc = cboPhuongThuc.Text;
    if (!ThongBao.XacNhan($"Xác nhận trả phòng {_phieuChon.DanhSachPhong} cho khách {_phieuChon.KhachHang}\n" +
                          $"và thanh toán bằng {phuongThuc}?\n\n{lblConPhaiTra.Text}")) return;
    try
    {
        _hoaDonDaLap = _service.ThanhToan(Session.MaNV, _phieuChon.MaDatPhong, numGiamGia.Value, phuongThuc);
        ThongBao.ThanhCong($"Thanh toán thành công. Mã hóa đơn: {_hoaDonDaLap.MaHD}\nPhòng đã chuyển sang trạng thái \"Đang dọn\".");
        TaiDanhSach();
        btnInHoaDon.Enabled = true;
        if (ThongBao.XacNhan("Bạn có muốn in hóa đơn không?")) InHoaDon();
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}
// FormTraPhong_Load (đổ PhuongThucThanhToan vào cboPhuongThuc), dgvDangO_CellClick, numGiamGia_ValueChanged,
// XoaHoaDonTam, HienTien (ConPhaiTra âm thì hiện "Hoàn lại khách"): chép từ final.
```

### Giải thích transaction (trọng tâm khi bảo vệ)

| Câu hỏi | Trả lời |
|---|---|
| Transaction bắt đầu, kết thúc ở đâu? | `db.Database.BeginTransaction()` ở đầu hàm `ThanhToan`, `tran.Commit()` sau `SaveChanges()` |
| Nếu lỗi giữa chừng? | Mọi `throw` trước `Commit` làm khối `using var tran` bị dispose, tự **Rollback**: phòng, phiếu, hóa đơn đều giữ nguyên |
| `SaveChanges` có tự là transaction không? | Có, cho **một lần gọi**. Nhưng `TaoDatPhong` gọi `SaveChanges` **2 lần** (lấy `MaDatPhong` rồi mới thêm chi tiết), nên cần transaction ngoài để gói cả hai |
| Vì sao `TinhHoaDon` nhận `db`? | Để đọc dữ liệu **trong cùng** transaction, số tiền tính ra khớp đúng thời điểm lưu |
| Hai người cùng thanh toán 1 phiếu? | Người sau gặp `phieu.TrangThai != TTDatPhong.DaNhan` thì bị chặn; nếu lọt nữa, `UQ_HoaDon_DatPhong` ở CSDL chặn tiếp |

### Kiểm tra

| Thao tác | Mong đợi |
|---|---|
| Chọn khách, giảm giá 50.000 | Tổng giảm 50.000; "Còn phải trả" cập nhật |
| Giảm giá 999.999.999 | Cảnh báo, giảm giá về 0 |
| Thanh toán → Yes | Mã hóa đơn; khách biến khỏi danh sách |

```sql
SELECT TOP 1 * FROM HoaDon ORDER BY MaHD DESC;                         -- hóa đơn vừa tạo, MaNV = người đăng nhập
SELECT TrangThai FROM DatPhong WHERE MaDatPhong = <mã>;                 -- DaTra
SELECT SoPhong, TrangThai FROM Phong p JOIN ChiTietDatPhong ct ON ct.MaPhong = p.MaPhong WHERE ct.MaDatPhong = <mã>; -- DonDep
```

**Thử rollback (bắt buộc làm một lần để hiểu):** tạm thêm `throw new Exception("test");` ngay trước `db.SaveChanges();`, chạy Thanh toán. Kiểm tra SQL: phiếu vẫn `DaNhan`, phòng vẫn `DangO`, không có hóa đơn mới. Xóa dòng `throw`.

**Lỗi thường gặp:** `MaHD = 0` do đọc trước `SaveChanges()`; nút In bật khi chưa thanh toán (đặt `Enabled = False` trong Designer, chỉ bật sau `ThanhToan`); chữ `&` không hiện trên nút (phải gõ `&&`).
**Điểm dừng:** PR `feat(traphong): thanh toan va tra phong trong 1 transaction`.

---

## Bước 14 – In hóa đơn

**Mục tiêu:** xem trước và in hóa đơn (in ra máy in hoặc "Microsoft Print to PDF").
**Phụ thuộc:** Bước 13.

```csharp
private const string TEN_KHACH_SAN = "KHÁCH SẠN DNK";

private void InHoaDon()
{
    if (_hoaDonDaLap == null) return;
    using var tai = new PrintDocument { DocumentName = $"HoaDon_{_hoaDonDaLap.MaHD}" };
    tai.PrintPage += VeHoaDon;    // mỗi trang in gọi VeHoaDon để vẽ
    using var xemTruoc = new PrintPreviewDialog { Document = tai, Width = 900, Height = 750, StartPosition = FormStartPosition.CenterScreen };
    xemTruoc.ShowDialog(this);
}

private void VeHoaDon(object sender, PrintPageEventArgs e)
{
    var hd = _hoaDonDaLap!;
    Graphics g = e.Graphics!;
    float trai = e.MarginBounds.Left, phai = e.MarginBounds.Right, y = e.MarginBounds.Top;
    // Vẽ lần lượt: tên khách sạn, "HÓA ĐƠN THANH TOÁN", thông tin khách, bảng chi tiết (Nội dung | SL | ĐVT | Đơn giá | Thành tiền),
    // các dòng tổng (Tiền phòng, Tiền dịch vụ, Giảm giá, TỔNG CỘNG, Đã đặt cọc, KHÁCH THANH TOÁN / HOÀN LẠI KHÁCH), lời cảm ơn.
    // Mỗi dòng: g.DrawString(...) rồi y += chiều cao dòng. Chép đầy đủ từ final.
}
```

Cần `using System.Drawing.Printing;` đầu file. **Kiểm tra:** in ra "Microsoft Print to PDF", mở file PDF, số tiền khớp màn hình. **Lỗi thường gặp:** chữ chồng lên nhau (quên tăng `y`); `PrintPreviewDialog` trống (gắn `PrintPage` sau khi mở dialog).
**Điểm dừng:** PR `feat(traphong): in hoa don`.

---

## Bước 15 – Đặt phòng (transaction, chặn trùng lịch)

**Mục tiêu:** chọn khách, khoảng ngày, tick nhiều phòng trống, nhập cọc → lưu phiếu và chi tiết trong một transaction.
**Phụ thuộc:** Nguyên đã merge `PhongService.TimPhongTrong`, `KhachHangService.LayChoCombo`, `FormKhachHang` (có thuộc tính `MaKHVuaThem`).

### Code – `DatPhongService.TaoDatPhong`

```csharp
// maNV: nhân viên lập phiếu, Form truyền Session.MaNV vào (Service không đọc Session)
public int TaoDatPhong(int maNV, int maKH, DateTime tuNgay, DateTime denNgay, List<int> dsMaPhong, decimal tienCoc, string? ghiChu)
{
    DateTime tu = tuNgay.Date, den = denNgay.Date;
    if (dsMaPhong.Count == 0) throw new NghiepVuException("Vui lòng chọn ít nhất 1 phòng.");
    if (tu < DateTime.Today) throw new NghiepVuException("Ngày nhận phòng không được ở trong quá khứ.");
    if (den <= tu) throw new NghiepVuException("Ngày trả phải sau ngày nhận ít nhất 1 ngày.");
    if (tienCoc < 0) throw new NghiepVuException("Tiền cọc không được âm.");
    KiemTra.DoDaiToiDa(ghiChu, 255, "Ghi chú");

    using var db = new MyDbContext();
    if (!db.KhachHang.Any(k => k.MaKH == maKH))
        throw new NghiepVuException("Vui lòng chọn khách hàng.");

    using var tran = db.Database.BeginTransaction();

    // Chống đặt trùng khi 2 lễ tân bấm "Xác nhận" cùng lúc: xin khóa ứng dụng "DatPhong" của SQL Server
    // (sp_getapplock), khóa giữ tới khi transaction kết thúc. Tại một thời điểm chỉ 1 giao dịch được
    // "kiểm tra phòng trống + ghi phiếu"; giao dịch thứ 2 phải chờ, khi chạy sẽ thấy phiếu của giao dịch thứ nhất.
    int kqKhoa = db.Database
        .SqlQueryRaw<int>("DECLARE @kq INT; " +
                          "EXEC @kq = sp_getapplock @Resource = N'DatPhong', @LockMode = 'Exclusive', " +
                          "@LockOwner = 'Transaction', @LockTimeout = 10000; " +
                          "SELECT @kq AS Value;")
        .AsEnumerable().First();
    if (kqKhoa < 0)
        throw new NghiepVuException("Hệ thống đang bận xử lý đặt phòng khác. Vui lòng thử lại.");

    // Gọi sang phần của Nguyên: kiểm tra lại phòng còn trống, dùng CHUNG db + transaction ở trên.
    // TimPhongTrong dùng LINQ !Any(lịch trùng).
    var phongCon = PhongService.TimPhongTrong(db, tu, den).Select(p => p.MaPhong).ToHashSet();
    if (dsMaPhong.Any(m => !phongCon.Contains(m)))
        throw new NghiepVuException("Có phòng vừa được người khác đặt. Hãy tìm lại phòng trống.");

    // [LINQ - Truy vấn 2 bảng] lấy giá hiện tại của các phòng được chọn
    var giaPhong = (from p in db.Phong
                    join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
                    where dsMaPhong.Contains(p.MaPhong)
                    select new { p.MaPhong, l.GiaTheoDem })
                   .ToList();

    decimal tongDuKien = giaPhong.Sum(g => g.GiaTheoDem) * (den - tu).Days;
    if (tienCoc > tongDuKien)
        throw new NghiepVuException($"Tiền cọc không được lớn hơn tổng tiền phòng dự kiến ({tongDuKien:N0} đ).");

    var phieu = new ItemDatPhong
    {
        MaKH = maKH, MaNV = maNV, NgayDat = DateTime.Now,
        NgayNhanDuKien = tu, NgayTraDuKien = den, TienCoc = tienCoc, TrangThai = TTDatPhong.DaDat,
        GhiChu = string.IsNullOrWhiteSpace(ghiChu) ? null : ghiChu.Trim()
    };
    db.DatPhong.Add(phieu);
    db.SaveChanges();   // lần 1: để SQL sinh MaDatPhong (IDENTITY)

    foreach (var g in giaPhong)
        db.ChiTietDatPhong.Add(new ItemChiTietDatPhong { MaDatPhong = phieu.MaDatPhong, MaPhong = g.MaPhong, DonGia = g.GiaTheoDem });
    db.SaveChanges();   // lần 2
    tran.Commit();      // 2 lần SaveChanges nằm chung 1 transaction
    return phieu.MaDatPhong;
}
```

**Vì sao cần khóa `sp_getapplock`:** nếu chỉ kiểm tra phòng trống rồi mới mở transaction, hai lễ tân bấm cùng lúc đều thấy phòng còn trống và cùng ghi phiếu. Mức cô lập mặc định (`READ COMMITTED`) không chặn được việc này vì hai bên chỉ *đọc* rồi *thêm dòng mới*. Khóa ứng dụng xếp các lần đặt phòng thành hàng: lần sau phải chờ lần trước `Commit` xong. Chờ quá 10 giây thì báo bận thay vì treo máy. Thử được bằng SSMS: mở transaction, `EXEC sp_getapplock @Resource = N'DatPhong', @LockMode = 'Exclusive', @LockOwner = 'Transaction'`, rồi bấm đặt phòng trên app.

**Điều kiện "trùng lịch"** (nằm trong `TimPhongTrong` của Nguyên, bạn phải giải thích được): phòng bị coi là bận nếu có một `ChiTietDatPhong` thuộc phiếu **Đã đặt hoặc Đang ở** mà `dp.NgayNhanDuKien < den && dp.NgayTraDuKien > tu`. Hai khoảng [a, b) và [c, d) giao nhau khi và chỉ khi `a < d` và `c < b`. Khách trả phòng ngày 27 thì khách khác vẫn nhận phòng ngày 27 được.

### Thao tác trong Visual Studio – `Forms/FormDatPhong`

`grpThongTin` (Dock Top, Height 205, Text `Thông tin đặt phòng`) → `lblHuongDan` (Dock Top, Height 34) → `dgvPhongTrong` (Dock Fill).

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| ComboBox | `cboKhachHang` | DropDownStyle **DropDown** (gõ được), **AutoCompleteMode SuggestAppend**, **AutoCompleteSource ListItems**, Width 340 | – |
| Button | `btnKhachMoi` | Text `+ Khách mới` | Click |
| DateTimePicker | `dtpNgayNhan`, `dtpNgayTra` | Custom `dd/MM/yyyy` | **ValueChanged** → cả hai dùng chung `dtpNgay_ValueChanged` |
| ComboBox | `cboLoaiPhong` | DropDownList | – |
| NumericUpDown | `numSoNguoi` | Min 1, Max 10 | – |
| Button | `btnTimPhong` | Text `Tìm phòng trống` | Click |
| NumericUpDown | `numTienCoc` | Max 1000000000, Increment 100000, ThousandsSeparator | – |
| TextBox | `txtGhiChu` | MaxLength 200 | – |
| Label | `lblTamTinh` | Size 360×110, BackColor 239; 246; 255, Font Bold, Text `Chưa chọn phòng` | – |
| Button | `btnDatPhong` | Text `Xác nhận đặt phòng`, BackColor xanh, Size 360×42 | Click |
| DataGridView | `dgvPhongTrong` | Dock Fill | **CurrentCellDirtyStateChanged**, **CellValueChanged** |

### Code – `Forms/FormDatPhong.cs` (phần chính)

```csharp
public FormDatPhong()
{
    InitializeComponent();
    GiaoDien.DinhDangLuoi(dgvPhongTrong);
    dgvPhongTrong.ReadOnly = false;   // cho phép tick cột "Chọn" (DinhDangLuoi đặt ReadOnly = true)
}

private void btnTimPhong_Click(object sender, EventArgs e)
{
    try
    {
        int? maLoai = cboLoaiPhong.SelectedValue is int ma && ma > 0 ? ma : null;
        _dsPhongTrong = _phongService.TimPhongTrong(dtpNgayNhan.Value, dtpNgayTra.Value, maLoai, (int)numSoNguoi.Value);
        dgvPhongTrong.DataSource = _dsPhongTrong;
        foreach (DataGridViewColumn cot in dgvPhongTrong.Columns)          // chỉ cột "Chọn" được sửa
            cot.ReadOnly = cot.DataPropertyName != nameof(PhongTrongDTO.Chon);
        if (_dsPhongTrong.Count == 0) ThongBao.CanhBao("Không còn phòng trống phù hợp trong khoảng ngày này.");
        CapNhatTamTinh();
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

// Tick checkbox thì ghi nhận ngay, không cần rời ô
private void dgvPhongTrong_CurrentCellDirtyStateChanged(object sender, EventArgs e)
{
    if (dgvPhongTrong.IsCurrentCellDirty) dgvPhongTrong.CommitEdit(DataGridViewDataErrorContexts.Commit);
}

private void CapNhatTamTinh()
{
    // [LINQ - Lọc + Tổng hợp trong bộ nhớ]
    var dsChon = _dsPhongTrong.Where(p => p.Chon).ToList();
    int soDem = Math.Max(0, (dtpNgayTra.Value.Date - dtpNgayNhan.Value.Date).Days);
    decimal tong = dsChon.Sum(p => p.GiaTheoDem) * soDem;
    lblTamTinh.Text = dsChon.Count == 0 ? "Chưa chọn phòng"
        : $"Đã chọn {dsChon.Count} phòng: {string.Join(", ", dsChon.Select(p => p.SoPhong))}\nSố đêm: {soDem}\nTạm tính: {tong:N0} đ";
}

/// <summary>Đổi ngày thì kết quả tìm cũ không còn đúng -> xóa để tìm lại.</summary>
private void dtpNgay_ValueChanged(object sender, EventArgs e)
{
    if (_dsPhongTrong.Count == 0) return;
    _dsPhongTrong = new List<PhongTrongDTO>();
    dgvPhongTrong.DataSource = null;
    CapNhatTamTinh();
}

private void btnKhachMoi_Click(object sender, EventArgs e)
{
    using var f = new FormKhachHang();                       // Form của Nguyên, mở dạng hộp thoại
    if (f.ShowDialog(this) == DialogResult.OK && f.MaKHVuaThem > 0)
    {
        try { TaiKhachHang(f.MaKHVuaThem); }                 // nạp lại combo và chọn sẵn khách vừa thêm
        catch (Exception ex) { ThongBao.XuLyLoi(ex); }
    }
}
// FormDatPhong_Load (dtpNgayNhan.MinDate = Today), TaiKhachHang, dgvPhongTrong_CellValueChanged => CapNhatTamTinh(),
// btnDatPhong_Click (kiểm tra cboKhachHang.SelectedValue is int, có phòng tick, XacNhan có tóm tắt
//   -> _datPhongService.TaoDatPhong(Session.MaNV, maKH, ...) -> làm mới): chép từ final.
// BoChonKhach(): bỏ chọn khách sau khi đặt xong để lần sau không đặt nhầm khách. ComboBox gắn DataSource
//   phải gán SelectedIndex = -1 HAI lần (lỗi đã biết của WinForms) rồi xóa Text: chép từ final.
```

### Kiểm tra

| Thao tác | Mong đợi |
|---|---|
| Không chọn khách, bấm Xác nhận | "Vui lòng chọn khách hàng…" |
| Ngày trả = ngày nhận | "Ngày trả phải sau ngày nhận ít nhất 1 ngày." |
| Cọc > tổng | "Tiền cọc không được lớn hơn tổng tiền phòng dự kiến (… đ)." |
| Đặt 2 phòng 201, 202 | "Đặt phòng thành công! Mã phiếu: …" |
| Ngay sau đó tìm lại cùng khoảng ngày | 201, 202 **không còn** trong danh sách |
| Mở 2 cửa sổ chương trình, cùng tick phòng 203, bấm lần lượt | Cửa sổ thứ hai báo "Có phòng vừa được người khác đặt…" |

```sql
SELECT TOP 1 dp.*, (SELECT STRING_AGG(p.SoPhong, ', ') FROM ChiTietDatPhong ct JOIN Phong p ON p.MaPhong = ct.MaPhong
                    WHERE ct.MaDatPhong = dp.MaDatPhong) Phong
FROM DatPhong dp ORDER BY MaDatPhong DESC;
```

**Lỗi thường gặp:** tick xong tạm tính không đổi (thiếu `CommitEdit` trong `CurrentCellDirtyStateChanged`); `cboKhachHang.SelectedValue` null khi người dùng gõ tên không có trong danh sách (đã chặn bằng `is not int`); chọn được ngày quá khứ (thiếu `dtpNgayNhan.MinDate = DateTime.Today`).
**Điểm dừng:** PR `feat(datphong): dat phong nhieu phong co transaction va chan trung lich`.

---

## Bước 16 – Tích hợp toàn luồng

**Mục tiêu:** trên `develop`, chạy trọn **đặt → nhận → gọi dịch vụ (Khánh) → trả phòng → thống kê (Khánh)**.
**Phụ thuộc:** mọi PR GĐ2.

1. `git checkout develop && git pull`, chạy lại script SQL, F5.
2. Đăng nhập `letan1`: Đặt phòng cho khách mới (bấm + Khách mới) 2 phòng, nhận hôm nay.
3. Nhận phòng → Sơ đồ phòng thấy 2 phòng đỏ, có tên khách.
4. Gọi dịch vụ: thêm 2 dịch vụ cho một phòng.
5. Đăng xuất, đăng nhập `ketoan`: Trả phòng, giảm giá, in hóa đơn.
6. Sơ đồ phòng thấy 2 phòng vàng "Đang dọn"; đăng nhập `letan1` → bấm phòng → "Đã dọn xong".
7. Thống kê doanh thu tháng hiện tại tăng đúng bằng `TongTien` vừa lập.

```sql
SELECT SUM(TongTien) FROM HoaDon WHERE YEAR(NgayLap) = YEAR(GETDATE()) AND MONTH(NgayLap) = MONTH(GETDATE());
```

Ghi lỗi tìm được thành **Issue** trên GitHub, gán cho người phụ trách.
**Điểm dừng:** tạo tag `v0.9-tich-hop` khi 7 bước trên chạy không lỗi.

---

# GIAI ĐOẠN 4 – PHÁT HÀNH

## Bước 17 – Merge `develop → main`, tag `v1.0`, Publish, nộp

```powershell
git checkout main
```

```powershell
git pull
```

```powershell
git merge --no-ff develop -m "release: v1.0"
```

```powershell
git tag v1.0
```

```powershell
git push origin main --tags
```

Publish:

```powershell
dotnet publish QuanLyKhachSan/QuanLyKhachSan.csproj -c Release -o ..\NopBai_QuanLyKhachSan\3_Publish
```

**[CẦN KIỂM TRA]** Máy chấm có **.NET 10 Desktop Runtime** chưa. Nếu chưa chắc, publish kèm runtime rồi chạy thử trên một máy chưa cài .NET:

```powershell
dotnet publish QuanLyKhachSan/QuanLyKhachSan.csproj -c Release -r win-x64 --self-contained true -o ..\NopBai_QuanLyKhachSan\3_Publish
```

Mã nguồn sạch: `git clone --branch v1.0 <url> ..\NopBai_QuanLyKhachSan\1_MaNguon`, xóa thư mục `.git` trong bản chép nộp nếu thầy không yêu cầu lịch sử. Chép `Database/QuanLyKhachSan.sql` và tài liệu theo mục 6.3 Tài liệu 0.

**Kiểm tra:** trên một máy khác (Nguyên hoặc Khánh), giải nén thư mục nộp, chạy script SQL, sửa `appsettings.json` trong `3_Publish`, chạy `QuanLyKhachSan.exe`.
**Lỗi thường gặp:** quên sửa `appsettings.json` trong thư mục publish; chạy `exe` báo thiếu runtime (dùng bản self-contained).
**Điểm dừng:** hồ sơ nộp đủ 4 thư mục, chạy được trên máy thứ hai.

---

## Phần tài liệu đặc tả em phải viết

Tham khảo bố cục bản mẫu `TaiLieu/TaiLieuDacTa_QuanLyKhachSan.docx`. Đăng viết:

| Mục | Độ dài | Nội dung bắt buộc | Hình/bảng |
|---|---|---|---|
| Trang bìa | 1 trang | Tên trường, khoa, môn, đề tài, GVHD, bảng 3 thành viên + MSSV | – |
| **1. Giới thiệu** | ~1 trang | Mục đích, phạm vi (có / không làm gì), đối tượng sử dụng, chức năng chính đối chiếu 5 nhóm bắt buộc, công nghệ, phân công | Bảng vai trò người dùng; bảng phân công |
| **2. Kiến trúc** | 2–3 trang | Sơ đồ 3 lớp; bảng thư mục mã nguồn; nguyên tắc tách lớp; luồng dữ liệu GUI → BLL → DAL → SQL và ngược lại; xử lý lỗi; phân quyền | Sơ đồ kiến trúc; sơ đồ tuần tự đặt phòng; bảng thư mục |
| Flowchart (trong Mục 3) | ~1 trang | Luồng **Đặt phòng** và **Trả phòng – thanh toán**, có nhánh lỗi/rollback | 2 flowchart |
| Ghép tài liệu | – | Mục lục tự động, đánh số hình/bảng, đếm tổng 10–15 trang | – |

Đoạn mẫu cho Mục 2.3:

> *Khi lễ tân bấm "Xác nhận đặt phòng", `FormDatPhong` đọc dữ liệu từ các control và gọi `DatPhongService.TaoDatPhong(...)`. Service kiểm tra ngày, tiền cọc, rồi mở transaction và xin khóa `sp_getapplock` để hai lễ tân không đặt chồng nhau. Trong transaction đó, Service gọi `PhongService.TimPhongTrong()` để chắc chắn phòng còn trống (truy vấn LINQ này được EF Core dịch thành `SELECT ... WHERE NOT EXISTS (...)`), thêm `DatPhong` và `ChiTietDatPhong`, `Commit` rồi trả mã phiếu về Form. Mọi lỗi nghiệp vụ được ném dưới dạng `NghiepVuException` và hiển thị bằng hộp thoại cảnh báo.*

---

## Chuẩn bị bảo vệ

| # | Câu hỏi | Gợi ý trả lời | Chỉ vào code |
|---|---|---|---|
| 1 | Kiến trúc chương trình gồm những lớp nào? | GUI = `Forms/`, BLL = `Services/` (+`DTO/`), DAL = `Models/` (`MyDbContext` + `Item*`). Form không gọi DbContext; Service không gọi MessageBox | Cây thư mục; `FormPhong.TaiDuLieu` → `PhongService.LayDanhSach` |
| 2 | Kết nối CSDL thế nào, khác mẫu của thầy chỗ nào? | Giống Lab6: `MyDbContext : DbContext`, `DbSet`, `OnConfiguring → UseSqlServer`. Khác: chuỗi kết nối đọc từ `appsettings.json` qua `CauHinh` | `Models/MyDbContext.cs`, `Utils/CauHinh.cs` |
| 3 | Đăng nhập kiểm tra ra sao? Mật khẩu lưu thế nào? | Lấy tài khoản bằng `FirstOrDefault` theo tên đăng nhập, rồi `MaHoa.KiemTraMatKhau` băm mật khẩu nhập vào bằng PBKDF2 với salt của tài khoản đó để so; sai tên hay sai mật khẩu đều báo cùng một câu; tài khoản `TrangThai = 0` bị chặn | `NhanVienService.DangNhap`, `MaHoa` |
| 4 | Phân quyền làm thế nào? | `Session.CoQuyen(...)`; `FormMain.PhanQuyen()` ẩn menu theo vai trò | `FormMain.PhanQuyen` |
| 5 | Transaction trong thanh toán? Lỗi giữa chừng thì sao? | `BeginTransaction` → sửa 3 bảng + thêm HoaDon → `SaveChanges` → `Commit`; `throw` trước `Commit` thì tự rollback. Đã thử bằng `throw` tạm | `ThanhToanService.ThanhToan` |
| 6 | Sao đặt phòng gọi `SaveChanges` 2 lần? | Lần 1 để có `MaDatPhong` (IDENTITY) gán cho chi tiết; 2 lần nằm chung transaction nên vẫn toàn vẹn | `DatPhongService.TaoDatPhong` |
| 7 | Chống đặt trùng phòng thế nào? Hai lễ tân bấm cùng lúc thì sao? | `TimPhongTrong` loại phòng có phiếu DaDat/DaNhan giao khoảng ngày (`!Any`). `TaoDatPhong` mở transaction, xin khóa `sp_getapplock` rồi mới kiểm tra lại và ghi phiếu, nên lần đặt thứ hai phải chờ lần thứ nhất xong và sẽ thấy phòng đã bị đặt | `TaoDatPhong`, `PhongService.TimPhongTrong` |
| 7b | Vì sao Service không dùng `Session`? Vì sao dùng `TTDatPhong.DaDat` thay vì chuỗi? | `Session` là trạng thái giao diện; Form truyền mã nhân viên vào tham số để tầng nghiệp vụ tách khỏi giao diện. Hằng số trong `HangSo.cs`: gõ sai thì trình biên dịch báo lỗi, gõ sai chuỗi thì chạy sai mà không ai biết | `HangSo.cs`, chữ ký `TaoDatPhong(int maNV, ...)` |
| 8 | Hóa đơn tính thế nào? Giá đổi thì sao? | Số đêm (tối thiểu 1) × `ChiTietDatPhong.DonGia` + Σ(SL × `SuDungDichVu.DonGia`) − giảm − cọc; đơn giá lưu lúc đặt/gọi nên đổi bảng giá không ảnh hưởng | `TinhTien.SoDem`, `ThanhToanService.TinhHoaDon` |
| 9 | **Sửa tại chỗ:** chỉ cho nhận phòng nếu khách đến muộn không quá 1 ngày? | Trong `NhanPhong` thêm: `if (phieu.NgayNhanDuKien.Date < DateTime.Today.AddDays(-1)) throw new NghiepVuException("Khách đến muộn quá 1 ngày.");` | `DatPhongService.NhanPhong` |
| 10 | **Sửa tại chỗ:** danh sách trả phòng sắp theo tên khách? | `LayDanhSach`: đổi `OrderByDescending(x => x.dp.NgayNhanDuKien)` thành `OrderBy(x => x.kh.HoTen)` | `DatPhongService.LayDanhSach` |

---

## Checklist hoàn thành

| Yêu cầu đề bài | Phần của Đăng | ☐ |
|---|---|---|
| CSDL ≥ 3 bảng có quan hệ, khóa, ràng buộc, dữ liệu mẫu | 9 bảng, 9 FK, CHECK/UNIQUE/DEFAULT đặt tên; script chạy lại được | ☐ |
| Nghiệp vụ giao dịch có trạng thái, chi tiết, nhất quán | Đặt / nhận / hủy / trả phòng; transaction ở `TaoDatPhong`, `NhanPhong`, `ThanhToan` | ☐ |
| LINQ: lọc | `DangNhap`, `NhanVienService.LayDanhSach`, `DatPhongService.LayDanhSach` | ☐ |
| LINQ: sắp xếp | `OrderBy/ThenBy` trong `NhanVienService`, `DatPhongService` | ☐ |
| LINQ: select / chuyển đổi | `Select(... new NhanVienDTO / DatPhongDTO)` | ☐ |
| LINQ: join ≥ 2 bảng | `TinhHoaDon` (3 bảng), `LayDanhSach` (2 bảng), `LichSuKhach` (left join) | ☐ |
| LINQ: group / sum | `TinhHoaDon` (group dịch vụ + Sum), `LayPhongTheoPhieu` | ☐ |
| Kiểm tra dữ liệu đầu vào | `KiemTra`, `NhanVienService.KiemTraHopLe`, kiểm tra ngày/cọc/giảm giá | ☐ |
| Xử lý ngoại lệ, không dừng đột ngột | `ThongBao.XuLyLoi`, `Program.cs` bắt `ThreadException` | ☐ |
| Thông báo / cảnh báo / xác nhận | `ThongBao.*`; xác nhận khi xóa, đăng xuất, thoát, thanh toán, hủy | ☐ |
| OOP, tách lớp | Forms / Services / Models / DTO / Utils | ☐ |
| Mở rộng | Đăng nhập + phân quyền, in hóa đơn | ☐ |
| Tài liệu | Bìa, Mục 1, Mục 2, 2 flowchart, ghép bản 10–15 trang | ☐ |
| Nộp | Tag `v1.0`, publish chạy được trên máy khác, hồ sơ 4 thư mục | ☐ |

---

## Bảng theo dõi: Bước → file → commit → PR

| Bước | File chính | Nhánh | Commit message | PR |
|---|---|---|---|---|
| 1 | `.gitignore`, `.sln`, `.csproj`, `appsettings.json` | `main`, `develop` | `chore: khoi tao solution WinForms net10 va goi NuGet` | (push thẳng lần đầu) |
| 2 | `Database/QuanLyKhachSan.sql` | `feature/dang-csdl` | `db: tao 9 bang va du lieu danh muc` | → develop, review: Nguyên |
| 3–4 | `Models/*`, `Utils/*` nền, `DTO/*` khung | `feature/dang-nentang` | `feat(nentang): 9 entity, MyDbContext, Utils, khung DTO` | → develop |
| 5–6 | `NhanVienService`, `FormLogin`, `FormMain`, `Program.cs` | `feature/dang-login` | `feat(login): dang nhap, man hinh chinh, phan quyen` | → develop, tag `v0.1-nen-tang` |
| 7–8 | `FormNhanVien`, `FormDoiMatKhau`, `NhanVienDTO` | `feature/dang-nhanvien` | `feat(nhanvien): quan ly nhan vien, doi mat khau` | → develop |
| 9 | `FormMain.cs` | `feature/dang-noimenu` | `feat(main): noi menu <ten>` | → develop (nhiều lần) |
| 10–11 | `DatPhongService`, `FormNhanPhong`, `DatPhongDTO`, `LichSuDTO` | `feature/dang-datphong` | `feat(nhanphong): danh sach phieu, nhan phong, huy phieu` | → develop |
| 12–14 | `TinhTien`, `ThanhToanService`, `FormTraPhong`, DTO hóa đơn | `feature/dang-thanhtoan` | `feat(traphong): tinh hoa don, thanh toan, in hoa don` | → develop |
| 15 | `DatPhongService.TaoDatPhong`, `FormDatPhong` | `feature/dang-datphong2` | `feat(datphong): dat phong co transaction, chan trung lich` | → develop |
| 16 | – | `develop` | – | tag `v0.9-tich-hop` |
| 17 | – | `main` | `release: v1.0` | develop → main, tag `v1.0` |
