# Tài liệu 2 – NGUYÊN

> Đọc trước: [00_Quy_trinh_chung.md](00_Quy_trinh_chung.md). Project final để đối chiếu: `D:\BTL_DotNet\QuanLyKhachSan`.
> Phần của bạn: **dữ liệu chính (Phòng), dữ liệu liên quan (Loại phòng, Khách hàng), tìm kiếm / lọc / sắp xếp / phân trang, tìm phòng trống**. Đây là phần chứa nhiều LINQ lọc, sắp xếp, select nhất. Ngoài ra bạn viết **Mục 4 – Thiết kế CSDL** trong tài liệu đặc tả.

## Tóm tắt công việc

| Bước | Việc | File chính | Thời gian | Cần chờ |
|---|---|---|---|---|
| 1 | Lấy code, chạy SQL, làm quen dữ liệu mẫu | – | 1 giờ | Tag `v0.1-nen-tang` của Đăng |
| 2 | Service loại phòng | `DTO/PhongDTO.cs` (`LoaiPhongDTO`), `Services/LoaiPhongService.cs` | 2 giờ | – |
| 3 | Form loại phòng (khuôn CRUD đầu tiên) | `Forms/FormLoaiPhong.*` | 3 giờ | – |
| 4 | Service phòng: lọc, sắp xếp, phân trang, CRUD | `PhongDTO`, `LocPhong`, `KetQuaTrang<T>`, `Services/PhongService.cs` | 4 giờ | Bước 2 |
| 5 | Form phòng + phân trang | `Forms/FormPhong.*` | 4 giờ | Bước 4 |
| 6 | **Tìm phòng trống** (Đăng cần gấp) | `PhongTrongDTO`, `PhongService.TimPhongTrong`, `Forms/FormTimPhong.*` | 4 giờ | Bước 4 |
| 7 | Service khách hàng | `KhachHangDTO`, `KhachHangChonDTO`, `Services/KhachHangService.cs` | 3 giờ | – |
| 8 | **Form khách hàng** (Đăng cần cho đặt phòng) | `Forms/FormKhachHang.*` | 4 giờ | Bước 7 |
| 9 | Sơ đồ phòng (trang chủ) | `PhongSoDoDTO`, `LaySoDoPhong`, `DemTheoTrangThai`, `CapNhatTrangThai`, `Forms/UcSoDoPhong.*` | 4 giờ | Bước 4 |
| 10 | Nối nút Xuất Excel | `FormLoaiPhong.cs`, `FormPhong.cs`, `FormKhachHang.cs` | 30 phút | `Utils/XuatExcel.cs` của Khánh |
| 11 | Lịch sử lưu trú | `Forms/FormLichSuKhach.*` | 2 giờ | `DatPhongService.LichSuKhach` của Đăng (Bước 10 của Đăng) |
| 12 | Sao lưu / phục hồi **[ĐỀ XUẤT]** | `Services/SaoLuuService.cs`, `Forms/FormSaoLuu.*` | 3 giờ | – |

**Thứ tự ưu tiên:** Bước 6 (`TimPhongTrong`) và Bước 8 (`FormKhachHang`, `KhachHangService.LayChoCombo`) phải lên `develop` **sớm nhất có thể**, vì màn hình Đặt phòng của Đăng gọi trực tiếp các hàm này.

Mọi Form của bạn **chỉ Đăng** nối vào menu `FormMain`. Trong mô tả PR ghi rõ: "Đăng nối `mnuPhong` → `new FormPhong()`".

---

## Bước 1 – Lấy code, chạy SQL, làm quen dữ liệu mẫu

**Mục tiêu:** máy bạn chạy được bản nền tảng của Đăng; bạn biết dữ liệu mẫu có gì để test.
**Phụ thuộc:** tag `v0.1-nen-tang`.

```powershell
git clone https://github.com/<tai-khoan-dang>/QuanLyKhachSan.git D:\BTL\QuanLyKhachSan
```

```powershell
cd D:\BTL\QuanLyKhachSan
```

```powershell
git checkout develop
```

Mở SSMS, kết nối `.\SQLEXPRESS` (tick *Trust server certificate*), mở `Database\QuanLyKhachSan.sql`, F5. Mở `QuanLyKhachSan.sln` bằng **File → Open → Project/Solution**, F5, đăng nhập `admin / 123456`.

### Dữ liệu seed của Đăng mà bạn dùng

```sql
USE QuanLyKhachSan;
SELECT * FROM LoaiPhong;                          -- 5 loại: Standard Đơn ... Suite
SELECT SoPhong, Tang, MaLoaiPhong, TrangThai FROM Phong ORDER BY SoPhong;   -- 30 phòng, 305 đang bảo trì
SELECT HoTen, CCCD, SDT, QuocTich FROM KhachHang; -- 25 khách, 5 người nước ngoài (hộ chiếu)
```

| Bạn test gì | Dùng dữ liệu nào |
|---|---|
| CRUD loại phòng, phòng | Seed của Đăng (có ngay sau Bước 1) |
| Chặn xóa loại phòng đang dùng | Loại phòng mã 1–5 đều có phòng |
| Chặn xóa phòng / khách đã có lịch sử | Cần bảng `DatPhong`, `ChiTietDatPhong` có dữ liệu: có sau khi Khánh merge **vùng dữ liệu 12 tháng** (Bước 4 của Khánh) |
| Tìm phòng trống bị loại phòng đang bận | Cần phiếu `DaDat`/`DaNhan`: có trong vùng dữ liệu của Khánh, hoặc tự chèn (dưới đây) |

**Cách thêm dữ liệu mẫu để thử** (chạy tay trong SSMS, **không commit** vào script; script là của Đăng/Khánh):

```sql
-- Một phiếu đã đặt phòng 201 từ ngày mai, 2 đêm (để thử TimPhongTrong)
DECLARE @dp INT;
INSERT DatPhong (MaKH, MaNV, NgayNhanDuKien, NgayTraDuKien, TienCoc, TrangThai)
VALUES (1, 2, DATEADD(DAY,1,CAST(GETDATE() AS DATE)), DATEADD(DAY,3,CAST(GETDATE() AS DATE)), 0, 'DaDat');
SET @dp = SCOPE_IDENTITY();
INSERT ChiTietDatPhong (MaDatPhong, MaPhong, DonGia)
SELECT @dp, MaPhong, 600000 FROM Phong WHERE SoPhong = '201';
```

Muốn dữ liệu thử **cố định cho cả nhóm**: tạo PR sửa `Database/QuanLyKhachSan.sql`, ghi rõ trong mô tả, nhờ Đăng duyệt.

**Lỗi thường gặp:** mở bằng *Open Folder* (không có Solution Explorer; xem mục 3.4 Tài liệu 0); quên chạy lại SQL sau khi `git pull` có thay đổi script.
**Điểm dừng:** không commit. Xong khi đăng nhập được và 3 câu SELECT ra 5 / 30 / 25 dòng.

---

## Bước 2 – Service loại phòng

**Mục tiêu:** có lớp nghiệp vụ cho Loại phòng: danh sách (kèm số phòng mỗi loại), thêm, sửa, xóa có kiểm tra.
**Phụ thuộc:** Bước 1.

```powershell
git checkout -b feature/nguyen-loaiphong develop
```

### File cần tạo / sửa

`QuanLyKhachSan/DTO/PhongDTO.cs` (thêm vào **vùng của Nguyên**), `QuanLyKhachSan/Services/LoaiPhongService.cs` (mới).

### Code – DTO

```csharp
// ===== Vùng của Nguyên =====
// DTO = lớp chỉ để hiển thị lên DataGridView. [DisplayName] là tiêu đề cột.
public class LoaiPhongDTO
{
    [DisplayName("Mã")] public int MaLoaiPhong { get; set; }
    [DisplayName("Tên loại")] public string TenLoai { get; set; } = "";
    [DisplayName("Giá/đêm")] public decimal GiaTheoDem { get; set; }
    [DisplayName("Số người tối đa")] public int SoNguoiToiDa { get; set; }
    [DisplayName("Số phòng")] public int SoLuongPhong { get; set; }     // cột tính toán, không có trong bảng
    [DisplayName("Mô tả")] public string? MoTa { get; set; }
}
```

### Code – `Services/LoaiPhongService.cs`

```csharp
using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    /// <summary>Nghiệp vụ Loại phòng (dữ liệu liên quan của Phòng). Phụ trách: Nguyên</summary>
    public class LoaiPhongService
    {
        public List<LoaiPhongDTO> LayDanhSach(string tuKhoa)
        {
            tuKhoa = tuKhoa.Trim();
            using var db = new MyDbContext();

            // [LINQ - Lọc + Sắp xếp + Chuyển đổi + Truy vấn 2 bảng]
            var q = from l in db.LoaiPhong
                    where tuKhoa == "" || l.TenLoai.Contains(tuKhoa)
                    orderby l.GiaTheoDem
                    select new LoaiPhongDTO
                    {
                        MaLoaiPhong = l.MaLoaiPhong,
                        TenLoai = l.TenLoai,
                        GiaTheoDem = l.GiaTheoDem,
                        SoNguoiToiDa = l.SoNguoiToiDa,
                        MoTa = l.MoTa,
                        SoLuongPhong = db.Phong.Count(p => p.MaLoaiPhong == l.MaLoaiPhong)   // truy vấn con sang bảng Phong
                    };
            return q.ToList();
        }

        /// <summary>Tất cả loại phòng, dùng đổ vào ComboBox (FormPhong, FormTimPhong, FormDatPhong dùng chung).</summary>
        public List<ItemLoaiPhong> LayTatCa()
        {
            using var db = new MyDbContext();
            return db.LoaiPhong.OrderBy(l => l.GiaTheoDem).ToList();
        }

        public void Them(ItemLoaiPhong loai)
        {
            KiemTraHopLe(loai);
            using var db = new MyDbContext();
            if (db.LoaiPhong.Any(l => l.TenLoai == loai.TenLoai))             // chặn trùng tên
                throw new NghiepVuException($"Loại phòng \"{loai.TenLoai}\" đã tồn tại.");
            db.LoaiPhong.Add(loai);
            db.SaveChanges();
        }

        public void Xoa(int maLoaiPhong)
        {
            using var db = new MyDbContext();
            var loai = db.LoaiPhong.Find(maLoaiPhong) ?? throw new NghiepVuException("Loại phòng không còn tồn tại.");
            // Ràng buộc khóa ngoại: không xóa loại phòng đang có phòng dùng
            if (db.Phong.Any(p => p.MaLoaiPhong == maLoaiPhong))
                throw new NghiepVuException("Loại phòng này đang có phòng sử dụng, không thể xóa.");
            db.LoaiPhong.Remove(loai);
            db.SaveChanges();
        }

        private static void KiemTraHopLe(ItemLoaiPhong loai)
        {
            loai.TenLoai = loai.TenLoai.Trim();
            KiemTra.BatBuoc(loai.TenLoai, "tên loại phòng");
            KiemTra.DoDaiToiDa(loai.TenLoai, 50, "Tên loại phòng");
            KiemTra.DoDaiToiDa(loai.MoTa, 255, "Mô tả");
            if (loai.GiaTheoDem <= 0) throw new NghiepVuException("Giá theo đêm phải lớn hơn 0.");
            if (loai.SoNguoiToiDa < 1 || loai.SoNguoiToiDa > 10)
                throw new NghiepVuException("Số người tối đa phải từ 1 đến 10.");
        }
    }
}
```

`Sua(ItemLoaiPhong loai)`: chép từ final. Tìm bản ghi cũ bằng `Find`, kiểm tra trùng tên **trừ chính nó** (`l.TenLoai == loai.TenLoai && l.MaLoaiPhong != loai.MaLoaiPhong`), gán từng trường, `SaveChanges()`.

### Giải thích

- Kiểm tra ở **2 tầng**: Service kiểm tra trước để báo lỗi tiếng Việt dễ hiểu; CSDL có `UQ_LoaiPhong_TenLoai`, `CK_LoaiPhong_Gia`, `FK_Phong_LoaiPhong` làm hàng rào cuối.
- `Find(ma)` tìm theo khóa chính; `?? throw` biến kết quả `null` thành thông báo thân thiện.
- Sửa giá loại phòng **không làm sai phiếu cũ**, vì `ChiTietDatPhong.DonGia` đã lưu giá lúc đặt.

### LINQ trong bước

| Câu | Loại | Thầy có thể hỏi → trả lời |
|---|---|---|
| `where tuKhoa == "" \|\| l.TenLoai.Contains(tuKhoa)` | Lọc | "Bỏ trống ô tìm thì sao?" → vế `tuKhoa == ""` đúng nên lấy hết |
| `orderby l.GiaTheoDem` | Sắp xếp | "Giá giảm dần?" → `orderby l.GiaTheoDem descending` |
| `select new LoaiPhongDTO {...}` | Chuyển đổi | "Sao cần DTO?" → thêm cột `SoLuongPhong` không có trong bảng; đặt tiêu đề cột tiếng Việt |
| `db.Phong.Count(p => p.MaLoaiPhong == l.MaLoaiPhong)` | Truy vấn 2 bảng | Dịch ra SQL là truy vấn con `(SELECT COUNT(*) FROM Phong WHERE ...)` |
| `db.Phong.Any(...)` | Kiểm tra tồn tại | `Any` dịch thành `EXISTS`, dừng ngay khi gặp dòng đầu, nhanh hơn `Count() > 0` |

### Kiểm tra

Test ở Bước 3 qua giao diện. Kết quả `LayDanhSach("")` phải khớp:

```sql
SELECT l.TenLoai, l.GiaTheoDem, COUNT(p.MaPhong) SoPhong
FROM LoaiPhong l LEFT JOIN Phong p ON p.MaLoaiPhong = l.MaLoaiPhong
GROUP BY l.TenLoai, l.GiaTheoDem ORDER BY l.GiaTheoDem;     -- 5 dòng, mỗi loại 6 phòng
```

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| Sửa loại phòng giữ nguyên tên vẫn báo "đã tồn tại" | Thiếu điều kiện `&& l.MaLoaiPhong != loai.MaLoaiPhong` |
| `CS0246 LoaiPhongDTO not found` | Thiếu `using QuanLyKhachSan.DTO;` |

**Điểm dừng:** commit `feat(loaiphong): LoaiPhongService co kiem tra va chan xoa`.

---

## Bước 3 – Form loại phòng (khuôn CRUD đầu tiên)

**Mục tiêu:** màn hình thêm/sửa/xóa/tìm loại phòng. Các Form CRUD sau (Phòng, Khách hàng) làm theo đúng khuôn này.
**Phụ thuộc:** Bước 2.

### Thao tác trong Visual Studio

Chuột phải `Forms` → **Add → Form (Windows Forms)** → `FormLoaiPhong.cs`. Thuộc tính Form: Text `Quản lý loại phòng`, Font **Segoe UI 10**, ClientSize 1100; 600, BackColor 243; 246; 252, AutoScaleMode Dpi.

Kéo **theo thứ tự** `grpThongTin` → `pnlTimKiem` → `dgvLoaiPhong`. Mở *View → Other Windows → Document Outline*: `dgvLoaiPhong` (Dock Fill) phải nằm **trên cùng** danh sách.

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| GroupBox | `grpThongTin` | Text `Thông tin loại phòng`, **Dock Top**, Height 165, BackColor White | – |
| Label + TextBox | `lblTenLoai`, `txtTenLoai` | Text `Tên loại (*):`; MaxLength 50, Width 200 | – |
| Label + NumericUpDown | `lblGia`, `numGia` | Maximum 100000000, Increment 50000, **ThousandsSeparator True** | – |
| Label + NumericUpDown | `lblSoNguoi`, `numSoNguoi` | Minimum 1, Maximum 10, Value 2 | – |
| Label + TextBox | `lblMoTa`, `txtMoTa` | Multiline True, MaxLength 255, Size 230×110 | – |
| Button | `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi` | Size 110×40; Text Thêm / Sửa / Xóa / Làm mới | **Click** |
| Panel | `pnlTimKiem` | **Dock Top**, Height 56 | – |
| Label + TextBox | `lblTim`, `txtTimKiem` | PlaceholderText `Tên loại phòng...` | **KeyDown** |
| Button | `btnTim`, `btnXuatExcel` | Text `Tìm`, `Xuất Excel` | **Click** |
| DataGridView | `dgvLoaiPhong` | **Dock Fill** | **CellClick** |

Form: sự kiện **Load** → `FormLoaiPhong_Load`. Gắn sự kiện: chọn control → Properties → biểu tượng ⚡ → nhấp đúp ô sự kiện.

### Code – `Forms/FormLoaiPhong.cs`

```csharp
using QuanLyKhachSan.DTO;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Services;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Forms
{
    /// <summary>Quản lý loại phòng. Phụ trách: Nguyên</summary>
    public partial class FormLoaiPhong : Form
    {
        private readonly LoaiPhongService _service = new();
        private int _maDangChon;   // 0 = chưa chọn dòng nào

        public FormLoaiPhong()
        {
            InitializeComponent();
            GiaoDien.DinhDangLuoi(dgvLoaiPhong);    // định dạng chung của Đăng (Utils/GiaoDien.cs)
        }

        private void FormLoaiPhong_Load(object sender, EventArgs e) { LamMoiForm(); TaiDuLieu(); }

        private void TaiDuLieu()
        {
            try { dgvLoaiPhong.DataSource = _service.LayDanhSach(txtTimKiem.Text); }
            catch (Exception ex) { ThongBao.XuLyLoi(ex); }    // mất kết nối CSDL -> báo lỗi, không văng chương trình
        }

        private void LamMoiForm()
        {
            _maDangChon = 0;
            txtTenLoai.Clear();
            numGia.Value = 500000;
            numSoNguoi.Value = 2;
            txtMoTa.Clear();
            dgvLoaiPhong.ClearSelection();
            txtTenLoai.Focus();
        }

        /// <summary>Đọc các ô nhập thành đối tượng Item để gửi cho Service.</summary>
        private ItemLoaiPhong DocForm() => new()
        {
            MaLoaiPhong = _maDangChon,
            TenLoai = txtTenLoai.Text,
            GiaTheoDem = numGia.Value,
            SoNguoiToiDa = (int)numSoNguoi.Value,
            MoTa = string.IsNullOrWhiteSpace(txtMoTa.Text) ? null : txtMoTa.Text.Trim()
        };

        private void dgvLoaiPhong_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var dong = GiaoDien.DongDangChon<LoaiPhongDTO>(dgvLoaiPhong);   // lấy DTO của dòng đang chọn
            if (dong == null) return;
            _maDangChon = dong.MaLoaiPhong;
            txtTenLoai.Text = dong.TenLoai;
            numGia.Value = Math.Min(dong.GiaTheoDem, numGia.Maximum);      // tránh lỗi vượt Maximum
            numSoNguoi.Value = dong.SoNguoiToiDa;
            txtMoTa.Text = dong.MoTa;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {
                var loai = DocForm();
                loai.MaLoaiPhong = 0;                 // thêm mới: để SQL tự sinh mã
                _service.Them(loai);
                ThongBao.ThanhCong("Thêm loại phòng thành công.");
                LamMoiForm();
                TaiDuLieu();
            }
            catch (Exception ex) { ThongBao.XuLyLoi(ex); }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (_maDangChon == 0) { ThongBao.CanhBao("Vui lòng chọn loại phòng cần xóa trong bảng."); return; }
            if (!ThongBao.XacNhan($"Bạn có chắc muốn xóa loại phòng \"{txtTenLoai.Text}\"?")) return;
            try
            {
                _service.Xoa(_maDangChon);
                ThongBao.ThanhCong("Đã xóa loại phòng.");
                LamMoiForm();
                TaiDuLieu();
            }
            catch (Exception ex) { ThongBao.XuLyLoi(ex); }
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) { TaiDuLieu(); e.SuppressKeyPress = true; }   // Enter = tìm, không kêu "bíp"
        }

        // btnSua_Click (chưa chọn -> cảnh báo; Sua; báo "Giá mới chỉ áp dụng cho các lần đặt phòng sau"),
        // btnLamMoi_Click (xóa ô tìm + LamMoiForm + TaiDuLieu), btnTim_Click => TaiDuLieu(): chép từ final.
        // btnXuatExcel_Click: làm ở Bước 10.
    }
}
```

Tạm thời, để test trước khi Đăng nối menu, sửa `Program.cs` **trên máy bạn** (không commit): thay `frmMain.ShowDialog()` bằng `new FormLoaiPhong().ShowDialog()`. Hoặc nhờ Đăng nối menu sớm.

### Giải thích

- **Form không chứa SQL hay LINQ.** Form chỉ: đọc ô nhập (`DocForm`) → gọi Service → hiển thị (`TaiDuLieu`). Nhờ vậy thay giao diện không phải sửa nghiệp vụ (OOP, tách lớp).
- Mọi sự kiện có `try/catch → ThongBao.XuLyLoi(ex)`; `NghiepVuException` hiện **Cảnh báo**, lỗi SQL hiện **Lỗi**.
- Xóa luôn hỏi `XacNhan` (yêu cầu đề bài: xác nhận thao tác quan trọng).

### Kiểm tra

| Nhập / bấm | Mong đợi |
|---|---|
| Tên trống → Thêm | "Vui lòng nhập tên loại phòng." |
| Tên `Deluxe` → Thêm | "Loại phòng "Deluxe" đã tồn tại." |
| `VIP`, giá 3.000.000, 2 người → Thêm | Thành công, lưới thêm dòng "Số phòng = 0" |
| Chọn `Deluxe` → Xóa → Yes | "Loại phòng này đang có phòng sử dụng, không thể xóa." |
| Chọn `VIP` → Xóa → Yes | "Đã xóa loại phòng." |
| Gõ `Standard` → Enter | Còn 2 dòng |

```sql
SELECT * FROM LoaiPhong WHERE TenLoai = N'VIP';   -- có sau khi Thêm, mất sau khi Xóa
```

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| Lưới che mất GroupBox | Thứ tự Dock sai: trong Document Outline kéo `dgvLoaiPhong` lên đầu |
| `ArgumentOutOfRangeException` khi bấm dòng | Giá trong CSDL lớn hơn `numGia.Maximum`; dùng `Math.Min` như code |
| Bấm dòng tiêu đề bị lỗi | `DongDangChon` trả `null` → đã `return` |

**Điểm dừng:** push, PR → `develop` với tiêu đề `feat(loaiphong): quan ly loai phong`; ghi "Đăng nối `mnuLoaiPhong` → `new FormLoaiPhong()`". Review: Khánh.

---

## Bước 4 – Service phòng: lọc, sắp xếp, phân trang, CRUD

**Mục tiêu:** `PhongService.LayDanhSach` lọc theo từ khóa, loại phòng, trạng thái; sắp xếp 4 kiểu; trả về **từng trang 12 dòng**. CRUD có chặn trùng và chặn sửa trạng thái "Đang ở".
**Phụ thuộc:** Bước 2.

```powershell
git checkout -b feature/nguyen-phong develop
```

### Code – DTO (vùng Nguyên, `DTO/PhongDTO.cs`)

```csharp
public class PhongDTO
{
    [DisplayName("Mã")] public int MaPhong { get; set; }
    [DisplayName("Số phòng")] public string SoPhong { get; set; } = "";
    [DisplayName("Tầng")] public int Tang { get; set; }
    [Browsable(false)] public int MaLoaiPhong { get; set; }            // ẩn: dùng để chọn lại ComboBox
    [DisplayName("Loại phòng")] public string TenLoai { get; set; } = "";
    [DisplayName("Giá/đêm")] public decimal GiaTheoDem { get; set; }
    [DisplayName("Sức chứa")] public int SoNguoiToiDa { get; set; }
    [Browsable(false)] public string TrangThaiMa { get; set; } = "";    // mã lưu CSDL: Trong, DangO...
    [DisplayName("Trạng thái")] public string TrangThai { get; set; } = "";  // chữ hiển thị: Trống, Đang ở...
    [DisplayName("Ghi chú")] public string? GhiChu { get; set; }
}

/// <summary>Điều kiện lọc + sắp xếp + phân trang cho màn hình Quản lý phòng.</summary>
public class LocPhong
{
    public string TuKhoa { get; set; } = "";
    public int? MaLoaiPhong { get; set; }
    public string? TrangThai { get; set; }
    public string SapXep { get; set; } = "SoPhong";   // SoPhong | Tang | GiaTang | GiaGiam
    public int Trang { get; set; } = 1;
    public int KichThuocTrang { get; set; } = 12;
}

/// <summary>Kết quả 1 trang dữ liệu kèm tổng số dòng (để tính số trang).</summary>
public class KetQuaTrang<T>
{
    public List<T> DanhSach { get; set; } = new();
    public int TongSo { get; set; }
}
```

### Code – `Services/PhongService.cs` (phần danh sách)

```csharp
public KetQuaTrang<PhongDTO> LayDanhSach(LocPhong loc)
{
    using var db = new MyDbContext();

    // [LINQ - Truy vấn 2 bảng] Nối Phong với LoaiPhong để lấy tên loại, giá
    var q = from p in db.Phong
            join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
            select new { p, l };

    // [LINQ - Lọc] ghép điều kiện dần; chưa chạy SQL ở đây (IQueryable chỉ xây câu lệnh)
    string tuKhoa = loc.TuKhoa.Trim();
    if (tuKhoa != "")
        q = q.Where(x => x.p.SoPhong.Contains(tuKhoa) || x.l.TenLoai.Contains(tuKhoa) || (x.p.GhiChu != null && x.p.GhiChu.Contains(tuKhoa)));
    if (loc.MaLoaiPhong.HasValue)
        q = q.Where(x => x.p.MaLoaiPhong == loc.MaLoaiPhong.Value);
    if (!string.IsNullOrEmpty(loc.TrangThai))
        q = q.Where(x => x.p.TrangThai == loc.TrangThai);

    // [LINQ - Sắp xếp] theo lựa chọn trên ComboBox
    q = loc.SapXep switch
    {
        "Tang" => q.OrderBy(x => x.p.Tang).ThenBy(x => x.p.SoPhong),
        "GiaTang" => q.OrderBy(x => x.l.GiaTheoDem).ThenBy(x => x.p.SoPhong),
        "GiaGiam" => q.OrderByDescending(x => x.l.GiaTheoDem).ThenBy(x => x.p.SoPhong),
        _ => q.OrderBy(x => x.p.SoPhong)
    };

    int tongSo = q.Count();   // SQL lần 1: đếm tổng (để tính số trang)

    // [LINQ - Phân trang (Skip/Take) + Chuyển đổi dữ liệu hiển thị (Select)]  -> SQL lần 2: OFFSET ... FETCH
    var ds = q.Skip((loc.Trang - 1) * loc.KichThuocTrang)
              .Take(loc.KichThuocTrang)
              .Select(x => new PhongDTO
              {
                  MaPhong = x.p.MaPhong, SoPhong = x.p.SoPhong, Tang = x.p.Tang,
                  MaLoaiPhong = x.l.MaLoaiPhong, TenLoai = x.l.TenLoai, GiaTheoDem = x.l.GiaTheoDem,
                  SoNguoiToiDa = x.l.SoNguoiToiDa, TrangThaiMa = x.p.TrangThai, GhiChu = x.p.GhiChu
              })
              .ToList();

    // Đổi mã sang chữ SAU khi ToList (Dictionary không dịch được sang SQL)
    foreach (var d in ds) d.TrangThai = HienThi.Ten(HienThi.TrangThaiPhong, d.TrangThaiMa);
    return new KetQuaTrang<PhongDTO> { DanhSach = ds, TongSo = tongSo };
}
```

### Code – CRUD và quy tắc trạng thái

```csharp
public void Them(ItemPhong phong)
{
    using var db = new MyDbContext();
    KiemTraHopLe(db, phong);
    if (phong.TrangThai == TTPhong.DangO || phong.TrangThai == TTPhong.DonDep)
        throw new NghiepVuException("Phòng mới chỉ được ở trạng thái Trống hoặc Bảo trì.");
    if (db.Phong.Any(p => p.SoPhong == phong.SoPhong))
        throw new NghiepVuException($"Số phòng {phong.SoPhong} đã tồn tại.");
    db.Phong.Add(phong);
    db.SaveChanges();
}

public void Xoa(int maPhong)
{
    using var db = new MyDbContext();
    var phong = db.Phong.Find(maPhong) ?? throw new NghiepVuException("Phòng không còn tồn tại.");
    // Phòng đã từng được đặt thì không xóa, để giữ lịch sử hóa đơn (FK_CTDP_Phong)
    if (db.ChiTietDatPhong.Any(ct => ct.MaPhong == maPhong))
        throw new NghiepVuException($"Phòng {phong.SoPhong} đã có lịch sử đặt phòng, không thể xóa.\nHãy chuyển sang trạng thái Bảo trì nếu không dùng nữa.");
    db.Phong.Remove(phong);
    db.SaveChanges();
}

/// <summary>Trạng thái "Đang ở" chỉ được đổi qua nghiệp vụ nhận phòng / trả phòng.</summary>
private static void KiemTraDoiTrangThai(string cu, string moi)
{
    if (cu == moi) return;
    if (cu == TTPhong.DangO)
        throw new NghiepVuException("Phòng đang có khách ở. Trạng thái chỉ thay đổi khi khách trả phòng.");
    if (moi == TTPhong.DangO)
        throw new NghiepVuException("Trạng thái \"Đang ở\" chỉ được cập nhật qua nghiệp vụ Nhận phòng.");
}
```

`Sua(ItemPhong phong)` (gọi `KiemTraDoiTrangThai(cu.TrangThai, phong.TrangThai)` trước khi gán) và `KiemTraHopLe(db, phong)` (số phòng bắt buộc ≤ 10 ký tự, tầng 1–50, loại phòng phải tồn tại bằng `db.LoaiPhong.Any`, trạng thái phải có trong `HienThi.TrangThaiPhong`): chép từ final.

### Giải thích

- `IQueryable` **chưa chạy** khi gọi `Where`/`OrderBy`; chỉ chạy khi `Count()` hoặc `ToList()`. Vì vậy ghép điều kiện dần bằng `if` vẫn ra **một** câu SQL gọn, không tải cả bảng về rồi mới lọc.
- `KetQuaTrang<T>` là lớp **generic**: một khuôn dùng cho mọi loại danh sách cần phân trang (OOP).
- Chặn xóa bằng `Any` trước khi `Remove`, để không phải đợi CSDL báo lỗi khóa ngoại khó hiểu.

### LINQ trong bước – câu hỏi bảo vệ

| Câu | Loại | Hỏi → Trả lời |
|---|---|---|
| `join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong` | Join 2 bảng | "Đây là INNER hay LEFT join?" → INNER; phòng luôn có loại vì `MaLoaiPhong NOT NULL` |
| `q.Where(...)` ×3 | Lọc nhiều tiêu chí | "Thêm lọc theo tầng tại chỗ?" → thêm `Tang` vào `LocPhong`, `if (loc.Tang.HasValue) q = q.Where(x => x.p.Tang == loc.Tang);` |
| `switch` + `OrderBy/ThenBy/OrderByDescending` | Sắp xếp | "ThenBy để làm gì?" → khi giá bằng nhau thì xếp tiếp theo số phòng, thứ tự ổn định |
| `Skip((Trang-1)*12).Take(12)` | Phân trang | "Dịch ra SQL gì?" → `ORDER BY ... OFFSET @p ROWS FETCH NEXT 12 ROWS ONLY` |
| `Select(x => new PhongDTO {...})` | Chuyển đổi | "Vì sao trạng thái đổi sau ToList?" → `HienThi.Ten` là hàm C#, EF không dịch sang SQL được |

### Kiểm tra

Test qua giao diện ở Bước 5. Đối chiếu SQL:

```sql
-- Trang 2 khi sắp theo giá giảm (12 dòng/trang)
SELECT p.SoPhong, l.TenLoai, l.GiaTheoDem, p.TrangThai
FROM Phong p JOIN LoaiPhong l ON l.MaLoaiPhong = p.MaLoaiPhong
ORDER BY l.GiaTheoDem DESC, p.SoPhong
OFFSET 12 ROWS FETCH NEXT 12 ROWS ONLY;
```

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| `The LINQ expression ... could not be translated` | Gọi `HienThi.Ten(...)` bên trong `Select` trước `ToList()`. Dời ra vòng `foreach` sau |
| Phân trang lặp dòng giữa các trang | Thiếu `OrderBy` trước `Skip` (SQL không bảo đảm thứ tự). Luôn sắp xếp trước khi phân trang |
| `CS8506` khi gán `q = loc.SapXep switch {...}` | Các nhánh phải cùng kiểu; dùng đúng `q.OrderBy...` như mẫu |

**Điểm dừng:** commit `feat(phong): PhongService loc, sap xep, phan trang, CRUD`.

---

## Bước 5 – Form phòng + phân trang

**Mục tiêu:** màn hình quản lý phòng có lọc 3 tiêu chí, sắp xếp, phân trang 12 dòng; chỉ Quản lý được thêm/sửa/xóa.
**Phụ thuộc:** Bước 4 (cùng nhánh).

### Thao tác trong Visual Studio – `Forms/FormPhong`

Thứ tự kéo: `grpThongTin` (Top) → `pnlTimKiem` (Top) → `pnlPhanTrang` (**Bottom**) → `dgvPhong` (Fill).

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| GroupBox | `grpThongTin` | Text `Thông tin phòng`, Dock Top, Height 165 | – |
| TextBox | `txtSoPhong` | MaxLength 10 | – |
| NumericUpDown | `numTang` | Min 1, Max 50 | – |
| ComboBox | `cboLoaiPhong` | DropDownList | – |
| ComboBox | `cboTrangThai` | DropDownList | – |
| TextBox | `txtGhiChu` | Multiline, MaxLength 255 | – |
| Button ×4 | `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi` | 110×40 | Click |
| Panel | `pnlTimKiem` | Dock Top, Height 56 | – |
| TextBox | `txtTimKiem` | PlaceholderText `Số phòng, loại, ghi chú...` | KeyDown |
| ComboBox ×3 | `cboLocLoai`, `cboLocTrangThai`, `cboSapXep` | DropDownList | – |
| Button | `btnTim`, `btnXuatExcel` | | Click |
| Panel | `pnlPhanTrang` | **Dock Bottom**, Height 45 | – |
| Button | `btnTruoc` | Text `< Trước` | Click |
| Label | `lblTrang` | Text `Trang 1/1`, AutoSize False, TextAlign MiddleCenter | – |
| Button | `btnSau` | Text `Sau >` | Click |
| Label | `lblTongSo` | Text `Tổng: 0 phòng` | – |
| DataGridView | `dgvPhong` | Dock Fill | CellClick |

### Code – `Forms/FormPhong.cs` (phần riêng so với khuôn CRUD)

```csharp
private readonly PhongService _phongService = new();
private readonly LoaiPhongService _loaiService = new();
private int _maDangChon;
private int _trang = 1;
private int _tongTrang = 1;

private void FormPhong_Load(object sender, EventArgs e)
{
    try
    {
        var dsLoai = _loaiService.LayTatCa();
        cboLoaiPhong.DisplayMember = "TenLoai";
        cboLoaiPhong.ValueMember = "MaLoaiPhong";
        cboLoaiPhong.DataSource = dsLoai;

        // Bộ lọc có thêm dòng "Tất cả" mã 0
        var dsLoc = new List<ItemLoaiPhong> { new() { MaLoaiPhong = 0, TenLoai = "-- Tất cả loại --" } };
        dsLoc.AddRange(dsLoai);
        cboLocLoai.DisplayMember = "TenLoai";
        cboLocLoai.ValueMember = "MaLoaiPhong";
        cboLocLoai.DataSource = dsLoc;

        HienThi.DoVaoCombo(cboTrangThai, HienThi.TrangThaiPhong);
        HienThi.DoVaoCombo(cboLocTrangThai, HienThi.TrangThaiPhong, "-- Tất cả trạng thái --");

        cboSapXep.DisplayMember = "Value";
        cboSapXep.ValueMember = "Key";
        cboSapXep.DataSource = new List<KeyValuePair<string, string>>
        {
            new("SoPhong", "Sắp xếp: Số phòng"), new("Tang", "Sắp xếp: Tầng"),
            new("GiaTang", "Sắp xếp: Giá tăng dần"), new("GiaGiam", "Sắp xếp: Giá giảm dần")
        };

        btnThem.Enabled = btnSua.Enabled = btnXoa.Enabled = Session.LaAdmin;   // chỉ Quản lý được sửa
        LamMoiForm();
        TaiDuLieu();
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void TaiDuLieu()
{
    try
    {
        var loc = new LocPhong
        {
            TuKhoa = txtTimKiem.Text,
            MaLoaiPhong = cboLocLoai.SelectedValue is int ma && ma > 0 ? ma : (int?)null,   // 0 = tất cả
            TrangThai = cboLocTrangThai.SelectedValue as string,                          // "" = tất cả
            SapXep = cboSapXep.SelectedValue as string ?? "SoPhong",
            Trang = _trang
        };
        var kq = _phongService.LayDanhSach(loc);

        _tongTrang = Math.Max(1, (int)Math.Ceiling(kq.TongSo / (double)loc.KichThuocTrang));
        if (_trang > _tongTrang) { _trang = _tongTrang; TaiDuLieu(); return; }   // lọc xong ít dòng hơn -> lùi trang

        dgvPhong.DataSource = kq.DanhSach;
        lblTrang.Text = $"Trang {_trang}/{_tongTrang}";
        lblTongSo.Text = $"Tổng: {kq.TongSo} phòng";
        btnTruoc.Enabled = _trang > 1;
        btnSau.Enabled = _trang < _tongTrang;
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void btnTim_Click(object sender, EventArgs e) { _trang = 1; TaiDuLieu(); }   // lọc mới -> về trang 1
private void btnTruoc_Click(object sender, EventArgs e) { if (_trang > 1) { _trang--; TaiDuLieu(); } }
private void btnSau_Click(object sender, EventArgs e) { if (_trang < _tongTrang) { _trang++; TaiDuLieu(); } }
// LamMoiForm, DocForm (MaLoaiPhong = cboLoaiPhong.SelectedValue is int ma ? ma : 0), dgvPhong_CellClick
// (cboLoaiPhong.SelectedValue = p.MaLoaiPhong; cboTrangThai.SelectedValue = p.TrangThaiMa), btnThem/Sua/Xoa: chép từ final.
```

### Giải thích

- ComboBox lọc dùng mã `0` hoặc chuỗi `""` cho "Tất cả", Form chuyển thành `null`, Service gặp `null` thì không thêm `Where`.
- Phân quyền ở Form (`Session.LaAdmin`) bổ sung cho phân quyền menu của Đăng: Lễ tân xem được nhưng không sửa.

### Kiểm tra

| Thao tác | Mong đợi |
|---|---|
| Mở form | "Trang 1/3", "Tổng: 30 phòng" |
| Bấm Sau 2 lần | "Trang 3/3", nút Sau mờ |
| Lọc loại Suite → Tìm | "Trang 1/1", 6 phòng |
| Sắp "Giá giảm dần" | Suite lên đầu |
| Thêm phòng `101` | "Số phòng 101 đã tồn tại." |
| Thêm `601`, tầng 6, trạng thái Đang ở | "Phòng mới chỉ được ở trạng thái Trống hoặc Bảo trì." |
| Sửa phòng 102 (đang ở) sang Trống | "Phòng đang có khách ở…" (cần dữ liệu của Khánh) |
| Xóa phòng 101 | "…đã có lịch sử đặt phòng, không thể xóa…" (cần dữ liệu của Khánh) |
| Đăng nhập `letan1` mở Quản lý phòng | 3 nút Thêm/Sửa/Xóa mờ |

```sql
SELECT COUNT(*) FROM Phong p JOIN LoaiPhong l ON l.MaLoaiPhong = p.MaLoaiPhong WHERE l.TenLoai = N'Suite';   -- 6
```

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| Lưới che mất thanh phân trang | `pnlPhanTrang` phải Dock Bottom và nằm **dưới** `dgvPhong` trong Document Outline (control Fill nằm trên cùng) |
| Chọn "Tất cả" vẫn chỉ ra một loại | `SelectedValue` là `0`; phải đổi thành `null` như code (`ma > 0 ? ma : (int?)null`) |
| Lọc xong đang ở trang 3 mà chỉ còn 1 trang → lưới trống | Thiếu đoạn `if (_trang > _tongTrang)` |

**Điểm dừng:** push, PR `feat(phong): quan ly phong, loc, sap xep, phan trang`; ghi "Đăng nối `mnuPhong`".

---

## Bước 6 – Tìm phòng trống (Đăng cần gấp)

**Mục tiêu:** tìm các phòng còn trống trong khoảng `[ngày nhận, ngày trả)`, lọc theo loại, số người, giá tối đa. `FormDatPhong` của Đăng gọi lại chính hàm này.
**Phụ thuộc:** Bước 4.

```powershell
git checkout -b feature/nguyen-timphong develop
```

### Code – DTO (vùng Nguyên)

```csharp
/// <summary>Phòng còn trống trong khoảng ngày (dùng cho tìm phòng và đặt phòng).</summary>
public class PhongTrongDTO
{
    [DisplayName("Chọn")] public bool Chon { get; set; }      // FormDatPhong cho tick cột này
    [Browsable(false)] public int MaPhong { get; set; }
    [DisplayName("Số phòng")] public string SoPhong { get; set; } = "";
    [DisplayName("Tầng")] public int Tang { get; set; }
    [DisplayName("Loại phòng")] public string TenLoai { get; set; } = "";
    [DisplayName("Sức chứa")] public int SoNguoiToiDa { get; set; }
    [DisplayName("Giá/đêm")] public decimal GiaTheoDem { get; set; }
    [Browsable(false)] public string TrangThaiMa { get; set; } = "";
    [DisplayName("Hiện tại")] public string TrangThai { get; set; } = "";
}
```

### Code – `PhongService.TimPhongTrong`

```csharp
/// <summary>
/// Tìm các phòng còn trống trong khoảng [tuNgay, denNgay).
/// Phòng bị coi là bận nếu có phiếu Đã đặt/Đang ở có khoảng ngày giao nhau.
/// Hàm này được phần Đặt phòng (Đăng) gọi lại.
/// </summary>
public List<PhongTrongDTO> TimPhongTrong(DateTime tuNgay, DateTime denNgay, int? maLoaiPhong = null,
                                         int soNguoi = 1, decimal? giaToiDa = null)
{
    using var db = new MyDbContext();
    return TimPhongTrong(db, tuNgay, denNgay, maLoaiPhong, soNguoi, giaToiDa);
}

/// <summary>
/// Bản dùng chung DbContext (và transaction) của người gọi.
/// DatPhongService.TaoDatPhong (Đăng) gọi bản này BÊN TRONG transaction để kiểm tra lại phòng trống.
/// </summary>
internal static List<PhongTrongDTO> TimPhongTrong(MyDbContext db, DateTime tuNgay, DateTime denNgay,
                                                  int? maLoaiPhong = null, int soNguoi = 1, decimal? giaToiDa = null)
{
    DateTime tu = tuNgay.Date, den = denNgay.Date;
    if (den <= tu) throw new NghiepVuException("Ngày trả phải sau ngày nhận ít nhất 1 ngày.");

    // [LINQ - Truy vấn nhiều bảng] Phong + LoaiPhong, loại bỏ phòng có lịch trùng
    // (truy vấn con trên ChiTietDatPhong + DatPhong, dịch ra SQL là NOT EXISTS)
    var q = from p in db.Phong
            join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
            where p.TrangThai != TTPhong.BaoTri
               && l.SoNguoiToiDa >= soNguoi
               && !(from ct in db.ChiTietDatPhong
                    join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
                    where ct.MaPhong == p.MaPhong
                       && (dp.TrangThai == TTDatPhong.DaDat || dp.TrangThai == TTDatPhong.DaNhan)   // phiếu hủy/đã trả không giữ phòng
                       && dp.NgayNhanDuKien < den && dp.NgayTraDuKien > tu         // hai khoảng ngày giao nhau
                    select ct.MaCTDP).Any()
            select new { p, l };

    if (maLoaiPhong.HasValue) q = q.Where(x => x.p.MaLoaiPhong == maLoaiPhong.Value);
    if (giaToiDa.HasValue) q = q.Where(x => x.l.GiaTheoDem <= giaToiDa.Value);

    var ds = q.OrderBy(x => x.l.GiaTheoDem).ThenBy(x => x.p.SoPhong)
              .Select(x => new PhongTrongDTO
              {
                  MaPhong = x.p.MaPhong, SoPhong = x.p.SoPhong, Tang = x.p.Tang, TenLoai = x.l.TenLoai,
                  SoNguoiToiDa = x.l.SoNguoiToiDa, GiaTheoDem = x.l.GiaTheoDem, TrangThaiMa = x.p.TrangThai
              })
              .ToList();

    foreach (var d in ds) d.TrangThai = HienThi.Ten(HienThi.TrangThaiPhong, d.TrangThaiMa);
    return ds;
}
```

### Giải thích điều kiện trùng lịch (bắt buộc hiểu)

Khoảng đã đặt `[NgayNhanDuKien, NgayTraDuKien)` và khoảng cần tìm `[tu, den)` **giao nhau** khi và chỉ khi `NgayNhanDuKien < den` **và** `NgayTraDuKien > tu`.

```
Đã đặt:        |-----|              (21 → 24)
Cần tìm 1:          |-----|         (24 → 26)  -> 24 > 24 sai  -> KHÔNG trùng (khách cũ trả sáng 24)
Cần tìm 2:       |-----|            (22 → 25)  -> 21 < 25 và 24 > 22 -> TRÙNG
```

Vì sao **không** loại theo `Phong.TrangThai = 'DangO'`? Trạng thái phòng chỉ đúng cho **hôm nay**; đặt cho tuần sau thì phòng đang có khách hôm nay vẫn có thể trống. Lịch mới là căn cứ đúng. Cột "Hiện tại" chỉ để lễ tân tham khảo.

### Thao tác trong Visual Studio – `Forms/FormTimPhong`

`grpDieuKien` (Dock Top, Height 130, Text `Điều kiện tìm phòng trống`) → `dgvKetQua` (Dock Fill).

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| DateTimePicker | `dtpTuNgay`, `dtpDenNgay` | Format Custom, CustomFormat `dd/MM/yyyy` | – |
| ComboBox | `cboLoaiPhong` | DropDownList | – |
| NumericUpDown | `numSoNguoi` | Min 1, Max 10 | – |
| NumericUpDown | `numGiaToiDa` | Max 100000000, Increment 100000, ThousandsSeparator | – |
| Button | `btnTim` | Text `Tìm phòng trống`, BackColor xanh, ForeColor White, FlatStyle Flat | Click |
| Label | `lblKetQua` | Text `Giá tối đa = 0 nghĩa là không giới hạn.`, ForeColor xanh | – |
| DataGridView | `dgvKetQua` | Dock Fill | – |

```csharp
private void FormTimPhong_Load(object sender, EventArgs e)
{
    dtpTuNgay.Value = DateTime.Today;
    dtpDenNgay.Value = DateTime.Today.AddDays(1);
    try
    {
        var ds = new List<ItemLoaiPhong> { new() { MaLoaiPhong = 0, TenLoai = "-- Tất cả loại --" } };
        ds.AddRange(new LoaiPhongService().LayTatCa());
        cboLoaiPhong.DisplayMember = "TenLoai";
        cboLoaiPhong.ValueMember = "MaLoaiPhong";
        cboLoaiPhong.DataSource = ds;
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void btnTim_Click(object sender, EventArgs e)
{
    try
    {
        int? maLoai = cboLoaiPhong.SelectedValue is int ma && ma > 0 ? ma : null;
        decimal? giaToiDa = numGiaToiDa.Value > 0 ? numGiaToiDa.Value : null;   // 0 = không giới hạn
        var ds = _service.TimPhongTrong(dtpTuNgay.Value, dtpDenNgay.Value, maLoai, (int)numSoNguoi.Value, giaToiDa);
        dgvKetQua.DataSource = ds;
        if (dgvKetQua.Columns["Chon"] is DataGridViewColumn cotChon) cotChon.Visible = false;   // màn hình này chỉ xem
        int soDem = (dtpDenNgay.Value.Date - dtpTuNgay.Value.Date).Days;
        lblKetQua.Text = $"Tìm thấy {ds.Count} phòng trống\ncho {soDem} đêm.";
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}
```

### Kiểm tra

Dùng phiếu thử ở Bước 1 (phòng 201 đặt từ ngày mai, 2 đêm):

| Điều kiện | Mong đợi |
|---|---|
| Hôm nay → ngày mai | Có 201 (khách đến ngày mai, đúng lúc hôm nay trả) |
| Ngày mai → ngày kia | **Không** có 201 |
| Ngày trả = ngày nhận | "Ngày trả phải sau ngày nhận ít nhất 1 ngày." |
| Số người 4 | Chỉ Family, Suite |
| Giá tối đa 600.000 | Chỉ Standard Đơn, Standard Đôi |
| Bất kỳ ngày nào | Không bao giờ có 305 (bảo trì) |

SQL tương đương để đối chiếu số lượng:

```sql
DECLARE @tu DATE = DATEADD(DAY,1,CAST(GETDATE() AS DATE)), @den DATE = DATEADD(DAY,2,CAST(GETDATE() AS DATE));
SELECT p.SoPhong FROM Phong p
WHERE p.TrangThai <> 'BaoTri'
  AND NOT EXISTS (SELECT 1 FROM ChiTietDatPhong ct JOIN DatPhong dp ON dp.MaDatPhong = ct.MaDatPhong
                  WHERE ct.MaPhong = p.MaPhong AND dp.TrangThai IN ('DaDat','DaNhan')
                    AND dp.NgayNhanDuKien < @den AND dp.NgayTraDuKien > @tu);
```

### Lỗi thường gặp

| Lỗi | Cách sửa |
|---|---|
| Phòng khách vừa trả sáng nay không hiện | Dùng `<=`/`>=` thay vì `<`/`>`; khoảng là nửa mở `[nhận, trả)` |
| Phiếu đã hủy vẫn giữ phòng | Thiếu điều kiện `dp.TrangThai == TTDatPhong.DaDat \|\| dp.TrangThai == TTDatPhong.DaNhan` |
| Đổi giờ trong ngày làm lệch kết quả | Thiếu `.Date` ở `tu`, `den` |

**Điểm dừng:** PR `feat(timphong): tim phong trong theo khoang ngay`. Nhắn Đăng: "`TimPhongTrong` đã lên develop."

---

## Bước 7 – Service khách hàng

**Mục tiêu:** tìm khách theo **2 tiêu chí** (từ khóa tên/CCCD/SĐT + quốc tịch), 3 kiểu sắp xếp; thêm/sửa có kiểm tra CCCD (người Việt) / hộ chiếu (người nước ngoài); chặn trùng; chặn xóa khách đã đặt phòng.
**Phụ thuộc:** Bước 1.

```powershell
git checkout -b feature/nguyen-khachhang develop
```

### Code – DTO (vùng Nguyên, `DTO/KhachHangDTO.cs`)

```csharp
public class KhachHangDTO
{
    [DisplayName("Mã")] public int MaKH { get; set; }
    [DisplayName("Họ tên")] public string HoTen { get; set; } = "";
    [DisplayName("CCCD/Hộ chiếu")] public string CCCD { get; set; } = "";
    [DisplayName("SĐT")] public string SDT { get; set; } = "";
    [DisplayName("Email")] public string? Email { get; set; }
    [DisplayName("Ngày sinh")] public DateTime? NgaySinh { get; set; }
    [DisplayName("Giới tính")] public string? GioiTinh { get; set; }
    [DisplayName("Quốc tịch")] public string QuocTich { get; set; } = "";
    [DisplayName("Số lần lưu trú")] public int SoLanLuuTru { get; set; }
}

/// <summary>Dùng cho ComboBox chọn khách hàng (FormDatPhong của Đăng).</summary>
public class KhachHangChonDTO
{
    public int MaKH { get; set; }
    public string HienThi { get; set; } = "";
}
```

### Code – `Services/KhachHangService.cs`

```csharp
public List<KhachHangDTO> LayDanhSach(string tuKhoa, string? quocTich, string sapXep)
{
    tuKhoa = tuKhoa.Trim();
    using var db = new MyDbContext();

    // [LINQ - Lọc] theo 2 tiêu chí: từ khóa và quốc tịch
    var q = db.KhachHang.AsQueryable();
    if (tuKhoa != "")
        q = q.Where(k => k.HoTen.Contains(tuKhoa) || k.CCCD.Contains(tuKhoa) || k.SDT.Contains(tuKhoa));
    if (!string.IsNullOrEmpty(quocTich))
        q = q.Where(k => k.QuocTich == quocTich);

    // [LINQ - Chuyển đổi + Truy vấn 2 bảng] đếm số lần lưu trú từ bảng DatPhong
    var ds = q.Select(k => new KhachHangDTO
    {
        MaKH = k.MaKH, HoTen = k.HoTen, CCCD = k.CCCD, SDT = k.SDT, Email = k.Email,
        NgaySinh = k.NgaySinh, GioiTinh = k.GioiTinh, QuocTich = k.QuocTich,
        SoLanLuuTru = db.DatPhong.Count(d => d.MaKH == k.MaKH && d.TrangThai == TTDatPhong.DaTra)
    });

    // [LINQ - Sắp xếp] được cả theo cột tính toán SoLanLuuTru
    ds = sapXep switch
    {
        "TenAZ" => ds.OrderBy(x => x.HoTen),
        "LuuTruNhieu" => ds.OrderByDescending(x => x.SoLanLuuTru).ThenBy(x => x.HoTen),
        _ => ds.OrderByDescending(x => x.MaKH)   // mới thêm gần nhất
    };
    return ds.ToList();
}

/// <summary>Danh sách quốc tịch đang có (không trùng) để làm bộ lọc.</summary>
public List<string> LayDanhSachQuocTich()
{
    using var db = new MyDbContext();
    return db.KhachHang.Select(k => k.QuocTich).Distinct().OrderBy(x => x).ToList();   // [LINQ - Distinct + Sắp xếp]
}

/// <summary>Danh sách khách cho ComboBox: "Họ tên - CCCD" (Đăng dùng trong FormDatPhong).</summary>
public List<KhachHangChonDTO> LayChoCombo()
{
    using var db = new MyDbContext();
    return db.KhachHang.OrderBy(k => k.HoTen)
             .Select(k => new KhachHangChonDTO { MaKH = k.MaKH, HienThi = k.HoTen + " - " + k.CCCD })
             .ToList();
}

/// <summary>Thêm khách mới, trả về mã khách vừa tạo (để FormDatPhong chọn sẵn).</summary>
public int Them(ItemKhachHang kh)
{
    KiemTraHopLe(kh);
    using var db = new MyDbContext();
    if (db.KhachHang.Any(k => k.CCCD == kh.CCCD))
        throw new NghiepVuException($"CCCD/Hộ chiếu {kh.CCCD} đã tồn tại.");
    db.KhachHang.Add(kh);
    db.SaveChanges();
    return kh.MaKH;      // EF điền MaKH (IDENTITY) sau SaveChanges
}

/// <summary>Người Việt dùng CCCD 12 số, người nước ngoài dùng hộ chiếu.</summary>
private static void KiemTraHopLe(ItemKhachHang kh)
{
    kh.HoTen = kh.HoTen.Trim();
    kh.CCCD = kh.CCCD.Trim().ToUpper();
    kh.SDT = kh.SDT.Trim();
    kh.QuocTich = string.IsNullOrWhiteSpace(kh.QuocTich) ? "Việt Nam" : kh.QuocTich.Trim();
    kh.Email = string.IsNullOrWhiteSpace(kh.Email) ? null : kh.Email.Trim();

    KiemTra.BatBuoc(kh.HoTen, "họ tên");
    KiemTra.DoDaiToiDa(kh.HoTen, 100, "Họ tên");
    KiemTra.BatBuoc(kh.CCCD, "CCCD/Hộ chiếu");
    KiemTra.BatBuoc(kh.SDT, "số điện thoại");
    KiemTra.DoDaiToiDa(kh.QuocTich, 50, "Quốc tịch");

    bool laNguoiViet = kh.QuocTich == "Việt Nam";
    if (laNguoiViet && !KiemTra.LaCCCD(kh.CCCD))
        throw new NghiepVuException("CCCD của khách Việt Nam phải gồm đúng 12 chữ số.");
    if (!laNguoiViet && !KiemTra.LaHoChieu(kh.CCCD))
        throw new NghiepVuException("Số hộ chiếu phải gồm 6-12 ký tự chữ hoặc số.");
    if (laNguoiViet && !KiemTra.LaSDTVietNam(kh.SDT))
        throw new NghiepVuException("Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0.");
    if (!laNguoiViet && !KiemTra.LaSDTQuocTe(kh.SDT))
        throw new NghiepVuException("Số điện thoại quốc tế không hợp lệ (8-14 chữ số, có thể có dấu +).");
    if (kh.Email != null && !KiemTra.LaEmail(kh.Email))
        throw new NghiepVuException("Email không đúng định dạng.");
    if (kh.NgaySinh.HasValue)
    {
        if (kh.NgaySinh.Value.Date > DateTime.Today.AddYears(-16))
            throw new NghiepVuException("Khách đứng tên phải từ 16 tuổi trở lên.");
        if (kh.NgaySinh.Value.Year < 1900)
            throw new NghiepVuException("Ngày sinh không hợp lệ.");
    }
}
```

`LayTheoMa`, `Sua` (trùng CCCD trừ chính nó: `k.CCCD == kh.CCCD && k.MaKH != kh.MaKH`), `Xoa` (chặn khi `db.DatPhong.Any(d => d.MaKH == maKH)`): chép từ final.

### LINQ trong bước – câu hỏi bảo vệ

| Câu | Loại | Hỏi → Trả lời |
|---|---|---|
| 2 lệnh `Where` (từ khóa, quốc tịch) | Lọc 2 tiêu chí | Đáp ứng yêu cầu "tìm theo ít nhất 2 tiêu chí" |
| `OrderByDescending(x => x.SoLanLuuTru)` | Sắp xếp theo cột tính | EF đưa truy vấn con `COUNT` vào `ORDER BY` |
| `Select(k => k.QuocTich).Distinct()` | Chọn + loại trùng | `SELECT DISTINCT QuocTich` |
| `k.HoTen + " - " + k.CCCD` trong `Select` | Chuyển đổi | Phép nối chuỗi được dịch sang SQL |
| **Sửa tại chỗ:** "Chỉ tìm khách sinh sau 1990" | – | Thêm `q = q.Where(k => k.NgaySinh != null && k.NgaySinh.Value.Year > 1990);` |

### Kiểm tra

Test qua giao diện ở Bước 8. SQL đối chiếu cột "Số lần lưu trú":

```sql
SELECT kh.HoTen, COUNT(dp.MaDatPhong) SoLan
FROM KhachHang kh LEFT JOIN DatPhong dp ON dp.MaKH = kh.MaKH AND dp.TrangThai = 'DaTra'
GROUP BY kh.MaKH, kh.HoTen ORDER BY SoLan DESC;
```

**Lỗi thường gặp:** CCCD `0011...` bị mất số 0 đầu (lưu bằng `int`, phải là `string`/`VARCHAR`); khách nước ngoài báo sai SĐT vì so `QuocTich` lệch dấu (`"Viet Nam"` ≠ `"Việt Nam"`).
**Điểm dừng:** commit `feat(khachhang): KhachHangService tim kiem 2 tieu chi, kiem tra CCCD`.

---

## Bước 8 – Form khách hàng (Đăng cần cho đặt phòng)

**Mục tiêu:** CRUD khách hàng; Form này còn được **mở dạng hộp thoại** từ nút "+ Khách mới" của `FormDatPhong` (Đăng). Thêm xong thì tự đóng và báo mã khách vừa thêm.
**Phụ thuộc:** Bước 7 (cùng nhánh).

### Thao tác trong Visual Studio – `Forms/FormKhachHang`

`grpThongTin` (Dock Top, **Height 200**, Text `Thông tin khách hàng`) → `pnlTimKiem` (Top, 56) → `dgvKhachHang` (Fill). Form: StartPosition **CenterParent** (để khi mở dạng hộp thoại hiện giữa FormDatPhong).

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| TextBox | `txtHoTen` | MaxLength 100 | – |
| TextBox | `txtCCCD` | MaxLength 12 | – |
| TextBox | `txtSDT` | MaxLength 15 | – |
| ComboBox | `cboQuocTich` | DropDownStyle **DropDown** (gõ quốc tịch mới được), MaxLength 50 | – |
| TextBox | `txtEmail` | MaxLength 100 | – |
| DateTimePicker | `dtpNgaySinh` | Custom `dd/MM/yyyy`, **ShowCheckBox True** (bỏ tick = không nhập ngày sinh) | – |
| ComboBox | `cboGioiTinh` | DropDownList, Items: (dòng trống), `Nam`, `Nữ` | – |
| Button ×5 | `btnThem`, `btnSua`, `btnXoa`, `btnLamMoi`, `btnLichSu` | `btnLichSu` Text `Xem lịch sử lưu trú`, Width 230 | Click |
| TextBox | `txtTimKiem` | PlaceholderText `Tên, CCCD hoặc SĐT...` | KeyDown |
| ComboBox | `cboLocQuocTich`, `cboSapXep` | DropDownList | – |
| Button | `btnTim`, `btnXuatExcel` | | Click |
| DataGridView | `dgvKhachHang` | Dock Fill | CellClick |

### Code – `Forms/FormKhachHang.cs` (phần riêng)

```csharp
private readonly KhachHangService _service = new();
private int _maDangChon;
private int _maKHVuaThem;

/// <summary>Mã khách vừa thêm (để màn hình Đặt phòng tự chọn khách đó).</summary>
public int MaKHVuaThem => _maKHVuaThem;   // chỉ có get: tránh cảnh báo analyzer WFO1000 của WinForms

private void TaiQuocTich()
{
    try
    {
        var ds = _service.LayDanhSachQuocTich();
        if (!ds.Contains("Việt Nam")) ds.Insert(0, "Việt Nam");
        cboQuocTich.Items.Clear();
        cboQuocTich.Items.AddRange(ds.Cast<object>().ToArray());
        var dsLoc = new List<string> { "-- Tất cả quốc tịch --" };
        dsLoc.AddRange(ds);
        cboLocQuocTich.DataSource = dsLoc;
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private ItemKhachHang DocForm() => new()
{
    MaKH = _maDangChon, HoTen = txtHoTen.Text, CCCD = txtCCCD.Text, SDT = txtSDT.Text, Email = txtEmail.Text,
    NgaySinh = dtpNgaySinh.Checked ? dtpNgaySinh.Value.Date : null,        // bỏ tick = không có ngày sinh
    GioiTinh = string.IsNullOrEmpty(cboGioiTinh.Text) ? null : cboGioiTinh.Text,
    QuocTich = cboQuocTich.Text
};

private void btnThem_Click(object sender, EventArgs e)
{
    try
    {
        var kh = DocForm();
        kh.MaKH = 0;
        _maKHVuaThem = _service.Them(kh);
        ThongBao.ThanhCong($"Thêm khách hàng {kh.HoTen} thành công.");

        // Nếu đang mở dạng hộp thoại từ màn hình Đặt phòng thì đóng lại luôn
        if (Modal)
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }
        LamMoiForm();
        TaiQuocTich();      // có thể vừa thêm quốc tịch mới
        TaiDuLieu();
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

private void TaiDuLieu()
{
    try
    {
        string? quocTich = cboLocQuocTich.SelectedIndex > 0 ? cboLocQuocTich.Text : null;   // dòng 0 = tất cả
        dgvKhachHang.DataSource = _service.LayDanhSach(txtTimKiem.Text, quocTich, cboSapXep.SelectedValue as string ?? "MoiNhat");
    }
    catch (Exception ex) { ThongBao.XuLyLoi(ex); }
}

// Bước 8 tạm thời: btnLichSu_Click => ThongBao.CanhBao("Chức năng đang được xây dựng.");  (làm thật ở Bước 11)
// FormKhachHang_Load (cboSapXep: MoiNhat / TenAZ / LuuTruNhieu), LamMoiForm (QuocTich = "Việt Nam", dtpNgaySinh.Checked = false),
// dgvKhachHang_CellClick, btnSua/Xoa/LamMoi/Tim, txtTimKiem_KeyDown: chép từ final.
```

### Giải thích

- `Modal` là thuộc tính có sẵn của Form: `true` khi mở bằng `ShowDialog()`. Cùng một Form vừa nhúng trong FormMain, vừa làm hộp thoại "Khách mới". Viết một lần, dùng hai nơi.
- `DateTimePicker.ShowCheckBox` cho phép trường **không bắt buộc**; cột `NgaySinh DATE NULL` khớp với `DateTime?`.

### Kiểm tra

| Nhập | Mong đợi |
|---|---|
| CCCD `123`, quốc tịch Việt Nam | "CCCD của khách Việt Nam phải gồm đúng 12 chữ số." |
| CCCD `001095001234` (đã có) | "CCCD/Hộ chiếu 001095001234 đã tồn tại." |
| Quốc tịch `Pháp`, hộ chiếu `FR123456`, SĐT `+33612345678` | Thêm được; bộ lọc quốc tịch có thêm "Pháp" |
| SĐT `912345678` (9 số) | "Số điện thoại phải gồm 10 chữ số và bắt đầu bằng 0." |
| Email `abc@` | "Email không đúng định dạng." |
| Ngày sinh năm nay | "Khách đứng tên phải từ 16 tuổi trở lên." |
| Xóa `Nguyễn Văn An` | "…đã có lịch sử đặt phòng, không thể xóa." (cần dữ liệu của Khánh) |
| Gõ `Nguyễn` + lọc Việt Nam | Chỉ khách họ Nguyễn |
| Sắp "Lưu trú nhiều" | Khách nhiều lần lưu trú lên đầu |

```sql
SELECT * FROM KhachHang WHERE QuocTich = N'Pháp';
```

**Lỗi thường gặp:** `cboQuocTich` để DropDownList thì không gõ được quốc tịch mới (phải là DropDown); quên `if (Modal)` thì FormDatPhong không nhận được khách mới; `dtpNgaySinh.Value` gán `null` gây lỗi (chỉ gán khi `HasValue`, còn lại đặt `Checked = false`).
**Điểm dừng:** PR `feat(khachhang): quan ly khach hang, mo duoc dang hop thoai`. Nhắn Đăng: "`FormKhachHang`, `LayChoCombo`, `MaKHVuaThem` đã lên develop."

---

## Bước 9 – Sơ đồ phòng (trang chủ)

**Mục tiêu:** trang chủ hiện 30 phòng thành ô màu theo trạng thái (xanh Trống, đỏ Đang ở + tên khách, cam Đang dọn, xám Bảo trì), lọc theo tầng; bấm ô để đánh dấu dọn xong / bảo trì.
**Phụ thuộc:** Bước 4.

```powershell
git checkout -b feature/nguyen-sodo develop
```

### Code – DTO + Service

```csharp
/// <summary>Một ô trên sơ đồ phòng.</summary>
public class PhongSoDoDTO
{
    public int MaPhong { get; set; }
    public string SoPhong { get; set; } = "";
    public int Tang { get; set; }
    public string TenLoai { get; set; } = "";
    public string TrangThai { get; set; } = "";
    public string? TenKhach { get; set; }
}
```

```csharp
/// <summary>Mọi phòng kèm tên khách đang ở (nếu có).</summary>
public List<PhongSoDoDTO> LaySoDoPhong()
{
    using var db = new MyDbContext();

    // Khách đang ở từng phòng (3 bảng)
    var khachDangO = from ct in db.ChiTietDatPhong
                     join dp in db.DatPhong on ct.MaDatPhong equals dp.MaDatPhong
                     join kh in db.KhachHang on dp.MaKH equals kh.MaKH
                     where dp.TrangThai == TTDatPhong.DaNhan
                     select new { ct.MaPhong, kh.HoTen };

    // [LINQ - Left join] phòng nào không có khách thì TenKhach = null
    var q = from p in db.Phong
            join l in db.LoaiPhong on p.MaLoaiPhong equals l.MaLoaiPhong
            join k in khachDangO on p.MaPhong equals k.MaPhong into g
            from k in g.DefaultIfEmpty()
            orderby p.Tang, p.SoPhong
            select new PhongSoDoDTO
            {
                MaPhong = p.MaPhong, SoPhong = p.SoPhong, Tang = p.Tang, TenLoai = l.TenLoai,
                TrangThai = p.TrangThai, TenKhach = k != null ? k.HoTen : null
            };
    return q.ToList();
}

/// <summary>[LINQ - Nhóm] Đếm số phòng theo từng trạng thái.</summary>
public Dictionary<string, int> DemTheoTrangThai()
{
    using var db = new MyDbContext();
    return db.Phong.GroupBy(p => p.TrangThai)
                   .Select(g => new { TrangThai = g.Key, SoLuong = g.Count() })
                   .ToDictionary(x => x.TrangThai, x => x.SoLuong);
}

/// <summary>Đổi trạng thái phòng từ sơ đồ phòng (dọn xong, bảo trì...).</summary>
public void CapNhatTrangThai(int maPhong, string trangThaiMoi)
{
    using var db = new MyDbContext();
    var phong = db.Phong.Find(maPhong) ?? throw new NghiepVuException("Phòng không còn tồn tại.");
    KiemTraDoiTrangThai(phong.TrangThai, trangThaiMoi);   // dùng lại quy tắc của Bước 4
    phong.TrangThai = trangThaiMoi;
    db.SaveChanges();
}
```

### Thao tác trong Visual Studio – `Forms/UcSoDoPhong`

Đây là **UserControl** (không phải Form): chuột phải `Forms` → **Add → User Control (Windows Forms)** → `UcSoDoPhong.cs`. Size 1100; 600, Font Segoe UI 10, sự kiện **Load**.

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| Panel | `pnlLoc` | Dock Top, Height 56, BackColor White | – |
| Label ×4 | `lblTrong`, `lblDangO`, `lblDonDep`, `lblBaoTri` | Size 120×32, ForeColor White, TextAlign MiddleCenter; BackColor lần lượt 34;197;94 / 239;68;68 / 245;158;11 / 107;114;128 | – |
| Label + ComboBox | `lblTang`, `cboTang` | DropDownList | **SelectedIndexChanged** |
| Button | `btnLamMoi` | Text `Làm mới` | Click |
| Panel | `pnlSoDo` | **Dock Fill, AutoScroll True** | **Resize** |
| ContextMenuStrip | `cmsPhong` | Items: `mnuTenPhong` (Enabled False, Bold), `mnuTach` (Separator), `mnuDonXong` `Đã dọn xong (chuyển sang Trống)`, `mnuBaoTri` `Chuyển sang Bảo trì`, `mnuHetBaoTri` `Bảo trì xong (chuyển sang Trống)` | Click (3 mục cuối) |

### Code – `Forms/UcSoDoPhong.cs` (phần vẽ ô)

```csharp
private const int O_RONG = 160, O_CAO = 92, KHOANG_CACH = 12, LE = 16;

private static readonly Dictionary<string, Color> MauTrangThai = new()
{
    [TTPhong.Trong] = Color.FromArgb(34, 197, 94),  [TTPhong.DangO] = Color.FromArgb(239, 68, 68),
    [TTPhong.DonDep] = Color.FromArgb(245, 158, 11), [TTPhong.BaoTri] = Color.FromArgb(107, 114, 128)
};

/// <summary>Vẽ lại các ô: mỗi tầng 1 tiêu đề + các ô xếp ngang, hết chỗ thì xuống dòng.</summary>
private void VeSoDo()
{
    pnlSoDo.SuspendLayout();                               // tạm dừng vẽ cho nhanh
    pnlSoDo.AutoScrollPosition = new Point(0, 0);
    foreach (Control c in pnlSoDo.Controls.Cast<Control>().ToList()) c.Dispose();
    pnlSoDo.Controls.Clear();

    var ds = cboTang.SelectedIndex <= 0 ? _dsPhong : _dsPhong.Where(p => "Tầng " + p.Tang == cboTang.Text).ToList();
    int rongToiDa = Math.Max(pnlSoDo.ClientSize.Width - 2 * LE, O_RONG);
    int y = 8;

    // [LINQ - Nhóm] nhóm các phòng theo tầng (trong bộ nhớ)
    foreach (var nhomTang in ds.GroupBy(p => p.Tang).OrderBy(g => g.Key))
    {
        pnlSoDo.Controls.Add(new Label { Text = "TẦNG " + nhomTang.Key, Location = new Point(LE, y), Size = new Size(300, 28),
                                         Font = new Font("Segoe UI", 11F, FontStyle.Bold) });
        y += 32;
        int x = LE;
        foreach (var phong in nhomTang)
        {
            if (x + O_RONG > LE + rongToiDa) { x = LE; y += O_CAO + KHOANG_CACH; }   // hết chỗ -> xuống dòng
            var o = TaoOPhong(phong);
            o.Location = new Point(x, y);
            pnlSoDo.Controls.Add(o);
            x += O_RONG + KHOANG_CACH;
        }
        y += O_CAO + 20;
    }
    pnlSoDo.ResumeLayout();
}

private void OPhong_Click(object? sender, EventArgs e)
{
    if (sender is not Button btn || btn.Tag is not PhongSoDoDTO phong) return;
    _phongDangChon = phong;
    bool duocSua = Session.CoQuyen(VaiTroNV.Admin, VaiTroNV.LeTan);
    mnuTenPhong.Text = $"Phòng {phong.SoPhong} - {HienThi.Ten(HienThi.TrangThaiPhong, phong.TrangThai)}";
    mnuDonXong.Enabled = duocSua && phong.TrangThai == TTPhong.DonDep;
    mnuBaoTri.Enabled = duocSua && (phong.TrangThai == TTPhong.Trong || phong.TrangThai == TTPhong.DonDep);
    mnuHetBaoTri.Enabled = duocSua && phong.TrangThai == TTPhong.BaoTri;
    cmsPhong.Show(btn, new Point(0, btn.Height));          // hiện menu ngay dưới ô
}
// UcSoDoPhong_Load (if (DesignMode) return; TaiDuLieu();), TaiDuLieu (lần đầu đổ "Tất cả tầng" + "Tầng 1..5" vào cboTang,
// cập nhật 4 nhãn đếm bằng DemTheoTrangThai), TaoOPhong (Button 160x92, FlatStyle Flat, Tag = phong,
// Text = SoPhong \n TenLoai \n (TenKhach ?? trạng thái)), DoiTrangThai, 3 mnu*_Click, cboTang_SelectedIndexChanged,
// btnLamMoi_Click, pnlSoDo_Resize (vẽ lại khi đổi kích thước): chép từ final.
```

Nhắn Đăng: thêm `MoManHinh(new UcSoDoPhong(), "SƠ ĐỒ PHÒNG");` vào cuối `FormMain_Load` và nối `mnuTrangChu`.

### Giải thích

- Tự tính vị trí từng ô thay vì dùng `FlowLayoutPanel`, vì `FlowLayoutPanel` kèm nhãn tầng ngắt dòng hay để lại khoảng trống lớn.
- `if (DesignMode) return;` trong `Load`: khi mở UserControl trong Designer, VS cũng chạy `Load`; không chặn thì Designer cố kết nối CSDL và báo lỗi.

### Kiểm tra

| Thao tác | Mong đợi |
|---|---|
| Mở trang chủ | 5 hàng tầng; 305 màu xám |
| Lọc "Tầng 3" | Chỉ 6 ô tầng 3 |
| Bấm ô cam (Đang dọn) → Đã dọn xong | Ô chuyển xanh, nhãn "Trống" tăng 1 |
| Bấm ô đỏ (Đang ở) | 3 mục menu đều mờ |
| Kéo hẹp cửa sổ | Ô tự xuống dòng |

```sql
SELECT TrangThai, COUNT(*) FROM Phong GROUP BY TrangThai;   -- khớp 4 nhãn đếm
```

**Lỗi thường gặp:** Designer báo lỗi kết nối khi mở `UcSoDoPhong` (thiếu `DesignMode`); bộ nhớ tăng dần mỗi lần làm mới (quên `Dispose` các ô cũ).
**Điểm dừng:** PR `feat(sodo): so do phong tren trang chu`.

---

## Bước 10 – Nối nút Xuất Excel

**Mục tiêu:** các nút `btnXuatExcel` đã đặt sẵn hoạt động.
**Phụ thuộc:** Khánh đã merge `Utils/XuatExcel.cs`.

```powershell
git checkout -b feature/nguyen-excel develop
```

Thêm vào 3 Form, gắn sự kiện Click của `btnXuatExcel`:

```csharp
// FormLoaiPhong.cs
private void btnXuatExcel_Click(object sender, EventArgs e) => XuatExcel.TuLuoi(dgvLoaiPhong, "LoaiPhong");
// FormPhong.cs  (xuất trang đang hiển thị)
private void btnXuatExcel_Click(object sender, EventArgs e) => XuatExcel.TuLuoi(dgvPhong, "DanhSachPhong");
// FormKhachHang.cs
private void btnXuatExcel_Click(object sender, EventArgs e) => XuatExcel.TuLuoi(dgvKhachHang, "KhachHang");
```

**Kiểm tra:** bấm Xuất Excel → lưu file → mở bằng Excel: tiêu đề cột tiếng Việt, tiền có dấu phân cách, không có cột ẩn (`MaLoaiPhong`, `TrangThaiMa`).
**Lỗi thường gặp:** lỗi "file đang được mở" khi xuất đè (đóng file Excel trước); `XuatExcel` không tồn tại (chưa `git merge origin/develop`).
**Điểm dừng:** PR `feat(excel): xuat Excel cho loai phong, phong, khach hang`.

---

## Bước 11 – Lịch sử lưu trú

**Mục tiêu:** từ `FormKhachHang` bấm "Xem lịch sử lưu trú" → hộp thoại liệt kê mọi phiếu của khách, tổng số lần ở, số lần hủy, tổng chi tiêu.
**Phụ thuộc:** `DatPhongService.LichSuKhach` (Bước 10 của Đăng).

```powershell
git checkout -b feature/nguyen-lichsu develop
```

### Thao tác trong Visual Studio – `Forms/FormLichSuKhach`

Form: ClientSize 900; 495, BackColor White, MinimizeBox False, ShowInTaskbar False, StartPosition **CenterParent**, sự kiện Load.

| Control | Name | Thuộc tính |
|---|---|---|
| Label | `lblKhach` | Dock Top, Height 45, Font 12 Bold, ForeColor xanh |
| Label | `lblTongKet` | Dock **Bottom**, Height 45, Font 10 Bold |
| DataGridView | `dgvLichSu` | Dock Fill |

### Code

```csharp
public partial class FormLichSuKhach : Form
{
    private readonly int _maKH;

    // Hàm khởi tạo nhận tham số: Form biết đang xem khách nào
    public FormLichSuKhach(int maKH, string tenKhach)
    {
        InitializeComponent();
        GiaoDien.DinhDangLuoi(dgvLichSu);
        _maKH = maKH;
        lblKhach.Text = "Lịch sử lưu trú: " + tenKhach;
    }

    private void FormLichSuKhach_Load(object sender, EventArgs e)
    {
        try
        {
            var ds = new DatPhongService().LichSuKhach(_maKH);
            dgvLichSu.DataSource = ds;

            // [LINQ - Tổng hợp trong bộ nhớ]
            int soLanO = ds.Count(x => x.TrangThaiMa == TTDatPhong.DaTra);
            int soLanHuy = ds.Count(x => x.TrangThaiMa == TTDatPhong.DaHuy);
            decimal tongChi = ds.Sum(x => x.TongTien ?? 0);       // phiếu chưa có hóa đơn tính 0
            lblTongKet.Text = $"Tổng: {ds.Count} phiếu  |  Đã lưu trú: {soLanO} lần  |  Đã hủy: {soLanHuy}  |  Tổng chi tiêu: {tongChi:N0} đ";
        }
        catch (Exception ex) { ThongBao.XuLyLoi(ex); }
    }
}
```

Trong `FormKhachHang.cs` thay đoạn tạm ở Bước 8:

```csharp
private void btnLichSu_Click(object sender, EventArgs e)
{
    if (_maDangChon == 0) { ThongBao.CanhBao("Vui lòng chọn khách hàng trong bảng."); return; }
    using var f = new FormLichSuKhach(_maDangChon, txtHoTen.Text);
    f.ShowDialog(this);
}
```

**Kiểm tra:** chọn khách có nhiều lần ở → con số khớp:

```sql
SELECT COUNT(*) TongPhieu, SUM(CASE WHEN dp.TrangThai = 'DaTra' THEN 1 ELSE 0 END) DaO,
       SUM(CASE WHEN dp.TrangThai = 'DaHuy' THEN 1 ELSE 0 END) Huy, SUM(ISNULL(hd.TongTien, 0)) TongChi
FROM DatPhong dp LEFT JOIN HoaDon hd ON hd.MaDatPhong = dp.MaDatPhong WHERE dp.MaKH = 1;
```

**Lỗi thường gặp:** `Sum` báo lỗi với `decimal?` (dùng `x.TongTien ?? 0`); phiếu hủy không hiện (bên Đăng dùng inner join thay vì left join; báo Đăng).
**Điểm dừng:** PR `feat(khachhang): lich su luu tru`.

---

## Bước 12 – Sao lưu / phục hồi [ĐỀ XUẤT]

**Mục tiêu:** Quản lý sao lưu CSDL ra file `.bak` và phục hồi từ file đó (tính năng mở rộng của đề bài).
**Phụ thuộc:** `FormMain.DangXuatHeThong()` của Đăng (có từ GĐ0).

```powershell
git checkout -b feature/nguyen-saoluu develop
```

### Code – `Services/SaoLuuService.cs`

```csharp
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using QuanLyKhachSan.Models;
using QuanLyKhachSan.Utils;

namespace QuanLyKhachSan.Services
{
    public class SaoLuuService
    {
        private static string TenCSDL => new SqlConnectionStringBuilder(CauHinh.ChuoiKetNoi).InitialCatalog;

        public void SaoLuu(string duongDanFile)
        {
            using var db = new MyDbContext();
            // Tên CSDL không truyền bằng tham số được nên đặt trong [ ]; đường dẫn file dùng tham số {0} (chống SQL injection)
            string sql = "BACKUP DATABASE [" + TenCSDL + "] TO DISK = {0} WITH INIT, FORMAT";
            db.Database.ExecuteSqlRaw(sql, duongDanFile);
        }

        /// <summary>Phục hồi: phải kết nối vào master và ngắt các kết nối khác tới CSDL.</summary>
        public void PhucHoi(string duongDanFile)
        {
            var csb = new SqlConnectionStringBuilder(CauHinh.ChuoiKetNoi) { InitialCatalog = "master" };
            SqlConnection.ClearAllPools();     // đóng các kết nối EF đang giữ trong pool
            using var conn = new SqlConnection(csb.ConnectionString);
            conn.Open();
            string ten = TenCSDL;
            string sql = $@"
ALTER DATABASE [{ten}] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE [{ten}] FROM DISK = @file WITH REPLACE;
ALTER DATABASE [{ten}] SET MULTI_USER;";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@file", duongDanFile);
            cmd.CommandTimeout = 300;
            try { cmd.ExecuteNonQuery(); }
            catch
            {
                // Lỗi giữa chừng thì cố mở lại chế độ nhiều người dùng
                using var mo = new SqlCommand($"ALTER DATABASE [{ten}] SET MULTI_USER;", conn);
                try { mo.ExecuteNonQuery(); } catch { /* bỏ qua */ }
                throw;
            }
        }
    }
}
```

### Thao tác trong Visual Studio – `Forms/FormSaoLuu`

| Control | Name | Thuộc tính | Sự kiện |
|---|---|---|---|
| GroupBox | `grpSaoLuu` | Text `Sao lưu`, Location 20;20, Size 500×180 | – |
| Label | `lblMoTaSaoLuu` | Mô tả + gợi ý thư mục `D:\Backup` | – |
| Button | `btnSaoLuu` | Text `Sao lưu dữ liệu...` | Click |
| GroupBox | `grpPhucHoi` | Text `Phục hồi`, Location 540;20 | – |
| Label | `lblMoTaPhucHoi` | ForeColor đỏ, Text cảnh báo dữ liệu sẽ bị thay thế | – |
| Button | `btnPhucHoi` | Text `Phục hồi từ file...` | Click |
| TextBox | `txtNhatKy` | Multiline, ReadOnly, ScrollBars Vertical, Size 1020×200 | – |

Code Form: `btnSaoLuu_Click` dùng `SaveFileDialog` (Filter `*.bak`, tên mặc định `QuanLyKhachSan_yyyyMMdd_HHmm.bak`); `btnPhucHoi_Click` dùng `OpenFileDialog` → `XacNhan` → `PhucHoi` → `if (Parent?.FindForm() is FormMain main) main.DangXuatHeThong();` (bắt đăng nhập lại). Mỗi thao tác ghi một dòng vào `txtNhatKy`. Chép từ final.

**Kiểm tra:** sao lưu ra `D:\Backup\a.bak` → thêm một loại phòng → phục hồi `a.bak` → đăng nhập lại → loại phòng vừa thêm đã mất.
**Lỗi thường gặp:** `Cannot open backup device ... Access is denied` (SQL Server Express chạy bằng tài khoản dịch vụ, không ghi được vào `Desktop`/`Documents`; chọn `D:\Backup`; nếu vẫn lỗi, chuột phải thư mục → *Properties → Security* → cấp quyền ghi cho `NT Service\MSSQL$SQLEXPRESS`). `Exclusive access could not be obtained` khi phục hồi (còn kết nối mở; đã xử lý bằng `ClearAllPools` + `SINGLE_USER`).
**Điểm dừng:** PR `feat(saoluu): sao luu va phuc hoi CSDL`; nhắn Đăng nối `mnuSaoLuu`.

---

## Phần tài liệu đặc tả em phải viết – Mục 4: Thiết kế CSDL (2–3 trang)

Tham khảo `TaiLieu/TaiLieuDacTa_QuanLyKhachSan.docx`, mục 4.

| Mục | Nội dung bắt buộc | Hình / bảng |
|---|---|---|
| 4.1 Sơ đồ quan hệ | 9 bảng, 9 khóa ngoại; giải thích `ChiTietDatPhong` tách quan hệ nhiều – nhiều DatPhong ↔ Phong | **ERD** (vẽ bằng SSMS *Database Diagrams*, draw.io hoặc dùng `TaiLieu/hinh/so_do_erd.png`) |
| 4.2 Danh sách bảng | Bảng → mục đích → người phụ trách | Bảng 9 dòng |
| 4.3 Trường dữ liệu | Với các bảng nghiệp vụ (Phong, DatPhong, ChiTietDatPhong, HoaDon): trường, kiểu, PK/FK, CHECK/UNIQUE/DEFAULT; các ràng buộc khác liệt kê ngắn | Bảng trường dữ liệu |
| 4.4 Phối hợp các bảng | Một lượt lưu trú đi qua các bảng: đặt → nhận → gọi dịch vụ → trả phòng → thống kê; vì sao lưu `DonGia` tại thời điểm đặt | Danh sách 5 bước |

Lấy danh sách ràng buộc chính xác từ CSDL để không ghi sai:

```sql
SELECT OBJECT_NAME(parent_object_id) Bang, name RangBuoc, type_desc Loai
FROM sys.objects WHERE type IN ('PK','F','UQ','C','D') ORDER BY Bang, Loai;
```

Đoạn mẫu cho 4.4:

> *Khi đặt phòng, chương trình thêm một dòng `DatPhong` trạng thái `DaDat` và mỗi phòng được chọn một dòng `ChiTietDatPhong`. Đơn giá được chép từ `LoaiPhong` sang `ChiTietDatPhong.DonGia`, nên sau này quản lý đổi giá cũng không làm thay đổi số tiền của các phiếu cũ. Khóa ngoại `FK_CTDP_Phong` bảo đảm không thể xóa một phòng đã từng được đặt; chương trình kiểm tra trước bằng `Any()` để báo lỗi dễ hiểu và gợi ý chuyển phòng sang trạng thái Bảo trì.*

---

## Chuẩn bị bảo vệ

| # | Câu hỏi | Gợi ý trả lời | Chỉ vào code |
|---|---|---|---|
| 1 | Bảng nào là dữ liệu chính, bảng nào liên quan? | Chính: `Phong`. Liên quan: `LoaiPhong` (1–n với Phong), `KhachHang` | `PhongService`, `LoaiPhongService`, ERD |
| 2 | Khóa chính, khóa ngoại của `Phong`? | PK `MaPhong` (IDENTITY); FK `MaLoaiPhong → LoaiPhong`; UNIQUE `SoPhong`; CHECK `Tang 1..50`, `TrangThai IN (...)` | Script SQL, `ItemPhong` |
| 3 | Vì sao không xóa được phòng 101? | Có `ChiTietDatPhong` tham chiếu; Service chặn bằng `Any()` trước, CSDL chặn bằng `FK_CTDP_Phong` sau | `PhongService.Xoa` |
| 4 | Tìm phòng trống làm thế nào? | Join Phong–LoaiPhong, loại phòng bảo trì, loại phòng có phiếu DaDat/DaNhan giao khoảng ngày bằng `!(...).Any()` → SQL `NOT EXISTS` | `PhongService.TimPhongTrong` |
| 5 | Hai khoảng ngày giao nhau khi nào? | `NgayNhan < den && NgayTra > tu`; khoảng nửa mở nên trả ngày 24 thì nhận ngày 24 được | Như trên |
| 6 | Phân trang chạy ra sao? | `Count()` lấy tổng, `Skip((trang-1)*12).Take(12)` → `OFFSET/FETCH`; phải `OrderBy` trước | `PhongService.LayDanhSach`, `FormPhong.TaiDuLieu` |
| 7 | Tìm khách theo mấy tiêu chí? | 2: từ khóa (tên/CCCD/SĐT) + quốc tịch; 3 kiểu sắp xếp | `KhachHangService.LayDanhSach` |
| 8 | Kiểm tra CCCD thế nào? | Người Việt 12 chữ số; nước ngoài hộ chiếu 6–12 ký tự; chặn trùng bằng `Any` + `UQ_KhachHang_CCCD` | `KhachHangService.KiemTraHopLe` |
| 9 | **Sửa tại chỗ:** thêm lọc theo tầng trên màn hình Phòng? | Thêm `public int? Tang` vào `LocPhong`; trong `LayDanhSach`: `if (loc.Tang.HasValue) q = q.Where(x => x.p.Tang == loc.Tang.Value);`; thêm ComboBox tầng trên Form | `LocPhong`, `LayDanhSach` |
| 10 | **Sửa tại chỗ:** tìm phòng trống không cho chọn phòng đang dọn? | Trong `TimPhongTrong` sửa `where p.TrangThai != TTPhong.BaoTri` thành `where p.TrangThai != TTPhong.BaoTri && p.TrangThai != TTPhong.DonDep` | `TimPhongTrong` |

---

## Checklist hoàn thành

| Yêu cầu đề bài | Phần của Nguyên | ☐ |
|---|---|---|
| Quản lý dữ liệu chính, bảng ≥ 4 cột | `FormPhong`: 8 cột, thêm/sửa/xóa/xem | ☐ |
| Dữ liệu liên quan, thể hiện quan hệ | `FormLoaiPhong` (cột "Số phòng"), `FormKhachHang` (cột "Số lần lưu trú"), lịch sử lưu trú | ☐ |
| Tìm kiếm ≥ 2 tiêu chí bằng LINQ | Khách hàng: từ khóa + quốc tịch; Phòng: từ khóa + loại + trạng thái; Tìm phòng trống: 4 tiêu chí | ☐ |
| LINQ lọc | `Where` trong `PhongService`, `KhachHangService`, `LoaiPhongService` | ☐ |
| LINQ sắp xếp | `OrderBy/ThenBy/OrderByDescending` theo lựa chọn | ☐ |
| LINQ select | `Select → new PhongDTO / KhachHangDTO / ...`; `Distinct` quốc tịch | ☐ |
| LINQ join ≥ 2 bảng | `LayDanhSach` (Phong–LoaiPhong), `TimPhongTrong` (4 bảng), `LaySoDoPhong` (left join) | ☐ |
| LINQ group | `DemTheoTrangThai` (`GroupBy`), sơ đồ nhóm theo tầng | ☐ |
| Kiểm tra dữ liệu: thiếu, sai định dạng, trùng | Bắt buộc, độ dài, CCCD/hộ chiếu, SĐT, email, tuổi, trùng số phòng/CCCD/tên loại | ☐ |
| Ràng buộc khi xóa | Chặn xóa loại phòng có phòng, phòng có lịch sử, khách có phiếu | ☐ |
| Thông báo, cảnh báo, xác nhận | `ThongBao.*`; xác nhận khi xóa, bảo trì, phục hồi | ☐ |
| Mở rộng | Phân trang, sơ đồ phòng, xuất Excel, sao lưu/phục hồi | ☐ |
| Tài liệu | Mục 4: ERD, danh sách bảng, trường + ràng buộc, phối hợp các bảng | ☐ |

---

## Bảng theo dõi: Bước → file → commit → PR

| Bước | File chính | Nhánh | Commit message | PR |
|---|---|---|---|---|
| 1 | – | `develop` | – | – |
| 2–3 | `LoaiPhongDTO`, `LoaiPhongService`, `FormLoaiPhong` | `feature/nguyen-loaiphong` | `feat(loaiphong): quan ly loai phong` | → develop, review: Khánh |
| 4–5 | `PhongDTO`, `LocPhong`, `KetQuaTrang`, `PhongService`, `FormPhong` | `feature/nguyen-phong` | `feat(phong): quan ly phong, loc, sap xep, phan trang` | → develop |
| 6 | `PhongTrongDTO`, `TimPhongTrong`, `FormTimPhong` | `feature/nguyen-timphong` | `feat(timphong): tim phong trong theo khoang ngay` | → develop (**ưu tiên**) |
| 7–8 | `KhachHangDTO`, `KhachHangChonDTO`, `KhachHangService`, `FormKhachHang` | `feature/nguyen-khachhang` | `feat(khachhang): quan ly khach hang, mo duoc dang hop thoai` | → develop (**ưu tiên**) |
| 9 | `PhongSoDoDTO`, `LaySoDoPhong`, `DemTheoTrangThai`, `CapNhatTrangThai`, `UcSoDoPhong` | `feature/nguyen-sodo` | `feat(sodo): so do phong tren trang chu` | → develop |
| 10 | `FormLoaiPhong.cs`, `FormPhong.cs`, `FormKhachHang.cs` | `feature/nguyen-excel` | `feat(excel): xuat Excel cho loai phong, phong, khach hang` | → develop |
| 11 | `FormLichSuKhach`, `FormKhachHang.cs` | `feature/nguyen-lichsu` | `feat(khachhang): lich su luu tru` | → develop |
| 12 | `SaoLuuService`, `FormSaoLuu` | `feature/nguyen-saoluu` | `feat(saoluu): sao luu va phuc hoi CSDL` | → develop |
| Tài liệu | Mục 4 | `feature/nguyen-tailieu` | `docs: muc 4 thiet ke CSDL` | → develop |
