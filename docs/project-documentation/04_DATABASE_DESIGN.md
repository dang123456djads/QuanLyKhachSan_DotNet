# 04 – Thiết kế cơ sở dữ liệu

Nguồn sự thật: `Database/QuanLyKhachSan.sql` (DDL viết tay) và `QuanLyKhachSan/Models/*.cs` (ánh xạ EF Core). **Không dùng EF Migrations** – schema được tạo bằng cách chạy script trong SSMS.

## 1. Tổng quan

| Thuộc tính | Giá trị |
|---|---|
| Hệ quản trị | Microsoft SQL Server (mặc định instance `.\SQLEXPRESS`) |
| Tên CSDL | `QuanLyKhachSan` |
| Số bảng | 9 |
| Khóa chính | `INT IDENTITY(1,1)` ở mọi bảng |
| Kiểu tiền | `DECIMAL(18,0)` (VNĐ không có phần lẻ) – C# dùng `decimal` + `[Column(TypeName = "decimal(18,0)")]` |
| Chuỗi tiếng Việt | `NVARCHAR`; mã/trạng thái/tên đăng nhập dùng `VARCHAR` |
| Script | Xóa CSDL cũ (`SINGLE_USER WITH ROLLBACK IMMEDIATE` + `DROP`), tạo lại, chèn dữ liệu mẫu |

Phân công bảng (ghi ở đầu script):
- **Đăng:** `NhanVien`, `DichVu`, `SuDungDichVu`, `HoaDon`
- **Nguyên:** `LoaiPhong`, `Phong`
- **Khánh:** `KhachHang`, `DatPhong`, `ChiTietDatPhong`

## 2. Sơ đồ thực thể – quan hệ (ERD)

```mermaid
erDiagram
    LoaiPhong ||--o{ Phong : "phân loại"
    KhachHang ||--o{ DatPhong : "đặt"
    NhanVien ||--o{ DatPhong : "lập phiếu"
    DatPhong ||--|{ ChiTietDatPhong : "gồm phòng"
    Phong ||--o{ ChiTietDatPhong : "được đặt"
    ChiTietDatPhong ||--o{ SuDungDichVu : "gọi dịch vụ"
    DichVu ||--o{ SuDungDichVu : "được dùng"
    DatPhong ||--o| HoaDon : "thanh toán"
    NhanVien ||--o{ HoaDon : "thu ngân"

    NhanVien {
        int MaNV PK
        nvarchar HoTen
        varchar TenDangNhap UK
        varchar MatKhauHash
        varchar VaiTro "Admin, LeTan, KeToan"
        varchar SDT "NULL"
        bit TrangThai "1 = đang làm"
    }
    LoaiPhong {
        int MaLoaiPhong PK
        nvarchar TenLoai UK
        decimal GiaTheoDem "lớn hơn 0"
        int SoNguoiToiDa "1 đến 10"
        nvarchar MoTa "NULL"
    }
    Phong {
        int MaPhong PK
        varchar SoPhong UK
        int Tang "1 đến 50"
        int MaLoaiPhong FK
        varchar TrangThai "Trong, DangO, DonDep, BaoTri"
        nvarchar GhiChu "NULL"
    }
    KhachHang {
        int MaKH PK
        nvarchar HoTen
        varchar CCCD UK "CCCD hoặc hộ chiếu"
        varchar SDT
        varchar Email "NULL"
        date NgaySinh "NULL"
        nvarchar GioiTinh "Nam, Nữ, NULL"
        nvarchar QuocTich "mặc định Việt Nam"
    }
    DatPhong {
        int MaDatPhong PK
        int MaKH FK
        int MaNV FK
        datetime NgayDat
        date NgayNhanDuKien
        date NgayTraDuKien
        decimal TienCoc
        varchar TrangThai "DaDat, DaNhan, DaTra, DaHuy"
        nvarchar GhiChu "NULL"
    }
    ChiTietDatPhong {
        int MaCTDP PK
        int MaDatPhong FK
        int MaPhong FK
        decimal DonGia "giá lúc đặt"
        datetime NgayNhanThucTe "NULL"
        datetime NgayTraThucTe "NULL"
    }
    DichVu {
        int MaDV PK
        nvarchar TenDV UK
        nvarchar DonViTinh
        decimal DonGia
        bit TrangThai "1 = đang kinh doanh"
    }
    SuDungDichVu {
        int MaSDDV PK
        int MaCTDP FK
        int MaDV FK
        int SoLuong "lớn hơn 0"
        decimal DonGia "giá lúc gọi"
        datetime NgaySuDung
    }
    HoaDon {
        int MaHD PK
        int MaDatPhong FK "UNIQUE"
        int MaNV FK
        datetime NgayLap
        decimal TienPhong
        decimal TienDichVu
        decimal GiamGia
        decimal TongTien
        nvarchar PhuongThucTT "Tiền mặt, Chuyển khoản, Thẻ"
    }
```

## 3. Chi tiết từng bảng

### 3.1 `NhanVien` – entity `ItemNhanVien`
| Cột | Kiểu SQL | Ràng buộc | Ghi chú |
|---|---|---|---|
| `MaNV` | INT IDENTITY | `PK_NhanVien` | |
| `HoTen` | NVARCHAR(100) | NOT NULL | |
| `TenDangNhap` | VARCHAR(50) | NOT NULL, `UQ_NhanVien_TenDangNhap` | Service ép chữ thường, regex `^[a-z0-9_.]{3,50}$` |
| `MatKhauHash` | VARCHAR(100) | NOT NULL | Dạng `PBKDF2$100000$<salt base64>$<hash base64>` (83 ký tự: tiền tố 14 + salt 24 + `$` + hash 44) |
| `VaiTro` | VARCHAR(20) | `CK_NhanVien_VaiTro IN ('Admin','LeTan','KeToan')` | Khớp `Utils/HangSo.VaiTroNV` |
| `SDT` | VARCHAR(15) | NULL | |
| `TrangThai` | BIT | `DF_NhanVien_TrangThai DEFAULT 1` | 0 = khóa |

### 3.2 `LoaiPhong` – `ItemLoaiPhong`
| Cột | Kiểu | Ràng buộc |
|---|---|---|
| `MaLoaiPhong` | INT IDENTITY | `PK_LoaiPhong` |
| `TenLoai` | NVARCHAR(50) | `UQ_LoaiPhong_TenLoai` |
| `GiaTheoDem` | DECIMAL(18,0) | `CK_LoaiPhong_Gia > 0` |
| `SoNguoiToiDa` | INT | `CK_LoaiPhong_SoNguoi BETWEEN 1 AND 10` |
| `MoTa` | NVARCHAR(255) | NULL |

### 3.3 `Phong` – `ItemPhong`
| Cột | Kiểu | Ràng buộc |
|---|---|---|
| `MaPhong` | INT IDENTITY | `PK_Phong` |
| `SoPhong` | VARCHAR(10) | `UQ_Phong_SoPhong` |
| `Tang` | INT | `CK_Phong_Tang BETWEEN 1 AND 50` |
| `MaLoaiPhong` | INT | `FK_Phong_LoaiPhong` → `LoaiPhong` |
| `TrangThai` | VARCHAR(20) | `DF_Phong_TrangThai DEFAULT 'Trong'`, `CK_Phong_TrangThai IN ('Trong','DangO','DonDep','BaoTri')` |
| `GhiChu` | NVARCHAR(255) | NULL |

### 3.4 `KhachHang` – `ItemKhachHang`
| Cột | Kiểu | Ràng buộc |
|---|---|---|
| `MaKH` | INT IDENTITY | `PK_KhachHang` |
| `HoTen` | NVARCHAR(100) | NOT NULL |
| `CCCD` | VARCHAR(12) | `UQ_KhachHang_CCCD` – CCCD (VN) hoặc số hộ chiếu |
| `SDT` | VARCHAR(15) | NOT NULL |
| `Email` | VARCHAR(100) | NULL |
| `NgaySinh` | DATE | NULL |
| `GioiTinh` | NVARCHAR(5) | `CK_KhachHang_GioiTinh IN (N'Nam', N'Nữ')`, NULL |
| `QuocTich` | NVARCHAR(50) | `DF_KhachHang_QuocTich DEFAULT N'Việt Nam'` |

### 3.5 `DatPhong` – `ItemDatPhong` (phiếu đặt – nghiệp vụ chính)
| Cột | Kiểu | Ràng buộc |
|---|---|---|
| `MaDatPhong` | INT IDENTITY | `PK_DatPhong` |
| `MaKH` | INT | `FK_DatPhong_KhachHang` |
| `MaNV` | INT | `FK_DatPhong_NhanVien` (người lập phiếu) |
| `NgayDat` | DATETIME | `DF_DatPhong_NgayDat DEFAULT GETDATE()` |
| `NgayNhanDuKien`, `NgayTraDuKien` | DATE | `CK_DatPhong_Ngay CHECK (NgayTraDuKien > NgayNhanDuKien)` |
| `TienCoc` | DECIMAL(18,0) | `DF_DatPhong_TienCoc DEFAULT 0`, `CK_DatPhong_TienCoc >= 0` |
| `TrangThai` | VARCHAR(20) | `DF ... 'DaDat'`, `CK_DatPhong_TrangThai IN ('DaDat','DaNhan','DaTra','DaHuy')` |
| `GhiChu` | NVARCHAR(255) | NULL – lý do hủy được nối vào đây |

### 3.6 `ChiTietDatPhong` – `ItemChiTietDatPhong`
| Cột | Kiểu | Ràng buộc |
|---|---|---|
| `MaCTDP` | INT IDENTITY | `PK_ChiTietDatPhong` |
| `MaDatPhong` | INT | `FK_CTDP_DatPhong` |
| `MaPhong` | INT | `FK_CTDP_Phong` |
| `DonGia` | DECIMAL(18,0) | `CK_CTDP_DonGia > 0` – giá tại thời điểm đặt |
| `NgayNhanThucTe`, `NgayTraThucTe` | DATETIME | NULL – ghi khi nhận/trả |
| | | `UQ_CTDP_DatPhong_Phong UNIQUE (MaDatPhong, MaPhong)` |

### 3.7 `DichVu` – `ItemDichVu`
| Cột | Kiểu | Ràng buộc |
|---|---|---|
| `MaDV` | INT IDENTITY | `PK_DichVu` |
| `TenDV` | NVARCHAR(100) | `UQ_DichVu_TenDV` |
| `DonViTinh` | NVARCHAR(20) | NOT NULL |
| `DonGia` | DECIMAL(18,0) | `CK_DichVu_DonGia >= 0` |
| `TrangThai` | BIT | `DF_DichVu_TrangThai DEFAULT 1` |

### 3.8 `SuDungDichVu` – `ItemSuDungDichVu`
| Cột | Kiểu | Ràng buộc |
|---|---|---|
| `MaSDDV` | INT IDENTITY | `PK_SuDungDichVu` |
| `MaCTDP` | INT | `FK_SDDV_CTDP` → `ChiTietDatPhong` |
| `MaDV` | INT | `FK_SDDV_DichVu` |
| `SoLuong` | INT | `CK_SDDV_SoLuong > 0` |
| `DonGia` | DECIMAL(18,0) | NOT NULL – giá tại thời điểm gọi |
| `NgaySuDung` | DATETIME | `DF_SDDV_NgaySuDung DEFAULT GETDATE()` |

### 3.9 `HoaDon` – `ItemHoaDon`
| Cột | Kiểu | Ràng buộc |
|---|---|---|
| `MaHD` | INT IDENTITY | `PK_HoaDon` |
| `MaDatPhong` | INT | `FK_HoaDon_DatPhong`, `UQ_HoaDon_DatPhong` (quan hệ 1–0..1) |
| `MaNV` | INT | `FK_HoaDon_NhanVien` (thu ngân) |
| `NgayLap` | DATETIME | `DF_HoaDon_NgayLap DEFAULT GETDATE()` |
| `TienPhong`, `TienDichVu`, `TongTien` | DECIMAL(18,0) | NOT NULL |
| `GiamGia` | DECIMAL(18,0) | `DEFAULT 0`, `CK_HoaDon_GiamGia >= 0` |
| `PhuongThucTT` | NVARCHAR(30) | `CK_HoaDon_PhuongThuc IN (N'Tiền mặt', N'Chuyển khoản', N'Thẻ')` |

## 4. Các quyết định thiết kế quan trọng

| Quyết định | Lý do | Nơi dùng trong code |
|---|---|---|
| Tách `DatPhong` (phiếu) và `ChiTietDatPhong` (từng phòng) | 1 khách đặt nhiều phòng trong 1 phiếu; mỗi phòng có giá và ngày thực tế riêng | `DatPhongService.TaoDatPhong`, `NhanPhong`; `ThanhToanService.TinhHoaDon` |
| Lưu `DonGia` ở `ChiTietDatPhong` và `SuDungDichVu` | Đổi bảng giá không làm sai phiếu/hóa đơn cũ (snapshot giá) | `TaoDatPhong` (`DonGia = g.GiaTheoDem`), `DichVuService.ThemSuDung` (`DonGia = dv.DonGia`) |
| `SuDungDichVu` gắn `MaCTDP` (không gắn `MaDatPhong`) | Biết phòng nào gọi dịch vụ | `DichVuService.LayPhongDangO`, `LayDichVuDaDung` |
| `HoaDon.MaDatPhong` UNIQUE | Mỗi phiếu thanh toán đúng 1 lần – chốt chặn chống thanh toán trùng | `ThanhToanService.ThanhToan` |
| Lưu cả `TienPhong`, `TienDichVu`, `GiamGia`, `TongTien` trong `HoaDon` | Thống kê nhanh không phải tính lại; hóa đơn bất biến | `ThongKeDoanhThuService.DoanhThuTheoThang` |
| Ngày dự kiến kiểu `DATE`, ngày thực tế kiểu `DATETIME` | Đặt theo ngày; nhận/trả ghi cả giờ để in hóa đơn | `TinhTien.SoDem` dùng `.Date` |
| Trạng thái là `VARCHAR` + `CHECK` (không bảng tra cứu) | Đơn giản, số giá trị cố định; C# dùng hằng `TTPhong`, `TTDatPhong`, `VaiTroNV` | `Utils/HangSo.cs`, `Utils/HienThi.cs` |
| Không `ON DELETE CASCADE` | Không cho xóa dây chuyền dữ liệu lịch sử; service chặn xóa khi có liên kết | Các hàm `Xoa` trong service |
| Không tạo index phụ | Chỉ có index ngầm của PK và UNIQUE; đủ cho quy mô BTL | – (hướng cải tiến: index `ChiTietDatPhong(MaPhong)`, `DatPhong(TrangThai, NgayNhanDuKien)`) |

## 5. Ánh xạ EF Core (Models)

Ví dụ `Models/ItemDatPhong.cs`:
```csharp
[Table("DatPhong")] //Tên trùng với tên table trong csdl (giống mẫu ItemPhongBan của thầy)
public class ItemDatPhong
{
    [Key]
    public int MaDatPhong { get; set; }
    public int MaKH { get; set; }                       // FK -> KhachHang
    public int MaNV { get; set; }                       // FK -> NhanVien (người tạo phiếu)
    public DateTime NgayDat { get; set; }
    public DateTime NgayNhanDuKien { get; set; }
    public DateTime NgayTraDuKien { get; set; }
    [Column(TypeName = "decimal(18,0)")]
    public decimal TienCoc { get; set; }
    public string TrangThai { get; set; } = TTDatPhong.DaDat;    // DaDat | DaNhan | DaTra | DaHuy
    public string? GhiChu { get; set; }
}
```
- `[Table]` chỉ định tên bảng; `[Key]` chỉ định khóa chính (EF hiểu là IDENTITY vì kiểu `int`).
- Cột FK chỉ là thuộc tính `int` – **không có navigation property**, nên mọi quan hệ được nối bằng `join` trong LINQ.
- Kiểu nullable C# (`string?`, `DateTime?`) tương ứng cột `NULL`.
- `MyDbContext` không override `OnModelCreating` – không có cấu hình Fluent API.

## 6. Truy vấn tiêu biểu theo bảng

| Bảng | Đọc nhiều nhất ở | Ghi ở |
|---|---|---|
| `Phong` | `PhongService.LayDanhSach`, `TimPhongTrong`, `LaySoDoPhong` | `PhongService.Them/Sua/Xoa/CapNhatTrangThai`, `DatPhongService.NhanPhong`, `ThanhToanService.ThanhToan` |
| `DatPhong` | `DatPhongService.LayDanhSach`, `TimPhongTrong` (subquery) | `TaoDatPhong`, `NhanPhong`, `HuyDatPhong`, `ThanhToan` |
| `ChiTietDatPhong` | `TimPhongTrong`, `TinhHoaDon`, `ThongKeTheoLoaiPhong` | `TaoDatPhong`, `NhanPhong`, `ThanhToan` |
| `SuDungDichVu` | `LayDichVuDaDung`, `TinhHoaDon`, `TopDichVu` | `ThemSuDung`, `XoaSuDung` |
| `HoaDon` | `DoanhThuTheoThang`, `TopKhachHang`, `LichSuKhach` | `ThanhToan` |

## 7. Dữ liệu mẫu (cuối script)

| Bảng | Nội dung |
|---|---|
| `NhanVien` | 5 tài khoản, mật khẩu `123456` đã băm PBKDF2 sẵn (SQL Server không có hàm PBKDF2); `letan3` bị khóa |
| `LoaiPhong` | 5 loại: Standard Đơn 450.000 → Suite 2.200.000 |
| `Phong` | 5 tầng × 6 phòng (101–506), tầng = loại; `305` Bảo trì; `106`, `302` Đang dọn |
| `KhachHang` | 25 khách: 20 Việt Nam + 5 nước ngoài (hộ chiếu, SĐT quốc tế) |
| `DichVu` | 9 dịch vụ; Karaoke ngừng kinh doanh |
| Lịch sử | Cursor duyệt từng phòng, sinh ngẫu nhiên lượt thuê 12 tháng gần nhất (≈ 8 % hủy), dịch vụ, hóa đơn |
| Hiện tại | 6 phiếu `DaNhan` (khách đang ở) + 6 phiếu `DaDat` sắp tới; phiếu phòng 206 có thêm phòng 205 (ví dụ 1 phiếu nhiều phòng) |

Vì dữ liệu lịch sử sinh bằng `NEWID()`, **mỗi lần chạy script số liệu thống kê sẽ khác nhau** – cần lưu ý khi chuẩn bị số liệu demo.
