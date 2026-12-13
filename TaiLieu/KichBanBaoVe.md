# Kịch bản giới thiệu & demo khi bảo vệ – Hệ thống quản lý khách sạn

> Bám theo tiêu chí chấm INT1506. **Phần nhóm (4 điểm)** gồm mục 1–6, khoảng 8–10 phút. **Phần cá nhân** ở mục 7.
> Câu trong khung `>` là câu nói mẫu. Không cần học thuộc, nói lại bằng lời của mình.

---

## Chuẩn bị trước khi lên (5 phút trước giờ)

- [ ] SQL Server đang chạy. Đã chạy `Database/QuanLyKhachSan.sql` để có dữ liệu mẫu 12 tháng.
- [ ] Mở `QuanLyKhachSan.sln` bằng Visual Studio. Bấm **F5** thử một lần, ra màn hình đăng nhập là được.
- [ ] Mở sẵn file PDF tài liệu đặc tả để thầy xem.
- [ ] Nhớ tài khoản mẫu (mật khẩu đều là `123456`): `admin` (Quản lý), `letan1` (Lễ tân), `ketoan` (Kế toán), `letan3` (đã bị khóa).
- [ ] Nghĩ trước một khách để demo. Ví dụ: Nguyễn Văn An, CCCD `001203004567`, SĐT `0912000111`. **Kiểm tra CCCD này chưa có trong dữ liệu.**
- [ ] Phân vai: **Đăng** mở đầu, kiến trúc, dịch vụ, trả phòng, thống kê doanh thu. **Nguyên** phòng, tìm phòng, sơ đồ phòng. **Khánh** khách hàng, đặt phòng, nhận phòng.

---

## 1. Mở đầu (≈ 30 giây) – Đăng

> Em chào thầy. Nhóm em là nhóm 6, gồm 3 thành viên: em là Đặng Hải Đăng (nhóm trưởng), bạn Trương Nguyễn Chí Nguyên và bạn Nguyễn Văn Khánh. Đề tài của nhóm là **Hệ thống quản lý khách sạn**, viết bằng C# WinForms, kết nối SQL Server qua Entity Framework Core và dùng LINQ để truy vấn.

## 2. Bài toán (≈ 45 giây) – Đăng

> Ứng dụng dành cho một khách sạn vừa và nhỏ. Nó quản lý cả một lượt lưu trú của khách: **đặt phòng → nhận phòng → gọi dịch vụ → trả phòng, thanh toán**. Từ dữ liệu đó, chương trình thống kê doanh thu, công suất phòng và khách hàng thân thiết.
>
> Có 3 vai trò: **Quản lý** dùng được tất cả; **Lễ tân** làm khách hàng, đặt, nhận phòng, gọi dịch vụ; **Kế toán** làm thanh toán và xem thống kê. Menu tự ẩn hoặc hiện theo vai trò của người đăng nhập.
>
> Phạm vi: một khách sạn, nhân viên dùng chung một CSDL. Nhóm em không làm đặt phòng trực tuyến, thanh toán điện tử, quản lý kho hay tính lương.

## 3. Kiến trúc & CSDL (≈ 1 phút) – Đăng

*(Có thể mở Hình 2.1 và Hình 4.1 trong tài liệu đặc tả để chỉ vào.)*

> Chương trình chia **3 tầng** trong một project:
> - **Forms** là giao diện: chỉ hiện dữ liệu, nhận thao tác và gọi Service.
> - **Services** là nghiệp vụ: kiểm tra dữ liệu, viết truy vấn LINQ, dùng transaction.
> - **Models** gồm `MyDbContext` và 9 lớp `Item…`, ánh xạ sang 9 bảng SQL Server bằng EF Core.
>
> Ngoài ra có **DTO** là các lớp dữ liệu để hiển thị lên lưới, và **Utils** là phần dùng chung: thông báo, kiểm tra nhập, mã hóa mật khẩu, phiên đăng nhập.
>
> CSDL có **9 bảng, 9 khóa ngoại**. Bảng `ChiTietDatPhong` tách quan hệ nhiều–nhiều giữa phiếu đặt và phòng, nên một phiếu đặt được nhiều phòng.

## 4. Demo 5 nhóm chức năng (≈ 5–6 phút)

Làm **một lượt khách trọn vẹn** để thầy thấy dữ liệu nhất quán giữa các màn hình.

| Bước | Người | Đăng nhập | Thao tác | Câu nói / điều cần chỉ ra |
|---|---|---|---|---|
| 0 | Đăng | `letan3` | Đăng nhập (gõ đúng mật khẩu `123456`) | Báo **"Tài khoản đã bị khóa"**. *"Mật khẩu được băm SHA-256, tài khoản nghỉ việc thì khóa chứ không xóa."* |
| 1 | Đăng | `admin` | Đăng nhập → màn hình chính | *"Quản lý thấy đủ menu. Lát nữa Lễ tân đăng nhập sẽ không thấy menu Nhân viên, Thống kê."* |
| 2 | Nguyên | admin | **Phòng**: lọc theo loại, trạng thái; sắp xếp; chuyển trang | **Nhóm 1 – Dữ liệu chính.** *"Lưới 8 cột, lọc nhiều điều kiện, phân trang bằng Skip/Take."* |
| 3 | Nguyên | admin | **Loại phòng**, **Dịch vụ** (lướt qua) | **Nhóm 2 – Dữ liệu liên quan.** Thử **xóa một dịch vụ đã được gọi** → báo *"đã từng được sử dụng, không thể xóa"*. |
| 4 | Khánh | `letan1` | Đăng xuất, đăng nhập Lễ tân | Chỉ ra menu đã bị ẩn bớt. |
| 5 | Khánh | letan1 | **Khách hàng**: thêm khách, thử CCCD 11 số | Báo *"CCCD của khách Việt Nam phải gồm đúng 12 chữ số"*. Sửa lại cho đúng rồi lưu. Tìm khách theo tên/CCCD. **Nhóm 3 – Tìm kiếm, lọc.** |
| 6 | Khánh | letan1 | **Đặt phòng**: ngày nhận **hôm nay**, bấm tìm phòng trống, tick 2 phòng, nhập cọc, lưu | **Nhóm 4 – Nghiệp vụ.** *"Phòng đã có người đặt trùng ngày sẽ không hiện ra. Một phiếu đặt được nhiều phòng."* |
| 7 | Khánh | letan1 | **Nhận phòng** phiếu vừa đặt | Phiếu chuyển sang "Đang ở". *"Lúc đặt, phòng vẫn để Trống; chỉ khi nhận phòng mới chuyển sang Đang ở. Chưa đến ngày nhận thì không cho nhận."* |
| 8 | Nguyên | letan1 | **Sơ đồ phòng** | 2 phòng vừa nhận đã chuyển **đỏ**. Giải thích màu: xanh lá trống, đỏ đang ở, cam đang dọn, xám bảo trì. |
| 9 | Đăng | letan1 | **Gọi dịch vụ**: chọn phòng đang ở, gọi 2 suất | *"Đơn giá được chép sang lúc gọi, đổi bảng giá sau cũng không làm sai hóa đơn."* |
| 10 | Đăng | `ketoan` | **Trả phòng**: chọn phiếu, nhập giảm giá, thanh toán, in hóa đơn | *"Tiền phòng + dịch vụ − giảm giá − cọc. Bốn việc chạy trong **một transaction**: ghi giờ trả, phòng sang Đang dọn, phiếu sang Đã trả, tạo hóa đơn. Lỗi ở bước nào thì hủy hết."* Mở lại Sơ đồ phòng: 2 phòng chuyển **cam** (Đang dọn). *"Tài khoản Kế toán chỉ xem; Lễ tân bấm vào phòng → \"Đã dọn xong\" thì phòng về Trống."* |
| 11 | Đăng | ketoan | **Thống kê doanh thu** theo năm | **Nhóm 5 – Thống kê.** *"GroupBy theo tháng + Sum; hóa đơn vừa lập đã được cộng vào tháng này."* Bấm **Xuất Excel**, lưu file rồi mở cho thầy xem: *"Xuất đúng bảng của tab đang mở, số tiền ghi dạng số nên vẫn SUM được, dùng thư viện ClosedXML."* |
| 12 | Nguyên, Khánh | ketoan | Thống kê theo loại phòng; thống kê khách hàng | Công suất phòng; top khách hàng, lượt đặt/hủy theo tháng. |

> 💡 **Nếu bị hỏi giờ hoặc chương trình lỗi giữa chừng:** đừng sửa vội. Nói *"Em xin phép chuyển sang bước tiếp theo"*, rồi demo phần còn lại.

## 5. Kỹ thuật lập trình (≈ 1 phút) – mỗi người một ý

> - **LINQ:** chương trình có hơn 30 truy vấn, chỗ nào cũng có chú thích `[LINQ - …]`. Có đủ lọc (Where), sắp xếp (OrderBy), chọn (Select ra DTO), liên kết bảng (join 2–4 bảng, left join) và nhóm để thống kê (GroupBy + Sum/Count). *(Bấm Ctrl+Shift+F tìm `[LINQ` để thầy thấy danh sách.)*
> - **Hướng đối tượng:** mỗi bảng là một lớp Item; mỗi nghiệp vụ là một lớp Service; phần dùng chung nằm trong lớp static ở Utils.
> - **Kiểm tra đầu vào:** Service kiểm tra trước khi lưu: bắt buộc, độ dài, định dạng CCCD/SĐT/email, ngày trả sau ngày nhận, tiền cọc không vượt tiền phòng…
> - **Xử lý ngoại lệ:** sai thì Service `throw`; Form bọc `try/catch` và gọi `ThongBao.XuLyLoi`: lỗi SQL thì báo lỗi CSDL, lỗi nhập liệu thì hiện câu cảnh báo, chương trình không bị dừng.

## 6. Tài liệu & kết (≈ 30 giây) – Đăng

> Tài liệu đặc tả của nhóm dài 15 trang, gồm: kiến trúc, sơ đồ quan hệ CSDL, ảnh giao diện, 3 sơ đồ luồng xử lý (đặt phòng, trả phòng, trạng thái phiếu) và ví dụ LINQ.
>
> Hướng phát triển: đặt phòng trực tuyến, thanh toán điện tử, quản lý kho và tính lương. Em xin hết phần giới thiệu, mời thầy đặt câu hỏi.

---

## 7. Phần cá nhân – Đăng (tiêu chí 4: trình diễn phần mình làm + chỉ ra mã nguồn)

> Phần em phụ trách gồm 4 bảng: **NhanVien, DichVu, SuDungDichVu, HoaDon**, cùng các chức năng đăng nhập – phân quyền, màn hình chính, nhân viên, dịch vụ, gọi dịch vụ, trả phòng – hóa đơn và thống kê doanh thu.

Mở file trong Solution Explorer theo thứ tự này:

| Chức năng | Mở file | Chỉ vào |
|---|---|---|
| Đăng nhập | `Services/NhanVienService.cs` → `DangNhap` | `FirstOrDefault`, so mật khẩu đã băm, kiểm tra tài khoản bị khóa |
| Phân quyền | `Forms/FormMain.cs` | các dòng `mnu….Visible = admin / leTan / keToan` |
| Nhân viên | `NhanVienService.cs` → `LayDanhSach`, `Sua`, `Xoa` | lọc + đếm số phiếu đã lập; không tự khóa mình; đã lập phiếu thì không xóa |
| Gọi dịch vụ | `Services/DichVuService.cs` → `LayPhongDangO`, `ThemSuDung` | join 4 bảng; chép đơn giá lúc gọi |
| Trả phòng | `Services/ThanhToanService.cs` → `TinhHoaDon`, `ThanhToan` | join 3 bảng + GroupBy gộp dòng dịch vụ; `BeginTransaction` … `Commit` |
| Thống kê | `Services/ThongKeDoanhThuService.cs` | `GroupBy(h => h.NgayLap.Month)` + `Sum`; bù đủ 12 tháng |
| Xuất Excel | `Utils/XuatExcel.cs`, `FormThongKeDoanhThu.btnXuatExcel_Click` | `HoiVaXuat` mở hộp thoại lưu; `TuLuoi` đọc lưới, ghi từng ô, `SaveAs` |
| In hóa đơn | `Forms/FormTraPhong.cs` → `InHoaDon`, `VeHoaDon` | `PrintPage += VeHoaDon`; vẽ bằng `DrawString`, con trỏ dòng `y` |

Hai phần còn lại của điểm cá nhân:
- **Giải thích đoạn mã:** dùng `HocPhan_Dang.html`.
- **Sửa code tại chỗ:** dùng `LuyenSuaCode_Dang.md`.

---

## Những điều KHÔNG được nói (vì code hiện tại không có)

- Không nói "có **sao lưu / phục hồi** dữ liệu", "có **biểu đồ**": các chức năng này **không có** trong code hiện tại.
- Xuất Excel **chỉ có ở màn hình Thống kê doanh thu** (nút "Xuất Excel"), không có ở các màn hình khác.
- Không nói "Service ném `NghiepVuException`": code dùng `Exception` thường.
- Không nói "có form Sao lưu" (`FormSaoLuu` không tồn tại).

> README và file `TaiLieu_OnBaoVe_QuanLyKhachSan_v2.docx` vẫn còn ghi mấy mục trên. Nếu thầy mở README thì sẽ thấy lệch với code, nên cần sửa lại README trước hôm bảo vệ.
