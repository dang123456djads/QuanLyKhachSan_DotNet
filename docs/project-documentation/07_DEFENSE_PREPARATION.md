# 07 – Chuẩn bị bảo vệ đồ án

48 câu hỏi chia 6 nhóm (A–F). Mỗi câu gồm: **trả lời gợi ý**, **vị trí code** để mở ra chỉ cho giảng viên, và **câu hỏi tiếp theo** có thể bị hỏi.

| Nhóm | Chủ đề | Số câu | Người nên trả lời chính |
|---|---|---|---|
| [A](#a--tổng-quan--kiến-trúc) | Tổng quan & kiến trúc | 8 | Đăng |
| [B](#b--cơ-sở-dữ-liệu--entity-framework-core) | CSDL & EF Core | 8 | Khánh |
| [C](#c--linq) | LINQ | 8 | Nguyên |
| [D](#d--nghiệp-vụ--luồng-xử-lý) | Nghiệp vụ & luồng xử lý | 10 | Khánh + Đăng |
| [E](#e--oop-c-và-winforms) | OOP, C#, WinForms | 6 | Nguyên |
| [F](#f--bảo-mật-lỗi-đồng-thời-cải-tiến) | Bảo mật, lỗi, đồng thời, cải tiến | 8 | Đăng |

> Nguyên tắc: **mọi thành viên phải trả lời được mọi câu** (xem `08_TEAM_HANDOVER.md`). Cột "người trả lời chính" chỉ để phân vai khi luyện tập.

---

## A – Tổng quan & kiến trúc

**A1. Ứng dụng của nhóm làm gì? Ai dùng?**
- *Trả lời:* Ứng dụng desktop WinForms cho nhân viên khách sạn quản lý vòng đời lưu trú: khách hàng → tìm phòng → đặt → nhận → gọi dịch vụ → trả phòng & thanh toán → thống kê. 3 vai trò: Quản lý (Admin), Lễ tân, Kế toán.
- *Code:* `Forms/FormMain.cs` – `PhanQuyen()`; `Utils/HangSo.cs` – `VaiTroNV`.
- *Hỏi tiếp:* "Khách hàng có tự đặt phòng được không?" → Không, chỉ nhân viên thao tác; đặt online là hướng mở rộng, chưa cài đặt.

**A2. Kiến trúc của chương trình là gì?**
- *Trả lời:* Phân 3 tầng theo thư mục: `Forms` (giao diện) → `Services` (nghiệp vụ + LINQ) → `Models` (`MyDbContext` + entity, truy cập dữ liệu bằng EF Core). Thêm `DTO` để hiển thị và `Utils` dùng chung. Form không bao giờ tạo `MyDbContext`.
- *Code:* thư mục `QuanLyKhachSan/`; sơ đồ ở `01_PROJECT_STRUCTURE.md`.
- *Hỏi tiếp:* "Có dùng Dependency Injection / interface / repository không?" → **Không.** Form tạo service bằng `new`, service tạo `MyDbContext` bằng `new`. Nhóm chọn cách đơn giản theo mẫu Lab6 của thầy; nếu mở rộng sẽ tách interface để test được.

**A3. Chương trình bắt đầu chạy từ đâu?**
- *Trả lời:* `Program.Main()`: `ApplicationConfiguration.Initialize()`, đăng ký bắt lỗi toàn cục, rồi vòng `while (true)` mở `FormLogin` (modal) → nếu OK mở `FormMain` (modal) → nếu đăng xuất thì lặp lại, nếu thoát thì `break`.
- *Code:* `Program.cs`.
- *Hỏi tiếp:* "Sao không dùng `Application.Run(new FormMain())`?" → Để đăng xuất rồi đăng nhập lại mà không phải khởi động lại tiến trình, và xóa `Session` sạch sẽ giữa 2 phiên.

**A4. Các màn hình được mở như thế nào?**
- *Trả lời:* `FormMain.MoManHinh(Control, string)` nhúng form con vào `pnlNoiDung`: đặt `TopLevel = false`, `FormBorderStyle = None`, `Dock = Fill`, `Dispose` màn hình cũ. Mỗi lần bấm menu tạo instance mới.
- *Code:* `Forms/FormMain.cs` – `MoManHinh`.
- *Hỏi tiếp:* "Sao không dùng MDI?" → Nhúng vào panel cho giao diện 1 cửa sổ gọn, chỉ 1 màn hình tại một thời điểm, giải phóng tài nguyên màn hình cũ.

**A5. DTO là gì, sao không đưa thẳng entity lên lưới?**
- *Trả lời:* DTO là lớp chỉ chứa dữ liệu cần hiển thị, ghép từ nhiều bảng (ví dụ `DatPhongDTO` có tên khách, danh sách phòng, số đêm). Entity chỉ ánh xạ 1 bảng. DTO còn mang `[DisplayName]` (tiêu đề cột) và `[Browsable(false)]` (ẩn cột mã).
- *Code:* `DTO/KhachHangDTO.cs` – `DatPhongDTO`; `Services/DatPhongService.cs` – `LayDanhSach`.
- *Hỏi tiếp:* "`TrangThai` và `TrangThaiMa` khác nhau?" → `TrangThaiMa` là mã lưu CSDL (`DaDat`, ẩn); `TrangThai` là chữ tiếng Việt hiển thị, gán bằng `HienThi.Ten(...)`.

**A6. Chuỗi kết nối nằm ở đâu, đọc thế nào?**
- *Trả lời:* `appsettings.json` cạnh file exe. `CauHinh.ChuoiKetNoi` đọc lazy bằng `JsonDocument`, cache trong trường static; `MyDbContext.OnConfiguring` gọi `UseSqlServer(CauHinh.ChuoiKetNoi)`.
- *Code:* `Utils/CauHinh.cs`, `Models/MyDbContext.cs`.
- *Hỏi tiếp:* "Thầy viết thẳng chuỗi trong `OnConfiguring`, sao nhóm tách ra?" → Mỗi máy có tên SQL Server khác nhau; chỉ cần sửa file JSON, không phải sửa code/biên dịch lại.

**A7. Phân quyền được làm ở đâu?**
- *Trả lời:* Sau đăng nhập, `Session.NhanVien` giữ nhân viên hiện tại. `FormMain.PhanQuyen()` ẩn menu/nút theo `Session.LaAdmin` và `Session.CoQuyen(...)`. Một số form kiểm tra thêm (`FormPhong`: chỉ Admin bật Thêm/Sửa/Xóa; `UcSoDoPhong`: chỉ Admin/Lễ tân đổi trạng thái).
- *Code:* `Forms/FormMain.cs` – `PhanQuyen`; `Utils/Session.cs`.
- *Hỏi tiếp:* "Service có kiểm tra quyền không?" → **Không**, đây là giới hạn đã biết: phân quyền ở tầng UI. Với app desktop nội bộ là chấp nhận được; cải tiến là truyền vai trò vào service và kiểm tra ở đó.

**A8. Ai làm phần nào, các phần gọi nhau ở đâu?**
- *Trả lời:* Đăng: nhân viên, dịch vụ, trả phòng/hóa đơn, thống kê doanh thu, khung `FormMain`/`Program`. Nguyên: loại phòng, phòng, sơ đồ, tìm phòng, thống kê loại phòng. Khánh: khách hàng, đặt/nhận/hủy phòng, thống kê khách, sao lưu. Điểm nối: `FormDatPhong` và `DatPhongService.TaoDatPhong` gọi `PhongService.TimPhongTrong`; `FormTraPhong` gọi `DatPhongService.LayDangO`.
- *Code:* dòng `Phụ trách:` đầu mỗi file; `README.md` mục 3.
- *Hỏi tiếp:* "Nếu Nguyên sửa `TimPhongTrong` thì ảnh hưởng gì?" → Ảnh hưởng cả tìm phòng, đặt phòng và kiểm tra chống trùng trong transaction.

## B – Cơ sở dữ liệu & Entity Framework Core

**B1. CSDL có những bảng nào, quan hệ ra sao?**
- *Trả lời:* 9 bảng: `NhanVien`, `LoaiPhong`, `Phong`, `KhachHang`, `DatPhong`, `ChiTietDatPhong`, `DichVu`, `SuDungDichVu`, `HoaDon`. `LoaiPhong 1–n Phong`; `KhachHang 1–n DatPhong`; `DatPhong 1–n ChiTietDatPhong n–1 Phong`; `ChiTietDatPhong 1–n SuDungDichVu n–1 DichVu`; `DatPhong 1–0..1 HoaDon`; `NhanVien` lập `DatPhong` và `HoaDon`.
- *Code:* `Database/QuanLyKhachSan.sql`; ERD ở `04_DATABASE_DESIGN.md`.
- *Hỏi tiếp:* "Quan hệ 1–1 `DatPhong`–`HoaDon` thể hiện thế nào?" → FK `HoaDon.MaDatPhong` + `UQ_HoaDon_DatPhong`.

**B2. Vì sao tách `DatPhong` và `ChiTietDatPhong`?**
- *Trả lời:* Một phiếu có thể đặt nhiều phòng; mỗi phòng có đơn giá, ngày nhận/trả thực tế riêng. Đây là quan hệ nhiều–nhiều giữa phiếu và phòng, được tách bằng bảng chi tiết.
- *Code:* `DatPhongService.TaoDatPhong` (vòng `foreach (var g in giaPhong)`).
- *Hỏi tiếp:* "Một phòng có thể nằm 2 lần trong 1 phiếu không?" → Không, `UQ_CTDP_DatPhong_Phong (MaDatPhong, MaPhong)`.

**B3. Đổi giá phòng thì hóa đơn cũ có bị sai không?**
- *Trả lời:* Không. Lúc đặt, giá được chép vào `ChiTietDatPhong.DonGia`; lúc gọi dịch vụ, giá chép vào `SuDungDichVu.DonGia`. Hóa đơn tính từ các giá đã chép này.
- *Code:* `TaoDatPhong`: `DonGia = g.GiaTheoDem // lưu giá tại thời điểm đặt`; `DichVuService.ThemSuDung`: `DonGia = dv.DonGia`.
- *Hỏi tiếp:* "Vậy có vi phạm chuẩn 3NF không?" → Đây là dữ liệu lịch sử (giá tại một thời điểm), không phải dữ liệu phụ thuộc bắc cầu; lưu lại là đúng nghiệp vụ.

**B4. Entity được ánh xạ với bảng thế nào?**
- *Trả lời:* Data Annotations: `[Table("DatPhong")]`, `[Key]`, `[Column(TypeName = "decimal(18,0)")]`. Không có Fluent API, không có navigation property. Theo mẫu `ItemPhongBan` Lab6.
- *Code:* `Models/ItemDatPhong.cs`.
- *Hỏi tiếp:* "Không có navigation property thì join thế nào?" → Dùng `join ... on ... equals ...` tường minh trong LINQ.

**B5. Schema được tạo bằng Migrations hay script?**
- *Trả lời:* Script SQL viết tay (`Database/QuanLyKhachSan.sql`) chạy trong SSMS; entity viết tay khớp tên bảng/cột. Không dùng EF Migrations.
- *Code:* `Database/QuanLyKhachSan.sql`.
- *Hỏi tiếp:* "Ưu/nhược?" → Ưu: kiểm soát đầy đủ tên ràng buộc, CHECK, dữ liệu mẫu. Nhược: sửa schema phải sửa 2 nơi (script + entity) bằng tay.

**B6. `MyDbContext` được tạo và hủy khi nào?**
- *Trả lời:* Mỗi phương thức service: `using var db = new MyDbContext();` – hết phương thức thì `Dispose`, connection trả về pool. Context ngắn hạn tránh dữ liệu cũ và rò rỉ bộ nhớ.
- *Code:* bất kỳ service, ví dụ `KhachHangService.Them`.
- *Hỏi tiếp:* "Có trường hợp nào dùng chung context không?" → Có: `PhongService.TimPhongTrong(MyDbContext db, ...)` nhận context của `TaoDatPhong` để chạy trong cùng transaction.

**B7. EF Core cập nhật dữ liệu như thế nào khi sửa?**
- *Trả lời:* `Find` lấy entity → EF theo dõi (change tracking) → gán thuộc tính mới → `SaveChanges()` sinh `UPDATE` chỉ các cột thay đổi.
- *Code:* `PhongService.Sua`: `var cu = db.Phong.Find(...); cu.SoPhong = ...; db.SaveChanges();`.
- *Hỏi tiếp:* "Sao không `db.Update(phong)` trực tiếp từ form?" → Cần kiểm tra trạng thái cũ (`KiemTraDoiTrangThai(cu.TrangThai, phong.TrangThai)`) và chỉ cho sửa các cột cho phép.

**B8. Có những ràng buộc toàn vẹn nào ở CSDL?**
- *Trả lời:* PK mọi bảng; FK đặt tên (`FK_Phong_LoaiPhong`...); UNIQUE (tên đăng nhập, số phòng, CCCD, tên loại, tên dịch vụ, `(MaDatPhong, MaPhong)`, `HoaDon.MaDatPhong`); CHECK (vai trò, trạng thái, giá > 0, tầng 1–50, số người 1–10, ngày trả > ngày nhận, phương thức thanh toán...); DEFAULT (trạng thái, ngày, quốc tịch).
- *Code:* `Database/QuanLyKhachSan.sql` – các `CONSTRAINT`.
- *Hỏi tiếp:* "Service đã kiểm tra rồi, cần CHECK làm gì?" → Phòng thủ nhiều lớp: CHECK/UNIQUE chặn được dữ liệu sai khi 2 máy cùng ghi hoặc khi sửa CSDL ngoài app.

## C – LINQ

**C1. LINQ được dùng ở đâu? Có bao nhiêu chỗ?**
- *Trả lời:* 39 chỗ có chú thích `// [LINQ - ...]`, chủ yếu trong `Services`. Tìm bằng Ctrl+Shift+F chuỗi `[LINQ`. Bao gồm lọc, sắp xếp, chiếu, join 2/3/4 bảng, left join, group by, tổng hợp, truy vấn con, Distinct, Skip/Take, group join.
- *Code:* bảng ở `05_TECHNICAL_CONCEPTS.md` mục 4.
- *Hỏi tiếp:* "Chỉ ra 1 truy vấn join 4 bảng?" → `DichVuService.LayPhongDangO`.

**C2. Giải thích truy vấn tìm phòng trống.**
- *Trả lời:* Lấy `Phong` ⨝ `LoaiPhong`, bỏ phòng `BaoTri`, sức chứa ≥ số người, và **không tồn tại** chi tiết đặt của phiếu `DaDat`/`DaNhan` có `NgayNhanDuKien < den && NgayTraDuKien > tu`. Biểu thức `!(...).Any()` được EF dịch thành `NOT EXISTS`.
- *Code:* `PhongService.TimPhongTrong(MyDbContext db, ...)` dòng 81–119.
- *Hỏi tiếp:* "Vì sao điều kiện giao nhau là `<` và `>`?" → Khoảng nửa mở `[nhận, trả)`: khách A trả ngày 10, khách B nhận ngày 10 không bị coi là trùng.

**C3. Left join viết thế nào trong LINQ?**
- *Trả lời:* `join k in khachDangO on p.MaPhong equals k.MaPhong into g from k in g.DefaultIfEmpty()`; sau đó `k != null ? k.HoTen : null`.
- *Code:* `PhongService.LaySoDoPhong`; `DatPhongService.LichSuKhach` (DatPhong ⟕ HoaDon).
- *Hỏi tiếp:* "Sao cần left join ở lịch sử?" → Phiếu hủy/chưa trả không có hóa đơn nhưng vẫn phải hiện.

**C4. Group by + hàm tổng hợp – cho ví dụ.**
- *Trả lời:* Doanh thu theo tháng: `db.HoaDon.Where(h => h.NgayLap.Year == nam).GroupBy(h => h.NgayLap.Month).Select(g => new { Thang = g.Key, SoHoaDon = g.Count(), DoanhThu = g.Sum(x => x.TongTien) ... })`.
- *Code:* `ThongKeDoanhThuService.DoanhThuTheoThang`.
- *Hỏi tiếp:* "Tháng không có hóa đơn thì sao?" → `Enumerable.Range(1, 12)` bù dòng 0 để biểu đồ luôn đủ 12 cột.

**C5. Phân trang làm thế nào?**
- *Trả lời:* `Count()` để biết tổng; `Skip((Trang - 1) * KichThuocTrang).Take(KichThuocTrang)`; trả `KetQuaTrang<PhongDTO> { DanhSach, TongSo }`; form tính số trang `Ceiling(TongSo / 12)`.
- *Code:* `PhongService.LayDanhSach`; `FormPhong.TaiDuLieu`.
- *Hỏi tiếp:* "Phải `OrderBy` trước `Skip` không?" → Nên có; không sắp xếp thì thứ tự dòng không xác định, trang sau có thể lặp/thiếu dòng (EF Core cũng cảnh báo) – code luôn sắp xếp trước (nhánh mặc định `OrderBy(SoPhong)`).

**C6. Khác nhau giữa IQueryable và IEnumerable trong code?**
- *Trả lời:* `IQueryable` (từ `DbSet`) dịch sang SQL và chạy ở SQL Server khi gọi `ToList/Count/Any`. Sau `.AsEnumerable()`/`.ToList()` là `IEnumerable` xử lý trong RAM. Code chuyển sang RAM khi cần hàm C# không dịch được: `string.Join` (`LayPhongTheoPhieu`), `TinhTien.SoDem` (`ThongKePhongService`), `HienThi.Ten`.
- *Code:* `DatPhongService.LayPhongTheoPhieu`.
- *Hỏi tiếp:* "Nếu gọi `string.Join` khi còn là IQueryable?" → EF Core chỉ cho chạy hàm C# ở phép chiếu (Select) cuối cùng; đặt trong `Where`/`GroupBy`/`OrderBy` sẽ ném `InvalidOperationException` "could not be translated".

**C7. Truy vấn con trong `select` – ví dụ và SQL sinh ra?**
- *Trả lời:* `SoLanLuuTru = db.DatPhong.Count(d => d.MaKH == k.MaKH && d.TrangThai == TTDatPhong.DaTra)` → SQL `(SELECT COUNT(*) FROM DatPhong WHERE ...)` trong mệnh đề SELECT.
- *Code:* `KhachHangService.LayDanhSach`.
- *Hỏi tiếp:* "Hiệu năng?" → Mỗi dòng 1 subquery tương quan; với vài trăm khách là ổn, dữ liệu lớn có thể chuyển sang `GroupJoin`/index `DatPhong(MaKH)`.

**C8. Group join (`join ... into`) dùng ở đâu?**
- *Trả lời:* `ThongKePhongService.ThongKeTheoLoaiPhong`: `from l in cacLoai join x in luotThue on l.MaLoaiPhong equals x.MaLoaiPhong into nhom let soDem = nhom.Sum(...)` – mỗi loại phòng 1 dòng kể cả loại không có lượt thuê.
- *Code:* dòng 43–56 của `ThongKePhongService.cs`.
- *Hỏi tiếp:* "Sao làm trong bộ nhớ?" → Cần `TinhTien.SoDem` (hàm C#) để tính số đêm giống hệt hóa đơn.

## D – Nghiệp vụ & luồng xử lý

**D1. Trình bày luồng đặt phòng.**
- *Trả lời:* Form tìm phòng trống → tick phòng → `TaoDatPhong(Session.MaNV, maKH, tu, den, dsMaPhong, coc, ghiChu)`. Service kiểm tra tham số → mở transaction → `sp_getapplock` → kiểm tra lại phòng trống → lấy giá → kiểm tra cọc ≤ tổng → INSERT `DatPhong` → INSERT từng `ChiTietDatPhong` → Commit.
- *Code:* `DatPhongService.TaoDatPhong` (67–137); `FormDatPhong.btnDatPhong_Click`.
- *Hỏi tiếp:* "Sao phải `SaveChanges` 2 lần?" → Lần 1 để SQL sinh `MaDatPhong` (IDENTITY), lần 2 lưu chi tiết dùng mã đó; cả hai nằm trong cùng transaction.

**D2. Làm sao chống 2 lễ tân đặt trùng 1 phòng cùng lúc?**
- *Trả lời:* Trong transaction gọi `sp_getapplock @Resource = N'DatPhong', @LockMode = 'Exclusive', @LockOwner = 'Transaction', @LockTimeout = 10000`. Giao dịch thứ 2 phải chờ; khi chạy sẽ kiểm tra lại `TimPhongTrong(db, ...)` và thấy phòng đã bị đặt → báo lỗi. Khóa nhả khi commit/rollback.
- *Code:* `DatPhongService.cs` dòng 80–98.
- *Hỏi tiếp:* "Chỉ dùng transaction không được sao?" → READ COMMITTED không khóa "dòng chưa tồn tại"; 2 giao dịch cùng thấy phòng trống rồi cùng INSERT. Có thể dùng SERIALIZABLE nhưng dễ deadlock hơn; applock đơn giản và rõ ràng.

**D3. Nhận phòng kiểm tra những gì?**
- *Trả lời:* Phiếu phải `DaDat`; đã đến ngày nhận; chưa qua ngày trả dự kiến; mọi phòng đang `Trong`. Sau đó ghi `NgayNhanThucTe`, phòng → `DangO`, phiếu → `DaNhan` trong 1 transaction.
- *Code:* `DatPhongService.NhanPhong` (143–174).
- *Hỏi tiếp:* "Phòng còn đang dọn thì sao?" → Báo "Phòng chưa sẵn sàng: 106 (Đang dọn)" và hướng dẫn vào Sơ đồ phòng bấm Dọn xong.

**D4. Hóa đơn được tính thế nào?**
- *Trả lời:* Mỗi phòng: `SoDem(NgayNhanThucTe, thời điểm trả) × DonGia` (tối thiểu 1 đêm). Dịch vụ: gom theo (tên, ĐVT, đơn giá), `Sum(SoLuong × DonGia)`. `Tong = TienPhong + TienDichVu − GiamGia`; `ConPhaiTra = Tong − TienCoc` (âm → hoàn lại khách).
- *Code:* `ThanhToanService.TinhHoaDon` (20–84); `Services/TinhTien.SoDem`; `HoaDonDTO.ConPhaiTra`.
- *Hỏi tiếp:* "Nhận 23h trả 7h sáng hôm sau tính mấy đêm?" → 1 đêm (so sánh `.Date`). "Nhận và trả cùng ngày?" → vẫn 1 đêm do `Math.Max(1, ...)`.

**D5. Thanh toán làm những gì trong transaction?**
- *Trả lời:* Kiểm tra phương thức hợp lệ và phiếu `DaNhan` → tính lại hóa đơn tại `bayGio` → ghi `NgayTraThucTe` → phòng `DonDep` → phiếu `DaTra` → INSERT `HoaDon` → Commit. Lỗi bất kỳ bước nào thì rollback toàn bộ.
- *Code:* `ThanhToanService.ThanhToan` (95–135).
- *Hỏi tiếp:* "Sao phòng sang Đang dọn chứ không sang Trống?" → Phản ánh thực tế buồng phòng phải dọn; nhận phòng chặn phòng `DonDep`, nên không thể giao phòng chưa dọn.

**D6. Xem trước hóa đơn và hóa đơn lưu có thể khác nhau không?**
- *Trả lời:* Cùng dùng hàm `TinhHoaDon(db, ...)`; xem trước tính ở `DateTime.Now` lúc chọn, lưu tính lại ở `bayGio` lúc thanh toán. Chỉ khác nếu thời điểm vượt qua nửa đêm (số đêm tăng). Số liệu lưu là số liệu đúng tại thời điểm trả.
- *Code:* `ThanhToanService.TinhHoaDon` (public 14 và private 20).
- *Hỏi tiếp:* "Sao không lưu luôn hóa đơn tạm?" → Hóa đơn tạm chỉ để khách xem/thương lượng giảm giá, chưa phải giao dịch.

**D7. Hủy phiếu hoạt động thế nào? Có xóa không?**
- *Trả lời:* Chỉ phiếu `DaDat` được hủy; bắt buộc lý do; trạng thái → `DaHuy`, lý do + thời gian nối vào `GhiChu` (cắt 255 ký tự). Không xóa bản ghi để giữ lịch sử và tính tỷ lệ hủy.
- *Code:* `DatPhongService.HuyDatPhong`; `FormNhanPhong.btnHuyPhieu_Click`.
- *Hỏi tiếp:* "Tiền cọc của phiếu hủy xử lý sao?" → Chưa có nghiệp vụ hoàn cọc (chưa cài đặt); chỉ ghi chú.

**D8. Vì sao không cho xóa phòng/khách/nhân viên/dịch vụ đã có lịch sử?**
- *Trả lời:* Xóa sẽ làm mất/hỏng hóa đơn và thống kê (FK cũng chặn). Thay vào đó: phòng → Bảo trì, nhân viên → bỏ "Đang làm", dịch vụ → bỏ "Đang kinh doanh".
- *Code:* `PhongService.Xoa`, `KhachHangService.Xoa`, `NhanVienService.Xoa`, `DichVuService.Xoa`, `LoaiPhongService.Xoa`.
- *Hỏi tiếp:* "Nếu bỏ kiểm tra trong service?" → SQL báo lỗi FK, `ThongBao.XuLyLoi` hiện "Không lưu được dữ liệu vào CSDL".

**D9. Trạng thái phòng thay đổi theo những đường nào? Ai được đổi tay?**
- *Trả lời:* `Trong → DangO` (nhận phòng), `DangO → DonDep` (thanh toán), `DonDep → Trong` (dọn xong), `Trong/DonDep ↔ BaoTri`. `DangO` chỉ đổi qua nghiệp vụ – `KiemTraDoiTrangThai` chặn đổi tay. Admin/Lễ tân đổi trên Sơ đồ phòng.
- *Code:* `PhongService.KiemTraDoiTrangThai`, `CapNhatTrangThai`; `UcSoDoPhong.OPhong_Click`.
- *Hỏi tiếp:* "Phòng mới tạo được để Đang ở không?" → Không, `PhongService.Them` chỉ cho `Trong` hoặc `BaoTri`.

**D10. Khách ở quá ngày trả dự kiến thì hệ thống xử lý sao?**
- *Trả lời (trung thực):* Hóa đơn tính theo ngày trả thực tế nên tiền đúng. Tuy nhiên `TimPhongTrong` chỉ xét `NgayTraDuKien`, nên phòng có thể được đặt cho khách khác sau ngày đó; khi khách mới đến, `NhanPhong` sẽ chặn vì phòng chưa `Trong`. Chưa có chức năng gia hạn.
- *Code:* `PhongService.TimPhongTrong`, `DatPhongService.NhanPhong`.
- *Hỏi tiếp:* "Cải tiến?" → Trong `TimPhongTrong` coi phiếu `DaNhan` là chiếm phòng tới `max(NgayTraDuKien, hôm nay + 1)`; thêm chức năng gia hạn cập nhật `NgayTraDuKien`.

## E – OOP, C# và WinForms

**E1. Dự án thể hiện OOP ở đâu?**
- *Trả lời:* Đóng gói (kiểm tra private trong service), kế thừa (`NghiepVuException : Exception`, `BieuDoCot : Control`, `MyDbContext : DbContext`), đa hình (override `OnPaint`, `OnConfiguring`; `XuLyLoi` xử lý theo kiểu exception), generic (`KetQuaTrang<T>`, `DongDangChon<T>`).
- *Code:* `Utils/NghiepVuException.cs`, `Utils/BieuDoCot.cs`, `DTO/PhongDTO.cs`.
- *Hỏi tiếp:* "Có interface/abstract class không?" → Không.

**E2. Vì sao tự tạo `NghiepVuException`?**
- *Trả lời:* Để phân biệt lỗi do người dùng/quy tắc nghiệp vụ (hiện cảnh báo vàng, nội dung thân thiện) với lỗi hệ thống (SQL, bug – hiện lỗi đỏ). `ThongBao.XuLyLoi` kiểm tra `ex is NghiepVuException`.
- *Code:* `Utils/NghiepVuException.cs`, `Utils/ThongBao.cs`.
- *Hỏi tiếp:* "Sao không trả về `bool` + thông báo?" → Exception dừng luồng ngay tại chỗ lỗi, không phải kiểm tra giá trị trả về ở mọi cấp; form chỉ cần 1 khối catch.

**E3. `partial class` và file `.Designer.cs` là gì?**
- *Trả lời:* Một lớp form chia 2 file: Designer sinh `InitializeComponent()` (tạo control, gắn sự kiện `+=`), file `.cs` chứa handler viết tay. Biên dịch gộp thành 1 lớp.
- *Code:* `Forms/FormMain.Designer.cs` (`mnuDatPhong.Click += mnuDatPhong_Click;`).
- *Hỏi tiếp:* "Sửa tay Designer có sao không?" → Có thể bị VS ghi đè; nhóm quy định mỗi người chỉ sửa Designer của mình.

**E4. Biểu đồ được vẽ thế nào?**
- *Trả lời:* `BieuDoCot` kế thừa `Control`, override `OnPaint` vẽ bằng `Graphics` (GDI+); `DatDuLieu(...)` lưu dữ liệu rồi `Invalidate()` để vẽ lại; bật `DoubleBuffered` chống nháy.
- *Code:* `Utils/BieuDoCot.cs`; gọi từ `FormThongKeDoanhThu.btnXem_Click`.
- *Hỏi tiếp:* "Sao không dùng thư viện chart?" → Không phụ thuộc gói ngoài (WinForms .NET Core không có sẵn `System.Windows.Forms.DataVisualization`), và minh họa kế thừa/override.

**E5. In hóa đơn làm thế nào?**
- *Trả lời:* `PrintDocument` + sự kiện `PrintPage` → `VeHoaDon` vẽ chữ/đường kẻ bằng `e.Graphics`; `PrintPreviewDialog` cho xem trước, in ra máy in hoặc PDF.
- *Code:* `FormTraPhong.InHoaDon`, `VeHoaDon`.
- *Hỏi tiếp:* "Hóa đơn dài hơn 1 trang?" → Chưa xử lý `e.HasMorePages` (giới hạn; hóa đơn thường ngắn).

**E6. Một số cú pháp C# hiện đại trong code?**
- *Trả lời:* `using var`, target-typed `new()`, `?? throw`, switch expression, pattern matching `is not int maKH`, tuple có tên, local function, range `[..255]`, nullable reference types.
- *Code:* bảng ở `05_TECHNICAL_CONCEPTS.md` mục 6.
- *Hỏi tiếp:* "`using var` khác `using (...) { }`?" → Cùng gọi `Dispose`, nhưng `using var` dispose ở cuối phạm vi chứa nó, bớt một cấp lồng.

## F – Bảo mật, lỗi, đồng thời, cải tiến

**F1. Mật khẩu được lưu thế nào?**
- *Trả lời:* PBKDF2-SHA256, 100.000 vòng, salt ngẫu nhiên 16 byte, hash 32 byte, lưu dạng `PBKDF2$100000$salt$hash` trong `NhanVien.MatKhauHash`. Không lưu mật khẩu gốc.
- *Code:* `Utils/MaHoa.BamMatKhau`, `KiemTraMatKhau`.
- *Hỏi tiếp:* "Salt để làm gì?" → 2 người cùng mật khẩu ra hash khác nhau; không tra ngược được bằng rainbow table. "Sao lặp 100.000 lần?" → Làm chậm tấn công dò mật khẩu.

**F2. Vì sao đăng nhập không lọc mật khẩu trong câu SQL?**
- *Trả lời:* Mỗi tài khoản có salt riêng nằm trong chuỗi hash, phải lấy tài khoản ra trước rồi mới băm mật khẩu nhập với salt đó để so.
- *Code:* `NhanVienService.DangNhap` (chú thích dòng 22–24).
- *Hỏi tiếp:* "`FixedTimeEquals` để làm gì?" → So sánh hết mọi byte với thời gian cố định, kẻ tấn công không đoán được "đúng bao nhiêu byte" qua thời gian phản hồi.

**F3. Dự án có bị SQL Injection không?**
- *Trả lời:* LINQ to Entities luôn sinh câu lệnh có tham số. Chỗ dùng SQL thô: `ExecuteSqlRaw(sql, duongDanFile)` dùng placeholder `{0}` → tham số; `PhucHoi` dùng `SqlParameter @file`. Tên CSDL chèn vào chuỗi lấy từ chuỗi kết nối (không phải từ người dùng nhập) và đặt trong `[...]`.
- *Code:* `Services/SaoLuuService.cs`.
- *Hỏi tiếp:* "Sao tên CSDL không truyền tham số?" → T-SQL không cho tham số hóa tên đối tượng trong `BACKUP/RESTORE DATABASE`.

**F4. Lỗi được xử lý thế nào để chương trình không văng?**
- *Trả lời:* Mọi handler có `try/catch → ThongBao.XuLyLoi`; thêm lưới an toàn `Application.ThreadException` và `AppDomain.UnhandledException` trong `Program.Main`. `XuLyLoi` phân loại 4 nhóm lỗi.
- *Code:* `Utils/ThongBao.XuLyLoi`, `Program.cs`.
- *Hỏi tiếp:* "Tắt SQL Server lúc đang chạy thì sao?" → `SqlException` → thông báo lỗi kết nối kèm gợi ý kiểm tra `appsettings.json`, chương trình vẫn chạy.

**F5. Transaction rollback xảy ra như thế nào trong code?**
- *Trả lời:* `using var tran = db.Database.BeginTransaction();` – nếu exception trước `tran.Commit()`, khi ra khỏi phạm vi `tran.Dispose()` tự rollback. Không cần gọi `Rollback()` tường minh.
- *Code:* `TaoDatPhong`, `NhanPhong`, `ThanhToan`.
- *Hỏi tiếp:* "`SaveChanges` không có transaction thì sao?" → Bản thân mỗi `SaveChanges` đã nằm trong transaction ngầm; transaction tường minh cần khi gộp nhiều `SaveChanges` hoặc cần đọc-kiểm-tra-ghi nhất quán.

**F6. 2 máy cùng thanh toán 1 phiếu thì sao?**
- *Trả lời:* Máy sau thấy phiếu không còn `DaNhan` → "không thể trả phòng". Nếu cả 2 cùng đọc trước khi máy kia commit, ràng buộc `UQ_HoaDon_DatPhong` chặn hóa đơn thứ 2 và transaction đó rollback.
- *Code:* `ThanhToanService.ThanhToan`; `Database/QuanLyKhachSan.sql` – `UQ_HoaDon_DatPhong`.
- *Hỏi tiếp:* "Sao không dùng applock như đặt phòng?" → Có ràng buộc UNIQUE làm chốt chặn tự nhiên; đặt phòng thì không có ràng buộc UNIQUE nào biểu diễn được "khoảng ngày không giao nhau".

**F7. Hạn chế lớn nhất của dự án là gì?**
- *Trả lời (trung thực):* (1) Phân quyền chỉ ở UI; (2) không có unit test; (3) truy vấn đồng bộ trên UI thread; (4) chưa có gia hạn/đổi phòng, trả từng phòng; (5) không khóa tài khoản sau nhiều lần sai.
- *Code:* `ANALYSIS_REPORT.md` mục 7.
- *Hỏi tiếp:* "Ưu tiên sửa cái nào trước?" → Kiểm tra quyền trong service (bảo mật), rồi tách interface để viết unit test cho `TinhHoaDon`, `TimPhongTrong`.

**F8. Nếu làm tiếp, nhóm sẽ cải tiến gì về kiến trúc?**
- *Trả lời:* Tách `IXxxService` + DI (`Microsoft.Extensions.DependencyInjection`) để test/mock; chuyển truy vấn sang `async` (`ToListAsync`) để UI không đứng; thêm audit log; thêm index cho `ChiTietDatPhong(MaPhong)` và `DatPhong(TrangThai, NgayNhanDuKien)`; đặt phòng online bằng ASP.NET Core dùng chung CSDL.
- *Code:* – (định hướng, **chưa cài đặt**).
- *Hỏi tiếp:* "Vì sao không làm luôn?" → Ưu tiên đáp ứng đúng yêu cầu đề (WinForms + LINQ + CSDL) và giữ code dễ hiểu cho cả nhóm.

---

## Phụ lục 1 – Những điều KHÔNG được nói sai

| Đừng nói | Sự thật trong code |
|---|---|
| "Dùng mô hình MVC / Web API" | WinForms desktop, 3 tầng theo thư mục |
| "Có Repository / DI / interface" | Không có |
| "Dùng EF Migrations / Code First" | Script SQL viết tay + entity viết tay |
| "Mật khẩu mã hóa MD5/SHA-256" | PBKDF2-SHA256 có salt, 100.000 vòng |
| "Service kiểm tra quyền" | Chỉ UI (`FormMain.PhanQuyen`) |
| "Dùng async để không treo giao diện" | Không có async |
| "Dùng thư viện Chart" | `BieuDoCot` tự vẽ bằng GDI+ |
| "Hóa đơn tính theo ngày dự kiến" | Tính theo ngày nhận thực tế → thời điểm trả |
| "Xóa phiếu khi hủy" | Chỉ đổi trạng thái `DaHuy` + ghi chú |

## Phụ lục 2 – Checklist trước buổi bảo vệ

- [ ] Chạy lại `Database/QuanLyKhachSan.sql` để có dữ liệu "hôm nay" (phiếu `DaDat`/`DaNhan` tính theo ngày chạy script).
- [ ] Kiểm tra `appsettings.json` đúng tên SQL Server của máy demo.
- [ ] Đăng nhập thử cả 3 vai trò.
- [ ] Chạy kịch bản demo ở `06_SETUP_AND_EXECUTION.md` mục 4 ít nhất 1 lần.
- [ ] Mở sẵn trong Visual Studio: `DatPhongService.cs`, `PhongService.cs`, `ThanhToanService.cs`, `MaHoa.cs`, `FormMain.cs`, `QuanLyKhachSan.sql`.
- [ ] Mỗi người tự trả lời to 48 câu trên, đổi vai hỏi nhau.
