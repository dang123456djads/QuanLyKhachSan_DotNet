# Tài liệu dự án Quản lý khách sạn – Chỉ mục

Bộ tài liệu kỹ thuật được viết từ việc đọc trực tiếp mã nguồn (`QuanLyKhachSan/`) và script CSDL (`Database/QuanLyKhachSan.sql`). Không có chức năng, công nghệ hay luồng xử lý nào được suy đoán thêm; những gì **chưa cài đặt** đều được ghi rõ.

## Danh sách tài liệu

| File | Nội dung | Khi nào đọc |
|---|---|---|
| [ANALYSIS_REPORT.md](ANALYSIS_REPORT.md) | Kết quả khảo sát: công nghệ, thống kê mã nguồn, những gì **có** và **không có**, rủi ro | Đọc đầu tiên để có bức tranh chung |
| [00_PROJECT_OVERVIEW.md](00_PROJECT_OVERVIEW.md) | Dự án giải quyết bài toán gì, công nghệ, vai trò, phạm vi chức năng | Trước khi đọc code |
| [01_PROJECT_STRUCTURE.md](01_PROJECT_STRUCTURE.md) | Cây thư mục, trách nhiệm từng file, sơ đồ phụ thuộc tầng, quy ước đặt tên | Khi cần tìm "code nằm ở đâu" |
| [02_SYSTEM_FLOW.md](02_SYSTEM_FLOW.md) | **Quan trọng nhất**: khởi động, kết nối CSDL, đăng nhập, điều hướng, vòng đời 1 thao tác, luồng dữ liệu, luồng lỗi, transaction, máy trạng thái, công thức tính tiền | Đọc kỹ, đọc lại nhiều lần |
| [03_FEATURE_FLOWS.md](03_FEATURE_FLOWS.md) | 15 chức năng × 10 mục (mục đích → sequence diagram → quy tắc → lỗi → ghi chú bảo vệ) | Khi cần hiểu sâu 1 chức năng |
| [04_DATABASE_DESIGN.md](04_DATABASE_DESIGN.md) | ERD, chi tiết 9 bảng và ràng buộc, quyết định thiết kế, ánh xạ EF Core, dữ liệu mẫu | Khi bị hỏi về CSDL |
| [05_TECHNICAL_CONCEPTS.md](05_TECHNICAL_CONCEPTS.md) | WinForms, data binding, EF Core, danh mục LINQ, OOP, C# hiện đại, ngoại lệ, transaction, bảo mật, GDI+ | Ôn lý thuyết gắn với code |
| [06_SETUP_AND_EXECUTION.md](06_SETUP_AND_EXECUTION.md) | Cài đặt, cấu hình, chạy, smoke test, kịch bản demo, xử lý sự cố | Trước khi chạy/demo |
| [07_DEFENSE_PREPARATION.md](07_DEFENSE_PREPARATION.md) | 48 câu hỏi bảo vệ (nhóm A–F) + trả lời + vị trí code + câu hỏi tiếp theo; những điều không được nói sai | Luyện bảo vệ |
| [08_TEAM_HANDOVER.md](08_TEAM_HANDOVER.md) | Bản đồ module, chủ sở hữu + người dự phòng, kế hoạch học chéo, điểm nối, checklist hiểu toàn bộ | Phân công học trong nhóm |

## Thứ tự đọc đề xuất

```
Lần 1 (2 giờ):  README → ANALYSIS_REPORT → 00 → 01 → 02
Lần 2 (3 giờ):  03 (đọc kèm mở code trong Visual Studio) → 04
Lần 3 (2 giờ):  05 → 06 (tự chạy kịch bản demo)
Trước bảo vệ:   07 (trả lời to từng câu) → 08 (checklist)
```

Lộ trình theo người:

| Thành viên | Đọc kỹ thêm |
|---|---|
| Đăng | `03` F01, F02, F06, F11, F12, F13 (doanh thu); `07` nhóm A, F |
| Nguyên | `03` F03, F04, F05, F08, F13 (loại phòng), F15; `07` nhóm C, E |
| Khánh | `03` F07, F09, F10, F13 (khách hàng), F14; `07` nhóm B, D |

Sau đó **mỗi người đọc phần của hai người còn lại** theo kế hoạch ở `08_TEAM_HANDOVER.md` mục 4.

## Quy ước trong tài liệu

- Đường dẫn tính từ thư mục gốc solution `D:\BTL_DotNet\QuanLyKhachSan\`; trong các bảng theo thư mục, tên file ngắn (ví dụ `PhongService.cs`) nằm trong thư mục được nêu ở tiêu đề bảng.
- Trích dẫn dạng `Lớp.PhươngThức` (ví dụ `DatPhongService.TaoDatPhong`); số trong ngoặc (ví dụ `(67)`) là số dòng khai báo phương thức tại thời điểm viết tài liệu.
- Đoạn code trong tài liệu được chép từ mã nguồn thật.
- Ba nhãn trạng thái: **Đã cài đặt** (có trong code), **Chưa cài đặt** (không có trong code), **Có thể cải tiến** (đề xuất).
- Sơ đồ dùng Mermaid (xem được trên GitHub, VS Code có extension Mermaid, hoặc https://mermaid.live).

## Kiểm tra chất lượng đã thực hiện (QA)

| Hạng mục | Cách kiểm | Kết quả |
|---|---|---|
| Đường dẫn file được trích dẫn | Script quét mọi `` `...cs/.sql/.json` `` và kiểm tra tồn tại | 110 đường dẫn, tất cả tồn tại (trừ tên mẫu `FormX.cs`, `X.cs` dùng để minh họa) |
| Tên `Lớp.PhươngThức` | Script đối chiếu 64 tham chiếu với mã nguồn | Khớp toàn bộ |
| Cú pháp Mermaid | `mermaid.parse` (mermaid 11) cho từng khối | 25/25 sơ đồ hợp lệ |
| Số liệu nhất quán | Đếm lại: 39 chú thích `[LINQ`, 19 form, 21 DTO, 9 bảng, 15 chức năng, 48 câu hỏi | Khớp giữa các file |
| Mã nguồn nghiệp vụ | Không sửa bất kỳ file nào trong `QuanLyKhachSan/` hay `Database/` | Đúng |

Tài liệu phản ánh mã nguồn tại ngày 07/12/2026. Khi code thay đổi (đặc biệt số dòng), cần cập nhật lại các file liên quan.
