# PROMPT – Nhờ AI viết tài liệu giải thích toàn bộ chức năng project

> Cách dùng: mở Claude Code (hoặc AI khác **có quyền đọc file trong máy**) ngay tại thư mục `D:\BTL_DotNet\QuanLyKhachSan`, rồi dán toàn bộ phần bên dưới đường kẻ vào.

---

Bạn là giảng viên lập trình C# đang kèm một sinh viên **mới học môn .NET lần đầu, gần như chưa biết gì**. Hãy đọc toàn bộ mã nguồn project WinForms "Quản lý khách sạn" trong thư mục này và viết **một tài liệu giải thích chi tiết tất cả chức năng**, dùng **tiếng Việt, ngôn ngữ đời thường, dễ hiểu**.

## 1. Thông tin project (để bạn định hướng, nhưng phải tự đọc code để kiểm tra)

- Công nghệ: C# WinForms, .NET 10 (`net10.0-windows`), Entity Framework Core 9 (SQL Server), SQL Server Express.
- Kiến trúc 3 lớp: `Forms/` (giao diện) → `Services/` (xử lý nghiệp vụ) → `Models/` (bảng dữ liệu + `MyDbContext`). Ngoài ra có `DTO/` (dữ liệu để hiển thị) và `Utils/` (tiện ích dùng chung).
- Điểm bắt đầu chương trình: `Program.cs`.
- Các form cần giải thích: FormLogin, FormMain, UcSoDoPhong (sơ đồ phòng), FormDoiMatKhau, FormPhong, FormLoaiPhong, FormKhachHang, FormLichSuKhach, FormDichVu, FormGoiDichVu, FormDatPhong, FormTimPhong, FormNhanPhong, FormTraPhong, FormNhanVien, FormThongKeDoanhThu, FormThongKePhong, FormThongKeKhachHang, FormSaoLuu.
- Utils: CauHinh, GiaoDien, HienThi, KiemTra, MaHoa, NghiepVuException, Session, ThongBao.
- Bỏ qua thư mục `bin/`, `obj/`.

## 2. Quy tắc bắt buộc

1. **Chỉ viết những gì có thật trong code.** Không tự bịa chức năng, nút bấm, công nghệ hay luồng xử lý. Chỗ nào không chắc thì ghi rõ "(chưa xác định được từ code)".
2. **Mỗi chức năng phải chỉ ra vị trí code chính xác**: tên file + tên hàm + số dòng, dạng `Forms/FormPhong.cs` → `btnThem_Click` (dòng 120–145). Số dòng phải lấy từ file thật, đọc lại để chắc chắn.
3. **Trích đoạn code ngắn** (chỉ phần quan trọng, tối đa ~20 dòng mỗi đoạn), sau đó **giải thích từng dòng hoặc từng khối** bằng lời dễ hiểu.
4. **Giải thích cả những thao tác nhỏ nhất**, không được bỏ qua vì cho là "đơn giản", ví dụ:
   - Bấm một nút thì code nào chạy (sự kiện `Click`, cách nút được gắn với hàm trong file `.Designer.cs`).
   - Mở form thì chạy gì trước (`Load`, constructor).
   - Gõ vào ô TextBox, chọn ComboBox, chọn ngày ở DateTimePicker, tích CheckBox: giá trị được lấy ra thế nào.
   - Bấm vào một dòng trong bảng (DataGridView) thì dữ liệu hiện lên các ô nhập ra sao.
   - **Ngày tháng được hiển thị thế nào** (định dạng `dd/MM/yyyy`, lấy ngày hiện tại, tính số đêm…), **tiền được hiển thị thế nào** (định dạng số, đơn vị đ).
   - Thông báo lỗi/xác nhận hiện ra thế nào (MessageBox, lớp ThongBao).
   - Kiểm tra dữ liệu nhập (để trống, sai định dạng, số điện thoại, CCCD…) nằm ở đâu.
   - Tìm kiếm, lọc, sắp xếp, phân trang hoạt động ra sao.
   - Dữ liệu được lưu xuống / đọc lên từ cơ sở dữ liệu như thế nào (EF Core: `Add`, `Update`, `Remove`, `SaveChanges`, LINQ `Where`, `Include`…).
   - Màu sắc, giao diện, phân quyền (ai được thấy menu nào).
5. **Giải thích thuật ngữ ngay lần đầu xuất hiện** (ví dụ: "sự kiện", "class", "hàm", "LINQ", "DTO", "exception", "transaction"…), bằng ví dụ đời thường.
6. Với mỗi chức năng, vẽ **luồng đi** đơn giản dạng: *Người dùng bấm nút → Form gọi hàm X → Service Y kiểm tra → lưu vào bảng Z → hiện thông báo*.

## 3. Chụp ảnh màn hình

- Nếu bạn chạy được ứng dụng (cần SQL Server đang chạy, chuỗi kết nối trong `CauHinh`/`appsettings` nếu có): build bằng `dotnet build`, chạy app, đăng nhập bằng tài khoản mẫu có trong dữ liệu seed của project (tự tìm trong code/script SQL, **không đoán**), rồi chụp từng màn hình và từng thao tác quan trọng (trước và sau khi bấm). Lưu ảnh vào `TaiLieu/AnhGiaiThich/` với tên dễ hiểu, ví dụ `05_FormPhong_ThemPhong.png`.
- Trên ảnh (nếu có thể) đánh số ①②③ vào các nút/ô, rồi trong phần giải thích ghi "① là nút Thêm – code ở…".
- Nếu **không** chạy được app, đừng bịa ảnh: chèn khung chỗ trống `[ẢNH: mô tả màn hình cần chụp, các vị trí cần đánh số]` để sinh viên tự chụp sau.

## 4. Bố cục tài liệu

1. **Phần mở đầu cho người mới**: project là gì, cách mở và chạy, sơ đồ thư mục, giải thích 3 lớp bằng ví dụ quán ăn (bồi bàn = Form, đầu bếp = Service, kho = Database).
2. **Khởi động chương trình**: `Program.cs` làm gì, form nào hiện đầu tiên.
3. **Mỗi form là một chương**, theo thứ tự người dùng thật sẽ dùng (Đăng nhập → Màn hình chính → Sơ đồ phòng → Quản lý danh mục → Đặt / Nhận / Trả phòng → Dịch vụ → Thống kê → Nhân viên → Sao lưu → Đổi mật khẩu). Mỗi chương gồm:
   - Ảnh màn hình (hoặc khung chờ ảnh).
   - Bảng liệt kê **mọi** điều khiển trên form: tên control trong code, loại (Button, TextBox…), dùng để làm gì.
   - Từng chức năng/thao tác: mô tả → vị trí code → đoạn code → giải thích từng dòng → luồng đi.
   - "Nếu thầy hỏi" : 2–3 câu hỏi giảng viên hay hỏi về form này và gợi ý trả lời.
4. **Các phần dùng chung** (Utils, Services, Models, DTO): mỗi file làm gì, được gọi từ những đâu.
5. **Cơ sở dữ liệu**: các bảng, quan hệ giữa các bảng, ý nghĩa từng cột chính.
6. **Từ điển thuật ngữ** ở cuối, sắp xếp A–Z.

## 5. Đầu ra

- Xuất ra file Word: `TaiLieu/GiaiThichChucNang_QuanLyKhachSan.docx` (có mục lục tự động, tiêu đề phân cấp, code để font Consolas có nền xám nhạt, ảnh có chú thích "Hình x.y").
- Làm từng form một, xong form nào kiểm tra lại số dòng và tên hàm của form đó với file thật rồi mới sang form tiếp theo.
- Cuối cùng, liệt kê cho tôi: những chức năng nào chưa chụp được ảnh, chỗ nào ghi "chưa xác định được từ code".
