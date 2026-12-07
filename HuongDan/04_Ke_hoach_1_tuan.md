# Kế hoạch 7 ngày – BTL .NET Quản lý khách sạn

Nhóm: **Đăng** (nhóm trưởng), **Nguyên**, **Khánh**. Kế hoạch gốc 7 tuần (Tài liệu 0, mục 6) được nén vào **7 ngày**.

## 0. Vì sao làm kịp trong 1 tuần

- Đã có sẵn **project mẫu chạy được** (`D:\BTL_DotNet\QuanLyKhachSan`), gồm đủ Form, Designer, Service, DTO, script SQL.
- Đã có sẵn **tài liệu đặc tả** (`TaiLieu\TaiLieuDacTa_QuanLyKhachSan.docx`).
- Tài liệu cá nhân 01/02/03 có code của từng bước.

Vì vậy mỗi bước **không phải gõ từ đầu**. Mỗi bước gồm:

1. Chép code của bước đó (từ tài liệu hoặc project mẫu) vào repo DotNetApp.
2. Build, chạy, tick checklist trên thẻ Trello.
3. **Đọc hiểu** code vừa chép. Khi bảo vệ, thầy hỏi chính phần đó.
4. Commit, push, mở PR.

Thời gian của mỗi bước còn khoảng **1/3 so với ước tính gốc**.

### Quy tắc khi chép từ project mẫu

| Loại file | Cách làm |
|---|---|
| `Forms/*.cs` + `*.Designer.cs` của bước | Chép **nguyên cặp file** |
| `Services/*.cs`, `DTO/*.cs` | Chép **dần theo bước**: chỉ thêm các hàm/lớp mà bước đó nói tới. Ví dụ `NhanVienService`: Bước 5 chỉ có `DangNhap`, Bước 7 thêm CRUD, Bước 8 thêm `DoiMatKhau` |
| `FormMain.cs`, `Program.cs`, `Database/QuanLyKhachSan.sql` | **Làm theo code trong tài liệu**, KHÔNG chép nguyên file. File mẫu tham chiếu tới Form chưa có, nên sẽ không build được |

### 5 luật để không bị kẹt

1. **Sáng nào cũng** `git checkout develop && git pull`, rồi `git merge develop` vào nhánh đang làm.
2. PR mở ra thì **duyệt trong vòng 2 giờ**, không để qua đêm. Người duyệt: Đăng duyệt PR của Nguyên, Khánh; Nguyên duyệt PR của Đăng.
3. Mỗi bước một commit, **mỗi 1–2 bước một PR**. Không dồn cả ngày vào một PR to.
4. Bước có 🔴 trên Trello thì làm **trước**, vì người khác đang chờ.
5. Tối mỗi ngày **họp 15 phút** (Zalo/Meet): ai xong gì, mai làm gì, đang kẹt ở đâu.

---

## 1. Lịch tổng quát

| Ngày | Đăng | Nguyên | Khánh | Mốc cuối ngày |
|---|---|---|---|---|
| **1** | GĐ0: Bước 1→6 | Cài máy, đọc tài liệu → Bước 1, 2, 3 | Cài máy, đọc tài liệu → Bước 1, **2**, **4** | tag `v0.1-nen-tang`; có `XuatExcel` + dữ liệu mẫu trên `develop` |
| **2** | Bước 7, 8, 9, **10** | Bước 4, **6**, 7 | Bước 3, 5, 6 | Có `TimPhongTrong`, `LichSuKhach` trên `develop` |
| **3** | Bước 11, **12**, 13 | Bước **8**, 5, 10 | Bước 7, 8 | Có `FormKhachHang`, `TinhTien` trên `develop` |
| **4** | Bước 14, **15** | Bước 9, 11 | Bước 9, 10 | Đủ mọi chức năng (chưa tích hợp) |
| **5** | Bước 16 (tích hợp, tag `v0.9`) → kiểm thử chéo, sửa lỗi | Kiểm thử phần Khánh, sửa lỗi; Bước 12 *(nếu dư giờ)* | Kiểm thử phần Đăng, sửa lỗi | Luồng đặt → nhận → dịch vụ → trả phòng chạy trọn, không còn lỗi nặng |
| **6** | Tài liệu: bìa, Mục 1, 2, ghép → **Bước 17** (`v1.0`, Publish) | Tài liệu Mục 4 | Tài liệu Mục 3, 5 | Hồ sơ nộp đủ, chạy được trên máy thứ hai |
| **7** | Chuẩn bị bảo vệ, tập demo cả nhóm, nộp | Chuẩn bị bảo vệ | Chuẩn bị bảo vệ | **Nộp bài** |

Số bước ghi theo tài liệu cá nhân của từng người (01_Dang, 02_Nguyen, 03_Khanh). Số **in đậm** là bước người khác đang chờ.

### Thứ tự chung #01–#49 (trùng với số trên thẻ Trello)

Mỗi thẻ Trello có một số **#NN không trùng nhau**: đó là thứ tự lượt làm của cả nhóm. Mỗi người luôn làm thẻ **của mình có số nhỏ nhất** chưa xong. "Bước N" trong tên thẻ chỉ để tra tài liệu Word.

| # | Ngày | Người | Việc |
|---|---|---|---|
| 01 | 1 | Đăng | Mời Nguyên, Khánh vào repo + Branch protection |
| 02 | 1 | Cả nhóm | Cài môi trường |
| 03 | 1 | Cả nhóm | Đọc Tài liệu 0 |
| 04 | 1 | Đăng | Bước 1 – Solution, project, NuGet |
| 05 | 1 | Đăng | Bước 2 – Script SQL 9 bảng |
| 06 | 1 | Đăng | Bước 3 – 9 entity + `MyDbContext` |
| 07 | 1 | Đăng | Bước 4 – Utils + khung DTO |
| 08 | 1 | Đăng | Bước 5 – Đăng nhập |
| 09 | 1 | Đăng | Bước 6 – `FormMain`, phân quyền, tag `v0.1` |
| 10 | 1 | Nguyên | Bước 1 – Lấy code, chạy SQL |
| 11 | 1 | Khánh | Bước 1 – Lấy code, chạy SQL |
| 12 | 1 | Khánh | 🔴 Bước 2 – Xuất Excel |
| 13 | 1 | Nguyên | Bước 2 – Service loại phòng |
| 14 | 1 | Khánh | 🔴 Bước 4 – Dữ liệu mẫu 12 tháng |
| 15 | 1 | Nguyên | Bước 3 – Form loại phòng |
| 16 | 2 | Đăng | Bước 7 – Quản lý nhân viên |
| 17 | 2 | Nguyên | Bước 4 – Service phòng |
| 18 | 2 | Khánh | Bước 3 – Biểu đồ cột |
| 19 | 2 | Nguyên | 🔴 Bước 6 – Tìm phòng trống |
| 20 | 2 | Đăng | Bước 8 – Đổi mật khẩu |
| 21 | 2 | Khánh | Bước 5 – Service dịch vụ |
| 22 | 2 | Nguyên | Bước 7 – Service khách hàng |
| 23 | 2 | Khánh | Bước 6 – Form dịch vụ |
| 24 | 2 | Đăng | Bước 9 – Nối menu (làm tiếp mỗi khi có PR mới) |
| 25 | 2 | Đăng | 🔴 Bước 10 – Đọc phiếu đặt (`LichSuKhach`) |
| 26 | 3 | Nguyên | 🔴 Bước 8 – Form khách hàng |
| 27 | 3 | Đăng | Bước 11 – Nhận phòng, hủy phiếu |
| 28 | 3 | Khánh | Bước 7 – Gọi dịch vụ |
| 29 | 3 | Đăng | 🔴 Bước 12 – Tính hóa đơn (`TinhTien`) |
| 30 | 3 | Nguyên | Bước 5 – Form phòng |
| 31 | 3 | Khánh | Bước 8 – Thống kê doanh thu |
| 32 | 3 | Đăng | Bước 13 – Thanh toán, trả phòng |
| 33 | 3 | Nguyên | Bước 10 – Nối nút Xuất Excel |
| 34 | 4 | Đăng | Bước 14 – In hóa đơn |
| 35 | 4 | Nguyên | Bước 9 – Sơ đồ phòng |
| 36 | 4 | Khánh | Bước 9 – Thống kê khách hàng |
| 37 | 4 | Đăng | Bước 15 – Đặt phòng |
| 38 | 4 | Nguyên | Bước 11 – Lịch sử lưu trú |
| 39 | 4 | Khánh | Bước 10 – Thống kê loại phòng |
| 40 | 5 | Đăng | Bước 16 – Tích hợp, tag `v0.9` |
| 41 | 5 | Nguyên | Bước 12 – Sao lưu *(bỏ được)* |
| 42 | 5 | Cả nhóm | Kiểm thử chéo |
| 43 | 6 | Đăng | Tài liệu: bìa, Mục 1, 2, ghép |
| 44 | 6 | Nguyên | Tài liệu: Mục 4 |
| 45 | 6 | Khánh | Tài liệu: Mục 3, 5 |
| 46 | 6 | Đăng | Bước 17 – `v1.0`, Publish, nộp |
| 47 | 7 | Đăng | Chuẩn bị bảo vệ |
| 48 | 7 | Nguyên | Chuẩn bị bảo vệ |
| 49 | 7 | Khánh | Chuẩn bị bảo vệ |

---

## 2. Chi tiết từng ngày, theo thứ tự

### Ngày 1 – Nền tảng

**Đăng** (cả ngày, càng sớm càng tốt):

1. **8h:** mời Nguyên, Khánh vào repo DotNetApp (Settings → Collaborators). Mời vào board Trello (Share).
2. **8h:** nén thư mục `D:\BTL_DotNet\QuanLyKhachSan`, gửi cho 2 bạn qua Drive/Zalo. Đây là project mẫu để chép.
3. Bước 1 – Solution, project WinForms .NET 10, NuGet, `appsettings.json`. Push `main`, tạo nhánh `develop`.
4. Bước 2 – Script SQL 9 bảng + danh mục (phần của Đăng trong file SQL).
5. Bước 3 – 9 entity + `MyDbContext`.
6. Bước 4 – Utils + khung DTO.
7. Bước 5 – Đăng nhập.
8. Bước 6 – `FormMain` + phân quyền. Merge vào `develop`, gắn tag **`v0.1-nen-tang`**, **nhắn nhóm ngay** (mục tiêu: trước 15h).
9. Bật Branch protection cho `main`, `develop`.
10. Tối: duyệt PR của Khánh (Excel, dữ liệu mẫu) và của Nguyên (loại phòng).

**Nguyên:**

1. Sáng: cài VS 2026, .NET 10, SQL Server Express (instance `SQLEXPRESS`), SSMS, Git.
2. Đọc Tài liệu 0 (mục 4, 5, 7) và phần đầu 02_Nguyen.
3. Mở project mẫu, chạy thử để biết sản phẩm cuối trông thế nào.
4. *Sau khi có tag `v0.1`:*
   - Bước 1 – clone, chạy SQL, đăng nhập `admin/123456`.
   - Bước 2 – Service loại phòng.
   - Bước 3 – Form loại phòng.
   - PR.

**Khánh:**

1. Sáng: cài môi trường, đọc tài liệu, chạy thử project mẫu.
2. *Sau khi có tag `v0.1`:*
   - Bước 1 – clone, chạy SQL.
   - 🔴 Bước 2 – `XuatExcel`. **PR ngay**, vì Đăng và Nguyên cần dùng.
   - 🔴 Bước 4 – Dữ liệu mẫu 12 tháng + khách đang ở. **PR ngay**, vì cả nhóm cần dữ liệu này để test.

### Ngày 2 – Danh mục

**Đăng:**

1. Bước 7 – Quản lý nhân viên.
2. Bước 8 – Đổi mật khẩu.
3. Bước 9 – Nối menu cho Form loại phòng (Nguyên), sau đó cho mỗi Form mới merge (15 phút/lần).
4. 🔴 Bước 10 – Đọc danh sách phiếu đặt, gồm cả `LichSuKhach`. Nguyên cần hàm này ở Ngày 4. **PR cuối ngày.**

**Nguyên:**

1. Bước 4 – Service phòng (lọc, sắp xếp, phân trang).
2. 🔴 Bước 6 – **Tìm phòng trống**. **PR ngay**, Đăng cần.
3. Bước 7 – Service khách hàng.

*Đổi thứ tự so với tài liệu: làm Bước 6, 7 trước Bước 5 vì Đăng đang chờ.*

**Khánh:**

1. Bước 3 – Biểu đồ cột.
2. Bước 5 – Service dịch vụ.
3. Bước 6 – Form dịch vụ. PR.

### Ngày 3 – Nghiệp vụ (phần 1)

**Đăng:**

1. Bước 11 – Nhận phòng, hủy phiếu. Dùng dữ liệu "đang ở/đã đặt" của Khánh.
2. 🔴 Bước 12 – Tính hóa đơn tạm (`TinhTien`). **PR ngay**, Khánh cần cho thống kê phòng.
3. Bước 13 – Thanh toán + trả phòng (transaction).

**Nguyên:**

1. 🔴 Bước 8 – **Form khách hàng**. **PR buổi sáng**, Đăng cần cho đặt phòng.
2. Bước 5 – Form phòng + phân trang.
3. Bước 10 – Nối nút Xuất Excel vào 3 Form.

**Khánh:**

1. Bước 7 – Gọi dịch vụ cho phòng đang ở.
2. Bước 8 – Thống kê doanh thu.

### Ngày 4 – Nghiệp vụ (phần 2) + thống kê

**Đăng:**

1. Bước 14 – In hóa đơn.
2. Bước 15 – **Đặt phòng** (transaction, chặn trùng lịch). Lúc này đã có `TimPhongTrong` + `FormKhachHang` của Nguyên.

**Nguyên:**

1. Bước 9 – Sơ đồ phòng (trang chủ).
2. Bước 11 – Lịch sử lưu trú (dùng `LichSuKhach` của Đăng).

**Khánh:**

1. Bước 9 – Thống kê khách hàng.
2. Bước 10 – Thống kê theo loại phòng (cần `TinhTien` đã merge ở Ngày 3).
3. PR "3 màn hình thống kê".

### Ngày 5 – Tích hợp + kiểm thử chéo

**Sáng – Đăng:** Bước 16.

1. Merge mọi PR.
2. Nối hết menu.
3. Chạy trọn luồng **đăng nhập → sơ đồ phòng → đặt → nhận → gọi dịch vụ → trả phòng → hóa đơn → thống kê → Excel**.
4. Gắn tag **`v0.9-tich-hop`**.

**Sáng – Nguyên, Khánh:** sửa lỗi Đăng báo khi tích hợp. Nguyên làm Bước 12 – Sao lưu, **chỉ khi dư giờ** (chức năng đề xuất, bỏ được).

**Chiều – cả nhóm kiểm thử chéo** trên `develop`:

| Người thử | Thử phần của | Thử những gì |
|---|---|---|
| Đăng | Nguyên | Loại phòng, phòng, tìm phòng, khách hàng, sơ đồ, lịch sử |
| Nguyên | Khánh | Dịch vụ, gọi dịch vụ, 3 thống kê, Excel |
| Khánh | Đăng | Đăng nhập, phân quyền, nhân viên, đặt/nhận/trả phòng, hóa đơn |

Gặp lỗi thì ghi **Issue trên GitHub**, gán người phụ trách. Tối: người phụ trách sửa và PR.

### Ngày 6 – Tài liệu + phát hành

Tài liệu đặc tả **đã có sẵn** (`TaiLieu\TaiLieuDacTa_QuanLyKhachSan.docx`). Không viết lại từ đầu.

Mỗi người **đọc và sửa phần của mình** cho khớp chương trình thật, rồi **chụp lại ảnh** từ bản của nhóm.

**Đăng:**

1. Gửi file tài liệu cho 2 bạn (sáng).
2. Sửa bìa, bảng thành viên + MSSV, Mục 1 – Giới thiệu, Mục 2 – Kiến trúc, 2 flowchart.
3. Chiều: nhận phần của 2 bạn, ghép, cập nhật mục lục, kiểm tra 10–15 trang.
4. Bước 17:
   - Merge `develop → main`, tag **`v1.0`**.
   - Publish self-contained win-x64 vào `3_Publish`.
   - **Chạy thử trên máy Nguyên hoặc Khánh.**
   - Xếp đủ 4 thư mục nộp (Tài liệu 0, mục 6.3).

**Nguyên:** Mục 4 – Thiết kế CSDL (4.1 ERD, 4.2 danh sách bảng, 4.3 trường + ràng buộc, 4.4 các bảng phối hợp). Gửi Đăng **trước 14h**.

**Khánh:** gửi Đăng **trước 14h**:

- Mục 3 – Chức năng: bảng chức năng, 5–6 ảnh giao diện, chèn flowchart của Đăng, bảng LINQ + 2 truy vấn tiêu biểu.
- Mục 5 – Hướng dẫn cài đặt.

### Ngày 7 – Bảo vệ + nộp

**Sáng – mỗi người tự chuẩn bị**, theo tài liệu cá nhân:

- Mục "Chuẩn bị bảo vệ": tự trả lời 10 câu hỏi.
- Tập 2 câu "sửa tại chỗ" trên máy.
- Tick "Checklist hoàn thành".

**Chiều – tập demo cả nhóm** (30 phút):

| Người demo | Phần demo |
|---|---|
| Đăng | Giới thiệu, đăng nhập, phân quyền, luồng đặt → nhận → trả phòng, hóa đơn |
| Nguyên | Danh mục phòng, tìm phòng trống, khách hàng, sơ đồ phòng, lịch sử |
| Khánh | Dịch vụ, gọi dịch vụ, 3 thống kê + biểu đồ, Xuất Excel |

Mỗi người hỏi 2 bạn còn lại vài câu trong phần "Chuẩn bị bảo vệ".

**Tối: nộp bài.**

---

## 3. Nếu bị trễ thì bỏ gì trước

Theo thứ tự, bỏ cái trên trước:

1. Bước 12 của Nguyên – Sao lưu/phục hồi (đề xuất, không bắt buộc).
2. Bước 14 của Đăng – In hóa đơn (vẫn hiện hóa đơn trên màn hình).
3. Bước 9 của Nguyên – Sơ đồ phòng (FormMain mở thẳng danh sách phòng).

**Không được bỏ:**

- Đăng nhập + phân quyền.
- 3 danh mục: phòng, khách hàng, dịch vụ.
- Đặt → nhận → trả phòng.
- Thống kê có biểu đồ.
- Xuất Excel.
- Tối thiểu 5 truy vấn LINQ.
