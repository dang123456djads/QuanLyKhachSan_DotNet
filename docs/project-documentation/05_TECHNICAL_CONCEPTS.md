# 05 – Các khái niệm kỹ thuật dùng trong dự án

Mỗi khái niệm: **định nghĩa ngắn → dùng ở đâu trong code → đoạn code thật**. Cuối file có bảng những khái niệm **không** dùng.

---

## 1. WinForms: mô hình hướng sự kiện

- Chương trình không chạy tuần tự từ trên xuống; nó **chờ sự kiện** (click, đổi giá trị, load form) rồi gọi hàm xử lý (event handler).
- Mỗi form là `partial class` tách 2 file:
  - `FormX.Designer.cs`: do Visual Studio sinh, có `InitializeComponent()` tạo control và **gắn sự kiện** bằng `+=`.
  - `FormX.cs`: code viết tay của handler.
- Ví dụ thật trong `Forms/FormMain.Designer.cs`:
  ```csharp
  mnuDatPhong.Click += mnuDatPhong_Click;
  tsbDatPhong.Click += mnuDatPhong_Click;   // nút toolbar dùng chung handler với menu
  Load += FormMain_Load;
  ```
- Sự kiện quan trọng được dùng: `Load`, `Click`, `CellClick`, `SelectionChanged`, `CellFormatting`, `CurrentCellDirtyStateChanged`, `CellValueChanged`, `ValueChanged`, `SelectedIndexChanged`, `KeyDown` (Enter để tìm), `FormClosing`, `Resize`, `Tick` (Timer), `PrintPage`.

## 2. Data binding với `DataGridView`

- Gán `dgv.DataSource = List<DTO>` → lưới tự sinh cột theo thuộc tính public.
- Attribute trên DTO điều khiển cột (`System.ComponentModel`):
  ```csharp
  [DisplayName("Mã phiếu")] public int MaDatPhong { get; set; }
  [Browsable(false)] public int MaKH { get; set; }          // ẩn khỏi lưới
  ```
- Đọc ngược dòng đang chọn: `GiaoDien.DongDangChon<T>(dgv)` = `dgv.CurrentRow?.DataBoundItem as T`.
- Định dạng tự động sau khi bind: `GiaoDien.DinhDangLuoi` đăng ký `dgv.DataBindingComplete += (s, e) => DinhDangCot(dgv);` → `decimal` hiển thị `N0`, `DateTime` hiển thị `dd/MM/yyyy` (cột tên bắt đầu `ThoiGian` thêm `HH:mm`).
- ComboBox: `DisplayMember` (chữ hiện), `ValueMember` (giá trị), `DataSource`; `HienThi.DoVaoCombo` đổ `Dictionary<string,string>` dưới dạng `KeyValuePair` (`DisplayMember = "Value"`, `ValueMember = "Key"`).

## 3. Entity Framework Core

| Khái niệm | Ý nghĩa | Trong code |
|---|---|---|
| `DbContext` | Phiên làm việc với CSDL, quản lý kết nối + theo dõi thay đổi | `Models/MyDbContext.cs` |
| `DbSet<T>` | Đại diện 1 bảng, là `IQueryable<T>` | `public DbSet<ItemPhong> Phong { get; set; }` |
| `OnConfiguring` | Cấu hình provider + chuỗi kết nối | `optionsBuilder.UseSqlServer(CauHinh.ChuoiKetNoi)` |
| Data Annotations | Ánh xạ class ↔ bảng | `[Table("DatPhong")]`, `[Key]`, `[Column(TypeName = "decimal(18,0)")]` |
| Change tracking | Entity lấy bằng `Find`/query được theo dõi; sửa thuộc tính rồi `SaveChanges()` sinh `UPDATE` | `PhongService.Sua`: `cu.SoPhong = phong.SoPhong; ... db.SaveChanges();` |
| `Add` / `Remove` | Đánh dấu INSERT / DELETE | `db.DatPhong.Add(phieu)`, `db.Phong.Remove(phong)` |
| `SaveChanges()` | Gửi mọi thay đổi trong 1 lệnh (EF tự bọc transaction ngầm) | mọi hàm ghi |
| IDENTITY sau `SaveChanges` | EF điền lại khóa tự tăng vào entity | `TaoDatPhong`: `db.SaveChanges(); // để có MaDatPhong` |
| Transaction tường minh | Gom nhiều `SaveChanges` + truy vấn đọc vào 1 giao dịch | `using var tran = db.Database.BeginTransaction(); ... tran.Commit();` |
| SQL thô | Gọi lệnh EF không biểu diễn được | `db.Database.SqlQueryRaw<int>(...)` (applock), `db.Database.ExecuteSqlRaw(sql, duongDanFile)` (backup) |
| Deferred execution | Truy vấn `IQueryable` chỉ chạy khi gọi `ToList/Count/Any/First/Find` | xem mục 4 |

Context **ngắn hạn**: `using var db = new MyDbContext();` trong từng phương thức – không chia sẻ context giữa các lần gọi.

## 4. LINQ – danh mục các kỹ thuật có trong code

Có 39 chú thích `// [LINQ - ...]` trong mã nguồn. Bảng dưới liệt kê từng kỹ thuật với vị trí tiêu biểu:

| Kỹ thuật | Vị trí | Trích đoạn |
|---|---|---|
| Lọc (`Where`) nhiều tiêu chí, ghép điều kiện động | `PhongService.LayDanhSach` | `if (loc.MaLoaiPhong.HasValue) q = q.Where(x => x.p.MaLoaiPhong == loc.MaLoaiPhong.Value);` |
| Sắp xếp động (`switch` expression + `OrderBy/ThenBy`) | `PhongService.LayDanhSach`, `KhachHangService.LayDanhSach` | `"GiaGiam" => q.OrderByDescending(x => x.l.GiaTheoDem).ThenBy(x => x.p.SoPhong)` |
| Phân trang (`Skip/Take`) | `PhongService.LayDanhSach` | `q.Skip((loc.Trang - 1) * loc.KichThuocTrang).Take(loc.KichThuocTrang)` |
| Chiếu (`Select` sang DTO) | hầu hết service | `.Select(x => new PhongDTO { ... })` |
| Join 2 bảng | `DatPhongService.LayDanhSach` | `from dp in db.DatPhong join kh in db.KhachHang on dp.MaKH equals kh.MaKH` |
| Join 3 bảng | `ThanhToanService.TinhHoaDon`, `ThongKeKhachHangService.TopKhachHang` | `ChiTietDatPhong ⨝ Phong ⨝ LoaiPhong` |
| Join 4 bảng | `DichVuService.LayPhongDangO`, `ThongKePhongService.ThongKeTheoLoaiPhong` | `ct ⨝ dp ⨝ p ⨝ kh` |
| Left join (`into` + `DefaultIfEmpty`) | `PhongService.LaySoDoPhong`, `DatPhongService.LichSuKhach` | `join k in khachDangO on p.MaPhong equals k.MaPhong into g from k in g.DefaultIfEmpty()` |
| Truy vấn con tương quan → `NOT EXISTS` | `PhongService.TimPhongTrong` | `!(from ct in ... where ... select ct.MaCTDP).Any()` |
| Truy vấn con đếm trong `select` | `KhachHangService.LayDanhSach`, `LoaiPhongService.LayDanhSach`, `NhanVienService.LayDanhSach`, `DichVuService.LayDanhSach` | `SoLanLuuTru = db.DatPhong.Count(d => d.MaKH == k.MaKH && d.TrangThai == TTDatPhong.DaTra)` |
| Truy vấn con `Min/Max` | `DatPhongService.LichSuKhach` | `.Min(ct => ct.NgayNhanThucTe) ?? dp.NgayNhanDuKien` |
| Nhóm (`group by`) + tổng hợp (`Count/Sum`) trên SQL | `ThongKeDoanhThuService.DoanhThuTheoThang`, `PhongService.DemTheoTrangThai` | `.GroupBy(h => h.NgayLap.Month).Select(g => new { ... g.Sum(x => x.TongTien) })` |
| Nhóm theo **khóa phức** | `ThanhToanService.TinhHoaDon`, `ThongKeKhachHangService.TopKhachHang` | `group s by new { d.TenDV, d.DonViTinh, s.DonGia } into g` |
| Đếm có điều kiện | `ThongKeKhachHangService.LuotDatTheoThang` | `Huy = g.Count(x => x.TrangThai == TTDatPhong.DaHuy)` |
| Top N | `TopDichVu`, `TopKhachHang` | `.OrderByDescending(x => x.DoanhThu).Take(soLuong)` |
| `Distinct` | `KhachHangService.LayDanhSachQuocTich`, `LayCacNam` | `db.KhachHang.Select(k => k.QuocTich).Distinct().OrderBy(x => x)` |
| Group join + `let` (LINQ to Objects) | `ThongKePhongService.ThongKeTheoLoaiPhong` | `join x in luotThue on l.MaLoaiPhong equals x.MaLoaiPhong into nhom let soDem = nhom.Sum(...)` |
| `Enumerable.Range` bù dữ liệu thiếu | `DoanhThuTheoThang`, `LuotDatTheoThang` | `Enumerable.Range(1, 12).Select(t => theoThang.FirstOrDefault(x => x.Thang == t) ?? new DoanhThuThangDTO { Thang = t })` |
| Chuyển sang bộ nhớ (`AsEnumerable`) rồi `GroupBy` + `string.Join` | `DatPhongService.LayPhongTheoPhieu` | `.AsEnumerable().GroupBy(x => x.MaDatPhong).ToDictionary(g => g.Key, g => string.Join(", ", ...))` |
| `ToDictionary`, `ToHashSet` | `DemTheoTrangThai`, `TaoDatPhong` | `PhongService.TimPhongTrong(db, tu, den).Select(p => p.MaPhong).ToHashSet()` |
| LINQ trên `List` của form | `FormDatPhong.CapNhatTamTinh`, `FormLichSuKhach_Load`, `UcSoDoPhong.VeSoDo` | `_dsPhongTrong.Where(p => p.Chon).ToList()` |

Hai cú pháp đều được dùng: **query syntax** (`from ... join ... select`) cho truy vấn nhiều bảng và **method syntax** (`.Where().OrderBy()`) cho lọc/sắp xếp.

**IQueryable vs IEnumerable** – điểm hay bị hỏi:
- `db.Phong.Where(...)` là `IQueryable`: điều kiện được dịch sang SQL, lọc tại SQL Server.
- Sau `.ToList()`/`.AsEnumerable()`: là `IEnumerable` trong RAM; dùng khi cần hàm C# không dịch được (ví dụ `string.Join`, `TinhTien.SoDem`, `HienThi.Ten`).

## 5. Lập trình hướng đối tượng (OOP)

| Nguyên lý | Biểu hiện trong code |
|---|---|
| **Đóng gói (Encapsulation)** | Quy tắc kiểm tra là `private static` trong service (`KiemTraHopLe`, `KiemTraDoiTrangThai`, `KiemTraPhongDangO`); form chỉ thấy phương thức public. Trường form là `private readonly`. `FormMain.DangXuat` là thuộc tính chỉ đọc bọc `_dangXuat`. |
| **Kế thừa (Inheritance)** | `NghiepVuException : Exception`; `BieuDoCot : Control`; `MyDbContext : DbContext`; mọi form `: Form`, `UcSoDoPhong : UserControl`. |
| **Đa hình (Polymorphism)** | Override: `BieuDoCot.OnPaint(PaintEventArgs e)`, `MyDbContext.OnConfiguring(...)`. `ThongBao.XuLyLoi(Exception ex)` xử lý khác nhau theo kiểu thực tế của `ex` (`is NghiepVuException`, `is DbUpdateException`, `is SqlException`). `MoManHinh(Control manHinh)` nhận cả `Form` lẫn `UserControl`. |
| **Trừu tượng (Abstraction)** | Form gọi `ThanhToanService.ThanhToan(...)` mà không biết chi tiết transaction/SQL. *(Không dùng `interface`/`abstract class`.)* |
| **Generic** | `KetQuaTrang<T>` (`DTO/PhongDTO.cs`), `GiaoDien.DongDangChon<T>(...) where T : class`. |
| **Static class** | Tiện ích không trạng thái: `ThongBao`, `KiemTra`, `MaHoa`, `GiaoDien`, `XuatExcel`, `HienThi`, `TinhTien`, `CauHinh`, `Session`, `TTPhong`… |
| **Thuộc tính tính toán** | `HoaDonDTO.ConPhaiTra => TongTien - TienCoc`; `Session.LaAdmin => NhanVien?.VaiTro == VaiTroNV.Admin`. |

## 6. Tính năng ngôn ngữ C# hiện đại xuất hiện trong code

| Tính năng | Ví dụ thật |
|---|---|
| `using` declaration | `using var db = new MyDbContext();` |
| Target-typed `new()` | `private readonly PhongService _service = new();` |
| Nullable reference types | `string? GhiChu`, `Session.NhanVien!` |
| `??`, `?.` | `ct.NgayNhanThucTe ?? phieu.NgayNhanDuKien`, `_manHinhHienTai?.Dispose()` |
| `throw` expression | `db.DatPhong.Find(ma) ?? throw new NghiepVuException("Không tìm thấy phiếu đặt phòng.")` |
| Switch expression | `q = loc.SapXep switch { "Tang" => ..., _ => ... }` |
| Pattern matching | `if (cboKhachHang.SelectedValue is not int maKH)`, `switch (giaTri) { case decimal d: ... }`, `if (manHinh is Form f)` |
| Tuple có tên | `IEnumerable<(string Nhan, double GiaTri)>` trong `BieuDoCot.DatDuLieu` |
| Local function | `Dong(...)`, `Tong(...)` bên trong `FormTraPhong.VeHoaDon` |
| Range operator | `phieu.GhiChu[..255]` trong `HuyDatPhong` |
| `params` | `Session.CoQuyen(params string[] vaiTro)` |
| Expression-bodied member | `public List<DatPhongDTO> LayDangO() => LayDanhSach(TTDatPhong.DaNhan);` |
| Interpolated string + format | `$"{tong:N0} đ"`, `$"{DateTime.Now:yyyyMMdd_HHmm}"` |
| Digit separator | `private const int SoVongLap = 100_000;` |
| Object initializer | `new ItemHoaDon { MaDatPhong = ..., TongTien = ... }` |

## 7. Chiến lược xử lý ngoại lệ

1. **Service ném** `NghiepVuException` cho mọi vi phạm có thể dự đoán (dữ liệu sai, sai trạng thái).
2. **Form bắt** mọi exception trong handler → `ThongBao.XuLyLoi(ex)`.
3. `XuLyLoi` phân loại: nghiệp vụ → cảnh báo vàng; lỗi lưu CSDL (`DbUpdateException` gốc `SqlException`) → lỗi đỏ "Không lưu được"; lỗi kết nối (`SqlException`) → hướng dẫn kiểm tra `appsettings.json`; còn lại → lỗi chung.
4. **Lưới an toàn**: `Application.ThreadException` (UI thread) và `AppDomain.UnhandledException` trong `Program.Main`.
5. **Ràng buộc CSDL** (`CHECK`, `UNIQUE`, `FK`) là tầng chặn cuối nếu service bỏ sót.

Mã: `Utils/ThongBao.cs` – `XuLyLoi(Exception ex)`, dùng `ex.GetBaseException()` để lấy lỗi gốc bên trong `DbUpdateException`.

## 8. Transaction, mức cô lập và khóa ứng dụng

- **Transaction** đảm bảo tính nguyên tử (all-or-nothing): `TaoDatPhong`, `NhanPhong`, `ThanhToan`. Nếu không `Commit`, `Dispose` của `IDbContextTransaction` sẽ rollback.
- **Mức cô lập** mặc định của SQL Server là READ COMMITTED – không ngăn hai giao dịch cùng đọc "phòng trống" rồi cùng ghi (*phantom/write skew*).
- **`sp_getapplock`**: khóa có tên do ứng dụng định nghĩa. `@LockOwner = 'Transaction'` → khóa tự giải phóng khi commit/rollback. Kết quả `>= 0` là được cấp (`0` ngay, `1` sau khi chờ), `< 0` là thất bại (timeout `-1`, bị hủy `-2`, deadlock `-3`, lỗi `-999`).
- Kiểm tra lại dữ liệu **sau khi có khóa** (check-then-act an toàn).

## 9. Bảo mật

| Chủ đề | Cài đặt | Vị trí |
|---|---|---|
| Lưu mật khẩu | PBKDF2-SHA256, 100.000 vòng, salt ngẫu nhiên 16 byte, hash 32 byte; định dạng tự mô tả `PBKDF2$vòng$salt$hash` | `Utils/MaHoa.BamMatKhau` |
| So sánh hash | `CryptographicOperations.FixedTimeEquals` chống tấn công đo thời gian | `Utils/MaHoa.KiemTraMatKhau` |
| Thông báo đăng nhập | Không phân biệt sai tên/sai mật khẩu | `NhanVienService.DangNhap` |
| SQL Injection | LINQ to Entities luôn sinh tham số; SQL thô dùng `{0}` (`ExecuteSqlRaw`) hoặc `@file` (`SqlParameter`) | `SaoLuuService` |
| Phân quyền | Ẩn menu theo vai trò (UI) | `FormMain.PhanQuyen` |
| Chuỗi kết nối | `Integrated Security=True` (Windows Authentication, không lưu mật khẩu SQL trong file) | `appsettings.json` |
| Chưa có | Khóa tài khoản sau N lần sai, audit log, kiểm tra quyền ở service, mã hóa dữ liệu cá nhân (CCCD) | – |

## 10. Đồ họa GDI+: in hóa đơn và biểu đồ

- **In ấn**: `PrintDocument` phát sự kiện `PrintPage` → handler vẽ bằng `e.Graphics.DrawString/DrawLine` theo tọa độ; `PrintPreviewDialog` cho xem trước, in ra máy in hoặc "Microsoft Print to PDF". Code: `FormTraPhong.InHoaDon`, `VeHoaDon`.
- **Custom control**: `BieuDoCot : Control` bật `DoubleBuffered`, `ResizeRedraw`; `DatDuLieu(...)` lưu dữ liệu rồi `Invalidate()` → hệ thống gọi `OnPaint` để vẽ trục, lưới, cột, nhãn (rút gọn số "1,5tr", "2 tỷ" bằng `RutGon`).
- **Control động**: `UcSoDoPhong.TaoOPhong` tạo `Button` lúc chạy, gán `Tag = phong`, đăng ký `btn.Click += OPhong_Click`; dùng `SuspendLayout/ResumeLayout` khi vẽ nhiều ô.

## 11. Đọc cấu hình

`Utils/CauHinh` dùng `System.Text.Json.JsonDocument` đọc `appsettings.json` cạnh file exe (`AppContext.BaseDirectory`), lưu cache trong trường static (lazy initialization). **Không** dùng `Microsoft.Extensions.Configuration`.

## 12. Những khái niệm KHÔNG có trong dự án

| Khái niệm | Thay thế thực tế |
|---|---|
| Dependency Injection / IoC container | `new XxxService()` trong form, `new MyDbContext()` trong service |
| Interface, abstract class | Lớp cụ thể |
| Repository / Unit of Work | `DbSet` dùng trực tiếp trong service; `DbContext` vốn đã là UoW |
| async/await, Task | Gọi đồng bộ, `Cursor = WaitCursor` |
| EF Migrations, Code First | Database First thủ công: script SQL + entity viết tay |
| Navigation property, `Include` | `join` tường minh |
| Fluent API | Data Annotations |
| Middleware, routing, MVC, Web API | Không áp dụng (desktop) |
| AutoMapper | Gán thủ công trong `Select(... new DTO { ... })` |
| Unit test / mocking | Không có |
| Logging framework | Không có (chỉ TextBox nhật ký trong `FormSaoLuu`) |
