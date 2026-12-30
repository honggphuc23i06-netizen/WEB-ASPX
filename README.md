# Web_ban_ve_xem_phim — Zanepn Cinema

Đồ án môn học: **Lập trình Web ASPX**  
Trường: **Đại học Đồng Tháp — Khoa Công nghệ và Kỹ thuật**  
Lớp học phần: **IN4309N10**  
Giảng viên hướng dẫn: **TS. Lương Thái Ngọc**  
Sinh viên thực hiện: **Nguyễn Hồng Phúc (0024417463)** · **Phan Minh Nhựt (0024418084)**

---

## 🎬 Giới thiệu đề tài
**Zanepn Cinema** là website đặt vé xem phim trực tuyến xây dựng trên nền tảng **ASP.NET Web Forms (.NET Framework 4.8 / C#)** và **Microsoft SQL Server**.

Hệ thống kết hợp chuẩn **3 bảng lõi** theo đề cương môn học (`Acounts`, `Menus`, `PageItems`) cùng **12 bảng nghiệp vụ mở rộng** (`MovieProfiles`, `ProductConcessions`, `PhongChieu`, `SuatChieu`, `Ghe`, `DonDatVe`, `ChiTietDatVe`, `ChiTietBapNuoc`, `MaGiamGia`, `DanhGiaPhim`, `NhatKyAdmin`, `PhanQuyenMenu`) và **3 View tương thích** (`TaiKhoan`, `Phim`, `SanPham`) kèm Trigger `INSTEAD OF`.

---

## 📁 Cấu trúc thư mục
```text
WEB-ASPX/
├── Database/
│   ├── Database_CINEMA_ChuanThay.sql   # Khởi tạo CSDL CINEMA (bảng lõi, nghiệp vụ, View, dữ liệu mẫu)
│   ├── NangCap_BaoCaoLon.sql           # Bổ sung MaGiamGia, DanhGiaPhim, NhatKyAdmin, Check-in QR
│   ├── NangCap_PhanQuyenMenu.sql       # Bổ sung bảng PhanQuyenMenu & 8 Menu Quản trị (Pos = 4)
│   ├── Them_Phim_Avatar_F1.sql         # Dữ liệu bổ sung phim Avatar & F1
│   └── LINQ_Model/                     # Sơ đồ thiết kế LINQ to SQL (CINEMA.dbml)
├── Docs/
│   ├── 0024418084_Phan_MInh_Nhựt - 0024417463_Nguyễn_Hồng_Phúc.pdf
│   ├── 0024418084_Phan_Minh_Nhut - 0024417463_Nguyen_Hong_Phuc_BaoCao_LINQ.docx
│   ├── 0024417463_NguyenHongPhuc - 0024418084_PhanMinhNhut.docx
│   ├── KichBan_BaoCao_Va_CauTrucHeThong.docx
│   └── SoTay_ChiCode_BaoCao.md
├── WebApp/                             # Mã nguồn ASP.NET Web Forms (11 trang Khách + 8 trang /Admin/, 100% LINQ to SQL)
├── ZanepnCinema.slnx                   # File solution mở trực tiếp bằng Visual Studio 2022
└── README.md
```

---

## ✨ Các tính năng nổi bật
### 1. Phân hệ Khách hàng
- **Trang chủ & Thẻ phim 3D Hologram:** Hero video trailer nền, thẻ phim nghiêng 3D theo con trỏ chuột, tìm kiếm/lọc/sắp xếp phim linh hoạt, menu đa cấp dựng động từ bảng `Menus`.
- **Phòng chiếu 3D xoay đa góc & Mô phỏng góc nhìn POV 3D:** Chuyển đổi 2D/3D bậc thang 80 ghế (A–H, 3 hạng giá Thường / VIP +20% / Đôi ×2), kéo chuột xoay phòng chiếu, mô phỏng tầm nhìn từ ghế tới màn hình kèm điểm đánh giá vị trí.
- **Gợi ý ghế đẹp nhất & Chống ghế lẻ:** Tự động chọn cụm 1–4 ghế liền kề gần vùng trung tâm đẹp nhất (hàng E–F) và cảnh báo khi để trống 1 ghế lẻ.
- **Chống trùng ghế & Giữ chỗ 15 phút:** Giao dịch **LINQ to SQL Transaction** (`db.Transaction` + `db.SubmitChanges()`) kết hợp ràng buộc `UNIQUE (MaSuat, MaGhe)`, đồng hồ đếm ngược 15 phút, tự động hủy đơn quá hạn (`Db.GiaiPhongDonQuaHan()`), trả ghế và hoàn lượt voucher.
- **Bắp nước, Voucher & Thanh toán QR:** Áp dụng mã giảm giá (`ZANEPN10`, `SINHVIEN20`, `GIAM30K`) trong giao dịch LINQ to SQL, bẫy lỗi chi tiết, xuất **Vé điện tử 3D lật 2 mặt (E-Ticket QR)** kèm nút **In vé / Lưu PDF**.
- **Tích điểm nâng hạng & Đánh giá phim:** Tự cộng điểm (`10.000đ = 1 điểm`) và nâng hạng `Member → Silver → Gold → VIP Member`, thẻ thành viên điện tử, đánh giá 1–5 sao & lịch sử vé phân tab.

### 2. Phân hệ Quản trị (8 phân hệ `/Admin/`)
- **Phân quyền tài khoản đến từng Menu (`PhanQuyenMenu`):** Tick chọn chi tiết từng menu Quản trị (`Pos = 4`) và menu Khách hàng (`Pos = 1`) cho từng tài khoản tại `Admin/TaiKhoan.aspx`; tự động ẩn menu không có quyền và chặn truy cập trực tiếp URL tại `AdminPage.OnInit`.
- **Dashboard Thống kê & Nhật ký Admin (`Admin/ThongKe.aspx`):** 6 chỉ số KPI, biểu đồ Top phim & Doanh thu theo ngày, tỷ lệ lấp đầy tính theo sức chứa thực (`Ghe`), xuất Excel (`.CSV` UTF-8 BOM chống Formula Injection) và `NhatKyAdmin`.
- **Cổng Soát Vé QR (`Admin/SoatVe.aspx`):** Quét/nhập mã `ZNP-xx`, chống dùng 1 vé 2 lần và chặn check-in suất đã kết thúc.
- **Module cập nhật dữ liệu (CRUD) đầy đủ:** Quản lý Phim, Suất chiếu (chống trùng lịch + 15 phút dọn phòng, chặn sửa/xóa suất đã có vé), Bắp nước, Menu đa cấp, Đơn đặt vé và Tài khoản.

---

## 🔒 Bảo mật đã triển khai
- Mã hóa mật khẩu **SHA-256**, khóa tạm đăng nhập sau 5 lần sai, chống Open Redirect (`returnUrl`).
- 100% truy vấn dữ liệu dùng **LINQ to SQL** (`CINEMADataContext` qua `DbContextHelper.GetContext()`, mở rộng đầy đủ 15 bảng tại `CINEMA.Extensions.cs`), tự động tham số hóa chống **SQL Injection**, mã hóa đầu ra chống **XSS**.
- Xác thực lại quyền/khóa tài khoản trực tiếp từ CSDL tại `AdminPage.OnInit` + `ViewStateUserKey` chống **CSRF**.
- Kiểm tra **magic bytes** tệp ảnh tải lên (JPEG/PNG/WEBP ≤ 2MB), chặn xem vé QR chưa thanh toán, chống **CSV Formula Injection**, bật `httpOnlyCookies`, `X-Content-Type-Options: nosniff`, `X-Frame-Options: SAMEORIGIN`.

---

## 🚀 Hướng dẫn cài đặt & Chạy
1. **Cơ sở dữ liệu:** Mở **SSMS**, chạy lần lượt 3 file trong `Database/`:
   - `Database_CINEMA_ChuanThay.sql`
   - `NangCap_BaoCaoLon.sql`
   - `NangCap_PhanQuyenMenu.sql`
2. **Cấu hình:** Kiểm tra chuỗi kết nối `CINEMA` trong `WebApp/Web.config` *(nếu dùng SQL Express, đổi `Data Source=.\SQLEXPRESS`)*.
3. **Chạy website:** Mở **`ZanepnCinema.slnx`** bằng **Visual Studio 2022**, đặt **`Default.aspx`** làm Start Page và bấm **F5 / Ctrl + F5**.
   - **Tài khoản mẫu:** `admin / 123` (Quản trị viên) · `khach01 / 123` (Khách hàng).
   - **Mã giảm giá thử nghiệm:** `ZANEPN10`, `SINHVIEN20`, `GIAM30K` · **Mã vé mẫu soát QR:** `ZNP-1`.
