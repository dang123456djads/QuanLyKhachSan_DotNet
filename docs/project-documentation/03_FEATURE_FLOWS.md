# 03 – Luồng chi tiết từng chức năng (Feature Flows)

Mỗi chức năng được mô tả theo **10 mục cố định**:

1. Mục đích
2. Vai trò được dùng
3. Điểm vào giao diện
4. File & phương thức liên quan
5. Luồng xử lý từng bước
6. Sơ đồ tuần tự (Mermaid sequence diagram)
7. Dữ liệu đọc / ghi
8. Quy tắc nghiệp vụ & kiểm tra dữ liệu
9. Lỗi & trường hợp biên
10. Ghi chú bảo vệ (điểm mạnh, giới hạn, hướng cải tiến)

Danh sách chức năng:

| Mã | Chức năng | Người phụ trách chính |
|---|---|---|
| [F01](#f01--đăng-nhập--đăng-xuất) | Đăng nhập & đăng xuất | Đăng |
| [F02](#f02--đổi-mật-khẩu) | Đổi mật khẩu | Đăng |
| [F03](#f03--sơ-đồ-phòng--đổi-trạng-thái-phòng) | Sơ đồ phòng & đổi trạng thái | Nguyên |
| [F04](#f04--quản-lý-phòng-lọc-sắp-xếp-phân-trang) | Quản lý phòng (lọc, sắp xếp, phân trang) | Nguyên |
| [F05](#f05--quản-lý-loại-phòng-và-dịch-vụ-crud-danh-mục) | Loại phòng & dịch vụ (CRUD danh mục) | Nguyên / Đăng |
| [F06](#f06--quản-lý-nhân-viên) | Quản lý nhân viên | Đăng |
| [F07](#f07--quản-lý-khách-hàng--lịch-sử-lưu-trú) | Khách hàng & lịch sử lưu trú | Khánh |
| [F08](#f08--tìm-phòng-trống) | Tìm phòng trống | Nguyên |
| [F09](#f09--đặt-phòng) | Đặt phòng | Khánh |
| [F10](#f10--nhận-phòng--hủy-phiếu) | Nhận phòng & hủy phiếu | Khánh |
| [F11](#f11--gọi-dịch-vụ) | Gọi dịch vụ | Đăng |
| [F12](#f12--trả-phòng--thanh-toán--in-hóa-đơn) | Trả phòng – thanh toán – in hóa đơn | Đăng |
| [F13](#f13--thống-kê-doanh-thu--loại-phòng--khách-hàng) | Thống kê (3 màn hình) | Đăng / Nguyên / Khánh |
| [F14](#f14--sao-lưu--phục-hồi-csdl) | Sao lưu & phục hồi | Khánh |
| [F15](#f15--xuất-excel) | Xuất Excel | dùng chung |

---

## F01 – Đăng nhập & đăng xuất

**1. Mục đích.** Xác thực nhân viên, tạo phiên làm việc (`Session.NhanVien`) dùng để phân quyền và ghi người lập phiếu/hóa đơn.

**2. Vai trò.** Mọi nhân viên có `TrangThai = true`.

**3. Điểm vào.** `FormLogin` (mở đầu tiên từ `Program.Main`); đăng xuất qua menu *Hệ thống → Đăng xuất* trong `FormMain`.

**4. File & phương thức.**

| Tầng | File | Phương thức |
|---|---|---|
| UI | `Forms/FormLogin.cs` | `btnDangNhap_Click`, `btnThoat_Click`, `chkHienMatKhau_CheckedChanged` |
| UI | `Forms/FormMain.cs` | `mnuDangXuat_Click`, `DangXuatHeThong`, `FormMain_FormClosing` |
| Entry | `Program.cs` | `Main` (vòng lặp đăng nhập) |
| BLL | `Services/NhanVienService.cs` | `DangNhap(string tenDangNhap, string matKhau)` (dòng 14) |
| Utils | `Utils/MaHoa.cs` | `KiemTraMatKhau(string matKhau, string chuoiDaLuu)` |
| Utils | `Utils/Session.cs` | `NhanVien`, `MaNV`, `LaAdmin`, `CoQuyen` |

**5. Luồng xử lý.**
1. `btnDangNhap_Click` đặt `Cursor = WaitCursor`, gọi `_service.DangNhap(txtTenDangNhap.Text, txtMatKhau.Text)`.
2. `DangNhap` trim tên, `KiemTra.BatBuoc` cho 2 ô.
3. `db.NhanVien.FirstOrDefault(x => x.TenDangNhap == tenDangNhap)` – lấy tài khoản theo tên (không lọc mật khẩu trong SQL vì mỗi tài khoản có salt riêng).
4. `MaHoa.KiemTraMatKhau` tách chuỗi `PBKDF2$vòng$salt$hash`, băm lại mật khẩu nhập với salt đó, so bằng `CryptographicOperations.FixedTimeEquals`.
5. Không có tài khoản **hoặc** sai mật khẩu → cùng một thông báo "Sai tên đăng nhập hoặc mật khẩu.".
6. `TrangThai == false` → "Tài khoản đã bị khóa...".
7. Thành công: `Session.NhanVien = nv`, `DialogResult = OK`, đóng form → `Program.Main` mở `FormMain`.
8. Đăng xuất: `DangXuatHeThong()` đặt `_dangXuat = true` rồi `Close()`; `Program.Main` đặt `Session.NhanVien = null` và lặp lại bước 1.

**6. Sơ đồ tuần tự.**
```mermaid
sequenceDiagram
    actor NV as Nhân viên
    participant P as Program.Main
    participant FL as FormLogin
    participant S as NhanVienService
    participant MH as MaHoa
    participant DB as SQL Server
    participant FM as FormMain

    P->>FL: new FormLogin().ShowDialog()
    NV->>FL: Nhập tài khoản + mật khẩu, Enter
    FL->>S: DangNhap(ten, matKhau)
    S->>DB: SELECT TOP 1 ... FROM NhanVien WHERE TenDangNhap = @p
    DB-->>S: ItemNhanVien
    S->>MH: KiemTraMatKhau(matKhau, MatKhauHash)
    MH-->>S: true
    S-->>FL: nv
    FL->>FL: Session.NhanVien = nv, DialogResult = OK
    FL-->>P: OK
    P->>FM: new FormMain().ShowDialog()
    NV->>FM: Menu Đăng xuất, xác nhận Yes
    FM->>FM: DangXuatHeThong(): _dangXuat = true, Close()
    FM-->>P: DangXuat = true
    P->>P: Session.NhanVien = null, quay lại vòng lặp
```

**7. Dữ liệu.** Đọc `NhanVien` (TenDangNhap, MatKhauHash, TrangThai, VaiTro). Không ghi.

**8. Quy tắc.** Bắt buộc nhập cả 2 ô; tên đăng nhập được trim; tài khoản khóa không vào được; thông báo lỗi không phân biệt sai tên/sai mật khẩu.

**9. Lỗi & biên.** SQL Server chưa chạy → `SqlException` → `ThongBao.XuLyLoi` báo lỗi kết nối, kèm gợi ý sửa `appsettings.json`. Chuỗi hash sai định dạng → `KiemTraMatKhau` trả `false` (bắt `FormatException`), không crash.

**10. Ghi chú bảo vệ.**
- Đã cài đặt: PBKDF2-SHA256 100.000 vòng, salt 16 byte, so sánh thời gian cố định.
- Chưa cài đặt: khóa tạm sau N lần sai, ghi log đăng nhập.
- `Session` là static – phù hợp app desktop 1 người dùng/1 tiến trình.

---

## F02 – Đổi mật khẩu

**1. Mục đích.** Cho nhân viên đang đăng nhập tự đổi mật khẩu.

**2. Vai trò.** Tất cả.

**3. Điểm vào.** Menu *Hệ thống → Đổi mật khẩu* → `FormMain.mnuDoiMatKhau_Click` mở `FormDoiMatKhau` dạng hộp thoại.

**4. File & phương thức.** `Forms/FormDoiMatKhau.cs` – `btnLuu_Click`; `Services/NhanVienService.cs` – `DoiMatKhau(int maNV, string matKhauCu, string matKhauMoi, string nhapLai)` (dòng 34), `KiemTraMatKhau` (private, dòng 144); `Utils/MaHoa.cs` – `KiemTraMatKhau`, `BamMatKhau`.

**5. Luồng xử lý.**
1. `btnLuu_Click` gọi `new NhanVienService().DoiMatKhau(Session.MaNV, txtMatKhauCu.Text, txtMatKhauMoi.Text, txtNhapLai.Text)`.
2. Service kiểm tra: mật khẩu cũ bắt buộc; mật khẩu mới ≥ 6 ký tự; nhập lại khớp.
3. `db.NhanVien.Find(maNV)`; so mật khẩu cũ bằng `MaHoa.KiemTraMatKhau`.
4. `nv.MatKhauHash = MaHoa.BamMatKhau(matKhauMoi)` (salt mới) → `SaveChanges()`.
5. Form báo thành công, `DialogResult = OK`, đóng.

**6. Sơ đồ tuần tự.**
```mermaid
sequenceDiagram
    actor NV as Nhân viên
    participant F as FormDoiMatKhau
    participant S as NhanVienService
    participant MH as MaHoa
    participant DB as SQL Server
    NV->>F: Nhập mật khẩu cũ, mới, nhập lại, bấm Lưu
    F->>S: DoiMatKhau(Session.MaNV, cu, moi, nhapLai)
    S->>S: BatBuoc(cu), KiemTraMatKhau(moi), moi == nhapLai
    S->>DB: Find NhanVien(maNV)
    S->>MH: KiemTraMatKhau(cu, MatKhauHash)
    MH-->>S: true
    S->>MH: BamMatKhau(moi)
    MH-->>S: PBKDF2 chuỗi mới
    S->>DB: UPDATE NhanVien SET MatKhauHash
    S-->>F: OK
    F-->>NV: Đổi mật khẩu thành công
```

**7. Dữ liệu.** Đọc/ghi `NhanVien.MatKhauHash`.

**8. Quy tắc.** Mật khẩu mới ≥ 6 ký tự; phải biết mật khẩu cũ; nhập lại khớp.

**9. Lỗi & biên.** Tài khoản bị xóa trong lúc đang đăng nhập → "Tài khoản không còn tồn tại.".

**10. Ghi chú bảo vệ.** Không có chính sách độ phức tạp (chữ hoa, ký tự đặc biệt) – chỉ kiểm độ dài.

---

## F03 – Sơ đồ phòng & đổi trạng thái phòng

**1. Mục đích.** Màn hình trang chủ: hiển thị mọi phòng theo tầng, tô màu theo trạng thái, tên khách đang ở; cho phép đánh dấu "dọn xong", "bảo trì".

**2. Vai trò.** Tất cả xem được; chỉ Admin/Lễ tân được bật các mục đổi trạng thái (`Session.CoQuyen(VaiTroNV.Admin, VaiTroNV.LeTan)`).

**3. Điểm vào.** Tự mở trong `FormMain_Load`; menu *Trang chủ* hoặc nút toolbar `tsbSoDo`.

**4. File & phương thức.**

| File | Phương thức |
|---|---|
| `Forms/UcSoDoPhong.cs` (UserControl) | `UcSoDoPhong_Load`, `TaiDuLieu` (37), `VeSoDo` (71), `TaoOPhong` (122), `OPhong_Click` (141), `DoiTrangThai` (154), `mnuDonXong_Click`, `mnuBaoTri_Click`, `mnuHetBaoTri_Click`, `cboTang_SelectedIndexChanged`, `pnlSoDo_Resize` |
| `Services/PhongService.cs` | `LaySoDoPhong` (122), `DemTheoTrangThai` (152), `CapNhatTrangThai` (204), `KiemTraDoiTrangThai` (214) |

**5. Luồng xử lý.**
1. `TaiDuLieu` gọi `_service.LaySoDoPhong()` – LINQ **left join** `Phong` + `LoaiPhong` + (khách đang ở: `ChiTietDatPhong` ⨝ `DatPhong` ⨝ `KhachHang` với `TrangThai == DaNhan`).
2. Lần đầu: đổ danh sách tầng (Distinct) vào `cboTang` → kích hoạt `VeSoDo`.
3. `DemTheoTrangThai()` – `GroupBy(p => p.TrangThai)` → 4 nhãn thống kê.
4. `VeSoDo` nhóm phòng theo tầng (`GroupBy`), tạo `Button` cho từng phòng (`TaoOPhong`), màu theo từ điển `MauTrangThai`, tự xuống dòng theo chiều rộng panel.
5. Click 1 ô → `OPhong_Click` bật/tắt mục menu ngữ cảnh theo trạng thái hiện tại và quyền, hiện `cmsPhong`.
6. Chọn mục → `DoiTrangThai(moi)` → `PhongService.CapNhatTrangThai` → `KiemTraDoiTrangThai` → `SaveChanges` → `TaiDuLieu()` vẽ lại.

**6. Sơ đồ tuần tự.**
```mermaid
sequenceDiagram
    actor LT as Lễ tân
    participant UC as UcSoDoPhong
    participant S as PhongService
    participant DB as SQL Server
    UC->>S: LaySoDoPhong()
    S->>DB: SELECT Phong JOIN LoaiPhong LEFT JOIN khách đang ở
    DB-->>S: rows
    S-->>UC: List PhongSoDoDTO
    UC->>S: DemTheoTrangThai()
    S-->>UC: Dictionary trạng thái → số phòng
    UC->>UC: VeSoDo(): GroupBy tầng, tạo Button
    LT->>UC: Click ô phòng 106 (Đang dọn)
    UC->>UC: OPhong_Click: bật mnuDonXong
    LT->>UC: Chọn "Dọn xong"
    UC->>S: CapNhatTrangThai(maPhong, Trong)
    S->>S: KiemTraDoiTrangThai(DonDep, Trong) hợp lệ
    S->>DB: UPDATE Phong SET TrangThai = 'Trong'
    UC->>UC: TaiDuLieu() vẽ lại
```

**7. Dữ liệu.** Đọc `Phong`, `LoaiPhong`, `ChiTietDatPhong`, `DatPhong`, `KhachHang`; ghi `Phong.TrangThai`.

**8. Quy tắc.**
- "Dọn xong" chỉ bật khi phòng `DonDep`; "Bảo trì" khi `Trong` hoặc `DonDep`; "Hết bảo trì" khi `BaoTri`.
- Service chặn đổi sang/khỏi `DangO` (`KiemTraDoiTrangThai`).

**9. Lỗi & biên.** Phòng bị xóa giữa chừng → "Phòng không còn tồn tại."; resize cửa sổ → `pnlSoDo_Resize` vẽ lại.

**10. Ghi chú bảo vệ.** Ví dụ rõ về **left join** (`join ... into g from k in g.DefaultIfEmpty()`) và **GroupBy**. Ô phòng là `Button` tạo động, lưu DTO vào `Tag`.

---

## F04 – Quản lý phòng (lọc, sắp xếp, phân trang)

**1. Mục đích.** CRUD bảng `Phong` (dữ liệu chính) với tìm kiếm, lọc theo loại/trạng thái, sắp xếp 4 kiểu, phân trang 12 dòng/trang.

**2. Vai trò.** Menu chỉ hiện với Admin; trong form, nút Thêm/Sửa/Xóa `Enabled = Session.LaAdmin`.

**3. Điểm vào.** Menu *Danh mục → Phòng* → `MoManHinh(new FormPhong(), ...)`.

**4. File & phương thức.**

| File | Phương thức |
|---|---|
| `Forms/FormPhong.cs` | `FormPhong_Load`, `TaiDuLieu`, `LamMoiForm`, `DocForm`, `dgvPhong_CellClick`, `btnThem_Click`, `btnSua_Click`, `btnXoa_Click`, `btnTim_Click`, `btnTruoc_Click`, `btnSau_Click`, `btnXuatExcel_Click` |
| `Services/PhongService.cs` | `LayDanhSach(LocPhong)` (15), `Them` (161), `Sua` (174), `Xoa` (192), `KiemTraHopLe` (223), `KiemTraDoiTrangThai` (214) |
| `Services/LoaiPhongService.cs` | `LayTatCa` (combo loại phòng) |
| `DTO/PhongDTO.cs` | `PhongDTO`, `LocPhong`, `KetQuaTrang<T>` |

**5. Luồng xử lý (xem danh sách).**
1. `TaiDuLieu` tạo `LocPhong { TuKhoa, MaLoaiPhong, TrangThai, SapXep, Trang = _trang }`.
2. `LayDanhSach`: `join` Phong–LoaiPhong → `Where` theo từ khóa (số phòng / tên loại / ghi chú), loại, trạng thái → `switch` sắp xếp (`Tang`, `GiaTang`, `GiaGiam`, mặc định `SoPhong`) → `Count()` tổng → `Skip((Trang-1)*12).Take(12)` → `Select` sang `PhongDTO`.
3. Form tính `_tongTrang = Max(1, Ceiling(TongSo / 12))`; nếu trang hiện tại vượt tổng (do lọc lại) thì lùi về trang cuối và tải lại.
4. Bật/tắt `btnTruoc`, `btnSau`; hiển thị "Trang x/y".

**Luồng thêm/sửa/xóa.** `DocForm()` → `Them`/`Sua`/`Xoa` → `ThongBao.ThanhCong` → `LamMoiForm` + `TaiDuLieu`.

**6. Sơ đồ tuần tự.**
```mermaid
sequenceDiagram
    actor AD as Admin
    participant F as FormPhong
    participant S as PhongService
    participant DB as SQL Server
    AD->>F: Nhập từ khóa, chọn lọc, bấm Tìm
    F->>F: _trang = 1, tạo LocPhong
    F->>S: LayDanhSach(loc)
    S->>DB: SELECT COUNT(*) ... WHERE ...
    S->>DB: SELECT ... ORDER BY ... OFFSET 0 ROWS FETCH NEXT 12 ROWS
    DB-->>S: 12 dòng
    S-->>F: KetQuaTrang(DanhSach, TongSo)
    F->>F: Tính tổng trang, gán DataSource
    AD->>F: Bấm Sau
    F->>F: _trang++
    F->>S: LayDanhSach(loc trang 2)
    AD->>F: Chọn dòng, sửa, bấm Sửa
    F->>S: Sua(DocForm())
    S->>S: KiemTraHopLe, trùng số phòng?, KiemTraDoiTrangThai
    S->>DB: UPDATE Phong
    F->>S: LayDanhSach(loc)
```

**7. Dữ liệu.** Đọc `Phong`, `LoaiPhong`; ghi `Phong`; khi xóa đọc thêm `ChiTietDatPhong`.

**8. Quy tắc.**
- Số phòng bắt buộc, ≤ 10 ký tự, **không trùng**; tầng 1–50; loại phòng phải tồn tại; trạng thái thuộc 4 giá trị hợp lệ; ghi chú ≤ 255.
- Phòng mới chỉ được `Trong` hoặc `BaoTri`.
- Không đổi tay sang/khỏi `DangO`.
- Không xóa phòng đã có trong `ChiTietDatPhong` – gợi ý chuyển Bảo trì.

**9. Lỗi & biên.** Lọc làm giảm số trang → tự lùi trang; chưa chọn dòng mà bấm Sửa/Xóa → cảnh báo; trùng số phòng vượt qua kiểm tra (2 máy cùng lúc) → `UQ_Phong_SoPhong` chặn, `XuLyLoi` báo "Không lưu được dữ liệu".

**10. Ghi chú bảo vệ.** Đây là chức năng minh họa **phân trang Skip/Take** + **sắp xếp động** + DTO generic `KetQuaTrang<T>`. Phân trang chỉ cài cho danh sách phòng (các danh sách khác tải toàn bộ).

---

## F05 – Quản lý loại phòng và dịch vụ (CRUD danh mục)

> Hai màn hình có cùng khuôn mẫu nên mô tả chung; khác biệt ghi rõ.

**1. Mục đích.** Quản lý bảng giá phòng (`LoaiPhong`) và danh mục dịch vụ (`DichVu`).

**2. Vai trò.** Admin.

**3. Điểm vào.** Menu *Danh mục → Loại phòng* (`FormLoaiPhong`) và *Danh mục → Dịch vụ* (`FormDichVu`).

**4. File & phương thức.**

| | Loại phòng | Dịch vụ |
|---|---|---|
| Form | `Forms/FormLoaiPhong.cs`: `TaiDuLieu`, `DocForm`, `btnThem_Click`, `btnSua_Click`, `btnXoa_Click` | `Forms/FormDichVu.cs`: cùng tên handler, thêm `chkChiDangKD` |
| Service | `LoaiPhongService.LayDanhSach(tuKhoa)`, `Them`, `Sua`, `Xoa`, `KiemTraHopLe` | `DichVuService.LayDanhSach(tuKhoa, chiDangKinhDoanh)`, `Them`, `Sua`, `Xoa`, `KiemTraHopLe` |
| DTO | `LoaiPhongDTO` (có `SoLuongPhong`) | `DichVuDTO` (có `SoLanSuDung`) |

**5. Luồng xử lý.**
1. `LayDanhSach` dùng truy vấn con đếm: `SoLuongPhong = db.Phong.Count(p => p.MaLoaiPhong == l.MaLoaiPhong)` / `SoLanSuDung = db.SuDungDichVu.Count(s => s.MaDV == d.MaDV)` (EF dịch thành subquery trong SELECT).
2. Thêm: `KiemTraHopLe` → chặn trùng tên → `Add` → `SaveChanges`.
3. Sửa: `Find` → chặn trùng tên với bản ghi khác → gán từng thuộc tính → `SaveChanges`.
4. Xóa: chặn nếu còn dữ liệu phụ thuộc → `Remove` → `SaveChanges`.

**6. Sơ đồ tuần tự (Xóa dịch vụ).**
```mermaid
sequenceDiagram
    actor AD as Admin
    participant F as FormDichVu
    participant S as DichVuService
    participant DB as SQL Server
    AD->>F: Chọn dịch vụ, bấm Xóa, xác nhận
    F->>S: Xoa(maDV)
    S->>DB: Find DichVu(maDV)
    S->>DB: SuDungDichVu.Any(MaDV == maDV)?
    alt Đã từng được gọi
        S-->>F: throw NghiepVuException("...bỏ chọn Đang kinh doanh để ngừng bán")
        F-->>AD: Cảnh báo
    else Chưa dùng
        S->>DB: DELETE DichVu
        S-->>F: OK
        F->>S: LayDanhSach(tuKhoa, chiDangKD)
    end
```

**7. Dữ liệu.** `LoaiPhong` (+ đọc `Phong`), `DichVu` (+ đọc `SuDungDichVu`).

**8. Quy tắc.**
- Loại phòng: tên bắt buộc ≤ 50, không trùng; giá > 0; số người 1–10; mô tả ≤ 255; không xóa khi còn phòng thuộc loại.
- Dịch vụ: tên ≤ 100, đơn vị tính ≤ 20, đơn giá ≥ 0, không trùng tên; không xóa khi đã được dùng (chỉ bỏ "Đang kinh doanh").
- Đổi giá **không** ảnh hưởng phiếu/hóa đơn cũ (đơn giá đã được chép sang `ChiTietDatPhong` / `SuDungDichVu`) – ghi trong XML comment của `LoaiPhongService.Sua` và `DichVuService.Sua`.

**9. Lỗi & biên.** Ràng buộc SQL `CK_LoaiPhong_Gia`, `CK_LoaiPhong_SoNguoi`, `UQ_LoaiPhong_TenLoai`, `UQ_DichVu_TenDV`, `CK_DichVu_DonGia` là chốt chặn cuối.

**10. Ghi chú bảo vệ.** Mẫu "xóa mềm" (khóa/ngừng thay vì xóa) để bảo toàn lịch sử hóa đơn.

---

## F06 – Quản lý nhân viên

**1. Mục đích.** Thêm/sửa/khóa/xóa tài khoản nhân viên, gán vai trò.

**2. Vai trò.** Admin.

**3. Điểm vào.** Menu *Danh mục → Nhân viên* → `FormNhanVien`.

**4. File & phương thức.** `Forms/FormNhanVien.cs`: `FormNhanVien_Load`, `TaiDuLieu`, `DocForm`, `btnThem_Click` (76), `btnSua_Click` (93), `btnXoa_Click` (113). `Services/NhanVienService.cs`: `LayDanhSach` (48), `Them` (76), `Sua` (92), `Xoa` (116), `KiemTraHopLe` (128), `KiemTraMatKhau` (144).

**5. Luồng xử lý.**
1. `LayDanhSach(tuKhoa, vaiTro)`: lọc theo họ tên/tên đăng nhập, vai trò; sắp xếp theo vai trò rồi tên; đếm `SoPhieuDaLap = db.DatPhong.Count(d => d.MaNV == x.MaNV)`; gán tên vai trò hiển thị.
2. Thêm: `Them(nv, txtMatKhau.Text)` → kiểm tra → chặn trùng tên đăng nhập → `MatKhauHash = MaHoa.BamMatKhau(matKhau)`.
3. Sửa: `Sua(DocForm(), txtMatKhau.Text, Session.MaNV)`; để trống mật khẩu thì giữ hash cũ.
4. Xóa: `Xoa(_maDangChon, Session.MaNV)`.

**6. Sơ đồ tuần tự (Sửa).**
```mermaid
sequenceDiagram
    actor AD as Admin
    participant F as FormNhanVien
    participant S as NhanVienService
    participant MH as MaHoa
    participant DB as SQL Server
    AD->>F: Chọn nhân viên, đổi vai trò / bỏ Đang làm, bấm Sửa
    F->>S: Sua(DocForm(), txtMatKhau.Text, Session.MaNV)
    S->>S: KiemTraHopLe: trim, ToLower, regex tên đăng nhập, SĐT
    S->>DB: Find NhanVien, Any(trùng TenDangNhap)?
    alt Tự khóa / tự hạ quyền chính mình
        S-->>F: throw NghiepVuException
    else Hợp lệ
        opt Có nhập mật khẩu mới
            S->>MH: BamMatKhau(matKhauMoi)
        end
        S->>DB: UPDATE NhanVien
        S-->>F: OK
    end
```

**7. Dữ liệu.** Đọc/ghi `NhanVien`; đọc `DatPhong`, `HoaDon` khi đếm/xóa.

**8. Quy tắc.**
- Họ tên bắt buộc ≤ 100; tên đăng nhập regex `^[a-z0-9_.]{3,50}$` (tự chuyển chữ thường), không trùng; vai trò thuộc `HienThi.VaiTro`; SĐT (nếu có) 10 số bắt đầu bằng 0; mật khẩu ≥ 6.
- Không thể tự khóa, tự hạ quyền, tự xóa tài khoản đang đăng nhập (so `nv.MaNV == maNVDangNhap`).
- Không xóa nhân viên đã lập phiếu hoặc hóa đơn – chỉ khóa.

**9. Lỗi & biên.** `CK_NhanVien_VaiTro`, `UQ_NhanVien_TenDangNhap` trong SQL chặn dữ liệu sai nếu bỏ qua service.

**10. Ghi chú bảo vệ.** `maNVDangNhap` được truyền từ form – service không phụ thuộc `Session` nên có thể gọi/kiểm thử độc lập.

---

## F07 – Quản lý khách hàng & lịch sử lưu trú

**1. Mục đích.** Lưu hồ sơ khách (người Việt dùng CCCD, người nước ngoài dùng hộ chiếu), tìm kiếm, xem lịch sử đặt phòng và tổng chi tiêu.

**2. Vai trò.** Admin, Lễ tân.

**3. Điểm vào.** Menu *Danh mục → Khách hàng*, nút toolbar `tsbKhachHang`; hoặc nút **+ Khách mới** trên `FormDatPhong` (mở `FormKhachHang` dạng **hộp thoại modal**). Nút *Lịch sử* mở `FormLichSuKhach`.

**4. File & phương thức.**

| File | Phương thức |
|---|---|
| `Forms/FormKhachHang.cs` | `FormKhachHang_Load`, `TaiQuocTich`, `TaiDuLieu`, `DocForm`, `btnThem_Click` (118), `btnSua_Click`, `btnXoa_Click`, `btnLichSu_Click` (184), thuộc tính `MaKHVuaThem` |
| `Forms/FormLichSuKhach.cs` | constructor `(int maKH, string tenKhach)`, `FormLichSuKhach_Load` |
| `Services/KhachHangService.cs` | `LayDanhSach` (16), `LayDanhSachQuocTich` (53), `LayChoCombo` (61), `Them` (76), `Sua` (88), `Xoa` (107), `KiemTraHopLe` (118) |
| `Services/DatPhongService.cs` | `LichSuKhach` (192), `LayPhongTheoPhieu` (228) |

**5. Luồng xử lý.**
1. `LayDanhSach(tuKhoa, quocTich, sapXep)`: lọc tên/CCCD/SĐT + quốc tịch; `SoLanLuuTru` = số phiếu `DaTra`; sắp xếp `TenAZ` / `LuuTruNhieu` / mặc định mã giảm dần.
2. Thêm: `Them(kh)` trả `MaKH`. Nếu form đang mở **modal** (`if (Modal)`) → `DialogResult = OK`, đóng để `FormDatPhong` chọn sẵn khách mới.
3. Lịch sử: `LichSuKhach(maKH)` – **left join** `DatPhong` với `HoaDon`; ngày nhận/trả ưu tiên ngày **thực tế** (`Min(NgayNhanThucTe)`, `Max(NgayTraThucTe)`) nếu có; ghép số phòng bằng `LayPhongTheoPhieu`. Form tổng hợp số lần ở, số lần hủy, tổng chi tiêu bằng LINQ trong bộ nhớ.

**6. Sơ đồ tuần tự (thêm khách từ màn hình Đặt phòng).**
```mermaid
sequenceDiagram
    actor LT as Lễ tân
    participant DP as FormDatPhong
    participant KH as FormKhachHang (modal)
    participant S as KhachHangService
    participant DB as SQL Server
    LT->>DP: Bấm "+ Khách mới"
    DP->>KH: new FormKhachHang().ShowDialog(this)
    LT->>KH: Nhập thông tin, bấm Thêm
    KH->>S: Them(DocForm())
    S->>S: KiemTraHopLe (CCCD/hộ chiếu, SĐT, email, tuổi ≥ 16)
    S->>DB: Any(CCCD trùng)?
    S->>DB: INSERT KhachHang
    S-->>KH: MaKH mới
    KH->>KH: Modal → DialogResult = OK, Close()
    KH-->>DP: OK, MaKHVuaThem
    DP->>DP: TaiKhachHang(f.MaKHVuaThem) chọn sẵn khách
```

**7. Dữ liệu.** Đọc/ghi `KhachHang`; đọc `DatPhong`, `HoaDon`, `ChiTietDatPhong`, `Phong` cho lịch sử.

**8. Quy tắc (`KhachHangService.KiemTraHopLe`).**
- Họ tên bắt buộc ≤ 100; CCCD/hộ chiếu bắt buộc, tự `ToUpper`; SĐT bắt buộc; quốc tịch trống → "Việt Nam".
- Người Việt: CCCD đúng 12 số (`KiemTra.LaCCCD`), SĐT `^0\d{9}$`.
- Người nước ngoài: hộ chiếu 6–12 chữ/số, SĐT `^\+?\d{8,14}$`.
- Email (nếu có) đúng định dạng; ngày sinh: ≥ 16 tuổi, năm ≥ 1900.
- CCCD không trùng; không xóa khách đã có phiếu đặt.

**9. Lỗi & biên.** `UQ_KhachHang_CCCD`, `CK_KhachHang_GioiTinh` trong SQL; cột `CCCD` là `VARCHAR(12)` nên hộ chiếu tối đa 12 ký tự – khớp regex.

**10. Ghi chú bảo vệ.** Một form dùng 2 chế độ (nhúng và modal) nhờ thuộc tính `Form.Modal`. Lịch sử dùng **left join** + truy vấn con `Min/Max` trong `select`.

---

## F08 – Tìm phòng trống

**1. Mục đích.** Tra cứu nhanh phòng còn trống trong khoảng ngày theo loại, số người, giá tối đa (chỉ xem, không đặt).

**2. Vai trò.** Admin, Lễ tân.

**3. Điểm vào.** Menu *Nghiệp vụ → Tìm phòng* → `FormTimPhong`. Cùng thuật toán được `FormDatPhong` dùng khi đặt.

**4. File & phương thức.** `Forms/FormTimPhong.cs`: `FormTimPhong_Load`, `btnTim_Click` (39). `Services/PhongService.cs`: `TimPhongTrong(...)` public (70) → `internal static TimPhongTrong(MyDbContext db, ...)` (81).

**5. Luồng xử lý.**
1. Form đọc ngày từ/đến, loại (0 = tất cả → `null`), số người, giá tối đa (0 → `null`).
2. Service: `den <= tu` → lỗi "Ngày trả phải sau ngày nhận ít nhất 1 ngày.".
3. Truy vấn: `Phong` ⨝ `LoaiPhong`, loại `BaoTri`, `SoNguoiToiDa >= soNguoi`, **và không tồn tại** chi tiết đặt phòng của phiếu `DaDat`/`DaNhan` có khoảng ngày giao nhau.
4. Lọc thêm loại/giá, sắp xếp theo giá rồi số phòng, `Select` sang `PhongTrongDTO`.
5. Form ẩn cột `Chon`, hiển thị số phòng tìm được và số đêm.

Điều kiện giao khoảng ngày (khoảng nửa mở `[tu, den)`):
```csharp
&& !(from ct in db.ChiTietDatPhong
     join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
     where ct.MaPhong == p.MaPhong
        && (dp.TrangThai == TTDatPhong.DaDat || dp.TrangThai == TTDatPhong.DaNhan)
        && dp.NgayNhanDuKien < den && dp.NgayTraDuKien > tu
     select ct.MaCTDP).Any()
```

**6. Sơ đồ tuần tự.**
```mermaid
sequenceDiagram
    actor LT as Lễ tân
    participant F as FormTimPhong
    participant S as PhongService
    participant DB as SQL Server
    LT->>F: Chọn ngày, loại, số người, giá tối đa, bấm Tìm
    F->>S: TimPhongTrong(tu, den, maLoai, soNguoi, giaToiDa)
    S->>S: using var db, gọi TimPhongTrong(db, ...)
    S->>DB: SELECT ... WHERE TrangThai <> 'BaoTri' AND NOT EXISTS (giao ngày)
    DB-->>S: phòng trống
    S-->>F: List PhongTrongDTO
    F-->>LT: Lưới kết quả + "Tìm thấy n phòng trống cho k đêm"
```

**7. Dữ liệu.** Chỉ đọc `Phong`, `LoaiPhong`, `ChiTietDatPhong`, `DatPhong`.

**8. Quy tắc.** Phòng `BaoTri` không bao giờ trống; phòng `DonDep`/`DangO` hiện tại **vẫn có thể** xuất hiện nếu không có lịch trùng (cột "Hiện tại" hiển thị trạng thái để lễ tân biết). Khách trả hôm nay và khách nhận hôm nay **không** bị coi là trùng (so sánh `<`, `>`).

**9. Lỗi & biên.** Khách ở quá `NgayTraDuKien` không được tính là chiếm phòng (giới hạn đã nêu ở `ANALYSIS_REPORT.md`).

**10. Ghi chú bảo vệ.** Đây là truy vấn LINQ phức tạp nhất về logic: **truy vấn con tương quan** dịch thành `NOT EXISTS`. Thiết kế 2 overload (public tạo context / internal dùng context của người gọi) để tái sử dụng trong transaction đặt phòng.

---

## F09 – Đặt phòng

**1. Mục đích.** Tạo phiếu đặt phòng cho 1 khách, gồm **1 hoặc nhiều phòng**, khoảng ngày dự kiến, tiền cọc, ghi chú; đảm bảo không đặt trùng.

**2. Vai trò.** Admin, Lễ tân.

**3. Điểm vào.** Menu *Nghiệp vụ → Đặt phòng* hoặc nút toolbar `tsbDatPhong` → `FormDatPhong`.

**4. File & phương thức.**

| File | Phương thức |
|---|---|
| `Forms/FormDatPhong.cs` | `FormDatPhong_Load` (27), `TaiKhachHang` (47), `BoChonKhach` (62), `btnKhachMoi_Click` (69), `btnTimPhong_Click` (79), `dtpNgay_ValueChanged` (104), `dgvPhongTrong_CurrentCellDirtyStateChanged` (113), `CapNhatTamTinh` (120), `btnDatPhong_Click` (134) |
| `Services/DatPhongService.cs` | `TaoDatPhong(int maNV, int maKH, DateTime tuNgay, DateTime denNgay, List<int> dsMaPhong, decimal tienCoc, string? ghiChu)` (67) |
| `Services/PhongService.cs` | `TimPhongTrong` public (70) và `internal static` (81) |
| `Services/KhachHangService.cs` | `LayChoCombo` (61) |

**5. Luồng xử lý.**
1. `Load`: `dtpNgayNhan.MinDate = Today`, ngày trả mặc định ngày mai; nạp combo khách (`LayChoCombo` → "Họ tên - CCCD") rồi `BoChonKhach()` để ô khách trống; nạp combo loại phòng với dòng "-- Tất cả loại --".
2. `btnTimPhong_Click` → `_phongService.TimPhongTrong(...)` → lưới có cột checkbox `Chon` (chỉ cột này được sửa).
3. Đổi ngày → `dtpNgay_ValueChanged` xóa kết quả cũ (kết quả không còn đúng với ngày mới).
4. Tick checkbox → `CurrentCellDirtyStateChanged` gọi `CommitEdit` ngay → `CellValueChanged` → `CapNhatTamTinh()` (LINQ trong bộ nhớ: `Where(p => p.Chon)`, `Sum(GiaTheoDem) × số đêm`).
5. `btnDatPhong_Click`: kiểm tra đã chọn khách, đã chọn ≥ 1 phòng → hộp xác nhận tóm tắt → `TaoDatPhong(Session.MaNV, ...)`.
6. Service (trong transaction):
   1. Kiểm tra tham số (ngày, cọc, ghi chú ≤ 255), khách tồn tại.
   2. `BeginTransaction()` → `sp_getapplock` (chờ tối đa 10 s, < 0 → "Hệ thống đang bận...").
   3. `PhongService.TimPhongTrong(db, tu, den)` **kiểm tra lại** – nếu phòng đã chọn không còn trống → "Có phòng vừa được người khác đặt...".
   4. Lấy giá hiện tại (`Phong` ⨝ `LoaiPhong`), tính tổng dự kiến; tiền cọc không được lớn hơn tổng.
   5. `Add(ItemDatPhong { TrangThai = DaDat, NgayDat = Now, ... })` → `SaveChanges()` để có `MaDatPhong` (IDENTITY).
   6. Với mỗi phòng: `Add(ItemChiTietDatPhong { DonGia = GiaTheoDem })` → `SaveChanges()` → `tran.Commit()` → trả mã phiếu.
7. Form báo "Đặt phòng thành công! Mã phiếu: ...", xóa lưới, reset cọc/ghi chú, `BoChonKhach()`.

**6. Sơ đồ tuần tự.**
```mermaid
sequenceDiagram
    actor LT as Lễ tân
    participant F as FormDatPhong
    participant DS as DatPhongService
    participant PS as PhongService
    participant DB as SQL Server
    LT->>F: Chọn khách, ngày nhận/trả, bấm Tìm phòng
    F->>PS: TimPhongTrong(tu, den, maLoai, soNguoi)
    PS-->>F: List PhongTrongDTO
    LT->>F: Tick phòng 205, 206, nhập cọc
    F->>F: CapNhatTamTinh()
    LT->>F: Đặt phòng, xác nhận Yes
    F->>DS: TaoDatPhong(Session.MaNV, maKH, tu, den, dsMaPhong, coc, ghiChu)
    DS->>DS: Kiểm tra ngày, cọc, độ dài ghi chú
    DS->>DB: KhachHang.Any(MaKH)
    DS->>DB: BEGIN TRANSACTION
    DS->>DB: EXEC sp_getapplock 'DatPhong' Exclusive
    DB-->>DS: 0 (cấp khóa) hoặc 1 (cấp sau khi chờ)
    DS->>PS: TimPhongTrong(db, tu, den)
    PS->>DB: SELECT ... NOT EXISTS (cùng transaction)
    PS-->>DS: phòng còn trống
    DS->>DB: SELECT giá Phong JOIN LoaiPhong
    DS->>DB: INSERT DatPhong (DaDat)
    DS->>DB: INSERT ChiTietDatPhong x2 (DonGia)
    DS->>DB: COMMIT (nhả applock)
    DS-->>F: maPhieu
    F-->>LT: Đặt phòng thành công, reset form
```

**7. Dữ liệu.** Đọc `KhachHang`, `Phong`, `LoaiPhong`, `ChiTietDatPhong`, `DatPhong`; ghi `DatPhong`, `ChiTietDatPhong`.

**8. Quy tắc.**
- Ngày nhận ≥ hôm nay; ngày trả > ngày nhận (cũng có `CK_DatPhong_Ngay` trong SQL).
- Tiền cọc 0 ≤ cọc ≤ tổng tiền phòng dự kiến.
- Đơn giá được **chép** vào `ChiTietDatPhong.DonGia` tại thời điểm đặt.
- `UQ_CTDP_DatPhong_Phong`: một phòng không xuất hiện 2 lần trong cùng phiếu.

**9. Lỗi & biên.**
- Hai lễ tân đặt cùng phòng cùng lúc → người sau chờ khóa, rồi nhận lỗi "Có phòng vừa được người khác đặt".
- Khóa bị giữ quá 10 s → "Hệ thống đang bận...".
- Exception ở bất kỳ bước nào trước `Commit` → `tran` bị `Dispose` → rollback, không có phiếu "mồ côi".
- ComboBox gắn `DataSource` bị lỗi giữ lựa chọn cũ khi gán `SelectedIndex = -1` một lần → `BoChonKhach()` gán 2 lần và xóa `Text` (ghi chú trong code).

**10. Ghi chú bảo vệ.**
- Không tin dữ liệu trên form: kiểm tra lại phòng trống **bên trong** transaction.
- Vì sao cần `sp_getapplock`? READ COMMITTED không khóa "khoảng trống" – 2 giao dịch cùng đọc thấy phòng trống rồi cùng INSERT. Applock tuần tự hóa đoạn "kiểm tra + ghi".
- Hướng cải tiến: khóa theo từng phòng (`@Resource = 'Phong_' + MaPhong`) để giảm chờ khi đặt các phòng khác nhau.

---

## F10 – Nhận phòng & hủy phiếu

**1. Mục đích.** Theo dõi phiếu đặt; check-in khách (phiếu `DaDat` → `DaNhan`, phòng → `DangO`); hủy phiếu chưa nhận kèm lý do.

**2. Vai trò.** Admin, Lễ tân.

**3. Điểm vào.** Menu *Nghiệp vụ → Nhận phòng* hoặc `tsbNhanPhong` → `FormNhanPhong`.

**4. File & phương thức.**

| File | Phương thức |
|---|---|
| `Forms/FormNhanPhong.cs` | `FormNhanPhong_Load` (21), `TaiDuLieu` (30), `dgvDatPhong_SelectionChanged` (50), `dgvDatPhong_CellFormatting` (59), `btnNhanPhong_Click` (73), `btnHuyPhieu_Click` (94) |
| `Services/DatPhongService.cs` | `LayDanhSach` (15), `NhanPhong` (143), `HuyDatPhong` (177), `LayPhongTheoPhieu` (228) |

**5. Luồng xử lý.**
1. `Load`: combo trạng thái mặc định `DaDat`, khoảng lọc ngày −7 → +30 ngày.
2. `LayDanhSach(trangThai, tuKhoa, tuNgay, denNgay)`: `DatPhong` ⨝ `KhachHang`, lọc, sắp xếp ngày nhận giảm dần; ghép danh sách phòng; tính `SoDem`; gán tên trạng thái.
3. `SelectionChanged`: chỉ bật *Nhận phòng* / *Hủy phiếu* khi phiếu đang chọn là `DaDat`. `CellFormatting` tô màu chữ cột trạng thái.
4. **Nhận phòng** → `NhanPhong(maDatPhong)` trong transaction:
   - Phiếu phải `DaDat`; chưa tới ngày nhận → lỗi; đã tới/qua ngày trả dự kiến → lỗi "hãy hủy phiếu và đặt lại".
   - Mọi phòng của phiếu phải đang `Trong` (không `DonDep`/`BaoTri`/`DangO`), nếu không liệt kê phòng chưa sẵn sàng.
   - Ghi `NgayNhanThucTe = Now` cho từng chi tiết; `Phong.TrangThai = DangO`; `DatPhong.TrangThai = DaNhan`; `SaveChanges` + `Commit`.
5. **Hủy phiếu** → bắt buộc nhập `txtLyDo` → xác nhận → `HuyDatPhong(ma, lyDo)`: chỉ `DaDat` → `DaHuy`; nối `"Hủy dd/MM/yyyy HH:mm: lý do"` vào `GhiChu`, cắt còn 255 ký tự.

**6. Sơ đồ tuần tự (Nhận phòng).**
```mermaid
sequenceDiagram
    actor LT as Lễ tân
    participant F as FormNhanPhong
    participant S as DatPhongService
    participant DB as SQL Server
    LT->>F: Chọn phiếu Đã đặt, bấm Nhận phòng, xác nhận
    F->>S: NhanPhong(maDatPhong)
    S->>DB: BEGIN TRANSACTION
    S->>DB: Find DatPhong
    S->>S: TrangThai == DaDat? đúng ngày?
    S->>DB: SELECT ChiTietDatPhong, Phong của phiếu
    S->>S: Lọc phòng có TrangThai khác Trong
    alt Có phòng chưa sẵn sàng
        S-->>F: throw NghiepVuException("Phòng chưa sẵn sàng: 106 (Đang dọn)...")
    else Tất cả Trống
        S->>DB: UPDATE ChiTietDatPhong.NgayNhanThucTe, Phong = DangO, DatPhong = DaNhan
        S->>DB: COMMIT
        S-->>F: OK
        F->>S: LayDanhSach(...) tải lại
    end
```

**7. Dữ liệu.** Đọc `DatPhong`, `KhachHang`, `ChiTietDatPhong`, `Phong`; ghi `ChiTietDatPhong.NgayNhanThucTe`, `Phong.TrangThai`, `DatPhong.TrangThai`, `DatPhong.GhiChu`.

**8. Quy tắc.** Chỉ phiếu `DaDat` được nhận/hủy; nhận phòng chỉ trong khoảng `NgayNhanDuKien ≤ hôm nay < NgayTraDuKien`; phiếu đã nhận/đã trả không hủy được.

**9. Lỗi & biên.** Phòng còn "Đang dọn" → phải vào Sơ đồ phòng bấm "Dọn xong" trước (thông báo hướng dẫn rõ). Hủy phiếu không dùng transaction tường minh vì chỉ cập nhật 1 bản ghi bằng 1 `SaveChanges`.

**10. Ghi chú bảo vệ.** `SaveChanges()` gom nhiều UPDATE vào một lệnh; transaction tường minh bảo đảm đọc-kiểm tra-ghi nằm trong cùng giao dịch. Hủy phiếu **không xóa** dữ liệu (giữ lịch sử, phục vụ thống kê tỷ lệ hủy).

---

## F11 – Gọi dịch vụ

**1. Mục đích.** Ghi nhận dịch vụ khách sử dụng trong thời gian ở (theo **từng phòng**), xóa dòng ghi nhầm.

**2. Vai trò.** Admin, Lễ tân.

**3. Điểm vào.** Menu *Nghiệp vụ → Gọi dịch vụ* hoặc `tsbGoiDichVu` → `FormGoiDichVu`.

**4. File & phương thức.** `Forms/FormGoiDichVu.cs`: `FormGoiDichVu_Load` (21), `dgvPhongDangO_CellClick` (37), `TaiDichVuDaDung` (45), `cboDichVu_SelectedIndexChanged` (60), `btnThemDV_Click` (66), `btnXoaDV_Click` (90). `Services/DichVuService.cs`: `LayDangKinhDoanh` (38), `LayPhongDangO` (84), `LayDichVuDaDung` (106), `ThemSuDung` (131), `XoaSuDung` (151), `KiemTraPhongDangO` (161).

**5. Luồng xử lý.**
1. `Load`: combo dịch vụ đang kinh doanh; lưới phòng đang ở = truy vấn **4 bảng** `ChiTietDatPhong` ⨝ `DatPhong` ⨝ `Phong` ⨝ `KhachHang` với `DaNhan`.
2. Chọn phòng → `LayDichVuDaDung(maCTDP)` (`SuDungDichVu` ⨝ `DichVu`), hiển thị tổng tiền dịch vụ.
3. *Thêm*: `ThemSuDung(maCTDP, maDV, soLuong)` → kiểm số lượng 1–100 → `KiemTraPhongDangO` → dịch vụ còn kinh doanh → `Add(ItemSuDungDichVu { DonGia = dv.DonGia, NgaySuDung = Now })`.
4. *Xóa*: xác nhận → `XoaSuDung(maSDDV)` → `KiemTraPhongDangO` → `Remove`.

**6. Sơ đồ tuần tự.**
```mermaid
sequenceDiagram
    actor LT as Lễ tân
    participant F as FormGoiDichVu
    participant S as DichVuService
    participant DB as SQL Server
    F->>S: LayDangKinhDoanh(), LayPhongDangO()
    S-->>F: dịch vụ, phòng đang ở
    LT->>F: Chọn phòng 102
    F->>S: LayDichVuDaDung(maCTDP)
    LT->>F: Chọn "Nước suối", SL 2, bấm Thêm
    F->>S: ThemSuDung(maCTDP, maDV, 2)
    S->>DB: SELECT DatPhong.TrangThai qua ChiTietDatPhong
    S->>S: TrangThai == DaNhan?
    S->>DB: Find DichVu, TrangThai == true?
    S->>DB: INSERT SuDungDichVu (DonGia hiện tại)
    F->>S: LayDichVuDaDung(maCTDP)
    S-->>F: danh sách + thành tiền
```

**7. Dữ liệu.** Đọc `DichVu`, `ChiTietDatPhong`, `DatPhong`, `Phong`, `KhachHang`; ghi `SuDungDichVu`.

**8. Quy tắc.** Chỉ thêm/xóa khi phiếu đang `DaNhan`; số lượng 1–100 (SQL: `CK_SDDV_SoLuong > 0`); dịch vụ ngừng kinh doanh không gọi được; đơn giá chép tại thời điểm gọi.

**9. Lỗi & biên.** Khách vừa thanh toán ở máy khác → thêm/xóa bị chặn "Phòng này không còn khách ở...".

**10. Ghi chú bảo vệ.** Dịch vụ gắn với `MaCTDP` (phòng cụ thể) chứ không gắn phiếu → phiếu nhiều phòng vẫn biết phòng nào gọi gì; hóa đơn gom lại theo phiếu.

---

## F12 – Trả phòng – thanh toán – in hóa đơn

**1. Mục đích.** Tính hóa đơn theo số đêm thực tế + dịch vụ, áp giảm giá, trừ cọc, thanh toán (3 phương thức), cập nhật trạng thái, in hóa đơn.

**2. Vai trò.** Admin, Lễ tân, Kế toán.

**3. Điểm vào.** Menu *Nghiệp vụ → Trả phòng* hoặc `tsbTraPhong` → `FormTraPhong`.

**4. File & phương thức.**

| File | Phương thức |
|---|---|
| `Forms/FormTraPhong.cs` | `FormTraPhong_Load` (28), `TaiDanhSach` (35), `dgvDangO_CellClick` (60), `numGiamGia_ValueChanged` (69), `TinhLai` (75), `HienTien` (97), `btnThanhToan_Click` (108), `InHoaDon` (135), `VeHoaDon` (144) |
| `Services/ThanhToanService.cs` | `TinhHoaDon(int, decimal)` public (14), `TinhHoaDon(MyDbContext, int, decimal, DateTime)` private static (20), `ThanhToan(int maNV, int maDatPhong, decimal giamGia, string phuongThuc)` (95) |
| `Services/DatPhongService.cs` | `LayDangO` (60) |
| `Services/TinhTien.cs` | `SoDem` (12) |
| `DTO/DichVuDTO.cs` | `HoaDonDTO`, `DongHoaDonDTO` |

**5. Luồng xử lý.**
1. `Load`: combo phương thức từ `HienThi.PhuongThucThanhToan`; `TaiDanhSach` → `new DatPhongService().LayDangO()` (= `LayDanhSach(DaNhan)`), ẩn bớt cột.
2. Chọn khách → `TinhLai()` → `_service.TinhHoaDon(maDatPhong, giamGia)` (**chưa lưu**):
   - Truy vấn 3 bảng `ChiTietDatPhong` ⨝ `Phong` ⨝ `LoaiPhong` → mỗi phòng 1 dòng: `SoDem(NgayNhanThucTe ?? NgayNhanDuKien, DateTime.Now) × DonGia`.
   - Truy vấn 3 bảng `SuDungDichVu` ⨝ `ChiTietDatPhong` ⨝ `DichVu` → `group by (TenDV, DonViTinh, DonGia)` → `Sum(SoLuong)`, `Sum(SoLuong × DonGia)`.
   - Giảm giá phải trong [0, tổng]; `TongTien = TienPhong + TienDichVu − GiamGia`.
3. `HienTien` hiển thị; `ConPhaiTra < 0` → "Hoàn lại khách".
4. Đổi giảm giá → `numGiamGia_ValueChanged` → tính lại (giảm giá sai → cảnh báo và đặt về 0).
5. *Thanh toán* → xác nhận → `ThanhToan(Session.MaNV, ...)` trong transaction:
   1. Phương thức phải thuộc danh sách; phiếu phải `DaNhan`.
   2. `bayGio = Now`; tính lại hóa đơn bằng **cùng** `TinhHoaDon(db, ..., bayGio)`.
   3. `NgayTraThucTe = bayGio`; phòng → `DonDep`; phiếu → `DaTra`; `Add(ItemHoaDon)`; `SaveChanges` + `Commit`.
   4. Gán `MaHD`, `PhuongThucTT`, `NhanVienLap` vào DTO và trả về.
6. Form tải lại danh sách, bật nút *In hóa đơn*, hỏi in ngay → `InHoaDon()` tạo `PrintDocument` + `PrintPreviewDialog`; `VeHoaDon` vẽ bằng `Graphics.DrawString/DrawLine`.

**6. Sơ đồ tuần tự.**
```mermaid
sequenceDiagram
    actor TN as Thu ngân
    participant F as FormTraPhong
    participant S as ThanhToanService
    participant T as TinhTien
    participant DB as SQL Server
    TN->>F: Chọn khách đang ở
    F->>S: TinhHoaDon(maDatPhong, 0)
    S->>DB: Find DatPhong, KhachHang
    S->>DB: SELECT phòng (3 bảng)
    S->>T: SoDem(ngayNhanThucTe, Now)
    S->>DB: SELECT dịch vụ GROUP BY (3 bảng)
    S-->>F: HoaDonDTO tạm
    TN->>F: Nhập giảm giá, chọn Tiền mặt, bấm Thanh toán, Yes
    F->>S: ThanhToan(Session.MaNV, maDatPhong, giamGia, phuongThuc)
    S->>DB: BEGIN TRANSACTION
    S->>S: TrangThai == DaNhan?
    S->>S: TinhHoaDon(db, ..., bayGio)
    S->>DB: UPDATE ChiTietDatPhong.NgayTraThucTe, Phong = DonDep, DatPhong = DaTra
    S->>DB: INSERT HoaDon
    S->>DB: COMMIT
    S->>DB: Find NhanVien (tên thu ngân)
    S-->>F: HoaDonDTO (MaHD)
    F->>F: TaiDanhSach(), hỏi in
    F->>F: InHoaDon(): PrintPreviewDialog + VeHoaDon
```

**7. Dữ liệu.** Đọc `DatPhong`, `KhachHang`, `ChiTietDatPhong`, `Phong`, `LoaiPhong`, `SuDungDichVu`, `DichVu`, `NhanVien`; ghi `ChiTietDatPhong.NgayTraThucTe`, `Phong.TrangThai`, `DatPhong.TrangThai`, `HoaDon`.

**8. Quy tắc.**
- Số đêm tối thiểu 1 (nhận và trả cùng ngày vẫn tính 1 đêm) – `TinhTien.SoDem`.
- Tính tiền theo **ngày thực tế**, không theo ngày dự kiến → trả sớm tính ít đêm hơn, trả muộn tính nhiều hơn.
- Giảm giá 0 ≤ giảm ≤ tổng (SQL: `CK_HoaDon_GiamGia >= 0`).
- Mỗi phiếu tối đa 1 hóa đơn (`UQ_HoaDon_DatPhong`).
- Phương thức thuộc `{"Tiền mặt", "Chuyển khoản", "Thẻ"}` (khớp `CK_HoaDon_PhuongThuc`).

**9. Lỗi & biên.**
- Bấm thanh toán 2 lần / 2 máy cùng thanh toán: lần 2 thấy phiếu không còn `DaNhan` → lỗi; nếu lọt qua đồng thời thì `UQ_HoaDon_DatPhong` chặn và rollback.
- Tiền cọc > tổng → hiển thị "Hoàn lại khách" (không lỗi).
- Hóa đơn tạm tính dùng `DateTime.Now` lúc xem; hóa đơn chính thức dùng `bayGio` lúc thanh toán (có thể khác nếu qua nửa đêm – số liệu cuối cùng là bản tính lại trong transaction).

**10. Ghi chú bảo vệ.**
- Một hàm tính (`TinhHoaDon` private static nhận `db`) dùng cho cả xem trước lẫn lưu → không lệch công thức.
- Ví dụ rõ về **transaction 4 bước** và **group by nhiều khóa**.
- Chưa cài đặt: trả từng phòng riêng trong phiếu nhiều phòng, xuất hóa đơn PDF trực tiếp (dùng "Microsoft Print to PDF" qua hộp thoại in).

---

## F13 – Thống kê doanh thu / loại phòng / khách hàng

**1. Mục đích.** Báo cáo cho quản lý/kế toán: bảng số liệu + biểu đồ cột + xuất Excel.

**2. Vai trò.** Admin, Kế toán (menu `mnuThongKe`).

**3. Điểm vào.** Menu *Thống kê* → `FormThongKeDoanhThu`, `FormThongKePhong`, `FormThongKeKhachHang`.

**4. File & phương thức.**

| Màn hình | Form | Service | Truy vấn |
|---|---|---|---|
| Doanh thu | `FormThongKeDoanhThu`: `Load` (18), `btnXem_Click` (31), `btnXuatExcel_Click` | `ThongKeDoanhThuService.DoanhThuTheoThang(nam)` (13), `TopDichVu(nam, soLuong)` (37), `LayCacNam` (54) | `HoaDon` group theo tháng; `SuDungDichVu` ⨝ `DichVu` group theo tên |
| Loại phòng | `FormThongKePhong`: `Load` (22), `btnXem_Click` (30), `VeBieuDo` (49) | `ThongKePhongService.ThongKeTheoLoaiPhong(tuNgay, denNgay)` (17) | 4 bảng → group join trong bộ nhớ |
| Khách hàng | `FormThongKeKhachHang`: `Load` (18), `btnXem_Click` (31) | `ThongKeKhachHangService.TopKhachHang(nam, soLuong)` (14), `LuotDatTheoThang(nam)` (34), `LayCacNam` (65) | `HoaDon` ⨝ `DatPhong` ⨝ `KhachHang` group; `DatPhong` group theo tháng, đếm có điều kiện |

**5. Luồng xử lý (doanh thu).**
1. `Load`: `cboNam.DataSource = LayCacNam()` (các năm có hóa đơn, luôn có năm hiện tại) → tự gọi `btnXem_Click`.
2. `DoanhThuTheoThang(nam)`: `Where(Year == nam).GroupBy(Month).Select(Count, Sum...)` trên SQL → bổ sung tháng trống bằng `Enumerable.Range(1, 12)` để đủ 12 cột.
3. `TopDichVu(nam, 10)`: group theo `TenDV`, `OrderByDescending(DoanhThu).Take(10)`.
4. Form gán `DataSource` cho 2 lưới, gọi `bieuDo.DatDuLieu(...)` → `BieuDoCot.Invalidate()` → `OnPaint` vẽ cột.

**Loại phòng:** lấy các lượt `DaTra` có `NgayTraThucTe` trong `[tu, den+1)`, đếm số phòng mỗi loại (`GroupBy` trên SQL), rồi **group join** trong bộ nhớ: lượt thuê, số đêm (`TinhTien.SoDem`), doanh thu phòng, công suất `= 100 × đêm bán / (số phòng × số ngày)`. Combo `cboBieuDo` đổi chỉ số vẽ (công suất / lượt / doanh thu) mà không truy vấn lại.

**Khách hàng:** top khách theo `Sum(TongTien)`; lượt đặt theo tháng với `Count(x => x.TrangThai == DaTra)`, `Count(... DaHuy)`, tỷ lệ hủy làm tròn 1 chữ số.

**6. Sơ đồ tuần tự (doanh thu).**
```mermaid
sequenceDiagram
    actor KT as Kế toán
    participant F as FormThongKeDoanhThu
    participant S as ThongKeDoanhThuService
    participant DB as SQL Server
    participant B as BieuDoCot
    F->>S: LayCacNam()
    S-->>F: [2026, 2025]
    KT->>F: Chọn năm, bấm Xem
    F->>S: DoanhThuTheoThang(nam)
    S->>DB: SELECT DATEPART(month, NgayLap), COUNT, SUM ... GROUP BY DATEPART(month, NgayLap)
    S->>S: Bổ sung đủ 12 tháng
    S-->>F: 12 DoanhThuThangDTO
    F->>B: DatDuLieu(("T1", doanhThu)...)
    B->>B: Invalidate → OnPaint vẽ cột
    F->>S: TopDichVu(nam, 10)
    S->>DB: SELECT TOP(10) TenDV, SUM ... GROUP BY TenDV ORDER BY doanh thu DESC
    F->>B: DatDuLieu(top dịch vụ)
```

**7. Dữ liệu.** Chỉ đọc: `HoaDon`, `SuDungDichVu`, `DichVu`, `DatPhong`, `KhachHang`, `ChiTietDatPhong`, `Phong`, `LoaiPhong`.

**8. Quy tắc.** Doanh thu tính theo **ngày lập hóa đơn**; thống kê loại phòng tính theo **ngày trả thực tế**; lượt đặt tính theo **ngày đặt**. `FormThongKePhong` chặn "Đến ngày" < "Từ ngày".

**9. Lỗi & biên.** Năm không có dữ liệu → 12 cột bằng 0; biểu đồ rỗng hiện "Chưa có dữ liệu".

**10. Ghi chú bảo vệ.** Minh họa `GroupBy` + hàm tổng hợp được EF dịch sang SQL, và **group join** (`join ... into nhom`) trong LINQ to Objects. Biểu đồ là control **tự viết** kế thừa `Control` (không dùng thư viện chart).

---

## F14 – Sao lưu & phục hồi CSDL

**1. Mục đích.** Sao lưu toàn bộ CSDL ra file `.bak` và phục hồi từ file.

**2. Vai trò.** Admin.

**3. Điểm vào.** Menu *Hệ thống → Sao lưu/Phục hồi* → `FormSaoLuu`.

**4. File & phương thức.** `Forms/FormSaoLuu.cs`: `GhiNhatKy` (16), `btnSaoLuu_Click` (21), `btnPhucHoi_Click` (47). `Services/SaoLuuService.cs`: `TenCSDL` (14), `SaoLuu` (17), `PhucHoi` (26).

**5. Luồng xử lý.**
1. *Sao lưu*: `SaveFileDialog` gợi ý `QuanLyKhachSan_yyyyMMdd_HHmm.bak` → `SaoLuu(path)` → `ExecuteSqlRaw("BACKUP DATABASE [" + TenCSDL + "] TO DISK = {0} WITH INIT, FORMAT", path)` (đường dẫn là **tham số**, tên CSDL lấy từ chuỗi kết nối).
2. *Phục hồi*: `OpenFileDialog` → xác nhận → `PhucHoi(path)`:
   - Tạo chuỗi kết nối tới `master`, `SqlConnection.ClearAllPools()` để đóng kết nối đang giữ CSDL.
   - Một lệnh gồm: `SET SINGLE_USER WITH ROLLBACK IMMEDIATE` → `RESTORE DATABASE ... FROM DISK = @file WITH REPLACE` → `SET MULTI_USER`; `CommandTimeout = 300`.
   - Lỗi giữa chừng → cố chạy lại `SET MULTI_USER`, rồi `throw` lại lỗi gốc.
3. Thành công → ghi nhật ký, thông báo, gọi `FormMain.DangXuatHeThong()` để đăng nhập lại.

**6. Sơ đồ tuần tự (Phục hồi).**
```mermaid
sequenceDiagram
    actor AD as Admin
    participant F as FormSaoLuu
    participant S as SaoLuuService
    participant M as SQL Server (master)
    participant FM as FormMain
    AD->>F: Bấm Phục hồi, chọn file .bak, xác nhận
    F->>S: PhucHoi(path)
    S->>S: ClearAllPools()
    S->>M: Open SqlConnection (Initial Catalog = master)
    S->>M: SINGLE_USER, RESTORE WITH REPLACE, MULTI_USER
    alt Lỗi
        S->>M: ALTER DATABASE SET MULTI_USER
        S-->>F: throw
        F->>F: GhiNhatKy("Phục hồi thất bại"), XuLyLoi
    else Thành công
        S-->>F: OK
        F->>FM: DangXuatHeThong()
        FM-->>AD: Quay về màn hình đăng nhập
    end
```

**7. Dữ liệu.** Toàn bộ CSDL `QuanLyKhachSan` (đọc khi backup, thay thế khi restore).

**8. Quy tắc.** Luôn hỏi xác nhận trước khi phục hồi; bắt buộc đăng nhập lại sau phục hồi.

**9. Lỗi & biên.** Đường dẫn file là đường dẫn **trên máy SQL Server**; tài khoản dịch vụ SQL Server phải có quyền ghi/đọc thư mục đó (thường lỗi "Access is denied" nếu chọn thư mục người dùng như Desktop). Tài khoản Windows đăng nhập SQL phải có quyền `BACKUP DATABASE`/`RESTORE`.

**10. Ghi chú bảo vệ.** Chỉ dùng ADO.NET thuần (`SqlConnection`, `SqlCommand`) ở đúng chỗ này vì EF Core không thể chạy lệnh trên CSDL đang bị thay thế. Tên CSDL không truyền được bằng tham số SQL nên đặt trong `[...]`, giá trị lấy từ chuỗi kết nối (không phải từ người dùng nhập).

---

## F15 – Xuất Excel

**1. Mục đích.** Xuất dữ liệu đang hiển thị trên bất kỳ lưới nào ra file `.xlsx`.

**2. Vai trò.** Theo form chứa nút (Phòng, Loại phòng, Dịch vụ, Nhân viên, Khách hàng, 3 màn hình thống kê).

**3. Điểm vào.** Nút *Xuất Excel* – ví dụ `FormPhong.btnXuatExcel_Click => XuatExcel.TuLuoi(dgvPhong, "DanhSachPhong")`.

**4. File & phương thức.** `Utils/XuatExcel.cs` – `TuLuoi(DataGridView dgv, string tenFile)`; thư viện `ClosedXML` (`XLWorkbook`).

**5. Luồng xử lý.**
1. Lưới rỗng → cảnh báo, dừng.
2. `SaveFileDialog` tên mặc định `{tenFile}_yyyyMMdd_HHmm.xlsx`.
3. Lấy cột `Visible`, bỏ cột checkbox, theo `DisplayIndex` → dòng 1 là `HeaderText` (tô nền xanh, chữ trắng, đậm).
4. Duyệt từng ô: `decimal` → định dạng `#,##0`; `DateTime` → `dd/MM/yyyy`; `bool` → "Có"/"Không"; còn lại `ToString()`.
5. `AdjustToContents()`, `SaveAs`, hỏi mở file → `Process.Start(... UseShellExecute = true)`.

**6. Sơ đồ tuần tự.**
```mermaid
sequenceDiagram
    actor U as Người dùng
    participant F as Form bất kỳ
    participant X as XuatExcel
    participant C as ClosedXML
    U->>F: Bấm Xuất Excel
    F->>X: TuLuoi(dgv, "DanhSachPhong")
    X->>U: SaveFileDialog
    U-->>X: Đường dẫn .xlsx
    X->>C: new XLWorkbook, Worksheets.Add("DuLieu")
    X->>C: Ghi tiêu đề + từng ô theo kiểu dữ liệu
    X->>C: SaveAs(path)
    X->>U: Hỏi mở file
```

**7. Dữ liệu.** Không truy cập CSDL – xuất đúng những gì đang hiển thị trên lưới (đã lọc/phân trang).

**8. Quy tắc.** Chỉ cột đang hiện; thứ tự theo giao diện.

**9. Lỗi & biên.** File đang mở trong Excel → `IOException` → thông báo "Không ghi được file...". Lưới phòng đang phân trang → chỉ xuất **trang hiện tại**.

**10. Ghi chú bảo vệ.** Hàm dùng chung một chỗ cho mọi form (tái sử dụng), dùng **pattern matching** `switch (giaTri) { case decimal d: ... }`.
