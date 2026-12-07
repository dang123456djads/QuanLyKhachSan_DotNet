/* =====================================================================
   CSDL: QUẢN LÝ KHÁCH SẠN  -  Bài tập lớn Lập trình .NET
   Chạy toàn bộ file này trong SSMS (F5). Script sẽ XÓA và TẠO LẠI CSDL.
   Tài khoản mẫu (mật khẩu đều là 123456): admin, letan1, letan2, ketoan
   ---------------------------------------------------------------------
   Phân công bảng:
     Đăng   : NhanVien, DichVu, SuDungDichVu, HoaDon
     Nguyên : LoaiPhong, Phong
     Khánh  : KhachHang, DatPhong, ChiTietDatPhong
   ===================================================================== */
USE master;
GO
IF DB_ID('QuanLyKhachSan') IS NOT NULL
BEGIN
    ALTER DATABASE QuanLyKhachSan SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QuanLyKhachSan;
END
GO
CREATE DATABASE QuanLyKhachSan;
GO
USE QuanLyKhachSan;
GO

/* ============================ TẠO BẢNG ============================ */

-- [Đăng] Nhân viên / tài khoản đăng nhập
CREATE TABLE NhanVien (
    MaNV        INT IDENTITY(1,1) CONSTRAINT PK_NhanVien PRIMARY KEY,
    HoTen       NVARCHAR(100) NOT NULL,
    TenDangNhap VARCHAR(50)   NOT NULL CONSTRAINT UQ_NhanVien_TenDangNhap UNIQUE,
    MatKhauHash VARCHAR(100)  NOT NULL,              -- PBKDF2$vòng lặp$salt$hash (xem Utils/MaHoa.cs)
    VaiTro      VARCHAR(20)   NOT NULL CONSTRAINT CK_NhanVien_VaiTro CHECK (VaiTro IN ('Admin', 'LeTan', 'KeToan')),
    SDT         VARCHAR(15)   NULL,
    TrangThai   BIT           NOT NULL CONSTRAINT DF_NhanVien_TrangThai DEFAULT 1   -- 1: đang làm, 0: đã khóa
);

-- [Nguyên] Loại phòng
CREATE TABLE LoaiPhong (
    MaLoaiPhong  INT IDENTITY(1,1) CONSTRAINT PK_LoaiPhong PRIMARY KEY,
    TenLoai      NVARCHAR(50)  NOT NULL CONSTRAINT UQ_LoaiPhong_TenLoai UNIQUE,
    GiaTheoDem   DECIMAL(18,0) NOT NULL CONSTRAINT CK_LoaiPhong_Gia CHECK (GiaTheoDem > 0),
    SoNguoiToiDa INT           NOT NULL CONSTRAINT CK_LoaiPhong_SoNguoi CHECK (SoNguoiToiDa BETWEEN 1 AND 10),
    MoTa         NVARCHAR(255) NULL
);

-- [Nguyên] Phòng (dữ liệu chính)
CREATE TABLE Phong (
    MaPhong     INT IDENTITY(1,1) CONSTRAINT PK_Phong PRIMARY KEY,
    SoPhong     VARCHAR(10)   NOT NULL CONSTRAINT UQ_Phong_SoPhong UNIQUE,
    Tang        INT           NOT NULL CONSTRAINT CK_Phong_Tang CHECK (Tang BETWEEN 1 AND 50),
    MaLoaiPhong INT           NOT NULL CONSTRAINT FK_Phong_LoaiPhong REFERENCES LoaiPhong(MaLoaiPhong),
    TrangThai   VARCHAR(20)   NOT NULL CONSTRAINT DF_Phong_TrangThai DEFAULT 'Trong'
                CONSTRAINT CK_Phong_TrangThai CHECK (TrangThai IN ('Trong', 'DangO', 'DonDep', 'BaoTri')),
    GhiChu      NVARCHAR(255) NULL
);

-- [Khánh] Khách hàng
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

-- [Khánh] Phiếu đặt phòng (nghiệp vụ chính)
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

-- [Khánh] Chi tiết đặt phòng: 1 phiếu có thể đặt nhiều phòng
CREATE TABLE ChiTietDatPhong (
    MaCTDP         INT IDENTITY(1,1) CONSTRAINT PK_ChiTietDatPhong PRIMARY KEY,
    MaDatPhong     INT           NOT NULL CONSTRAINT FK_CTDP_DatPhong REFERENCES DatPhong(MaDatPhong),
    MaPhong        INT           NOT NULL CONSTRAINT FK_CTDP_Phong    REFERENCES Phong(MaPhong),
    DonGia         DECIMAL(18,0) NOT NULL CONSTRAINT CK_CTDP_DonGia CHECK (DonGia > 0),   -- giá tại thời điểm đặt
    NgayNhanThucTe DATETIME      NULL,
    NgayTraThucTe  DATETIME      NULL,
    CONSTRAINT UQ_CTDP_DatPhong_Phong UNIQUE (MaDatPhong, MaPhong)
);

-- [Đăng] Dịch vụ
CREATE TABLE DichVu (
    MaDV      INT IDENTITY(1,1) CONSTRAINT PK_DichVu PRIMARY KEY,
    TenDV     NVARCHAR(100) NOT NULL CONSTRAINT UQ_DichVu_TenDV UNIQUE,
    DonViTinh NVARCHAR(20)  NOT NULL,
    DonGia    DECIMAL(18,0) NOT NULL CONSTRAINT CK_DichVu_DonGia CHECK (DonGia >= 0),
    TrangThai BIT           NOT NULL CONSTRAINT DF_DichVu_TrangThai DEFAULT 1   -- 1: đang kinh doanh
);

-- [Đăng] Khách sử dụng dịch vụ trong thời gian ở
CREATE TABLE SuDungDichVu (
    MaSDDV     INT IDENTITY(1,1) CONSTRAINT PK_SuDungDichVu PRIMARY KEY,
    MaCTDP     INT           NOT NULL CONSTRAINT FK_SDDV_CTDP   REFERENCES ChiTietDatPhong(MaCTDP),
    MaDV       INT           NOT NULL CONSTRAINT FK_SDDV_DichVu REFERENCES DichVu(MaDV),
    SoLuong    INT           NOT NULL CONSTRAINT CK_SDDV_SoLuong CHECK (SoLuong > 0),
    DonGia     DECIMAL(18,0) NOT NULL,                                        -- giá tại thời điểm dùng
    NgaySuDung DATETIME      NOT NULL CONSTRAINT DF_SDDV_NgaySuDung DEFAULT GETDATE()
);

-- [Đăng] Hóa đơn: mỗi phiếu đặt phòng có tối đa 1 hóa đơn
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

/* ============================ DỮ LIỆU MẪU ============================ */
SET NOCOUNT ON;

-- Mật khẩu của cả 5 tài khoản đều là 123456, băm bằng PBKDF2-SHA256 (khớp hàm MaHoa.BamMatKhau trong C#).
-- Mỗi tài khoản có salt ngẫu nhiên riêng nên chuỗi băm khác nhau dù cùng mật khẩu.
-- SQL Server không có sẵn hàm PBKDF2 nên các chuỗi dưới đây được tính trước bằng C#.
INSERT NhanVien (HoTen, TenDangNhap, MatKhauHash, VaiTro, SDT) VALUES
(N'Đặng Hải Đăng',    'admin',  'PBKDF2$100000$DhiZOmkZqHYtddx6U8dVYg==$sB2lmgWSlKgei2lMbv0dzoo5aWvNxhM39rmmJhF6ZeU=', 'Admin',  '0912345678'),
(N'Trần Thị Nguyên',  'letan1', 'PBKDF2$100000$aSijbDNmqgkE+NqJJCQ60g==$HwsIzaFWGgeawXwi/otMUhreOlppueYo/Bx6di3M+CU=', 'LeTan',  '0987654321'),
(N'Lê Minh Khánh',    'letan2', 'PBKDF2$100000$gvtiYyVM+TpjVMUgXWOKPw==$nij5u27ZWYvUQ6koes6goUNWwXK3kc8G26n8gy9lVTY=', 'LeTan',  '0934567890'),
(N'Phạm Thu Hà',      'ketoan', 'PBKDF2$100000$0fWD0mhJ0TYGrI2SFO6Nxw==$Uz1CMG2XIlpwEbxjTWtXo9vHf2d/zpzETSfjfnrZJEY=', 'KeToan', '0905123456'),
(N'Vũ Văn Nam',       'letan3', 'PBKDF2$100000$M+NSGbwhuE51zj/jWwLL2Q==$P85wBk9cAcu7/S/YQPtdp/NcjVhVdplw0HEri5rkGr4=', 'LeTan',  '0977111222');
UPDATE NhanVien SET TrangThai = 0 WHERE TenDangNhap = 'letan3';   -- tài khoản đã nghỉ việc

INSERT LoaiPhong (TenLoai, GiaTheoDem, SoNguoiToiDa, MoTa) VALUES
(N'Standard Đơn', 450000,  1, N'1 giường đơn, 18m2'),
(N'Standard Đôi', 600000,  2, N'1 giường đôi, 22m2'),
(N'Deluxe',       900000,  2, N'Giường King, ban công, 30m2'),
(N'Family',       1300000, 4, N'2 giường đôi, 40m2'),
(N'Suite',        2200000, 4, N'Phòng khách riêng, view thành phố, 60m2');

-- 5 tầng x 6 phòng: tầng 1 = Standard Đơn, ..., tầng 5 = Suite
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

INSERT KhachHang (HoTen, CCCD, SDT, Email, NgaySinh, GioiTinh, QuocTich) VALUES
(N'Nguyễn Văn An',      '001095001234', '0912000001', 'an.nguyen@gmail.com',    '1995-03-12', N'Nam', N'Việt Nam'),
(N'Trần Thị Bình',      '001196002345', '0912000002', 'binh.tran@gmail.com',    '1996-07-21', N'Nữ',  N'Việt Nam'),
(N'Lê Hoàng Cường',     '031090003456', '0912000003', NULL,                     '1990-11-02', N'Nam', N'Việt Nam'),
(N'Phạm Thị Dung',      '036188004567', '0912000004', 'dung.pham@yahoo.com',    '1988-01-30', N'Nữ',  N'Việt Nam'),
(N'Hoàng Văn Em',       '001099005678', '0912000005', NULL,                     '1999-05-15', N'Nam', N'Việt Nam'),
(N'Vũ Thị Phương',      '001197006789', '0912000006', 'phuong.vu@gmail.com',    '1997-09-09', N'Nữ',  N'Việt Nam'),
(N'Đỗ Minh Giang',      '024085007890', '0912000007', NULL,                     '1985-12-24', N'Nam', N'Việt Nam'),
(N'Bùi Thị Hạnh',       '001192008901', '0912000008', 'hanh.bui@gmail.com',     '1992-04-18', N'Nữ',  N'Việt Nam'),
(N'Ngô Quang Huy',      '001093009012', '0912000009', NULL,                     '1993-06-06', N'Nam', N'Việt Nam'),
(N'Đặng Thị Lan',       '001198010123', '0912000010', 'lan.dang@gmail.com',     '1998-08-08', N'Nữ',  N'Việt Nam'),
(N'Phan Văn Long',      '038087011234', '0912000011', NULL,                     '1987-02-14', N'Nam', N'Việt Nam'),
(N'Mai Thị Mai',        '001191012345', '0912000012', 'mai.mai@gmail.com',      '1991-10-10', N'Nữ',  N'Việt Nam'),
(N'Trịnh Văn Nam',      '001094013456', '0912000013', NULL,                     '1994-03-03', N'Nam', N'Việt Nam'),
(N'Lý Thị Oanh',        '001189014567', '0912000014', 'oanh.ly@gmail.com',      '1989-12-01', N'Nữ',  N'Việt Nam'),
(N'Cao Văn Phúc',       '001096015678', '0912000015', NULL,                     '1996-11-11', N'Nam', N'Việt Nam'),
(N'Dương Thị Quỳnh',    '001100016789', '0912000016', 'quynh.duong@gmail.com',  '2000-01-01', N'Nữ',  N'Việt Nam'),
(N'Hồ Văn Sơn',         '040086017890', '0912000017', NULL,                     '1986-07-07', N'Nam', N'Việt Nam'),
(N'Tạ Thị Thảo',        '001195018901', '0912000018', 'thao.ta@gmail.com',      '1995-05-25', N'Nữ',  N'Việt Nam'),
(N'Kiều Văn Tuấn',      '001092019012', '0912000019', NULL,                     '1992-09-19', N'Nam', N'Việt Nam'),
(N'Lương Thị Uyên',     '001101020123', '0912000020', 'uyen.luong@gmail.com',   '2001-02-28', N'Nữ',  N'Việt Nam'),
(N'John Smith',         'C1234567',     '+14155550101', 'john.smith@mail.com',  '1980-06-15', N'Nam', N'Mỹ'),
(N'Emily Johnson',      'C7654321',     '+14155550102', 'emily.j@mail.com',     '1990-04-04', N'Nữ',  N'Mỹ'),
(N'Kim Min Jun',        'M98765432',    '+821012345678', 'minjun.kim@mail.com', '1993-08-20', N'Nam', N'Hàn Quốc'),
(N'Tanaka Yuki',        'TK1122334',    '+819012345678', NULL,                  '1988-03-17', N'Nữ',  N'Nhật Bản'),
(N'Wang Li',            'E55667788',    '+8613812345678', NULL,                 '1985-10-30', N'Nam', N'Trung Quốc');

INSERT DichVu (TenDV, DonViTinh, DonGia) VALUES
(N'Nước suối',          N'Chai',  15000),
(N'Bia Hà Nội',         N'Lon',   35000),
(N'Ăn sáng buffet',     N'Suất',  150000),
(N'Giặt ủi',            N'Kg',    50000),
(N'Thuê xe máy',        N'Ngày',  150000),
(N'Spa - Massage',      N'Lượt',  400000),
(N'Đưa đón sân bay',    N'Lượt',  300000),
(N'Snack minibar',      N'Gói',   30000);
INSERT DichVu (TenDV, DonViTinh, DonGia, TrangThai) VALUES (N'Karaoke', N'Giờ', 200000, 0);   -- đã ngừng kinh doanh

/* ---- Lịch sử 12 tháng: sinh ngẫu nhiên các lượt thuê đã trả phòng (có hóa đơn) ---- */
DECLARE @homNay DATE = CAST(GETDATE() AS DATE);
DECLARE @maPhong INT, @gia DECIMAL(18,0), @ngay DATE, @soDem INT, @maKH INT, @maNV INT,
        @huy BIT, @coc DECIMAL(18,0), @maDP INT, @maCT INT, @k INT,
        @tienPhong DECIMAL(18,0), @tienDV DECIMAL(18,0), @giam DECIMAL(18,0), @pt NVARCHAR(30), @r INT;

DECLARE curPhong CURSOR LOCAL FAST_FORWARD FOR
    SELECT p.MaPhong, l.GiaTheoDem
    FROM Phong p JOIN LoaiPhong l ON p.MaLoaiPhong = l.MaLoaiPhong
    WHERE p.TrangThai <> 'BaoTri';
OPEN curPhong;
FETCH NEXT FROM curPhong INTO @maPhong, @gia;
WHILE @@FETCH_STATUS = 0
BEGIN
    SET @ngay = DATEADD(DAY, -365 + ABS(CHECKSUM(NEWID())) % 10, @homNay);
    WHILE 1 = 1
    BEGIN
        SET @soDem = 1 + ABS(CHECKSUM(NEWID())) % 4;
        IF DATEADD(DAY, @soDem, @ngay) >= DATEADD(DAY, -3, @homNay) BREAK;

        SET @maKH = (SELECT TOP 1 MaKH FROM KhachHang ORDER BY NEWID());
        SET @maNV = (SELECT TOP 1 MaNV FROM NhanVien WHERE VaiTro = 'LeTan' ORDER BY NEWID());
        SET @huy  = CASE WHEN ABS(CHECKSUM(NEWID())) % 100 < 8 THEN 1 ELSE 0 END;
        SET @coc  = CASE WHEN ABS(CHECKSUM(NEWID())) % 2 = 0 THEN 0 ELSE @gia END;

        INSERT DatPhong (MaKH, MaNV, NgayDat, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai)
        VALUES (@maKH, @maNV, DATEADD(DAY, -(1 + ABS(CHECKSUM(NEWID())) % 14), CAST(@ngay AS DATETIME)),
                @ngay, DATEADD(DAY, @soDem, @ngay), @coc, CASE WHEN @huy = 1 THEN 'DaHuy' ELSE 'DaTra' END);
        SET @maDP = SCOPE_IDENTITY();

        INSERT ChiTietDatPhong (MaDatPhong, MaPhong, DonGia, NgayNhanThucTe, NgayTraThucTe)
        VALUES (@maDP, @maPhong, @gia,
                CASE WHEN @huy = 1 THEN NULL ELSE DATEADD(HOUR, 14, CAST(@ngay AS DATETIME)) END,
                CASE WHEN @huy = 1 THEN NULL ELSE DATEADD(HOUR, 11, CAST(DATEADD(DAY, @soDem, @ngay) AS DATETIME)) END);
        SET @maCT = SCOPE_IDENTITY();

        IF @huy = 0
        BEGIN
            SET @k = ABS(CHECKSUM(NEWID())) % 4;      -- 0..3 lần gọi dịch vụ
            WHILE @k > 0
            BEGIN
                INSERT SuDungDichVu (MaCTDP, MaDV, SoLuong, DonGia, NgaySuDung)
                SELECT TOP 1 @maCT, MaDV, 1 + ABS(CHECKSUM(NEWID())) % 3, DonGia,
                       DATEADD(HOUR, 19, CAST(@ngay AS DATETIME))
                FROM DichVu WHERE TrangThai = 1 ORDER BY NEWID();
                SET @k -= 1;
            END

            SET @tienPhong = @soDem * @gia;
            SET @tienDV = ISNULL((SELECT SUM(SoLuong * DonGia) FROM SuDungDichVu WHERE MaCTDP = @maCT), 0);
            SET @giam = CASE WHEN ABS(CHECKSUM(NEWID())) % 10 = 0 THEN ROUND(@tienPhong * 0.1, -3) ELSE 0 END;
            SET @r = ABS(CHECKSUM(NEWID())) % 3;
            SET @pt = CASE @r WHEN 0 THEN N'Tiền mặt' WHEN 1 THEN N'Chuyển khoản' ELSE N'Thẻ' END;

            INSERT HoaDon (MaDatPhong, MaNV, NgayLap, TienPhong, TienDichVu, GiamGia, TongTien, PhuongThucTT)
            VALUES (@maDP, @maNV, DATEADD(HOUR, 11, CAST(DATEADD(DAY, @soDem, @ngay) AS DATETIME)),
                    @tienPhong, @tienDV, @giam, @tienPhong + @tienDV - @giam, @pt);
        END

        SET @ngay = DATEADD(DAY, @soDem + 2 + ABS(CHECKSUM(NEWID())) % 14, @ngay);
    END
    FETCH NEXT FROM curPhong INTO @maPhong, @gia;
END
CLOSE curPhong;
DEALLOCATE curPhong;

/* ---- Tình trạng hiện tại: khách đang ở (DaNhan) và phiếu đặt sắp tới (DaDat) ---- */
DECLARE @HienTai TABLE (Id INT IDENTITY, SoPhong VARCHAR(10), MaKH INT, LechNhan INT, SoDem INT, TrangThai VARCHAR(20));
INSERT @HienTai (SoPhong, MaKH, LechNhan, SoDem, TrangThai) VALUES
('102',  1, -2, 4, 'DaNhan'), ('203',  3, -1, 3, 'DaNhan'), ('204', 21, -1, 2, 'DaNhan'),
('301',  7,  0, 2, 'DaNhan'), ('402',  9, -2, 5, 'DaNhan'), ('501', 23, -1, 3, 'DaNhan'),
('105',  2,  0, 2, 'DaDat'),  ('206',  4,  1, 3, 'DaDat'),  ('303',  6,  2, 2, 'DaDat'),
('404',  8,  3, 4, 'DaDat'),  ('502', 10,  5, 2, 'DaDat'),  ('101', 12,  7, 3, 'DaDat');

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
        UPDATE Phong SET TrangThai = 'DangO' WHERE MaPhong = @maPhong;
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

UPDATE Phong SET TrangThai = 'DonDep' WHERE SoPhong IN ('106', '302');
GO

-- Kiểm tra nhanh số lượng dữ liệu
SELECT 'NhanVien' AS Bang, COUNT(*) AS SoDong FROM NhanVien
UNION ALL SELECT 'LoaiPhong', COUNT(*) FROM LoaiPhong
UNION ALL SELECT 'Phong', COUNT(*) FROM Phong
UNION ALL SELECT 'KhachHang', COUNT(*) FROM KhachHang
UNION ALL SELECT 'DatPhong', COUNT(*) FROM DatPhong
UNION ALL SELECT 'ChiTietDatPhong', COUNT(*) FROM ChiTietDatPhong
UNION ALL SELECT 'DichVu', COUNT(*) FROM DichVu
UNION ALL SELECT 'SuDungDichVu', COUNT(*) FROM SuDungDichVu
UNION ALL SELECT 'HoaDon', COUNT(*) FROM HoaDon;
GO
