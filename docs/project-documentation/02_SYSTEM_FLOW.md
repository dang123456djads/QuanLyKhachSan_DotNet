# 02 – Luồng hệ thống (System Flow)

> File quan trọng nhất của bộ tài liệu. Mô tả **chính xác** chương trình chạy thế nào từ lúc bấm F5 đến khi đóng, một thao tác của người dùng đi qua những lớp nào, dữ liệu và lỗi di chuyển ra sao. Mọi bước đều dẫn tới file + phương thức có thật.

---

## 1. Bức tranh toàn cảnh

```mermaid
flowchart TD
    A(["Bấm F5 / chạy QuanLyKhachSan.exe"]) --> B["Program.Main()"]
    B --> C["ApplicationConfiguration.Initialize()"]
    C --> D["Đăng ký bắt lỗi toàn cục<br/>ThreadException + UnhandledException"]
    D --> E{"while (true)"}
    E --> F["new FormLogin().ShowDialog()"]
    F -->|"Cancel / đóng"| Z(["Thoát chương trình"])
    F -->|"DialogResult.OK<br/>Session.NhanVien đã có"| G["new FormMain().ShowDialog()"]
    G --> H["FormMain_Load: PhanQuyen + mở UcSoDoPhong"]
    H --> I["Người dùng thao tác menu<br/>MoManHinh(new FormX())"]
    I --> J{"Đóng FormMain bằng cách nào?"}
    J -->|"Đăng xuất / sau Phục hồi"| K["DangXuat = true"]
    J -->|"Thoát / nút X"| L["DangXuat = false"]
    K --> M["Session.NhanVien = null"]
    L --> M
    M -->|"dangXuat == true"| E
    M -->|"dangXuat == false"| Z
```

## 2. Khởi động – `Program.Main()`

File: `QuanLyKhachSan/Program.cs`

```csharp
[STAThread]
static void Main()
{
    ApplicationConfiguration.Initialize();

    // Bắt mọi lỗi chưa được xử lý để chương trình không bị dừng đột ngột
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
```

Giải thích từng bước:

| Bước | Dòng code | Ý nghĩa |
|---|---|---|
| 1 | `[STAThread]` | WinForms bắt buộc chạy trên luồng Single-Threaded Apartment (dùng cho clipboard, hộp thoại file, COM). |
| 2 | `ApplicationConfiguration.Initialize()` | Code do template .NET sinh: bật visual styles, DPI, font mặc định. |
| 3 | `SetUnhandledExceptionMode(CatchException)` + `ThreadException` | Mọi exception **lọt ra khỏi** event handler trên UI thread được chuyển tới `ThongBao.XuLyLoi` thay vì làm sập chương trình. |
| 4 | `AppDomain.UnhandledException` | Lưới an toàn cuối cho lỗi ở luồng khác; chỉ hiện thông báo (lúc này tiến trình vẫn sẽ kết thúc). |
| 5 | Vòng `while (true)` | Không dùng `Application.Run(form)`; thay vào đó mở **hộp thoại modal** liên tiếp để hỗ trợ đăng xuất → đăng nhập lại mà không khởi động lại app. |
| 6 | `using (...)` | Mỗi form được `Dispose` ngay sau khi đóng, giải phóng control/handle. |
| 7 | `Session.NhanVien = null` | Xóa phiên đăng nhập mỗi khi rời `FormMain`. |

> **Không có** `Host`, `ServiceCollection`, `appsettings` binding kiểu ASP.NET – khởi động chỉ gồm các bước trên.

## 3. Cấu hình & kết nối CSDL

### 3.1 Đọc chuỗi kết nối – `Utils/CauHinh.cs`
- `CauHinh.ChuoiKetNoi` là thuộc tính static **lazy**: lần đầu được đọc mới gọi `DocChuoiKetNoi()`, kết quả lưu vào `_chuoiKetNoi` cho các lần sau.
- `DocChuoiKetNoi()` mở `Path.Combine(AppContext.BaseDirectory, "appsettings.json")`, parse bằng `JsonDocument`, lấy `ConnectionStrings.QuanLyKhachSan`.
- Thiếu file hoặc chuỗi rỗng → ném `NghiepVuException` (hiển thị dạng cảnh báo).
- File `appsettings.json` được copy ra thư mục chạy nhờ `<CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>` trong `.csproj`.

### 3.2 Tạo kết nối – `Models/MyDbContext.cs`
```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    optionsBuilder.UseSqlServer(CauHinh.ChuoiKetNoi);
}
```
- `OnConfiguring` chạy mỗi khi một `new MyDbContext()` được dùng lần đầu.
- **Thời điểm kết nối SQL đầu tiên** là khi người dùng bấm *Đăng nhập* (`NhanVienService.DangNhap` → `db.NhanVien.FirstOrDefault(...)`). Vì vậy nếu SQL Server chưa chạy, lỗi xuất hiện ở màn hình đăng nhập, được `ThongBao.XuLyLoi` báo "Không kết nối hoặc truy vấn được cơ sở dữ liệu...".
- Connection pooling do `Microsoft.Data.SqlClient` tự quản lý; code không tự mở/đóng connection (trừ `SaoLuuService.PhucHoi` – xem mục 9).

### 3.3 Vòng đời `DbContext`
Mọi phương thức service theo cùng một mẫu:
```csharp
using var db = new MyDbContext();   // tạo context
// ... LINQ / SaveChanges ...
                                    // hết phương thức -> Dispose -> trả connection về pool
```
- Context **ngắn hạn**, không chia sẻ giữa các form/lần gọi → không bị dữ liệu cũ trong change tracker, không lo đa luồng.
- Ngoại lệ có chủ đích: `PhongService.TimPhongTrong(MyDbContext db, ...)` là bản `internal static` **nhận context của người gọi** để chạy chung transaction với `DatPhongService.TaoDatPhong`.

## 4. Đăng nhập → tạo phiên

```mermaid
sequenceDiagram
    actor NV as Nhân viên
    participant FL as FormLogin
    participant S as NhanVienService
    participant DB as MyDbContext / SQL Server
    participant MH as MaHoa
    participant SS as Session

    NV->>FL: Nhập tài khoản, mật khẩu, bấm Đăng nhập (hoặc Enter)
    FL->>S: DangNhap(txtTenDangNhap.Text, txtMatKhau.Text)
    S->>S: Trim + KiemTra.BatBuoc
    S->>DB: NhanVien.FirstOrDefault(TenDangNhap == ...)
    DB-->>S: ItemNhanVien hoặc null
    S->>MH: KiemTraMatKhau(matKhau, nv.MatKhauHash)
    MH-->>S: true / false
    alt Sai tên hoặc sai mật khẩu
        S-->>FL: throw NghiepVuException("Sai tên đăng nhập hoặc mật khẩu.")
        FL->>FL: catch → ThongBao.XuLyLoi, chọn lại ô mật khẩu
    else Tài khoản bị khóa (TrangThai = false)
        S-->>FL: throw NghiepVuException("Tài khoản đã bị khóa...")
    else Hợp lệ
        S-->>FL: ItemNhanVien
        FL->>SS: Session.NhanVien = nv
        FL->>FL: DialogResult = OK, Close()
    end
```

- `FormLogin.Designer.cs` đặt `AcceptButton = btnDangNhap` nên nhấn Enter tương đương bấm nút.
- `Session` (`Utils/Session.cs`) là **static class** giữ nhân viên đang đăng nhập cho toàn ứng dụng; các form đọc `Session.MaNV`, `Session.LaAdmin`, `Session.CoQuyen(...)`.
- Service **không đọc** `Session`: form truyền `Session.MaNV` vào tham số (`TaoDatPhong(Session.MaNV, ...)`, `ThanhToan(Session.MaNV, ...)`, `NhanVienService.Sua(..., Session.MaNV)`).

## 5. Màn hình chính và điều hướng

### 5.1 `FormMain_Load` – `Forms/FormMain.cs`
```csharp
var nv = Session.NhanVien!;
lblNguoiDung.Text = $"Nhân viên: {nv.HoTen}  |  Vai trò: {HienThi.Ten(HienThi.VaiTro, nv.VaiTro)}";
Text = $"Quản lý khách sạn - {nv.HoTen}";
PhanQuyen();
tmrDongHo_Tick(this, EventArgs.Empty);
tmrDongHo.Start();
MoManHinh(new UcSoDoPhong(), "SƠ ĐỒ PHÒNG");
```
Sự kiện `Load += FormMain_Load` và `FormClosing += FormMain_FormClosing` được gắn trong `FormMain.Designer.cs` (`InitializeComponent`).

### 5.2 Phân quyền – `FormMain.PhanQuyen()`
Chỉ đặt `Visible` cho menu (`mnu*`) và nút toolbar (`tsb*`):

| Biến | Công thức | Menu/nút bị ảnh hưởng |
|---|---|---|
| `admin` | `Session.LaAdmin` | `mnuSaoLuu`, `mnuLoaiPhong`, `mnuPhong`, `mnuDichVu`, `mnuNhanVien` |
| `leTan` | `Session.CoQuyen(Admin, LeTan)` | `mnuKhachHang`, `mnuTimPhong`, `mnuDatPhong`, `mnuNhanPhong`, `mnuGoiDichVu`, `tsbDatPhong`, `tsbNhanPhong`, `tsbGoiDichVu`, `tsbKhachHang` |
| `keToan` | `Session.CoQuyen(Admin, KeToan)` | `mnuThongKe` |
| `leTan \|\| keToan` | | `mnuTraPhong`, `tsbTraPhong` |
| `admin \|\| leTan` | | `mnuDanhMuc` |

Phân quyền chi tiết hơn trong từng màn hình:
- `FormPhong_Load`: `btnThem/btnSua/btnXoa.Enabled = Session.LaAdmin`.
- `UcSoDoPhong.OPhong_Click`: chỉ Admin/Lễ tân được bật các mục đổi trạng thái trong menu chuột.

> **Giới hạn đã biết:** đây là phân quyền ở **tầng giao diện**. Các service không kiểm tra vai trò.

### 5.3 Điều hướng – `FormMain.MoManHinh(Control manHinh, string tieuDe)`
```csharp
_manHinhHienTai?.Dispose();
pnlNoiDung.Controls.Clear();

if (manHinh is Form f)
{
    f.TopLevel = false;
    f.FormBorderStyle = FormBorderStyle.None;
}
manHinh.Dock = DockStyle.Fill;
pnlNoiDung.Controls.Add(manHinh);
manHinh.Show();

lblTieuDe.Text = tieuDe;
_manHinhHienTai = manHinh;
```
- Đây là cơ chế "router" duy nhất của ứng dụng: **nhúng** một `Form` (đặt `TopLevel = false`) hoặc `UserControl` vào panel `pnlNoiDung`.
- Màn hình cũ bị `Dispose()` → mỗi lần bấm menu là một **instance mới**, dữ liệu được nạp lại từ CSDL trong sự kiện `Load` của form đó.
- Không dùng MDI (`IsMdiContainer`), không có lịch sử Back/Forward.
- Các handler menu đều có dạng một dòng, ví dụ: `private void mnuDatPhong_Click(...) => MoManHinh(new FormDatPhong(), "ĐẶT PHÒNG");`. Nút toolbar dùng **chung** handler với menu (`tsbDatPhong.Click += mnuDatPhong_Click` trong Designer).
- Hộp thoại modal (không nhúng): `FormDoiMatKhau` (từ `mnuDoiMatKhau_Click`), `FormKhachHang` (từ `FormDatPhong.btnKhachMoi_Click`), `FormLichSuKhach` (từ `FormKhachHang.btnLichSu_Click`), `PrintPreviewDialog` (từ `FormTraPhong.InHoaDon`).

### 5.4 Đồng hồ
`tmrDongHo` (`System.Windows.Forms.Timer`, `Interval = 1000`) chạy trên UI thread, mỗi giây cập nhật `lblThoiGian` theo culture `vi-VN`.

## 6. Vòng đời một thao tác điển hình (request lifecycle)

Ví dụ: người dùng bấm **Thêm** trên `FormPhong`.

```mermaid
sequenceDiagram
    actor U as Người dùng
    participant F as FormPhong
    participant S as PhongService
    participant K as KiemTra / NghiepVuException
    participant C as MyDbContext
    participant DB as SQL Server
    participant G as GiaoDien / ThongBao

    U->>F: Click btnThem
    F->>F: btnThem_Click → DocForm() tạo ItemPhong
    F->>S: _phongService.Them(phong)
    S->>C: using var db = new MyDbContext()
    S->>K: KiemTraHopLe(db, phong)
    alt Dữ liệu sai
        K-->>F: throw NghiepVuException
        F->>G: catch → ThongBao.XuLyLoi → CanhBao
    else Hợp lệ
        S->>C: db.Phong.Any(SoPhong trùng?)
        C->>DB: SELECT CASE WHEN EXISTS ...
        S->>C: db.Phong.Add + SaveChanges()
        C->>DB: INSERT INTO Phong ...
        S-->>F: return
        F->>G: ThongBao.ThanhCong
        F->>F: LamMoiForm() + TaiDuLieu()
        F->>S: LayDanhSach(LocPhong)
        S-->>F: KetQuaTrang of PhongDTO
        F->>F: dgvPhong.DataSource = kq.DanhSach
        F->>G: DataBindingComplete → GiaoDien.DinhDangCot
    end
```

Các quy ước xuất hiện ở **mọi** form:
1. Handler sự kiện bọc lời gọi service trong `try { ... } catch (Exception ex) { ThongBao.XuLyLoi(ex); }`.
2. Kiểm tra nhanh trên form trước (chưa chọn dòng → `ThongBao.CanhBao` và `return`), kiểm tra nghiệp vụ đầy đủ nằm trong service.
3. Thao tác phá hủy (xóa, hủy phiếu, thanh toán, phục hồi) luôn hỏi `ThongBao.XacNhan(...)`.
4. Sau khi ghi thành công → nạp lại lưới (`TaiDuLieu()`).
5. Lưới được cấu hình một lần trong constructor bằng `GiaoDien.DinhDangLuoi(dgv)`; hàm này đăng ký `dgv.DataBindingComplete += (s, e) => DinhDangCot(dgv)` để định dạng tiền `N0`, ngày `dd/MM/yyyy`, cột `ThoiGian*` có giờ.
6. Dòng đang chọn được đọc bằng `GiaoDien.DongDangChon<T>(dgv)` = `dgv.CurrentRow?.DataBoundItem as T`.

## 7. Luồng dữ liệu: Entity → LINQ → SQL → DTO → Lưới

```mermaid
flowchart LR
    A["DbSet&lt;Item*&gt;<br/>(IQueryable)"] -->|"join / where / orderby / group"| B["Biểu thức LINQ"]
    B -->|"ToList() → EF Core dịch sang T-SQL"| C[("SQL Server")]
    C -->|"kết quả"| D["List&lt;XxxDTO&gt;"]
    D -->|"foreach: gán tên hiển thị<br/>HienThi.Ten(...)"| E["DTO hoàn chỉnh"]
    E -->|"dgv.DataSource ="| F["DataGridView<br/>[DisplayName], [Browsable(false)]"]
```

Điểm cần hiểu:
- **Truy vấn trên CSDL (IQueryable):** câu `from ... join ... where ... select new DTO {...}` chỉ được thực thi khi gọi `.ToList()`, `.Count()`, `.Any()`, `.First()`... EF Core dịch thành **một** câu SQL. Ví dụ `PhongService.TimPhongTrong` dịch `!(...).Any()` thành `NOT EXISTS`.
- **Truy vấn trong bộ nhớ (LINQ to Objects):** sau `.AsEnumerable()` / `.ToList()`. Dùng khi biểu thức không dịch được sang SQL, ví dụ `string.Join` trong `DatPhongService.LayPhongTheoPhieu`, hay `TinhTien.SoDem(...)` trong `ThongKePhongService`.
- **Mã → tên hiển thị:** SQL trả về mã (`DaDat`), service gán `TrangThai = HienThi.Ten(HienThi.TrangThaiDatPhong, TrangThaiMa)` trong vòng `foreach` (làm sau `ToList()` vì Dictionary C# không dịch được sang SQL).
- **Ghi dữ liệu:** dùng entity `Item*` + `Add/Remove` hoặc sửa thuộc tính của entity đã `Find` (change tracking) rồi `SaveChanges()`.

## 8. Luồng xử lý lỗi

```mermaid
flowchart TD
    A["Service phát hiện vi phạm<br/>throw new NghiepVuException(msg)"] --> C
    B["EF Core / SQL Server lỗi<br/>DbUpdateException, SqlException"] --> C
    C["catch (Exception ex) trong handler của Form"] --> D["ThongBao.XuLyLoi(ex)"]
    X["Exception KHÔNG được catch trong handler"] --> Y["Application.ThreadException"] --> D
    D --> E{"Loại lỗi?"}
    E -->|"ex is NghiepVuException"| F["CanhBao(ex.Message)<br/>icon Warning"]
    E -->|"DbUpdateException + gốc SqlException"| G["Loi: Không lưu được dữ liệu vào CSDL"]
    E -->|"gốc là SqlException"| H["Loi: Không kết nối hoặc truy vấn được CSDL<br/>+ gợi ý kiểm tra appsettings.json"]
    E -->|"khác"| I["Loi: Đã xảy ra lỗi + ex.Message"]
```

- `NghiepVuException` (`Utils/NghiepVuException.cs`) chỉ có constructor nhận `message`, kế thừa `Exception`.
- Trường hợp đặc biệt: `FormTraPhong.TinhLai()` bắt riêng `NghiepVuException` để **đặt lại** `numGiamGia.Value = 0` khi giảm giá vượt tổng tiền.
- `FormLogin.btnDangNhap_Click` dùng thêm `finally` để trả con trỏ chuột về mặc định.
- Transaction: nếu exception xảy ra trước `tran.Commit()`, đối tượng `tran` bị `Dispose` khi ra khỏi `using` → EF Core **rollback** tự động.

## 9. Luồng transaction và đồng thời (concurrency)

| Nghiệp vụ | Phương thức | Bảng bị ghi | Cơ chế |
|---|---|---|---|
| Đặt phòng | `DatPhongService.TaoDatPhong` | `DatPhong`, `ChiTietDatPhong` | `BeginTransaction` + `sp_getapplock 'DatPhong'` (Exclusive, owner Transaction, timeout 10 s) + kiểm tra lại phòng trống |
| Nhận phòng | `DatPhongService.NhanPhong` | `ChiTietDatPhong`, `Phong`, `DatPhong` | `BeginTransaction`, kiểm tra trạng thái phiếu/phòng |
| Thanh toán | `ThanhToanService.ThanhToan` | `ChiTietDatPhong`, `Phong`, `DatPhong`, `HoaDon` | `BeginTransaction`, kiểm tra `TrangThai == DaNhan`; `UQ_HoaDon_DatPhong` chặn hóa đơn thứ 2 |
| Phục hồi | `SaoLuuService.PhucHoi` | cả CSDL | `SqlConnection` vào `master`, `SINGLE_USER WITH ROLLBACK IMMEDIATE` → `RESTORE` → `MULTI_USER` |

Chi tiết khóa đặt phòng (`DatPhongService.cs`, dòng 80–98):
```csharp
using var tran = db.Database.BeginTransaction();

int kqKhoa = db.Database
    .SqlQueryRaw<int>("DECLARE @kq INT; " +
                      "EXEC @kq = sp_getapplock @Resource = N'DatPhong', @LockMode = 'Exclusive', " +
                      "@LockOwner = 'Transaction', @LockTimeout = 10000; " +
                      "SELECT @kq AS Value;")
    .AsEnumerable().First();
if (kqKhoa < 0)
    throw new NghiepVuException("Hệ thống đang bận xử lý đặt phòng khác. Vui lòng thử lại.");

var phongCon = PhongService.TimPhongTrong(db, tu, den).Select(p => p.MaPhong).ToHashSet();
if (dsMaPhong.Any(m => !phongCon.Contains(m)))
    throw new NghiepVuException("Có phòng vừa được người khác đặt. Hãy tìm lại phòng trống.");
```
- Hai lễ tân bấm "Xác nhận" cùng lúc: giao dịch thứ hai **chờ** khóa; khi được chạy, nó thấy phiếu của giao dịch thứ nhất và báo "Có phòng vừa được người khác đặt".
- Khóa tự nhả khi `tran.Commit()` hoặc rollback (`@LockOwner = 'Transaction'`).

## 10. Máy trạng thái nghiệp vụ

### 10.1 Phiếu đặt phòng (`DatPhong.TrangThai`)
```mermaid
stateDiagram-v2
    [*] --> DaDat: TaoDatPhong
    DaDat --> DaNhan: NhanPhong
    DaDat --> DaHuy: HuyDatPhong
    DaNhan --> DaTra: ThanhToan
    DaTra --> [*]
    DaHuy --> [*]
```

### 10.2 Phòng (`Phong.TrangThai`)
```mermaid
stateDiagram-v2
    [*] --> Trong: Them (mặc định)
    [*] --> BaoTri: Them (chọn Bảo trì)
    Trong --> DangO: NhanPhong
    DangO --> DonDep: ThanhToan
    DonDep --> Trong: Sơ đồ phòng - Dọn xong
    Trong --> BaoTri: Sơ đồ phòng / FormPhong
    DonDep --> BaoTri: Sơ đồ phòng / FormPhong
    BaoTri --> Trong: Hết bảo trì
```
- `PhongService.KiemTraDoiTrangThai(cu, moi)` chặn mọi thao tác tay đổi **sang** hoặc **khỏi** `DangO`.
- `PhongService.Them` chặn tạo phòng mới ở `DangO` hoặc `DonDep`.

## 11. Luồng nghiệp vụ đầu-cuối: một lượt lưu trú

```mermaid
sequenceDiagram
    actor LT as Lễ tân
    actor KT as Kế toán / Lễ tân
    participant KH as FormKhachHang
    participant DP as FormDatPhong
    participant NP as FormNhanPhong
    participant GD as FormGoiDichVu
    participant TP as FormTraPhong
    participant DB as SQL Server

    LT->>KH: Thêm khách (KhachHangService.Them)
    KH->>DB: INSERT KhachHang
    LT->>DP: Chọn khách, ngày, Tìm phòng (PhongService.TimPhongTrong)
    LT->>DP: Tick phòng, nhập cọc, Đặt phòng
    DP->>DB: Transaction + applock: INSERT DatPhong (DaDat) + ChiTietDatPhong (DonGia)
    LT->>NP: Chọn phiếu Đã đặt, Nhận phòng
    NP->>DB: Transaction: NgayNhanThucTe, Phong = DangO, DatPhong = DaNhan
    LT->>GD: Chọn phòng đang ở, thêm dịch vụ
    GD->>DB: INSERT SuDungDichVu (DonGia lúc gọi)
    KT->>TP: Chọn khách đang ở, xem hóa đơn tạm (TinhHoaDon)
    KT->>TP: Nhập giảm giá, chọn phương thức, Thanh toán
    TP->>DB: Transaction: NgayTraThucTe, Phong = DonDep, DatPhong = DaTra, INSERT HoaDon
    TP-->>KT: In / xem trước hóa đơn (PrintPreviewDialog)
    LT->>DB: Sơ đồ phòng - Dọn xong: Phong = Trong
```

## 12. Công thức tính tiền (dùng ở hóa đơn và thống kê)

| Đại lượng | Công thức | Code |
|---|---|---|
| Số đêm | `Math.Max(1, (ngayTra.Date - ngayNhan.Date).Days)` | `Services/TinhTien.SoDem` |
| Tiền 1 phòng | `SoDem(NgayNhanThucTe ?? NgayNhanDuKien, thoiDiemTra) × ChiTietDatPhong.DonGia` | `ThanhToanService.TinhHoaDon` |
| Tiền dịch vụ | `Σ SoLuong × SuDungDichVu.DonGia` (gom theo TenDV, DonViTinh, DonGia) | `ThanhToanService.TinhHoaDon` |
| Tổng tiền | `TienPhong + TienDichVu − GiamGia` (giảm giá trong [0, TienPhong + TienDichVu]) | `ThanhToanService.TinhHoaDon` |
| Còn phải trả | `TongTien − TienCoc` (âm → "Hoàn lại khách") | `HoaDonDTO.ConPhaiTra`, `FormTraPhong.HienTien` |
| Tạm tính khi đặt | `Σ GiaTheoDem × số đêm dự kiến` | `FormDatPhong.CapNhatTamTinh` (hiển thị), `DatPhongService.TaoDatPhong` (giới hạn tiền cọc) |
| Công suất phòng | `100 × Σ đêm bán / (số phòng của loại × số ngày)` | `ThongKePhongService.ThongKeTheoLoaiPhong` |

## 13. Kết thúc phiên

| Hành động | Code | Kết quả |
|---|---|---|
| Menu Đăng xuất | `mnuDangXuat_Click` → `XacNhan` → `DangXuatHeThong()` (`_dangXuat = true; Close();`) | `FormMain_FormClosing` thấy `_dangXuat` → không hỏi lại; `Program.Main` quay lại `FormLogin` |
| Phục hồi dữ liệu xong | `FormSaoLuu.btnPhucHoi_Click` → `Parent?.FindForm() is FormMain main` → `main.DangXuatHeThong()` | Bắt đăng nhập lại để nạp dữ liệu mới |
| Menu Thoát / nút X | `Close()` → `FormMain_FormClosing` hỏi xác nhận, `e.Cancel = true` nếu chọn No | Nếu đồng ý: `DangXuat == false` → thoát vòng lặp, kết thúc chương trình |

## 14. Luồng (thread) và hiệu năng

- Toàn bộ code chạy trên **một UI thread**; không có `async/await`, `Task.Run`, `BackgroundWorker`.
- Khi thao tác lâu (đăng nhập với PBKDF2 100.000 vòng, sao lưu, phục hồi) form đặt `Cursor = Cursors.WaitCursor` rồi trả lại trong `finally`.
- `UcSoDoPhong.VeSoDo` dùng `SuspendLayout/ResumeLayout` và `Dispose` các ô cũ khi vẽ lại; `BieuDoCot` bật `DoubleBuffered` để không nháy.
