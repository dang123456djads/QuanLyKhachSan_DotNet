# 08 – Bàn giao trong nhóm

Mục tiêu: **mỗi thành viên hiểu được toàn bộ hệ thống**, không chỉ phần mình viết, để trả lời bất kỳ câu hỏi nào khi bảo vệ và có thể sửa code của nhau. Phân công dưới đây lấy từ dòng `Phụ trách:` trong từng file và `README.md` mục 3.

---

## 1. Bản đồ module

| Module | File chính | Chủ sở hữu | Người dự phòng (phải hiểu sâu như chủ) |
|---|---|---|---|
| Khởi động, điều hướng, phân quyền | `Program.cs`, `Forms/FormMain.cs`, `Utils/Session.cs` | Đăng | Nguyên |
| Cấu hình, xử lý lỗi | `Utils/CauHinh.cs`, `Utils/ThongBao.cs`, `Utils/NghiepVuException.cs` | Đăng | Khánh |
| Đăng nhập, mật khẩu, nhân viên | `FormLogin`, `FormDoiMatKhau`, `FormNhanVien`, `Services/NhanVienService.cs`, `Utils/MaHoa.cs`, `Models/ItemNhanVien.cs` | Đăng | Khánh |
| Dịch vụ & gọi dịch vụ | `FormDichVu`, `FormGoiDichVu`, `Services/DichVuService.cs`, `ItemDichVu`, `ItemSuDungDichVu` | Đăng | Nguyên |
| Trả phòng – hóa đơn – in | `FormTraPhong`, `Services/ThanhToanService.cs`, `Services/TinhTien.cs`, `ItemHoaDon`, `DTO/DichVuDTO.cs` | Đăng | Khánh |
| Thống kê doanh thu | `FormThongKeDoanhThu`, `Services/ThongKeDoanhThuService.cs` | Đăng | Nguyên |
| Loại phòng, phòng | `FormLoaiPhong`, `FormPhong`, `Services/LoaiPhongService.cs`, `Services/PhongService.cs`, `ItemLoaiPhong`, `ItemPhong`, `DTO/PhongDTO.cs` | Nguyên | Khánh |
| Sơ đồ phòng, tìm phòng trống | `UcSoDoPhong`, `FormTimPhong`, `PhongService.LaySoDoPhong/TimPhongTrong` | Nguyên | Khánh |
| Thống kê loại phòng | `FormThongKePhong`, `Services/ThongKePhongService.cs` | Nguyên | Đăng |
| Giao diện lưới, Excel, biểu đồ | `Utils/GiaoDien.cs`, `Utils/XuatExcel.cs`, `Utils/BieuDoCot.cs` | Nguyên | Đăng |
| Khách hàng, lịch sử | `FormKhachHang`, `FormLichSuKhach`, `Services/KhachHangService.cs`, `ItemKhachHang`, `DTO/KhachHangDTO.cs`, `Utils/KiemTra.cs` | Khánh | Nguyên |
| Đặt / nhận / hủy phòng | `FormDatPhong`, `FormNhanPhong`, `Services/DatPhongService.cs`, `ItemDatPhong`, `ItemChiTietDatPhong` | Khánh | Đăng |
| Thống kê khách hàng | `FormThongKeKhachHang`, `Services/ThongKeKhachHangService.cs` | Khánh | Đăng |
| Sao lưu / phục hồi | `FormSaoLuu`, `Services/SaoLuuService.cs` | Khánh | Nguyên |
| Hằng số & hiển thị trạng thái | `Utils/HangSo.cs`, `Utils/HienThi.cs` | dùng chung | cả nhóm |
| CSDL | `Database/QuanLyKhachSan.sql`, `Models/MyDbContext.cs` | Đăng (bảng NV, DV, SDDV, HĐ), Nguyên (LP, P), Khánh (KH, DP, CTDP) | cả nhóm |

Người dự phòng được chọn sao cho **mỗi người dự phòng đúng các module có phụ thuộc với phần của mình** (ví dụ Khánh dự phòng phòng/tìm phòng vì `TaoDatPhong` gọi `TimPhongTrong`; Đăng dự phòng đặt phòng vì hóa đơn đọc `ChiTietDatPhong`).

## 2. Kiến thức nền chung – cả 3 người bắt buộc nắm

| # | Chủ đề | Đọc ở đâu | Tự kiểm tra |
|---|---|---|---|
| 1 | Chương trình chạy từ `Program.Main` → `FormLogin` → `FormMain` → `MoManHinh` | `02_SYSTEM_FLOW.md` mục 1–5 | Vẽ lại sơ đồ khởi động không nhìn tài liệu |
| 2 | Mẫu Form → Service → `MyDbContext`; `using var db` | `02_SYSTEM_FLOW.md` mục 3, 6 | Giải thích 1 lần bấm nút "Thêm" đi qua những hàm nào |
| 3 | `NghiepVuException` + `ThongBao.XuLyLoi` | `02_SYSTEM_FLOW.md` mục 8 | Nói được 4 nhánh của `XuLyLoi` |
| 4 | ERD 9 bảng, vì sao có `ChiTietDatPhong`, vì sao lưu `DonGia` | `04_DATABASE_DESIGN.md` | Vẽ ERD trên giấy |
| 5 | Máy trạng thái phiếu đặt + phòng | `02_SYSTEM_FLOW.md` mục 10 | Kể mọi đường chuyển trạng thái và hàm thực hiện |
| 6 | 3 transaction + `sp_getapplock` | `02_SYSTEM_FLOW.md` mục 9 | Giải thích tình huống 2 lễ tân đặt cùng phòng |
| 7 | Công thức hóa đơn, `TinhTien.SoDem` | `02_SYSTEM_FLOW.md` mục 12 | Tự tính 1 hóa đơn mẫu bằng tay |
| 8 | Danh mục kỹ thuật LINQ | `05_TECHNICAL_CONCEPTS.md` mục 4 | Chỉ ra 1 ví dụ mỗi loại trong code |
| 9 | PBKDF2, phân quyền UI | `05_TECHNICAL_CONCEPTS.md` mục 9 | Trả lời F1, F2, A7 ở `07_DEFENSE_PREPARATION.md` |
| 10 | Những thứ **không** có (DI, interface, async...) | `07_DEFENSE_PREPARATION.md` Phụ lục 1 | Không nói sai khi bị hỏi bẫy |

## 3. Gói bàn giao theo từng người

### 3.1 Đăng (nhóm trưởng)
- **Sở hữu:** khung chương trình, đăng nhập/nhân viên, dịch vụ, trả phòng – hóa đơn, thống kê doanh thu, cấu hình & xử lý lỗi.
- **Phương thức phải giải thích được từng dòng:** `Program.Main`, `FormMain.PhanQuyen`, `FormMain.MoManHinh`, `NhanVienService.DangNhap`, `MaHoa.BamMatKhau/KiemTraMatKhau`, `ThongBao.XuLyLoi`, `ThanhToanService.TinhHoaDon/ThanhToan`, `DichVuService.ThemSuDung`, `ThongKeDoanhThuService.DoanhThuTheoThang`.
- **Phải học thêm từ người khác:** `DatPhongService.TaoDatPhong` (applock), `PhongService.TimPhongTrong` (NOT EXISTS), `PhongService.LayDanhSach` (phân trang).
- **Nhóm câu hỏi dẫn dắt khi luyện:** A, F.

### 3.2 Nguyên
- **Sở hữu:** loại phòng, phòng, sơ đồ phòng, tìm phòng trống, thống kê loại phòng, tiện ích lưới/Excel.
- **Phương thức phải giải thích được từng dòng:** `PhongService.LayDanhSach` (lọc + sắp xếp + Skip/Take), `PhongService.TimPhongTrong` (cả 2 overload), `LaySoDoPhong` (left join), `KiemTraDoiTrangThai`, `UcSoDoPhong.VeSoDo/OPhong_Click`, `ThongKePhongService.ThongKeTheoLoaiPhong` (group join, công suất), `GiaoDien.DinhDangLuoi`, `XuatExcel.TuLuoi`.
- **Phải học thêm từ người khác:** `ThanhToanService.TinhHoaDon` (group by khóa phức), `DatPhongService.NhanPhong`, `BieuDoCot.OnPaint`.
- **Nhóm câu hỏi dẫn dắt khi luyện:** C, E.

### 3.3 Khánh
- **Sở hữu:** khách hàng, đặt/nhận/hủy phòng, lịch sử khách, thống kê khách hàng, sao lưu/phục hồi, kiểm tra dữ liệu nhập.
- **Phương thức phải giải thích được từng dòng:** `KhachHangService.KiemTraHopLe` (CCCD/hộ chiếu), `DatPhongService.TaoDatPhong` (transaction + applock), `NhanPhong`, `HuyDatPhong`, `LichSuKhach` (left join + Min/Max), `LayPhongTheoPhieu`, `ThongKeKhachHangService.LuotDatTheoThang`, `SaoLuuService.PhucHoi`, `FormDatPhong.BoChonKhach` (lỗi ComboBox).
- **Phải học thêm từ người khác:** `MaHoa`, `ThongBao.XuLyLoi`, `FormMain.MoManHinh`, `PhongService.TimPhongTrong`.
- **Nhóm câu hỏi dẫn dắt khi luyện:** B, D.

## 4. Kế hoạch học chéo (cross-training)

| Buổi | Nội dung | Người trình bày | Người nghe phải làm |
|---|---|---|---|
| 1 | Khung chương trình + luồng lỗi + đăng nhập (`02` mục 1–8) | Đăng | Nguyên, Khánh tự đặt breakpoint ở `Program.Main`, `DangNhap`, `XuLyLoi` và chạy từng bước (F10/F11) |
| 2 | CSDL + đặt/nhận/hủy phòng (`04`, `03` F09–F10) | Khánh | Đăng, Nguyên mở 2 cửa sổ app thử đặt trùng phòng; giữ applock trong SSMS để thấy thông báo "đang bận" |
| 3 | Phòng, tìm phòng, sơ đồ, phân trang (`03` F03, F04, F08) | Nguyên | Đăng, Khánh dùng SQL Server Profiler hoặc `ToQueryString()` (nếu muốn) để xem SQL sinh ra từ `TimPhongTrong` |
| 4 | Trả phòng – hóa đơn – thống kê (`03` F12, F13) | Đăng | Nguyên, Khánh tự tính tay 1 hóa đơn và so với màn hình |
| 5 | Hỏi vấn đáp chéo 48 câu (`07`) | Xoay vòng | Mỗi người trả lời câu thuộc nhóm **không phải** của mình |

Quy tắc: sau mỗi buổi, người nghe **tự giải thích lại** cho người trình bày; chỉ khi nói lại đúng mới đánh dấu đã nắm.

## 5. Điểm nối giữa các phần (dễ bị hỏi, dễ làm hỏng khi sửa)

| Điểm nối | Bên gọi | Bên bị gọi | Hệ quả nếu đổi chữ ký/hành vi |
|---|---|---|---|
| Tìm phòng trống | `FormDatPhong.btnTimPhong_Click`, `DatPhongService.TaoDatPhong` (Khánh) | `PhongService.TimPhongTrong` (Nguyên) | Đặt trùng phòng hoặc không tìm thấy phòng |
| Danh sách khách đang ở | `FormTraPhong.TaiDanhSach` (Đăng) | `DatPhongService.LayDangO` (Khánh) | Màn hình trả phòng rỗng/sai cột (form ẩn cột theo tên: `SDT`, `NgayNhan`, `SoDem`, `TienCoc`, `TrangThai`, `ThoiGianDat`, `GhiChu`) |
| Phòng đang ở để gọi dịch vụ | `DichVuService.LayPhongDangO` (Đăng) | bảng `ChiTietDatPhong`/`DatPhong` (Khánh) | Gọi dịch vụ sai phòng |
| Số đêm | `ThanhToanService`, `ThongKePhongService` | `TinhTien.SoDem` (Đăng) | Hóa đơn và thống kê lệch nhau |
| Trạng thái | Mọi service/form | `Utils/HangSo.cs` + `CHECK` trong SQL | Đổi 1 nơi phải đổi cả `HangSo`, `HienThi`, script SQL |
| Mở form khách dạng hộp thoại | `FormDatPhong.btnKhachMoi_Click` | `FormKhachHang` (`Modal`, `MaKHVuaThem`) | Không tự chọn khách mới sau khi thêm |
| Đăng xuất sau phục hồi | `FormSaoLuu.btnPhucHoi_Click` | `FormMain.DangXuatHeThong` | Người dùng tiếp tục làm việc trên dữ liệu cũ đã bị thay |

## 6. Quy ước khi sửa code (giữ nguyên như nhóm đang làm)

1. Chỉ sửa file thuộc phần mình, **đặc biệt** `*.Designer.cs` (VS sinh lại dễ xung đột).
2. Thêm bảng/cột: báo cả nhóm → sửa `Database/QuanLyKhachSan.sql` + `Item*.cs` + `DbSet` trong `MyDbContext`.
3. Thêm màn hình: thêm menu trong `FormMain` (Designer + handler `MoManHinh(new FormX(), "TIÊU ĐỀ")`) và cập nhật `PhanQuyen()`.
4. Thêm trạng thái/vai trò: sửa đồng thời `HangSo.cs`, `HienThi.cs`, ràng buộc `CHECK` trong script.
5. Mọi handler mới bọc `try/catch → ThongBao.XuLyLoi`; quy tắc nghiệp vụ đặt trong service, ném `NghiepVuException`.
6. Thao tác nhiều bảng → transaction như mẫu `NhanPhong`.
7. Truy vấn minh họa LINQ → thêm chú thích `// [LINQ - ...]`.

## 7. Checklist "tôi hiểu toàn bộ hệ thống" (mỗi người tự tích)

- [ ] Kể được trình tự từ bấm F5 tới khi thấy Sơ đồ phòng, nêu tên từng hàm.
- [ ] Vẽ được ERD 9 bảng và chỉ ra 3 ràng buộc UNIQUE quan trọng.
- [ ] Giải thích `TimPhongTrong` và vì sao dùng `<`, `>`.
- [ ] Giải thích `sp_getapplock` và kết quả trả về `0`, `1`, `< 0`.
- [ ] Tính tay được 1 hóa đơn có 2 phòng, 2 dịch vụ, giảm giá, tiền cọc.
- [ ] Nói được 4 nhánh của `ThongBao.XuLyLoi`.
- [ ] Chỉ ra 1 ví dụ: join 2/3/4 bảng, left join, group by, Skip/Take, Distinct, NOT EXISTS.
- [ ] Giải thích PBKDF2 + salt + `FixedTimeEquals`.
- [ ] Liệt kê được 5 thứ dự án **không** dùng (DI, interface, repository, async, migrations).
- [ ] Liệt kê được 3 giới hạn và hướng cải tiến.
- [ ] Demo trọn kịch bản `06_SETUP_AND_EXECUTION.md` mục 4 không cần người khác nhắc.
