# Quản lý khách sạn – BTL Lập trình .NET

C# WinForms (.NET 10) + Entity Framework Core 9.0.23 (cùng phiên bản mẫu của thầy) + SQL Server + LINQ.
Nhóm: **Đăng** (nhóm trưởng), **Nguyên**, **Khánh**.

## 1. Cài đặt và chạy

1. Mở SSMS, kết nối SQL Server trên máy, mở file `Database/QuanLyKhachSan.sql` rồi bấm **F5**.
   Script sẽ tạo CSDL `QuanLyKhachSan`, 9 bảng và dữ liệu mẫu của 12 tháng gần nhất.
2. Chuỗi kết nối trong `QuanLyKhachSan/appsettings.json` mặc định là **SQL Server Express**, instance `SQLEXPRESS` (`Data Source=.\\SQLEXPRESS`).
   Chỉ sửa `Data Source` nếu máy dùng SQL Server khác:
   - SQL Express đặt tên instance khác: `Data Source=.\\<ten-instance>`
   - Máy phòng lab (giống mẫu của thầy): `Data Source=GV709`
3. Mở **Visual Studio 2026** → *File → Open → Project/Solution* → chọn `QuanLyKhachSan.sln`, bấm **F5**.
   - Không dùng *Open Folder*: mở kiểu thư mục thì VS không nạp project, không có Solution Explorer.
   - Project chạy trên .NET 10 nên cần VS 2026 (VS 2022 không build được). Máy cần cài workload *.NET desktop development*.

Tài khoản mẫu, mật khẩu đều là `123456`:

| Tài khoản | Vai trò | Được dùng |
|---|---|---|
| `admin` | Quản lý | Tất cả chức năng |
| `letan1`, `letan2` | Lễ tân | Khách hàng, đặt/nhận/trả phòng, gọi dịch vụ |
| `ketoan` | Kế toán | Trả phòng – thanh toán, thống kê |
| `letan3` | Lễ tân | Đã bị khóa (dùng để thử chức năng chặn đăng nhập) |

## 2. Kiến trúc (theo mẫu `MyDbContext` / `ItemPhongBan` của thầy)

```
Forms/      Giao diện WinForms (Form + Designer)   ──gọi──►  Services/
Services/   Nghiệp vụ + truy vấn LINQ               ──dùng──► Models/MyDbContext
Models/     Item*.cs ([Table],[Key]) + MyDbContext  ──EF──►   SQL Server
DTO/        Lớp dữ liệu để hiển thị lên DataGridView
Utils/      Dùng chung: thông báo, kiểm tra nhập, xuất Excel, biểu đồ, phiên đăng nhập
```

- Service ném `NghiepVuException` khi dữ liệu sai hoặc vi phạm quy tắc nghiệp vụ.
- Form bắt mọi lỗi bằng `try/catch` → `ThongBao.XuLyLoi(ex)`, nên chương trình không bị dừng đột ngột.
- Các thao tác nhiều bảng (đặt phòng, nhận phòng, trả phòng) chạy trong **transaction**.

## 3. Phân công theo file

| | Đăng | Nguyên | Khánh |
|---|---|---|---|
| **Bảng** | NhanVien, DichVu, SuDungDichVu, HoaDon | LoaiPhong, Phong | KhachHang, DatPhong, ChiTietDatPhong |
| **Services** | NhanVienService, DichVuService, ThanhToanService, ThongKeDoanhThuService, TinhTien | LoaiPhongService, PhongService, ThongKePhongService | KhachHangService, DatPhongService, ThongKeKhachHangService, SaoLuuService |
| **Forms** | FormLogin, FormMain, FormDoiMatKhau, FormNhanVien, FormDichVu, FormGoiDichVu, FormTraPhong, FormThongKeDoanhThu | FormLoaiPhong, FormPhong, FormTimPhong, UcSoDoPhong, FormThongKePhong | FormKhachHang, FormLichSuKhach, FormDatPhong, FormNhanPhong, FormThongKeKhachHang, FormSaoLuu |
| **Utils** | CauHinh, ThongBao, Session, MaHoa | GiaoDien, XuatExcel | KiemTra |

Chỗ các phần gọi sang nhau:

- `FormDatPhong` (Khánh) gọi `PhongService.TimPhongTrong()` (Nguyên).
- `DatPhongService.TaoDatPhong()` (Khánh) gọi lại `TimPhongTrong()` để chặn đặt trùng phòng.
- `FormTraPhong` (Đăng) gọi `DatPhongService.LayDangO()` (Khánh).
- Mọi màn hình đều dùng `Session` (Đăng) và `GiaoDien`/`XuatExcel` (Nguyên).

## 4. LINQ dùng ở đâu (để trả lời khi bảo vệ)

Trong code, các chỗ dùng LINQ có chú thích `// [LINQ - ...]`. Tìm chuỗi `[LINQ` (Ctrl+Shift+F) để xem hết.

| Tình huống | Vị trí | Người làm |
|---|---|---|
| Lọc lấy 1 phần tử (đăng nhập) | `NhanVienService.DangNhap` – `FirstOrDefault` | Đăng |
| Nhóm theo tháng + Sum/Count | `ThongKeDoanhThuService.DoanhThuTheoThang` | Đăng |
| Join 2 bảng + GroupBy + OrderBy + Take | `ThongKeDoanhThuService.TopDichVu` | Đăng |
| Join 3 bảng + GroupBy gộp dòng hóa đơn | `ThanhToanService.TinhHoaDon` | Đăng |
| Join 4 bảng | `DichVuService.LayPhongDangO` | Đăng |
| Lọc nhiều điều kiện + sắp xếp + Skip/Take (phân trang) | `PhongService.LayDanhSach` | Nguyên |
| Join + truy vấn con `!Any()` (NOT EXISTS) tìm phòng trống | `PhongService.TimPhongTrong` | Nguyên |
| Left join (`DefaultIfEmpty`) | `PhongService.LaySoDoPhong` | Nguyên |
| GroupBy trạng thái | `PhongService.DemTheoTrangThai` | Nguyên |
| Join 4 bảng + group join + Sum, tính công suất | `ThongKePhongService.ThongKeTheoLoaiPhong` | Nguyên |
| Lọc 2 tiêu chí + Select DTO + sắp xếp động | `KhachHangService.LayDanhSach` | Khánh |
| Distinct | `KhachHangService.LayDanhSachQuocTich` | Khánh |
| Join + GroupBy ghép chuỗi số phòng | `DatPhongService.LayPhongTheoPhieu` | Khánh |
| Left join DatPhong – HoaDon | `DatPhongService.LichSuKhach` | Khánh |
| Join 3 bảng + GroupBy + Sum + OrderByDescending | `ThongKeKhachHangService.TopKhachHang` | Khánh |
| GroupBy + Count có điều kiện | `ThongKeKhachHangService.LuotDatTheoThang` | Khánh |

## 5. Quy tắc nghiệp vụ chính

- Không đặt trùng lịch một phòng. Không đặt phòng đang bảo trì. Ngày trả phải sau ngày nhận.
- Tiền cọc không được vượt tổng tiền phòng dự kiến.
- Chỉ nhận phòng khi đã đến ngày nhận và phòng đang Trống (phòng đang dọn thì phải đánh dấu dọn xong trên Sơ đồ phòng trước).
- Số đêm tối thiểu là 1. Giá phòng và giá dịch vụ được lưu tại thời điểm đặt/gọi, nên đổi bảng giá không làm sai hóa đơn cũ.
- Trả phòng: ghi giờ trả, chuyển phòng sang Đang dọn, phiếu sang Đã trả phòng, tạo hóa đơn – tất cả trong 1 transaction.
- Không xóa phòng, khách, dịch vụ hay nhân viên đã có lịch sử giao dịch (chỉ được khóa hoặc ngừng dùng).
- CCCD của khách Việt Nam phải đủ 12 số. Khách nước ngoài dùng số hộ chiếu. CCCD/hộ chiếu không được trùng.

## 6. Lưu ý khi làm việc nhóm

- Mỗi người chỉ sửa file trong phần của mình (xem bảng mục 3), đặc biệt là các file `*.Designer.cs`.
- Muốn thêm bảng thì báo nhau: sửa `Database/QuanLyKhachSan.sql`, thêm `Item*.cs` và `DbSet` vào `MyDbContext`.
- Muốn thêm menu thì sửa `FormMain` và commit riêng từng thay đổi nhỏ.
