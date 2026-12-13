# Mô tả ngắn bằng lời cho từng hàm (dùng cho phần "Luồng xử lý" dễ đọc).
# Hàm nào có chú thích /// <summary> trong code thì đã dùng chú thích đó; file này bổ sung cho các hàm còn lại.
import re

MOTA = {
    # ---- Khởi động ----
    'Program.Main': 'Điểm bắt đầu của chương trình: mở màn hình đăng nhập; đăng nhập đúng thì mở màn hình chính; nếu người dùng chọn Đăng xuất thì quay lại đăng nhập, còn Thoát thì kết thúc.',
    'Program.Application_ThreadException': 'Lưới an toàn: lỗi nào chưa được bắt ở đâu cả sẽ chạy vào đây và được hiện thành hộp thông báo, chương trình không bị tắt đột ngột.',
    # ---- Đăng nhập / đổi mật khẩu ----
    'FormLogin.btnDangNhap_Click': 'Bấm "Đăng nhập": gửi tên đăng nhập + mật khẩu cho Service kiểm tra. Đúng thì lưu nhân viên vào Session và đóng form với kết quả OK (Program sẽ mở màn hình chính); sai thì hiện lỗi và bôi đen ô mật khẩu để gõ lại.',
    'FormLogin.btnThoat_Click': 'Bấm "Thoát": đóng form đăng nhập với kết quả Cancel, Program kết thúc chương trình.',
    'FormLogin.chkHienMatKhau_CheckedChanged': 'Tích "Hiện mật khẩu": bật/tắt chế độ che ký tự của ô mật khẩu.',
    'FormDoiMatKhau.btnLuu_Click': 'Bấm "Lưu": gửi mật khẩu cũ, mới, nhập lại cho Service kiểm tra và lưu; thành công thì báo và đóng hộp thoại.',
    'NhanVienService.KiemTraMatKhau': 'Mật khẩu phải có ít nhất 6 ký tự; ngắn hơn thì ném Exception.',
    'MaHoa.BamMatKhau': 'Băm mật khẩu bằng SHA-256: chuỗi → mảng byte UTF-8 → SHA256.HashData → chuỗi hex 64 ký tự. Trong CSDL chỉ lưu chuỗi này, không lưu mật khẩu thật.',
    # ---- FormMain ----
    'FormMain.FormMain_Load': 'Khi màn hình chính vừa mở: ghi tên + vai trò lên thanh trạng thái, ẩn menu theo vai trò (PhanQuyen), bật đồng hồ và mở sẵn Sơ đồ phòng ở giữa.',
    'FormMain.mnuTrangChu_Click': 'Mở lại Sơ đồ phòng vào vùng giữa.',
    'FormMain.mnuDoiMatKhau_Click': 'Mở hộp thoại Đổi mật khẩu (dạng cửa sổ riêng, phải đóng mới quay lại được).',
    'FormMain.mnuDangXuat_Click': 'Hỏi xác nhận, đồng ý thì đánh dấu "đăng xuất" và đóng màn hình chính; Program thấy vậy sẽ mở lại màn hình đăng nhập.',
    'FormMain.mnuThoat_Click': 'Đóng màn hình chính (sự kiện FormClosing sẽ hỏi xác nhận trước khi thoát).',
    'FormMain.FormMain_FormClosing': 'Trước khi đóng màn hình chính: nếu không phải đăng xuất thì hỏi "Bạn có chắc muốn thoát?"; chọn No thì hủy việc đóng.',
    'FormMain.tmrDongHo_Tick': 'Timer chạy mỗi 1 giây: cập nhật ngày giờ hiện tại (tiếng Việt) lên thanh trạng thái.',
    # ---- Sơ đồ phòng ----
    'UcSoDoPhong.UcSoDoPhong_Load': 'Khi sơ đồ phòng vừa hiện: tải dữ liệu phòng và vẽ sơ đồ.',
    'UcSoDoPhong.TaiDuLieu': 'Lấy danh sách phòng từ Service; lần đầu thì đổ danh sách tầng vào ô "Xem" (việc chọn tầng sẽ tự vẽ sơ đồ), các lần sau thì vẽ lại luôn; cuối cùng đếm số phòng theo 4 trạng thái để hiện lên 4 ô màu.',
    'UcSoDoPhong.VeSoDo': 'Xóa các ô cũ rồi vẽ lại: lọc theo tầng đang chọn, gom phòng theo tầng, mỗi tầng một dòng tiêu đề và các ô phòng xếp ngang, hết chỗ thì xuống dòng.',
    'UcSoDoPhong.pnlSoDo_Resize': 'Khi kéo giãn cửa sổ: vẽ lại sơ đồ để các ô phòng xếp vừa chiều rộng mới.',
    'UcSoDoPhong.TaoOPhong': 'Tạo một nút (Button) cho một phòng: màu theo trạng thái, chữ gồm số phòng / loại / tên khách hoặc trạng thái, gắn dữ liệu phòng vào Tag và gắn sự kiện Click.',
    'UcSoDoPhong.OPhong_Click': 'Bấm vào một ô phòng: lấy phòng từ Tag của nút, bật/tắt các mục menu theo trạng thái phòng và quyền người dùng, rồi hiện menu ngay dưới ô.',
    'UcSoDoPhong.DoiTrangThai': 'Gọi Service đổi trạng thái của phòng đang chọn rồi tải lại sơ đồ.',
    'UcSoDoPhong.mnuDonXong_Click': 'Chọn "Đã dọn xong": phòng Đang dọn → Trống.',
    'UcSoDoPhong.mnuBaoTri_Click': 'Chọn "Chuyển sang bảo trì": hỏi xác nhận rồi đổi phòng sang Bảo trì.',
    'UcSoDoPhong.mnuHetBaoTri_Click': 'Chọn "Hết bảo trì": phòng Bảo trì → Trống.',
    'UcSoDoPhong.cboTang_SelectedIndexChanged': 'Chọn tầng khác ở ô "Xem": vẽ lại sơ đồ chỉ với tầng đó.',
    'UcSoDoPhong.btnLamMoi_Click': 'Bấm "Làm mới": tải lại dữ liệu phòng từ CSDL và vẽ lại.',
    # ---- Đặt phòng ----
    'FormDatPhong.FormDatPhong_Load': 'Khi mở form: đặt ngày nhận = hôm nay, ngày trả = ngày mai; nạp danh sách khách vào ô chọn khách và danh sách loại phòng vào ô lọc loại.',
    'FormDatPhong.TaiKhachHang': 'Nạp danh sách khách vào ô chọn khách; nếu có mã khách truyền vào (khách vừa thêm) thì chọn sẵn khách đó.',
    'FormDatPhong.btnKhachMoi_Click': 'Bấm "+ Khách mới": mở form Khách hàng dạng hộp thoại; thêm xong (OK) thì nạp lại danh sách khách và chọn sẵn khách vừa thêm.',
    'FormDatPhong.btnTimPhong_Click': 'Bấm "Tìm phòng trống": gọi Service tìm phòng trống theo ngày, loại, số người; hiện kết quả, chỉ cho tích cột "Chọn"; không có phòng thì cảnh báo.',
    'FormDatPhong.dtpNgay_ValueChanged': 'Đổi ngày nhận/trả: xóa kết quả tìm phòng cũ (vì không còn đúng với ngày mới) và cập nhật lại tạm tính.',
    'FormDatPhong.dgvPhongTrong_CurrentCellDirtyStateChanged': 'Khi vừa tích ô "Chọn": xác nhận giá trị ngay (CommitEdit) để sự kiện CellValueChanged chạy liền, không phải đợi rời ô.',
    'FormDatPhong.dgvPhongTrong_CellValueChanged': 'Khi giá trị ô trong bảng phòng thay đổi (tích/bỏ tích): tính lại tạm tính.',
    'FormDatPhong.CapNhatTamTinh': 'Tính tạm: các phòng đã tích × số đêm × giá/đêm, hiện lên khung bên phải.',
    'FormDatPhong.btnDatPhong_Click': 'Bấm "Xác nhận đặt phòng": kiểm tra đã chọn khách và ít nhất 1 phòng, hỏi xác nhận, gọi Service tạo phiếu (trong transaction), báo mã phiếu rồi xóa trắng form.',
    'FormDatPhong.lblHuongDan_Click': 'Bấm vào dòng hướng dẫn (không làm gì thêm).',
    # ---- Nhận phòng ----
    'FormNhanPhong.FormNhanPhong_Load': 'Khi mở form: nạp các trạng thái vào ô lọc (mặc định "Đã đặt"), đặt khoảng ngày lọc, rồi tải danh sách phiếu.',
    'FormNhanPhong.TaiDuLieu': 'Gọi Service lấy danh sách phiếu theo trạng thái, từ khóa và (nếu tích) khoảng ngày; hiện lên bảng và số phiếu; cập nhật nút theo dòng đang chọn.',
    'FormNhanPhong.btnNhanPhong_Click': 'Bấm "Nhận phòng": lấy phiếu đang chọn, hỏi xác nhận, gọi Service chuyển phiếu sang Đang ở và phòng sang Đang ở, rồi tải lại.',
    'FormNhanPhong.btnHuyPhieu_Click': 'Bấm "Hủy phiếu": bắt buộc nhập lý do, hỏi xác nhận, gọi Service hủy phiếu, rồi tải lại.',
    'FormNhanPhong.btnTim_Click': 'Bấm "Lọc": tải lại danh sách theo điều kiện lọc.',
    # ---- Trả phòng ----
    'FormTraPhong.FormTraPhong_Load': 'Khi mở form: nạp các hình thức thanh toán và tải danh sách khách đang ở.',
    'FormTraPhong.TaiDanhSach': 'Lấy danh sách phiếu đang ở, hiện lên bảng bên trái (ẩn bớt cột), rồi xóa hóa đơn tạm.',
    'FormTraPhong.XoaHoaDonTam': 'Xóa phần hóa đơn tạm bên phải về trạng thái ban đầu (chưa chọn khách).',
    'FormTraPhong.dgvDangO_CellClick': 'Bấm một khách đang ở: đặt giảm giá về 0, khóa nút In và tính hóa đơn tạm cho phiếu đó.',
    'FormTraPhong.numGiamGia_ValueChanged': 'Đổi số tiền giảm giá: tính lại hóa đơn tạm.',
    'FormTraPhong.HienTien': 'Ghi các con số tiền (tiền phòng, dịch vụ, giảm, tổng, cọc, còn phải trả / hoàn lại) lên các nhãn.',
    'FormTraPhong.btnThanhToan_Click': 'Bấm "Thanh toán & trả phòng": hỏi xác nhận, gọi Service lập hóa đơn + trả phòng (trong transaction), báo mã hóa đơn, tải lại, bật nút In và hỏi có in luôn không.',
    'FormTraPhong.btnInHoaDon_Click': 'Bấm "In hóa đơn": mở cửa sổ xem trước bản in của hóa đơn vừa lập.',
    'FormTraPhong.VeHoaDon': 'Vẽ nội dung hóa đơn lên trang giấy: tiêu đề, thông tin khách, bảng chi tiết, các dòng tổng tiền (dùng e.Graphics.DrawString / DrawLine).',
    # ---- Gọi dịch vụ ----
    'FormGoiDichVu.FormGoiDichVu_Load': 'Khi mở form: nạp danh sách dịch vụ vào ô chọn và danh sách phòng đang có khách vào bảng bên trái.',
    'FormGoiDichVu.dgvPhongDangO_CellClick': 'Bấm một phòng đang ở: ghi tên phòng/khách lên nhãn và tải các dịch vụ phòng đó đã gọi.',
    'FormGoiDichVu.TaiDichVuDaDung': 'Lấy các dịch vụ phòng đang chọn đã dùng, hiện lên bảng và tính tổng tiền dịch vụ.',
    'FormGoiDichVu.cboDichVu_SelectedIndexChanged': 'Chọn dịch vụ khác: hiện đơn giá / đơn vị tính của dịch vụ đó.',
    'FormGoiDichVu.btnThemDV_Click': 'Bấm "Thêm dịch vụ": kiểm tra đã chọn phòng và dịch vụ, gọi Service ghi thêm 1 lần dùng dịch vụ, rồi tải lại bảng dịch vụ đã dùng.',
    'FormGoiDichVu.btnXoaDV_Click': 'Bấm "Xóa dòng đã chọn": hỏi xác nhận, gọi Service xóa lần dùng dịch vụ đó, rồi tải lại.',
    # ---- Khách hàng / lịch sử ----
    'FormKhachHang.TaiQuocTich': 'Lấy các quốc tịch đã có trong CSDL (luôn có Việt Nam) đổ vào ô nhập quốc tịch và ô lọc.',
    'FormKhachHang.btnLichSu_Click': 'Bấm "Xem lịch sử lưu trú": mở hộp thoại lịch sử của khách đang chọn.',
    'FormLichSuKhach.FormLichSuKhach_Load': 'Khi mở hộp thoại: lấy các phiếu của khách, hiện lên bảng và tính tổng số lần ở, số lần hủy, tổng chi tiêu.',
    # ---- Tìm phòng ----
    'FormTimPhong.FormTimPhong_Load': 'Khi mở form: đặt ngày mặc định (hôm nay → mai) và nạp danh sách loại phòng vào ô lọc.',
    'FormTimPhong.btnTim_Click': 'Bấm "Tìm phòng trống": gọi Service tìm theo ngày, loại, số người, giá tối đa rồi hiện kết quả.',
    # ---- Thống kê ----
    'FormThongKeDoanhThu.FormThongKeDoanhThu_Load': 'Khi mở form: nạp các năm vào ô Năm rồi thống kê luôn.',
    'FormThongKeDoanhThu.btnXem_Click': 'Bấm "Thống kê": lấy doanh thu 12 tháng và top dịch vụ của năm đã chọn, hiện lên 2 thẻ và tính tổng cả năm.',
    'FormThongKePhong.FormThongKePhong_Load': 'Khi mở form: đặt khoảng ngày từ đầu năm đến hôm nay rồi thống kê luôn.',
    'FormThongKePhong.btnXem_Click': 'Bấm "Thống kê": kiểm tra ngày hợp lệ rồi lấy số đêm bán, doanh thu, công suất theo từng loại phòng.',
    'FormThongKeKhachHang.FormThongKeKhachHang_Load': 'Khi mở form: nạp các năm vào ô Năm rồi thống kê luôn.',
    'FormThongKeKhachHang.btnXem_Click': 'Bấm "Thống kê": lấy top khách chi tiêu nhiều nhất và số lượt đặt/hủy theo tháng của năm đã chọn.',
    'ThongKeKhachHangService.LayCacNam': 'Lấy các năm có phiếu đặt phòng (theo ngày đặt), năm mới nhất trước; luôn có năm hiện tại.',
    # ---- Service khác ----
    'DichVuService.LayDanhSach': 'Lấy danh sách dịch vụ (lọc theo từ khóa, sắp theo tên) kèm số lần đã được gọi.',
    'DichVuService.KiemTraHopLe': 'Kiểm tra dữ liệu dịch vụ: bỏ khoảng trắng thừa, bắt buộc nhập tên và đơn vị tính, giới hạn độ dài, đơn giá không âm. Sai thì ném Exception.',
    'LoaiPhongService.KiemTraHopLe': 'Kiểm tra dữ liệu loại phòng: bắt buộc tên, giới hạn độ dài, giá > 0, số người 1–10. Sai thì ném Exception.',
    'NhanVienService.KiemTraHopLe': 'Chuẩn hóa và kiểm tra nhân viên: bắt buộc họ tên; tên đăng nhập 3–50 ký tự (chữ thường không dấu, số, _ hoặc .); phải chọn vai trò; SĐT nếu có thì 10 số bắt đầu bằng 0. Sai thì ném Exception.',
    'PhongService.KiemTraHopLe': 'Kiểm tra phòng: bắt buộc số phòng (tối đa 10 ký tự), ghi chú tối đa 255 ký tự, tầng 1–50, loại phòng phải có trong CSDL, trạng thái hợp lệ. Sai thì ném Exception.',
    'KhachHangService.KiemTraHopLe': 'Chuẩn hóa và kiểm tra dữ liệu khách: họ tên, CCCD/hộ chiếu, SĐT, email, quốc tịch. Sai thì ném Exception.',
    'KhachHangService.LayTheoMa': 'Tìm một khách theo mã (hiện không có chỗ nào gọi hàm này).',
    'ThanhToanService.TinhHoaDon@20': 'Bản dùng chung DbContext: đọc phiếu và khách, lấy các phòng của phiếu (nối 3 bảng) để tính tiền phòng = số đêm × đơn giá đã lưu lúc đặt, gộp các lần gọi dịch vụ để tính tiền dịch vụ, rồi lập hóa đơn (HoaDonDTO).',
    # ---- Utils ----
    'CauHinh.ChuoiKetNoi': 'Chuỗi kết nối SQL Server; lần đầu dùng thì đọc từ appsettings.json rồi nhớ lại cho các lần sau.',
    'CauHinh.DocChuoiKetNoi': 'Đọc file appsettings.json cạnh file chạy, lấy ConnectionStrings:QuanLyKhachSan; thiếu file hoặc để trống thì báo lỗi.',
    'GiaoDien.Dgv_DataBindingComplete': 'Mỗi lần bảng được gán dữ liệu mới: định dạng lại cột (tiền có dấu phẩy, ngày dd/MM/yyyy…).',
    'KiemTra.LaEmail': 'Kiểm tra chuỗi có dạng email (có @ và dấu chấm).',
    'Session.MaNV': 'Mã nhân viên đang đăng nhập (0 nếu chưa đăng nhập).',
    'Session.LaAdmin': 'true nếu người đăng nhập là Quản lý.',
    'Session.LaLeTan': 'true nếu người đăng nhập là Lễ tân.',
    'Session.LaKeToan': 'true nếu người đăng nhập là Kế toán.',
    'ThongBao.ThanhCong': 'Hiện hộp thông báo thành công (biểu tượng i).',
    'ThongBao.CanhBao': 'Hiện hộp cảnh báo (biểu tượng tam giác vàng).',
    'ThongBao.Loi': 'Hiện hộp báo lỗi (biểu tượng X đỏ).',
}

# Tên màn hình theo lớp (dùng cho các mẫu chung)
TEN = {'FormLoaiPhong': 'loại phòng', 'FormPhong': 'phòng', 'FormDichVu': 'dịch vụ', 'FormKhachHang': 'khách hàng', 'FormNhanVien': 'nhân viên'}


def mo_ta(m, form_titles):
    """Trả về mô tả cho 1 hàm: viết tay > chú thích /// > mẫu theo tên."""
    if m['id'] in MOTA: return MOTA[m['id']]
    if m.get('xmldoc'): return m['xmldoc']
    cls, n = m['cls'], m['name']
    t = TEN.get(cls, '')
    if m['kind'] == 'ctor' and m['layer'] == 'Form':
        return 'Hàm khởi tạo: chạy khi gọi new ' + cls + '(). Gọi InitializeComponent() để tạo các control đã kéo thả trong Designer, và định dạng bảng (nếu có).'
    if n == 'InitializeComponent':
        return 'Do Visual Studio tự sinh: tạo từng control, đặt vị trí/kích thước/chữ và gắn sự kiện (+=) với hàm xử lý.'
    mm = re.match(r'mnu(\w+)_Click$', n)
    if cls == 'FormMain' and mm:
        for c in m['calls']:
            if c['kind'] == 'new' and c['cls'] in form_titles:
                return f'Mở màn hình "{form_titles[c["cls"]]}" ({c["cls"]}) vào vùng giữa của màn hình chính.'
    if n == cls + '_Load': return f'Khi màn hình vừa mở: chuẩn bị ô nhập và tải danh sách {t} lên bảng.'
    if n == 'TaiDuLieu': return f'Gọi Service lấy danh sách {t} (theo ô tìm kiếm / bộ lọc) rồi hiển thị lên bảng.'
    if n == 'LamMoiForm': return f'Xóa trắng các ô nhập, đặt giá trị mặc định, bỏ chọn dòng (đưa form về trạng thái thêm mới).'
    if n == 'DocForm': return f'Đọc các ô nhập trên form, gom thành một đối tượng để gửi cho Service.'
    if n.endswith('_CellClick'): return f'Bấm một dòng trong bảng: nhớ mã dòng đó và chép dữ liệu lên các ô nhập để sửa/xóa.'
    if n == 'btnThem_Click': return f'Bấm "Thêm": đọc form, gọi Service thêm {t} mới (Service kiểm tra dữ liệu, sai thì báo lỗi), thành công thì báo, xóa trắng form và tải lại bảng.'
    if n == 'btnSua_Click': return f'Bấm "Sửa": phải chọn dòng trước; đọc form, gọi Service cập nhật {t}, thành công thì báo và tải lại bảng.'
    if n == 'btnXoa_Click': return f'Bấm "Xóa": phải chọn dòng trước; hỏi xác nhận, gọi Service xóa {t} (Service chặn nếu đang được dùng), rồi tải lại bảng.'
    if n == 'btnLamMoi_Click': return 'Bấm "Làm mới": xóa trắng form và tải lại bảng.'
    if n == 'btnTim_Click': return 'Bấm "Tìm": tải lại bảng theo từ khóa trong ô tìm kiếm.'
    if n == 'txtTimKiem_KeyDown': return 'Nhấn Enter trong ô tìm kiếm thì tìm luôn (không cần bấm nút Tìm).'
    if n == 'btnTruoc_Click': return 'Bấm "< Trước": lùi về trang trước rồi tải lại.'
    if n == 'btnSau_Click': return 'Bấm "Sau >": sang trang sau rồi tải lại.'
    return ''
