# TÀI LIỆU TOÀN DIỆN HƯỚNG DẪN DỰ ÁN BÀI TẬP LỚN: WEBSITE ĐẶT VÉ XEM PHIM TRỰC TUYẾN (ZANEPN CINEMA)
**Môn học:** Lập trình Web (1221IN412402 - 3 Tín chỉ)  
**Trường:** Đại học Đồng Tháp - Khoa Công nghệ Thông tin  
**Giảng viên hướng dẫn:** Thầy Lương Thái Ngọc  
**Công nghệ:** ASP.NET Web Forms (.NET Framework 4.8 / C#), LINQ to SQL (.dbml) & ADO.NET, Microsoft SQL Server 2022  

---

# MỤC LỤC TỔNG QUAN
1. [BỐI CẢNH DỰ ÁN & ĐẶC TẢ CƠ SỞ DỮ LIỆU CHUẨN THẦY LƯƠNG THÁI NGỌC](#1-bối-cảnh-dự-án--đặc-tả-cơ-sở-dữ-liệu-chuẩn-thầy-lương-thái-ngọc)
2. [PHẦN 1: TỔNG QUAN QUY TRÌNG PHÁT TRIỂN DỰ ÁN](#phần-1-tổng-quan-quy-trình-phát-triển-dự-án)
3. [PHẦN 2: CHI TIẾT 11 GIAI ĐOẠN PHÁT TRIỂN (GĐ0 – GĐ10)](#phần-2-chi-tiết-11-giai-đoạn-phát-triển-gđ0--gđ10)
4. [PHẦN 3: ÁNH XẠ VỚI ĐỀ CƯƠNG MÔN HỌC (CHƯƠNG 1 - 6)](#phần-3-ánh-xạ-với-đề-cương-môn-học-chương-1---6)
5. [PHẦN 4: THỨ TỰ VÀ CÁC MỐC HOÀN THÀNH (MILESTONES)](#phần-4-thứ-tự-và-các-mốc-hoàn-thành-milestones)
6. [PHẦN 5: QUẢN LÝ LÀM VIỆC NHÓM 2 NGƯỜI & GIT/GITHUB CHỐNG XUNG ĐỘT](#phần-5-quản-lý-làm-việc-nhóm-2-người--gitgithub-chống-xung-đột)
7. [PHẦN 6: DANH MỤC SẢN PHẨM BÀN GIAO & ĐỀ CƯƠNG BÁO CÁO WORD](#phần-6-danh-mục-sản-phẩm-bàn-giao--đề-cương-báo-cáo-word)
8. [PHẦN 7: TIÊU CHÍ ĐÁNH GIÁ, RUBRIC CHẤM ĐIỂM (5.0) & CHECKLIST](#phần-7-tiêu-chí-đánh-giá-rubric-chấm-điểm-50--checklist)
9. [PHẦN 8: BẢNG QUẢN TRỊ 8+ RỦI RO KỸ THUẬT & CÁCH KHẮC PHỤC](#phần-8-bảng-quản-trị-8-rủi-ro-kỹ-thuật--cách-khắc-phục)
10. [PHẦN 9: PHỤ LỤC CODE MẪU HOÀN CHỈNH, TEST CASE & NHẬT KÝ](#phần-9-phụ-lục-code-mẫu-hoàn-chỉnh-test-case--nhật-ký)

---

# 1. BỐI CẢNH DỰ ÁN & ĐẶC TẢ CƠ SỞ DỮ LIỆU CHUẨN THẦY LƯƠNG THÁI NGỌC

## 1.1. Bối cảnh học phần
- **Học phần:** Lập trình Web (30 tiết lý thuyết + 30 tiết thực hành).
- **Cơ cấu đánh giá:** Chuyên cần 10% (1.0đ), Kiểm tra thực hành/Chuyên đề 40% (4.0đ), **Báo cáo Bài tập lớn cuối kỳ 50% (5.0đ)**.
- **Quy định công nghệ bắt buộc:** ASP.NET Web Forms (.aspx), C#, LINQ to SQL (.dbml) kết hợp ADO.NET Parameterized Query, Microsoft SQL Server 2022. Tuyệt đối không dùng ASP.NET Core, MVC hay Entity Framework để đúng chuẩn nội dung giảng dạy của Thầy.

## 1.2. Ánh xạ nghiệp vụ Rạp chiếu phim trên 3 Bảng lõi
Tên Database: `CINEMA`. **Bắt buộc giữ nguyên 100% tên bảng và tên cột theo chuẩn đề cương và bài giảng của Thầy Lương Thái Ngọc**:
1. **Bảng `Menus`** (Khóa chính: `ID_MN`):
   - Quản lý cây danh mục đa cấp và thanh điều hướng rạp phim. Cột `Parent` xác định cấp cha/con (Parent = 0 là danh mục gốc: Trang chủ, Phim chiếu rạp, Bắp nước, Khuyến mãi; Parent > 0 là danh mục phân loại: Vũ trụ Marvel, Vũ trụ DC, Phim Hành động, Hoạt hình...).
   - Cột `Pos` xác định vị trí hiển thị (1: Menu Header ngang, 2: Thể loại/Sidebar, 3: Footer).
   - Cột `Lable`: Nhãn hiển thị danh mục (giữ đúng tên cột `Lable` theo bài giảng của Thầy).
   - Cột `Hide`: Ẩn/hiện danh mục (0: hiện, 1: ẩn).
2. **Bảng `PageItems`** (Khóa chính: `ID_P`):
   - Lưu trữ toàn bộ Phim chiếu rạp, Combo bắp nước và Tin tức/Sự kiện. Liên kết với `Menus` qua `ID_MN`.
   - Cột `Title`: Tên Phim (ví dụ: *Iron Man, The Avengers, Deadpool & Wolverine*) hoặc Tên sản phẩm bắp nước (*Combo 1 Bắp + 1 Nước*).
   - Cột `Sumary`: Tóm tắt cốt truyện phim, mô tả ngắn gọn (giữ đúng tên cột `Sumary` theo bài giảng của Thầy).
   - Cột `Contents`: Nội dung chi tiết phim, thông tin đạo diễn, diễn viên, giới thiệu.
   - Cột `Image`: Đường dẫn file poster hoặc hình ảnh sản phẩm.
   - Cột `ItemType`: Phân loại đối tượng nghiệp vụ (`1`: Phim chiếu rạp, `2`: Sản phẩm bắp nước, `3`: Tin tức/Khuyến mãi).
   - Cột `Hide`: Ẩn/hiện phim khỏi trang web (`0`: Đang chiếu/hiển thị, `1`: Ngừng chiếu/ẩn).
3. **Bảng `Acounts`** (Khóa chính: `Username`):
   - Quản lý tài khoản đăng nhập toàn hệ thống (giữ đúng tên bảng `Acounts` theo đề cương).
   - `Permission`: 1 = Quản trị viên (Admin), 2 = Khách hàng thành viên (Member).
   - `Lock`: 0 = hoạt động, 1 = bị khóa tài khoản.
   - `Active`: 1 = đã kích hoạt tài khoản.
   - `Password`: Lưu mã băm **SHA-256** (chuỗi hex 64 ký tự) bảo mật tuyệt đối, không lưu mật khẩu thô.

## 1.3. Giải pháp Nghiệp vụ Rạp phim (Phòng, Suất chiếu, Ghế, Đặt vé)
Để bảo toàn 100% nghiệp vụ đặt vé hiện có của `ZanepnCinema` mà vẫn giữ 3 bảng lõi nguyên vẹn theo chuẩn Thầy, hệ thống bổ sung các bảng mở rộng độc lập:
1. `MovieProfiles`: Quan hệ 1-1 với `PageItems` qua `ID_P` để lưu thuộc tính phim kỹ thuật cao: `ThuongHieu`, `NhanPhim` (NEW, HOT, 3D, CLASSIC), `NamPhatHanh`, `LopPoster`, `ThoiLuong` (phút), `DaoDien`, `DoTuoi` (P, T13, T16, T18), `DuongDanTrailer`, `DangChieu`.
2. `ProductConcessions`: Quan hệ 1-1 với `PageItems` qua `ID_P` để lưu giá bắp nước: `Loai` (Bap, Nuoc, Combo), `Gia` gốc, `GiaKM` khuyến mãi, `DangBan`.
3. `PhongChieu`: Quản lý các phòng chiếu (`MaPhong`, `TenPhong`, `LoaiPhong`: 2D, 3D, IMAX, `HoatDong`).
4. `Ghe`: Sơ đồ 80 ghế/phòng (`MaGhe`, `MaPhong`, `Hang` A-H, `SoGhe` 1-10, `LoaiGhe`: Thuong, VIP, Doi).
5. `SuatChieu`: Quản lý suất chiếu (`MaSuat`, `ID_P` liên kết phim, `MaPhong`, `GioBatDau`, `GiaVe`, `DinhDang`).
6. `DonDatVe`: Đơn đặt vé của khách (`MaDon`, `Username` FK `Acounts`, `MaSuat`, `ThoiGianDat`, `TongTien`, `TrangThai`: *ChoThanhToan, DaThanhToan, DaHuy*).
7. `ChiTietDatVe`: Chi tiết ghế đã đặt trong từng đơn (`MaChiTiet`, `MaDon`, `MaSuat`, `MaGhe`, `GiaVe`). Ràng buộc UNIQUE `(MaSuat, MaGhe)` chống trùng ghế.
8. `ChiTietBapNuoc`: Chi tiết bắp nước trong đơn (`MaCTBN`, `MaDon`, `ID_P`, `SoLuong`, `DonGia`).

> [!TIP]
> **Khả năng tương thích ngược 100%:** Trong file CSDL [Database_CINEMA_ChuanThay.sql](file:///d:/NAM_3_HK1/3_LT_WEB-ASPX/File_CUOI/ZanepnCinema%20(1)%20-%20Copy/ZanepnCinema%20(1)%20-%20Copy/Database_CINEMA_ChuanThay.sql), hệ thống đã xây dựng sẵn 3 Views kèm Trigger: `dbo.TaiKhoan` (ánh xạ `Acounts`), `dbo.Phim` (ánh xạ `PageItems` + `MovieProfiles`), `dbo.SanPham` (ánh xạ `PageItems` + `ProductConcessions`). Điều này giúp toàn bộ code C# hiện tại của dự án chạy mượt mà ngay lập tức mà không cần sửa lại bất kỳ truy vấn nào!

---

# PHẦN 1: TỔNG QUAN QUY TRÌNG PHÁT TRIỂN DỰ ÁN

## 1.1. Mô hình phát triển: Iterative & Incremental (Lặp tăng tiến)
- **Đặc trưng:** Phát triển từng tính năng hoàn chỉnh từ CSDL $\rightarrow$ Backend C# $\rightarrow$ Giao diện ASPX.
- **Quy tắc vàng:** Luôn đảm bảo Solution ở trạng thái biên dịch thành công (Build Success 0 Error) sau mỗi mốc, tránh tình trạng gộp code ngày cuối gây lỗi hàng loạt.

## 1.2. Sơ đồ Mermaid 11 Giai đoạn (GĐ0 – GĐ10)

```mermaid
flowchart TD
    GD0["<b>GĐ0: Chuẩn bị môi trường</b><br/>VS 2022, SQL Server, Git"] --> GD1["<b>GĐ1: Phân tích nghiệp vụ</b><br/>Use Case Đặt vé, Phân quyền"]
    GD1 --> GD2["<b>GĐ2: Thiết kế CSDL & Layout</b><br/>Chạy Database_CINEMA, Site.Master"]
    GD2 --> GD3["<b>GĐ3: Kiến trúc truy cập CSDL</b><br/>LINQ to SQL (.dbml) & ADO.NET Helper"]
    GD3 --> GD4["<b>GĐ4: Giao diện Khách hàng</b><br/>Menu đa cấp Menus, Danh sách Phim PageItems"]
    GD3 --> GD5["<b>GĐ5: Phân hệ Quản trị Admin</b><br/>Login Acounts, Quản lý Phim, Suất, Bắp nước"]
    GD4 --> GD6["<b>GĐ6: Đặt vé & Chọn ghế</b><br/>Sơ đồ Ghế trực quan, Chọn Bắp nước, Tạo Đơn"]
    GD5 --> GD6
    GD6 --> GD7["<b>GĐ7: Thanh toán & Lịch sử</b><br/>Trang ThanhToan, LichSuDat, Đổi trạng thái"]
    GD7 --> GD8["<b>GĐ8: Bảo mật & Kiểm thử</b><br/>SHA-256 Acounts, 10+ Test Cases"]
    GD8 --> GD9["<b>GĐ9: Triển khai & Sao lưu</b><br/>Publish IIS, Backup CINEMA.bak"]
    GD9 --> GD10["<b>GĐ10: Hồ sơ Báo cáo & Bảo vệ</b><br/>Quyển báo cáo Word, Slide PPTX, Kịch bản Demo"]
```

---

# PHẦN 2: CHI TIẾT 11 GIAI ĐOẠN PHÁT TRIỂN (GĐ0 – GĐ10)

### GĐ0: Chuẩn bị môi trường & Thiết lập dự án
- **Mục tiêu:** Cấu hình đúng chuẩn môi trường theo bài giảng của Thầy Lương Thái Ngọc.
- **Công cụ:** Visual Studio 2022 Community (.NET Framework 4.8), SQL Server 2022, SSMS, Git.
- **Các bước:**
  1. Trong Visual Studio Installer: Tích chọn `ASP.NET and web development` và thành phần `LINQ to SQL tools`.
  2. Mở Solution `ZanepnCinema (1) - Copy.slnx`. Kiểm tra `Web.config` chuỗi kết nối tên `CINEMA`.
  3. Cấu trúc thư mục: `/Admin/`, `/App_Code/`, `/Content/` (CSS, ảnh poster), `/chapter-01/`.

### GĐ1: Phân tích yêu cầu & Sơ đồ Use Case
- **Khách hàng (Member):** Xem danh sách phim đang chiếu, xem chi tiết phim/trailer, chọn suất chiếu, chọn ghế ngồi theo phòng (Thường, VIP, Đôi), chọn combo bắp nước, xem hóa đơn thanh toán, tra cứu lịch sử đặt vé, hủy đơn chờ thanh toán.
- **Quản trị viên (Admin):** Đăng nhập bảo mật, quản lý danh mục `Menus`, thêm/sửa/ẩn phim `PageItems`, quản lý suất chiếu, quản lý sản phẩm bắp nước, duyệt đơn đặt vé và theo dõi doanh thu.

### GĐ2: Thiết lập CSDL & MasterPage
- **Các bước:**
  1. Mở SSMS, mở file `Database_CINEMA_ChuanThay.sql` và nhấn **F5** để khởi tạo database `CINEMA`.
  2. Thiết kế `Site.master` cho khách hàng: Topbar thông tin tài khoản, Header Menu động đọc từ bảng `Menus`, Banner quảng cáo, ContentPlaceHolder, Footer thương hiệu.
  3. Thiết kế trang quản trị trong thư mục `/Admin/`: Thanh điều hướng Sidebar, bảng GridView danh sách phim, bắp nước và đơn vé.

### GĐ3: Kết nối CSDL bằng LINQ to SQL & ADO.NET
- **Mục tiêu:** Ánh xạ 3 bảng lõi (`Acounts`, `Menus`, `PageItems`) cùng các bảng mở rộng thành lớp đối tượng C#.
- **Các bước:**
  1. Tạo file `Cinema.dbml`, kéo thả 3 bảng lõi và các bảng rạp phim vào designer.
  2. Xây dựng lớp `Db.cs` chứa các hàm ADO.NET Parameterized Query chống SQL Injection (`Db.Query`, `Db.Exec`, `Db.P`, `Db.HashMatKhau`).

### GĐ4: Giao diện Khách hàng & Menu đa cấp
- **Các bước:**
  1. Xây dựng Menu đa cấp tự động đọc từ bảng `Menus` với `Parent = 0` (cấp gốc) và `Parent > 0` (thể loại con: Marvel, DC...).
  2. Trang `Default.aspx`: Hiển thị poster các bộ phim đang chiếu từ bảng `PageItems` (`ItemType = 1`, `Hide = 0`), nhãn nổi bật (`NEW, HOT, 3D`), thời lượng và thể loại.
  3. Trang `PhimChiTiet.aspx`: Nhận `id` phim (`ID_P`), hiển thị banner lớn, thông tin chi tiết, trailer, danh sách suất chiếu theo ngày và sơ đồ chọn ghế.

### GĐ5: Phân hệ Quản trị Admin
- **Các bước:**
  1. Trang `DangNhap.aspx`: Kiểm tra `Acounts.Permission = 1`, `Lock = 0`, `Active = 1`, lưu `Session["user"]` và `Session["quyen"] = 1`.
  2. Trang `Admin/Phim.aspx`: Danh sách phim, form thêm phim mới lưu vào `PageItems` và `MovieProfiles`, nút bật/tắt ẩn hiện phim (`PageItems.Hide`).
  3. Trang `Admin/BapNuoc.aspx`: Quản lý danh mục bắp nước, điều chỉnh giá bán và giá khuyến mãi.
  4. Trang `Admin/Don.aspx`: Quản lý toàn bộ đơn đặt vé, lọc theo trạng thái, duyệt đơn đã thanh toán.

### GĐ6: Nghiệp vụ Đặt vé, Chọn ghế & Bắp nước
- **Các bước:**
  1. **Sơ đồ ghế động:** Đọc từ bảng `Ghe` theo `MaPhong` của suất chiếu. Render 8 hàng (A-H), phân loại màu sắc (Ghế Thường: trắng, Ghế VIP: vàng, Ghế Đôi: hồng).
  2. Ghế đã bán được xác định bằng `LEFT JOIN ChiTietDatVe` theo `MaSuat`, hiển thị trạng thái đã đặt (màu đỏ mờ, không thể bấm).
  3. Sử dụng Transaction trong `PhimChiTiet.aspx.cs` khi đặt vé: Lưu bản ghi vào `DonDatVe`, lưu danh sách ghế vào `ChiTietDatVe`. Bắt mã lỗi khóa UNIQUE `2627` nếu có xung đột đặt cùng lúc.
  4. Trang `BapNuoc.aspx` & Popup tại `ThanhToan.aspx`: Khách hàng chọn thêm bắp rang, nước ngọt, combo khuyến mãi lưu vào `ChiTietBapNuoc`.

### GĐ7: Quy trình Thanh toán & Lịch sử đặt vé
- **Các bước:**
  1. Trang `ThanhToan.aspx`: Hiển thị hóa đơn chi tiết (Tên phim, suất chiếu, phòng chiếu, danh sách ghế, bắp nước đi kèm, phụ phí dịch vụ, tổng tiền).
  2. Nút "Xác nhận thanh toán": Cập nhật trạng thái `DonDatVe.TrangThai = 'DaThanhToan'`, chuyển hướng sang `DatVeThanhCong.aspx`.
  3. Trang `LichSuDat.aspx`: Hiển thị lịch sử đặt vé của tài khoản (`Acounts.Username`), phân loại đơn "Đã thanh toán" / "Chờ thanh toán" / "Đã hủy", hỗ trợ nút Hủy đơn cho các đơn chưa thanh toán.

### GĐ8: Kiểm thử & Bảo mật cơ bản
- **Bảo mật mật khẩu:** Băm SHA-256 toàn bộ mật khẩu trong bảng `Acounts`.
- **Chống SQL Injection:** 100% câu truy vấn qua `SqlParameter` hoặc LINQ to SQL.
- **Chống XSS:** Áp dụng `HttpUtility.HtmlEncode()` trên toàn bộ chuỗi hiển thị.
- **Bảo vệ trang Admin:** Kế thừa lớp `AdminPage` tự động kiểm tra `Session["quyen"] == "1"`.

### GĐ9: Triển khai IIS & Sao lưu CSDL
- Cấu hình chạy ứng dụng trên máy chủ web cục bộ IIS (Internet Information Services) Windows.
- Xuất file sao lưu `CINEMA.bak` nộp kèm mã nguồn dự án.

### GĐ10: Hồ sơ Báo cáo & Bảo vệ đồ án
- Hoàn thiện quyển báo cáo Word theo chuẩn khoa CNTT ĐH Đồng Tháp, slide PowerPoint và chuẩn bị kịch bản phân vai demo 10-15 phút.

---

# PHẦN 3: ÁNH XẠ VỚI ĐỀ CƯƠNG MÔN HỌC (CHƯƠNG 1 - 6)

| Chương lý thuyết | Nội dung cốt lõi đề cương | Áp dụng trong Dự án Zanepn Cinema | Sản phẩm kiểm chứng cụ thể |
| :--- | :--- | :--- | :--- |
| **Chương 1:** Tổng quan Web & Web Server | Mô hình Client/Server, Cài đặt IIS, Cấu trúc dự án ASP.NET | Cấu hình `Web.config`, cổng truy cập IIS cục bộ, cấu trúc thư mục chuẩn | Project ASP.NET Web Forms biên dịch thành công 0 lỗi |
| **Chương 2:** HTML, CSS & Bố cục Layout | Thẻ HTML5, CSS3, bố cục MasterPage, Menu đa cấp | File `Site.master`, CSS rạp phim tông tối sang trọng (Dark Theme), hiệu ứng hover ghế | File `Site.master`, `Style.css`, giao diện responsive hiện đại |
| **Chương 3:** C# & Kết nối CSDL | ADO.NET, LINQ to SQL, kết nối CSDL, CRUD dữ liệu | Lớp `Db.cs`, ánh xạ 3 bảng lõi `Acounts, Menus, PageItems` và bảng mở rộng | File `Cinema.dbml`, các thao tác `Query`, `Exec`, `Transaction` |
| **Chương 4:** Các điều khiển Web Controls | TextBox, DropDownList, Repeater, GridView, FileUpload | Repeater hiển thị lưới phim, GridView quản trị danh sách phim/đơn vé | `Default.aspx`, `Admin/Phim.aspx`, `Admin/Don.aspx` |
| **Chương 5:** Đối tượng nâng cao & Session | Request, Response, Session, Application, Cookies | `Session["user"]` đăng nhập, `Session["quyen"]` phân quyền Admin, `Request.QueryString["id"]` | Đăng nhập, đăng xuất an toàn, truyền tham số phim/suất |
| **Chương 6:** Tối ưu hóa website | JavaScript, jQuery, Ajax UpdatePanel | Xử lý chọn ghế bằng JS trực quan trên client, tính tiền tự động trước khi postback | `PhimChiTiet.aspx`, bộ chọn ghế đổi màu tức thì bằng JS |

### Vấn đáp chuyên sâu: So sánh LINQ to SQL với ADO.NET
* **Câu hỏi của Giảng viên:** *"Tại sao trong bài giảng có cả ADO.NET và LINQ to SQL, nhóm em áp dụng như thế nào?"*
* **Trả lời chuẩn điểm tối đa:**  
  *"Dạ thưa Thầy, nhóm em vận dụng kết hợp cả hai công nghệ đúng theo tinh thần bài giảng:
  - **LINQ to SQL (.dbml):** Được dùng để ánh xạ mô hình CSDL quan hệ thành các thực thể đối tượng C#, đặc biệt hiệu quả trong việc mô hình hóa 3 bảng lõi `Acounts, Menus, PageItems`, giúp bắt lỗi kiểu dữ liệu ngay lúc gõ code (Compile-time checking) và quản lý dữ liệu an toàn.
  - **ADO.NET thuần có tham số (SqlParameter):** Được nhóm tối ưu trong các nghiệp vụ rạp phim phức tạp đòi hỏi Transaction cao (như thủ tục đặt vé đồng thời nhiều ghế tại `PhimChiTiet.aspx.cs`, kỹ thuật `FOR XML PATH` gộp danh sách ghế thành chuỗi, và các câu truy vấn có hiệu năng cao). Về bản chất, LINQ to SQL được xây dựng trên nền tảng ADO.NET, do đó việc kết hợp này vừa đảm bảo tính trực quan của ORM vừa đảm bảo hiệu năng và tính toàn vẹn dữ liệu."*

---

# PHẦN 4: THỨ TỰ VÀ CÁC MỐC HOÀN THÀNH (MILESTONES)

| Mốc (Milestone) | Tên mục tiêu | Sản phẩm cần Demo được | Checklist Tiêu chí hoàn thành (Done) |
| :---: | :--- | :--- | :--- |
| **Mốc 1** | CSDL & Khung nền tảng | Kết nối CSDL thành công | [x] Chạy script `Database_CINEMA_ChuanThay.sql` tạo đủ 3 bảng lõi + bảng mở rộng<br>[x] Tạo `Cinema.dbml` ánh xạ bảng thành công<br>[x] `Default.aspx` kết nối và hiển thị dữ liệu mẫu |
| **Mốc 2** | Giao diện Khách hàng | Duyệt phim & Suất chiếu | [x] Menu ngang đa cấp đọc từ `Menus`<br>[x] Danh sách phim đang chiếu từ `PageItems`<br>[x] Trang chi tiết phim hiển thị lịch chiếu theo ngày |
| **Mốc 3** | Quản trị Admin | Đăng nhập & Quản lý Phim | [x] Đăng nhập tài khoản `Acounts` phân quyền admin (`Permission = 1`)<br>[x] Quản lý thêm/sửa/ẩn phim `PageItems`<br>[x] Quản lý bắp nước và xem danh sách đơn |
| **Mốc 4** | Nghiệp vụ Đặt vé & Ghế | Đặt vé rạp phim hoàn chỉnh | [x] Sơ đồ ghế 80 ghế/phòng, phân màu Thường/VIP/Đôi<br>[x] Đánh dấu ghế đã bán, chống đặt trùng ghế bằng Transaction<br>[x] Thêm bắp nước và tính tổng hóa đơn chính xác |
| **Mốc 5** | Hoàn thiện & Bảo vệ | Triển khai IIS & Báo cáo | [x] Lịch sử đặt vé và hủy vé chưa thanh toán<br>[x] Publish chạy hoàn hảo trên IIS cục bộ<br>[x] Hoàn thiện Quyển báo cáo Word và Slide thuyết trình |

---

# PHẦN 5: QUẢN LÝ LÀM VIỆC NHÓM 2 NGƯỜI & GIT/GITHUB

## 5.1. Phân chia công việc theo Module độc lập
* **Thành viên A (Phụ trách Phân hệ Khách hàng & Nghiệp vụ Đặt vé):**
  - Thiết kế `Site.master`, CSS hiệu ứng giao diện rạp phim.
  - Lập trình trang chủ `Default.aspx`, chi tiết phim `PhimChiTiet.aspx`.
  - Xây dựng module Sơ đồ ghế chọn trực quan, chọn combo bắp nước `BapNuoc.aspx`.
  - Xây dựng trang thanh toán `ThanhToan.aspx`, `DatVeThanhCong.aspx`, `LichSuDat.aspx`.
* **Thành viên B (Phụ trách Phân hệ Quản trị Admin & CSDL):**
  - Viết và bảo trì script SQL Server chuẩn Thầy, quản lý file `Cinema.dbml`.
  - Xây dựng lớp truy cập CSDL `Db.cs` băm SHA-256 và bảo mật Session.
  - Xây dựng trang đăng nhập `DangNhap.aspx`, đăng ký `DangKy.aspx`.
  - Xây dựng toàn bộ phân hệ Admin: `Admin/Phim.aspx`, `Admin/BapNuoc.aspx`, `Admin/Don.aspx`.

## 5.2. Quy tắc sống còn chống xung đột (Conflict) trên Git
1. **File cấu hình và Project:** Chỉ Thành viên B được sửa file `Web.config` và file solution khi cần cấu hình kết nối.
2. **Quy tắc với file `.dbml`:** Chỉ Thành viên B được mở file `Cinema.dbml` cập nhật schema. Sau đó commit lên Git, Thành viên A chỉ việc `git pull` về sử dụng.
3. **Không commit file database nhị phân (`.mdf`, `.ldf`):** Chia sẻ CSDL hoàn toàn bằng file script văn bản `Database_CINEMA_ChuanThay.sql`.

---

# PHẦN 6: DANH MỤC SẢN PHẨM BÀN GIAO & ĐỀ CƯƠNG BÁO CÁO WORD

## 6.1. Danh mục sản phẩm nộp cuối kỳ
1. Thư mục Source Code hoàn chỉnh của dự án `ZanepnCinema`.
2. File script CSDL `Database_CINEMA_ChuanThay.sql` và file sao lưu `CINEMA.bak`.
3. File Báo cáo bài tập lớn định dạng Microsoft Word (`.docx`) và PDF chuẩn ĐH Đồng Tháp.
4. File Slide báo cáo PowerPoint (`.pptx`).

## 6.2. Đề cương chi tiết Báo cáo BTL (Chuẩn Khoa CNTT - ĐH Đồng Tháp)

```
TRANG BÌA (Theo mẫu chuẩn ĐH Đồng Tháp)
LỜI CẢM ƠN
MỤC LỤC & DANH MỤC HÌNH ẢNH / BẢNG BIỂU

CHƯƠNG 1: GIỚI THIỆU TỔNG QUAN ĐỀ TÀI
  1.1. Lý do chọn đề tài (Website đặt vé xem phim trực tuyến Zanepn Cinema)
  1.2. Mục tiêu và phạm vi của đề tài
  1.3. Khảo sát các hệ thống rạp phim thực tế (CGV Cinemas, Lotte Cinema, Galaxy Cinema, BHD Star)
  1.4. Phân tích ưu nhược điểm và định vị giải pháp của nhóm

CHƯƠNG 2: CƠ SỞ LÝ THUYẾT VÀ CÔNG NGHỆ ÁP DỤNG
  2.1. Nền tảng ASP.NET Web Forms (.NET Framework 4.8 / C#)
  2.2. Kỹ thuật ORM LINQ to SQL (.dbml) và ADO.NET Parameterized Query
  2.3. Hệ quản trị CSDL Microsoft SQL Server 2022
  2.4. Công nghệ hỗ trợ: HTML5, CSS3, JavaScript, Thuật toán băm SHA-256

CHƯƠNG 3: PHÂN TÍCH VÀ THIẾT KẾ HỆ THỐNG
  3.1. Phân tích yêu cầu chức năng (Phân hệ Khách hàng & Phân hệ Quản trị)
  3.2. Sơ đồ Use Case tổng quát và chi tiết
  3.3. Thiết kế Cơ sở dữ liệu:
       3.3.1. Đặc tả 3 bảng lõi chuẩn đề cương (Acounts, Menus, PageItems)
       3.3.2. Đặc tả các bảng mở rộng rạp phim (PhongChieu, SuatChieu, Ghe, DonDatVe, ChiTietDatVe, ChiTietBapNuoc)
       3.3.3. Sơ đồ quan hệ thực thể (Database Diagram)
  3.4. Thiết kế giao diện (Site Map, Wireframe, Bố cục MasterPage)

CHƯƠNG 4: KẾT QUẢ XÂY DỰNG WEBSITE VÀ THỬ NGHIỆM
  4.1. Giao diện và chức năng phân hệ Khách hàng:
       4.1.1. Trang chủ và Menu điều hướng đa cấp từ bảng Menus
       4.1.2. Xem chi tiết phim, trailer và lịch chiếu theo ngày
       4.1.3. Sơ đồ chọn ghế trực quan (Thường, VIP, Đôi) và chọn bắp nước
       4.1.4. Thanh toán hóa đơn và xem lịch sử vé đã đặt
  4.2. Giao diện và chức năng phân hệ Quản trị (Admin):
       4.2.1. Đăng nhập và phân quyền bảo mật qua bảng Acounts
       4.2.2. Quản lý danh mục phim PageItems (Thêm, Ẩn/Hiện, Sửa)
       4.2.3. Quản lý danh mục bắp nước và đơn đặt vé
  4.3. Kết quả kiểm thử hệ thống (Bảng Test Cases)

CHƯƠNG 5: KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN
  5.1. Những kết quả đã đạt được
  5.2. Những hạn chế tồn tại
  5.3. Hướng phát triển trong tương lai (Tích hợp thanh toán trực tuyến VNPay, mã QR vào rạp)

TÀI LIỆU THAM KHẢO
PHỤ LỤC: BẢNG PHÂN CÔNG CÔNG VIỆC VÀ TỶ LỆ ĐÓNG GÓP
```

---

# PHẦN 7: TIÊU CHÍ ĐÁNH GIÁ, RUBRIC CHẤM ĐIỂM (5.0) & CHECKLIST

### Rubric chấm điểm Bài tập lớn (Thang điểm 5.0)

| Tiêu chí đánh giá | Trọng số | Mức Khá (3.5 – 4.0 điểm) | Mức Giỏi / Xuất sắc (4.5 – 5.0 điểm) |
| :--- | :---: | :--- | :--- |
| **1. CSDL & Ánh xạ Bảng lõi** | **1.0 đ** | Có CSDL, kết nối được C# và hiển thị phim lên web. | Chuẩn 100% 3 bảng lõi `Acounts, Menus, PageItems` theo bài giảng của Thầy, bổ sung đầy đủ các bảng mở rộng rạp phim, có khóa ngoại, index và view tương thích. |
| **2. Phân hệ Khách hàng** | **1.0 đ** | Xem được phim, chọn được suất chiếu cơ bản. | Menu đa cấp động, lọc phim theo vũ trụ/thể loại, sơ đồ ghế phân loại màu (Thường/VIP/Đôi), chống trùng ghế bằng Transaction, chọn bắp nước, xem lịch sử đặt vé. |
| **3. Phân hệ Quản trị Admin** | **1.0 đ** | Đăng nhập Admin thành công, có trang xem danh sách phim. | Phân quyền chặt chẽ bằng Session, CRUD danh mục phim `PageItems`, quản lý bắp nước, duyệt đơn vé và quản lý trạng thái đơn hàng. |
| **4. Giao diện & Trải nghiệm (UI/UX)** | **1.0 đ** | Giao diện ngay ngắn, không vỡ khung hình. | Giao diện Dark Theme chuẩn rạp phim chuyên nghiệp, poster sắc nét, hiệu ứng chọn ghế mượt mà, thông báo thân thiện. |
| **5. Báo cáo Word & Vấn đáp Demo** | **1.0 đ** | Báo cáo đúng cấu trúc, trả lời được câu hỏi code cơ bản. | Báo cáo chi tiết chỉn chu, trả lời xuất sắc bản chất về LINQ to SQL, ADO.NET, Transaction đặt ghế, Session phân quyền. |

---

# PHẦN 8: BẢNG QUẢN TRỊ 8+ RỦI RO KỸ THUẬT & CÁCH KHẮC PHỤC

| STT | Tên lỗi / Rủi ro | Nguyên nhân thường gặp | Cách phòng ngừa & Khắc phục từng bước |
| :---: | :--- | :--- | :--- |
| **1** | Trùng ghế khi 2 người cùng đặt 1 lúc | Hai khách hàng cùng mở trang chọn ghế và bấm đặt cùng 1 ghế tại 1 suất chiếu. | **Khắc phục:** Sử dụng ràng buộc `UNIQUE (MaSuat, MaGhe)` trong CSDL và dùng `SqlTransaction` trong C#. Khi xảy ra lỗi mã `2627` hoặc `2601`, bắt ngoại lệ và thông báo: *"Ghế vừa được người khác đặt, vui lòng chọn lại."* |
| **2** | Lỗi tên Instance SQL Server giữa các máy | Máy bạn A dùng `.`, máy bạn B dùng `.\SQLEXPRESS`. | **Khắc phục:** Mở `Web.config`, cấu hình `Data Source=.` cho máy dùng SQL Server mặc định hoặc `Data Source=.\SQLEXPRESS` cho bản Express. |
| **3** | Mất dữ liệu khi nhấn Button (PostBack) | Code nạp dữ liệu trong `Page_Load` chạy lại làm đè dữ liệu người dùng. | **Khắc phục:** Luôn bọc hàm nạp dữ liệu ban đầu trong: `if (!IsPostBack) { LoadData(); }`. |
| **4** | Lộ mật khẩu người dùng dạng văn bản thô | Lưu trực tiếp mật khẩu người dùng vào CSDL không mã hóa. | **Khắc phục:** Sử dụng hàm `Db.HashMatKhau()` băm SHA-256 trước khi Insert hoặc so sánh lúc đăng nhập. |
| **5** | Khách gõ thẳng URL trang Admin | Khách truy cập trực tiếp `Admin/Phim.aspx` trên thanh địa chỉ trình duyệt. | **Khắc phục:** Tạo lớp `AdminPage` kế thừa `Page`, trong sự kiện `OnInit` kiểm tra nếu `Session["quyen"] != "1"` thì lập tức `Response.Redirect("~/DangNhap.aspx")`. |
| **6** | Lỗi ngày giờ suất chiếu trong quá khứ | Dữ liệu mẫu ngày chiếu bị cũ so với ngày hiện tại. | **Khắc phục:** Chạy lệnh cập nhật ngày trong SSMS: `UPDATE SuatChieu SET GioBatDau = DATEADD(DAY, 7, GioBatDau);`. |
| **7** | Lỗi chuỗi kết nối bị mã hóa SSL | SQL Server 2022 mặc định bắt buộc Encrypt. | **Khắc phục:** Thêm `TrustServerCertificate=True;` vào chuỗi kết nối trong `Web.config`. |
| **8** | File `.dbml` không đồng bộ khi sửa bảng SQL | Đã sửa cột trong SSMS nhưng C# không nhận. | **Khắc phục:** Mở file `.dbml`, chọn bảng bị đổi, bấm phím `Delete`, sau đó kéo lại bảng từ Server Explorer vào rồi bấm `Ctrl + S`. |

---

# PHẦN 9: PHỤ LỤC CODE MẪU HOÀN CHỈNH, TEST CASE & NHẬT KÝ

## 9.1. Sơ đồ cây cấu trúc thư mục Project chuẩn

```
ZanepnCinema/
│
├── App_Code/
│   ├── Db.cs                     (Lớp tiện ích ADO.NET, băm SHA-256, xử lý đơn vé)
│   ├── DbContextHelper.cs        (Khởi tạo kết nối LINQ to SQL tập trung)
│   └── AdminPage.cs              (Lớp cơ sở bảo vệ phân quyền Admin)
│
├── Content/
│   ├── images/                   (Poster phim: iron-man.png, avengers.png...)
│   └── Style.css                 (CSS Dark Theme giao diện rạp phim)
│
├── Admin/
│   ├── Phim.aspx                 (Quản lý danh sách phim PageItems)
│   ├── Phim.aspx.cs
│   ├── BapNuoc.aspx              (Quản lý sản phẩm bắp nước)
│   ├── BapNuoc.aspx.cs
│   ├── Don.aspx                  (Quản lý và duyệt đơn đặt vé)
│   └── Don.aspx.cs
│
├── Site.master                   (MasterPage giao diện Khách hàng)
├── Site.master.cs
├── Default.aspx                  (Trang chủ hiển thị danh sách phim đang chiếu)
├── PhimChiTiet.aspx              (Xem chi tiết phim, lịch chiếu & chọn ghế)
├── PhimChiTiet.aspx.cs
├── BapNuoc.aspx                  (Xem menu bắp nước lẻ & combo)
├── ThanhToan.aspx                (Chi tiết đơn hàng, chọn combo & thanh toán)
├── DatVeThanhCong.aspx           (Thông báo đặt vé thành công)
├── LichSuDat.aspx                (Tra cứu lịch sử vé đã đặt của khách hàng)
├── DangNhap.aspx                 (Đăng nhập tài khoản hệ thống)
├── DangKy.aspx                   (Đăng ký tài khoản thành viên mới)
├── DangXuat.aspx                 (Xóa Session đăng xuất an toàn)
├── Database_CINEMA_ChuanThay.sql (Script SQL Server chuẩn 3 bảng lõi của Thầy)
└── Web.config                    (File cấu hình kết nối CSDL)
```

## 9.2. Code mẫu cốt lõi của hệ thống

### MẪU 1: LỚP TIỆN ÍCH TRUY XUẤT CSDL & BĂM SHA-256 (`App_Code/Db.cs`)
```csharp
using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;

public static class Db
{
    public static string ConnStr
    {
        get { return ConfigurationManager.ConnectionStrings["CINEMA"].ConnectionString; }
    }

    public static SqlParameter P(string name, object value)
    {
        return new SqlParameter(name, value ?? DBNull.Value);
    }

    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnStr))
        using (var cmd = new SqlCommand(sql, cn))
        {
            cmd.Parameters.AddRange(ps);
            var dt = new DataTable();
            new SqlDataAdapter(cmd).Fill(dt);
            return dt;
        }
    }

    public static int Exec(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnStr))
        using (var cmd = new SqlCommand(sql, cn))
        {
            cmd.Parameters.AddRange(ps);
            cn.Open();
            return cmd.ExecuteNonQuery();
        }
    }

    // Băm SHA-256 an toàn chuẩn bài giảng
    public static string HashMatKhau(string matKhauTho)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhauTho ?? ""));
            StringBuilder sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }

    // Quy tắc giá ghế: Thường = giá suất, VIP = +20%, Đôi = x2
    public static int GiaGhe(int giaSuat, string loaiGhe)
    {
        if (loaiGhe == "VIP") return giaSuat * 12 / 10;
        if (loaiGhe == "Doi") return giaSuat * 2;
        return giaSuat;
    }
}
```

---

### MẪU 2: TRANSACTION ĐẶT VÉ CHỐNG XUNG ĐỘT TRÙNG GHẾ (`PhimChiTiet.aspx.cs`)
```csharp
protected void btnDat_Click(object sender, EventArgs e)
{
    if (Session["user"] == null)
    {
        Response.Redirect("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true);
        return;
    }

    var ids = new List<int>();
    foreach (string x in hfGhe.Value.Split(','))
    {
        int v;
        if (int.TryParse(x, out v) && !ids.Contains(v)) ids.Add(v);
    }
    if (ids.Count == 0) { lblMsg.Text = "Vui lòng chọn ít nhất một ghế."; return; }

    int maPhong = (int)suat["MaPhong"], giaSuat = (int)suat["GiaVe"];
    string user = (string)Session["user"];
    int maDonMoi = 0;

    using (var cn = new SqlConnection(Db.ConnStr))
    {
        cn.Open();
        using (SqlTransaction tx = cn.BeginTransaction())
        {
            try
            {
                var gia = new List<int>();
                int tong = 0;
                foreach (int id in ids)
                {
                    var c = new SqlCommand("SELECT LoaiGhe FROM Ghe WHERE MaGhe=@g AND MaPhong=@p", cn, tx);
                    c.Parameters.AddWithValue("@g", id);
                    c.Parameters.AddWithValue("@p", maPhong);
                    string loai = (string)c.ExecuteScalar();
                    int gv = Db.GiaGhe(giaSuat, loai);
                    gia.Add(gv);
                    tong += gv;
                }

                var ins = new SqlCommand(
                    "INSERT INTO DonDatVe (Username, MaSuat, TongTien, TrangThai) " +
                    "OUTPUT INSERTED.MaDon VALUES (@u, @s, @t, 'ChoThanhToan')", cn, tx);
                ins.Parameters.AddWithValue("@u", user);
                ins.Parameters.AddWithValue("@s", maSuat);
                ins.Parameters.AddWithValue("@t", tong);
                int maDon = (int)ins.ExecuteScalar();

                for (int i = 0; i < ids.Count; i++)
                {
                    var d = new SqlCommand(
                        "INSERT INTO ChiTietDatVe (MaDon, MaSuat, MaGhe, GiaVe) VALUES (@d, @s, @g, @gv)", cn, tx);
                    d.Parameters.AddWithValue("@d", maDon);
                    d.Parameters.AddWithValue("@s", maSuat);
                    d.Parameters.AddWithValue("@g", ids[i]);
                    d.Parameters.AddWithValue("@gv", gia[i]);
                    d.ExecuteNonQuery();
                }
                tx.Commit();
                maDonMoi = maDon;
            }
            catch (SqlException ex)
            {
                tx.Rollback();
                // Bắt mã lỗi trùng khóa UNIQUE (2627 / 2601) khi ghế vừa bị người khác đặt mất
                lblMsg.Text = (ex.Number == 2627 || ex.Number == 2601)
                    ? "Có ghế vừa được người khác đặt. Vui lòng chọn lại."
                    : "Không thể đặt vé, vui lòng thử lại.";
            }
        }
    }

    if (maDonMoi > 0)
        Response.Redirect("~/ThanhToan.aspx?madon=" + maDonMoi, true);
    else
        BuildSeats();
}
```

---

## 9.3. BẢNG 10 TEST CASES CỐT LÕI KIỂM THỬ HỆ THỐNG

| Mã TC | Chức năng kiểm thử | Các bước thực hiện | Dữ liệu đầu vào | Kết quả kỳ vọng |
| :---: | :--- | :--- | :--- | :--- |
| **TC01** | Đăng nhập Admin thành công | Nhập đúng tài khoản admin | `admin` / pass `123` | Đăng nhập thành công, chuyển hướng vào `/Admin/Phim.aspx`. |
| **TC02** | Đăng ký thành viên mới | Điền đầy đủ form đăng ký | `khachmoi` / `123` | Tạo bản ghi mới trong `Acounts` (`Permission = 2`), tự động đăng nhập. |
| **TC03** | Hiển thị Menu đa cấp | Mở trang chủ `Default.aspx` | Load trang | Menu ngang hiển thị đủ danh mục đọc từ bảng `Menus`. |
| **TC04** | Xem danh sách phim đang chiếu | Mở trang chủ | Load trang | Hiển thị đầy đủ poster, nhãn NEW/HOT/3D từ bảng `PageItems`. |
| **TC05** | Chọn suất chiếu theo ngày | Bấm vào khung giờ chiếu | Suất 1 (09:00, 2D) | Hiển thị sơ đồ 80 ghế của Phòng 1 tương ứng. |
| **TC06** | Đặt ghế thường và ghế VIP | Chọn ghế A1 và ghế F5 (VIP) | Ghế A1, F5 | Tính đúng đơn giá (A1: 90.000đ, F5 VIP: 108.000đ), tổng = 198.000đ. |
| **TC07** | Chống đặt trùng ghế | 2 tab trình duyệt cùng đặt ghế A1 | Ghế A1 | Tab thứ 2 báo lỗi: *"Có ghế vừa được người khác đặt. Vui lòng chọn lại."* |
| **TC08** | Thêm bắp nước vào đơn vé | Chọn Combo 1 Bắp + 1 Nước | Combo 59.000đ | Hóa đơn cộng thêm 59.000đ, lưu vào `ChiTietBapNuoc`. |
| **TC09** | Xác nhận thanh toán vé | Bấm nút "Thanh toán ngay" | Đơn đặt vé | `DonDatVe.TrangThai` chuyển thành `'DaThanhToan'`, chuyển trang thành công. |
| **TC10** | Tra cứu lịch sử & Hủy vé | Vào trang `LichSuDat.aspx` bấm Hủy | Đơn đang chờ | Đơn chuyển trạng thái `'DaHuy'`, ghế được giải phóng cho người khác đặt. |

---

## 9.4. MẪU NHẬT KÝ PHÂN CÔNG CÔNG VIỆC NHÓM 2 NGƯỜI

| Tuần / Mốc | Thành viên | Nhiệm vụ thực hiện | Thời gian | Trạng thái | Đánh giá |
| :---: | :---: | :--- | :---: | :---: | :---: |
| **Mốc 1** | Thành viên B | Chuẩn hóa CSDL `Database_CINEMA_ChuanThay.sql`, tạo `Cinema.dbml` | 2 ngày | Hoàn thành | 100% |
| **Mốc 1** | Thành viên A | Thiết kế `Site.master`, CSS Dark Theme rạp phim, thanh điều hướng | 2 ngày | Hoàn thành | 100% |
| **Mốc 2** | Thành viên A | Lập trình Menu đa cấp `Menus`, danh sách phim `PageItems`, chi tiết phim | 3 ngày | Hoàn thành | 100% |
| **Mốc 3** | Thành viên B | Làm trang đăng nhập/đăng ký `Acounts`, quản lý phim và bắp nước Admin | 3 ngày | Hoàn thành | 100% |
| **Mốc 4** | Thành viên A | Lập trình sơ đồ ghế trực quan, Transaction chống trùng ghế, thanh toán | 4 ngày | Hoàn thành | 100% |
| **Mốc 4** | Thành viên B | Làm chức năng duyệt đơn vé Admin và lịch sử đặt vé phía khách hàng | 2 ngày | Hoàn thành | 100% |
| **Mốc 5** | Cả 2 thành viên | Cấu hình chạy IIS, viết tài liệu Báo cáo Word và chuẩn bị Slide PPTX | 4 ngày | Hoàn thành | 100% |

---
**TÀI LIỆU KẾT THÚC – CHÚC NHÓM CÁC BẠN THỰC HIỆN DỰ ÁN THÀNH CÔNG VÀ ĐẠT ĐIỂM TỐI ĐA (5.0/5.0)!**
