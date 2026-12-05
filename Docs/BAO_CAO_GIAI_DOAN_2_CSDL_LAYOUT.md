# BÁO CÁO GIAI ĐOẠN 2: THIẾT KẾ CSDL & MASTERPAGE LAYOUT
**Dự án:** Website Đặt vé xem phim trực tuyến - Zanepn Cinema  
**Môn học:** Lập trình Web (1221IN412402) - ĐH Đồng Tháp  
**Giảng viên hướng dẫn:** Thầy Lương Thái Ngọc  
**Thời gian thực hiện:** Giai đoạn 2 (Tuần 2)  

---

## 1. MỤC TIÊU CỦA GIAI ĐOẠN 2
- Khởi tạo và chuẩn hóa CSDL `CINEMA` tuân thủ 100% cấu trúc 3 bảng lõi (`Acounts`, `Menus`, `PageItems`) theo bài giảng của Thầy Lương Thái Ngọc.
- Thiết kế bố cục giao diện thống nhất qua MasterPage `Site.master` (Header, Brand Logo, Menu đa cấp động, Khu vực tài khoản, ContentPlaceHolder, Footer).
- Lập trình cơ chế nạp Menu đa cấp tự động đọc từ CSDL bảng `Menus` (`Parent = 0` là cấp gốc, `Parent > 0` là cấp con) thay thế menu tĩnh.
- Xây dựng hoàn chỉnh trang Quản trị Menu cho Admin (`Admin/Menus.aspx` & `.cs`) phục vụ CRUD cây danh mục.
- Kiểm tra tính tương thích ngược và tiền biên dịch ASP.NET không lỗi.

---

## 2. KẾT QUẢ TRIỂN KHAI CSDL CHUẨN THẦY LƯƠNG THÁI NGỌC

File script: `Database_CINEMA_ChuanThay.sql`

```mermaid
erDiagram
    Acounts ||--o{ DonDatVe : "1 user đặt n đơn"
    Menus ||--o{ Menus : "Parent - Menu cha con"
    Menus ||--o{ PageItems : "1 danh mục có n phim/bắp"
    PageItems ||--|| MovieProfiles : "1-1 Thuộc tính chi tiết phim"
    PageItems ||--|| ProductConcessions : "1-1 Giá & loại bắp nước"
    PageItems ||--o{ SuatChieu : "1 phim có n suất chiếu"
    PhongChieu ||--o{ SuatChieu : "1 phòng có n suất chiếu"
    PhongChieu ||--o{ Ghe : "1 phòng có 80 ghế"
    SuatChieu ||--o{ DonDatVe : "1 suất có n đơn đặt"
    DonDatVe ||--o{ ChiTietDatVe : "1 đơn có n ghế"
    SuatChieu ||--o{ ChiTietDatVe : "1 suất có n ghế đã bán"
    Ghe ||--o{ ChiTietDatVe : "Khóa UNIQUE(MaSuat, MaGhe)"
    DonDatVe ||--o{ ChiTietBapNuoc : "1 đơn có n món bắp nước"
    PageItems ||--o{ ChiTietBapNuoc : "Món bắp nước đặt"
```

### 2.1. Danh mục 3 bảng lõi chuẩn 100%:
1. `Acounts`: `Username (PK), Password, Fullname, Permission, Email, Lock, Active, Phone, CreaDate`.
2. `Menus`: `ID_MN (PK), Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide`.
3. `PageItems`: `ID_P (PK), ID_MN (FK), Title, Sumary, Contents, CreaDate, ModiDate, OrderKey, UserAdd, UserTest, Hide, Image, ItemType`.

### 2.2. Danh mục các bảng mở rộng rạp phim:
- `MovieProfiles`: Thông số phim rạp (Đạo diễn, thời lượng, nhãn phim, độ tuổi, trailer...).
- `ProductConcessions`: Giá gốc, giá khuyến mãi của bắp nước và combo.
- `PhongChieu` & `Ghe`: 4 phòng chiếu, 320 ghế ngồi (phân loại Thường, VIP, Đôi).
- `SuatChieu`: 20 suất chiếu theo từng khung giờ và phòng.
- `DonDatVe`, `ChiTietDatVe`, `ChiTietBapNuoc`: Lưu đơn đặt vé, ghế đã đặt và bắp nước.

### 2.3. Lớp View tương thích ngược:
- `dbo.TaiKhoan` $\rightarrow$ Ánh xạ `Acounts` (kèm Trigger `INSTEAD OF INSERT`).
- `dbo.Phim` $\rightarrow$ Ánh xạ `PageItems` JOIN `MovieProfiles`.
- `dbo.SanPham` $\rightarrow$ Ánh xạ `PageItems` JOIN `ProductConcessions`.

---

## 3. NÂNG CẤP GIAO DIỆN MASTERPAGE (`Site.master` & `.cs`)

### 3.1. Cơ chế dựng Menu đa cấp tự động đọc từ CSDL:
- Thay thế hoàn toàn mã HTML menu cứng trước đây bằng Server Control `<asp:Literal ID="litNavMenu" runat="server" />`.
- Hàm `RenderMenu()` truy vấn bảng `Menus` theo `OrderKey`:
  - `Parent = 0`: Tạo mục menu chính trên Header.
  - `Parent > 0`: Tự động lồng vào khối dropdown `<div class="sub-nav">` hiển thị khi rê chuột (hover).
  - Kiểm tra quyền `Session["quyen"] == "1"` để hiển thị nút "Quản trị" cho Admin.
  - Có cơ chế Fallback an toàn nếu CSDL chưa kết nối.

### 3.2. Hiệu ứng CSS Dropdown mượt mà (`Content/Style.css`):
- Bổ sung quy tắc CSS cho class `.has-sub` và `.sub-nav` (tông nền tối rạp phim `#121216`, viền `#2a2a33`, đổ bóng chiều sâu và hiệu ứng đổi màu đỏ nổi bật `var(--r)` khi hover).

### 3.3. Hỗ trợ lọc phim động theo Menu (`Default.aspx.cs`):
- Xử lý tham số query string `?cat=marvel`, `?cat=dc` khi khách hàng bấm vào các menu con trên thanh điều hướng, tự động lọc danh sách phim tương ứng.

---

## 4. XÂY DỰNG TRANG QUẢN LÝ MENU CHO ADMIN (`Admin/Menus.aspx` & `.cs`)

- **Địa chỉ:** `/Admin/Menus.aspx` (bảo vệ quyền truy cập qua lớp cơ sở `AdminPage`).
- **Thanh điều hướng Admin (`subnav`):** Liên kết đồng bộ trên cả 4 trang:
  $$\text{Phim} \longleftrightarrow \text{Danh mục Menu} \longleftrightarrow \text{Đơn đặt vé} \longleftrightarrow \text{Bắp nước}$$
- **Chức năng:**
  - Form thêm Menu: Nhập tên `Lable`, chọn `Parent` (Menu gốc hoặc Menu con), đường dẫn `UrlLink`, vị trí `Pos`, thứ tự `OrderKey`.
  - Danh sách Menu (`Repeater`): Hiển thị bảng danh mục, thứ tự, trạng thái `Hide`.
  - Nút **Ẩn / Hiện** chuyển đổi trạng thái tức thì.
  - Nút **Xóa** có xác nhận JavaScript và kiểm tra ràng buộc không cho xóa menu cha khi còn menu con.

---

## 5. KẾT QUẢ KIỂM THỬ TIỀN BIÊN DỊCH
- Chạy công cụ tiền biên dịch `aspnet_compiler.exe` (.NET Framework 4.8):
  ```
  Microsoft (R) ASP.NET Compilation Tool version 4.8.9221.0
  Utility to precompile an ASP.NET application
  Result: 0 Warning(s), 0 Error(s).
  ```

---
**KẾT THÚC GIAI ĐOẠN 2 $\rightarrow$ SẴN SÀNG CHUYỂN SANG GIAI ĐOẠN 3: KẾT NỐI LINQ TO SQL (.dbml) & HOÀN THIỆN LỚP Db.cs!**
