# Web_ban_ve_xem_phim - Zanepn Cinema

Đồ án môn học: **Lập trình Web với ASP.NET (ASPX)**  
Trường: **Đại học Đồng Tháp**  
Giảng viên hướng dẫn: **Thầy Lương Thái Ngọc**  

---

## 🎬 Giới thiệu đề tài
**Zanepn Cinema** là website đặt vé xem phim trực tuyến hiện đại, xây dựng trên nền tảng **ASP.NET Web Forms (.NET Framework 4.8 / C#)** và hệ quản trị cơ sở dữ liệu **Microsoft SQL Server 2022**.

Hệ thống kết hợp chuẩn 3 bảng lõi theo đề cương bài giảng của Thầy:
- `Acounts`: Quản lý tài khoản, phân quyền quản trị (Permission = 1) và thành viên (Permission = 2), mật khẩu mã hóa **SHA-256**.
- `Menus`: Quản lý hệ thống menu điều hướng đa cấp linh hoạt.
- `PageItems`: Quản lý danh mục phim, bắp nước, sự kiện khuyến mãi.

Cùng các bảng mở rộng chuyên biệt cho nghiệp vụ rạp chiếu phim: `MovieProfiles`, `ProductConcessions`, `PhongChieu`, `SuatChieu`, `Ghe`, `DonDatVe`, `ChiTietDatVe`, `ChiTietBapNuoc`, `MaGiamGia`, `DanhGiaPhim`, `NhatKyAdmin` cùng 3 View tương thích (`TaiKhoan`, `Phim`, `SanPham`).

---

## ✨ Các tính năng nổi bật

### 1. Phân hệ Khách hàng (User)
- **Trang chủ & Thẻ phim 3D Hologram:** Hero video trailer nền, thẻ phim nghiêng 3D theo con trỏ chuột, tìm kiếm/lọc/sắp xếp phim linh hoạt, chuyển **Giao diện Sáng / Tối (Light / Dark Mode)**.
- **Phòng chiếu 3D xoay đa góc & Mô phỏng góc nhìn từ ghế (POV 3D):** Chuyển đổi 2D/3D bậc thang 80 ghế (A–H), kéo chuột xoay phòng chiếu, mô phỏng tầm nhìn 3D từ từng ghế tới màn hình kèm điểm đánh giá vị trí.
- **Gợi ý ghế đẹp nhất & Chống ghế lẻ:** Tự động chọn cụm 1–4 ghế liền kề gần điểm vàng IMAX (hàng E–F giữa rạp) và cảnh báo khi để trống 1 ghế lẻ.
- **Chống trùng ghế & Giữ chỗ 15 phút:** `SqlTransaction` + ràng buộc `UNIQUE (MaSuat, MaGhe)`, đồng hồ đếm ngược 15 phút đồng bộ SQL Server, tự hủy đơn quá hạn và giải phóng ghế.
- **Bắp nước, Voucher & Thanh toán QR:** Đặt kèm bắp nước/combo, áp dụng mã giảm giá (`ZANEPN10`, `SINHVIEN20`, `GIAM30K`) có khóa `UPDLOCK, HOLDLOCK`, xuất **Vé điện tử 3D lật 2 mặt** có QR động và nút **In vé / Lưu PDF**.
- **Tích điểm thành viên & Đánh giá phim:** Tự cộng điểm và nâng hạng (`Member` → `Silver` → `Gold` → `VIP Member`) khi thanh toán, đánh giá 1–5 sao & bình luận phim, lịch sử vé và hủy vé tự trả ghế.

### 2. Phân hệ Quản trị (8 phân hệ Admin)
- **Bảo mật truy cập `AdminPage`:** Tự động kiểm tra quyền Admin (`Session["quyen"] == "1"`) tại `OnInit`.
- **Dashboard Thống kê & Audit Log (`Admin/ThongKe.aspx`):** 6 chỉ số KPI, biểu đồ Top phim & Doanh thu theo ngày, tỷ lệ lấp đầy ghế, **Xuất báo cáo Excel (`.CSV` UTF-8 BOM)** và **Nhật ký Admin**.
- **Cổng Soát Vé QR (`Admin/SoatVe.aspx`):** Quét/nhập mã vé `ZNP-xx`, kiểm tra hợp lệ và xác nhận Check-in vào rạp (chống dùng 1 vé 2 lần).
- **CRUD đầy đủ (Thêm–Sửa–Ẩn–Xóa) & Upload ảnh an toàn:** Quản lý Phim, Suất chiếu (chống trùng lịch + 15 phút dọn phòng), Bắp nước, Menu đa cấp, Đơn đặt vé (lọc ngày/từ khóa) và Tài khoản (khóa/mở khóa, phân quyền).

---

## 🛠 Công nghệ & Kỹ thuật áp dụng
- **Backend:** C# (.NET Framework 4.8), ASP.NET Web Forms (`.aspx`, `.master`).
- **Database:** Microsoft SQL Server 2022.
- **ORM & Data Access:** LINQ to SQL (`CINEMA.dbml`) kết hợp ADO.NET Parameterized Query (`Db.Query`, `Db.Exec`).
- **Security:** Mã hóa mật khẩu một chiều SHA-256, chống SQL Injection, chống XSS (`HttpUtility.HtmlEncode`), bảo vệ Session phân quyền.
- **Frontend:** HTML5, CSS3 Dark Theme rạp chiếu phim, JavaScript tương tác chọn ghế mượt mà.

---

## 🚀 Hướng dẫn cài đặt & Khởi chạy

### 1. Cài đặt Cơ sở dữ liệu
1. Mở **SQL Server Management Studio (SSMS)**.
2. Mở và chạy (**Execute / F5**) file `Database/Database_CINEMA_ChuanThay.sql` để khởi tạo CSDL `CINEMA` và nạp dữ liệu mẫu.
3. Tiếp tục chạy thêm file `Database/NangCap_BaoCaoLon.sql` để tạo các bảng mở rộng (`MaGiamGia`, `DanhGiaPhim`, `NhatKyAdmin`) và cột Check-in soát vé QR.

### 2. Cấu hình kết nối
Mở file `WebApp/Web.config`, kiểm tra chuỗi kết nối:
```xml
<connectionStrings>
    <add name="CINEMA" connectionString="Data Source=.;Initial Catalog=CINEMA;Integrated Security=True;TrustServerCertificate=True;" providerName="System.Data.SqlClient" />
</connectionStrings>
```
*(Nếu dùng SQL Express, đổi `Data Source=.\SQLEXPRESS`)*.

### 3. Mở dự án và Chạy
1. Mở file solution **`ZanepnCinema.slnx`** bằng **Visual Studio 2022** (hoặc chọn **File → Open → Web Site...** và trỏ trực tiếp vào thư mục **`WebApp`**).
2. Chuột phải vào **`Default.aspx`** → chọn **Set As Start Page**.
3. Nhấn **Ctrl + F5** để chạy website trên trình duyệt.
