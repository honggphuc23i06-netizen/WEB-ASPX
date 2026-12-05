# BÁO CÁO GIAI ĐOẠN 1: PHÂN TÍCH YÊU CẦU & THIẾT KẾ USE CASE
**Dự án:** Website Đặt vé xem phim trực tuyến - Zanepn Cinema  
**Môn học:** Lập trình Web (1221IN412402) - ĐH Đồng Tháp  
**Giảng viên hướng dẫn:** Thầy Lương Thái Ngọc  
**Thời gian thực hiện:** Giai đoạn 1 (Tuần 1)  

---

## 1. MỤC TIÊU CỦA GIAI ĐOẠN 1
- Xác định tường minh phạm vi chức năng của hệ thống rạp chiếu phim trực tuyến `Zanepn Cinema`.
- Định danh các tác nhân (Actors) tương tác với hệ thống.
- Xây dựng sơ đồ Use Case tổng quát và chi tiết cho từng phân hệ (Khách hàng & Quản trị Admin).
- Đặc tả kịch bản Use Case chi tiết (Luồng chính, luồng phụ, điều kiện tiên quyết, dữ liệu phát sinh).
- Lập bảng User Stories chuẩn hóa (kèm tiêu chí nghiệm thu Acceptance Criteria) phục vụ nội dung **Chương 3 trong Quyển Báo Cáo Bài Tập Lớn Word**.

---

## 2. XÁC ĐỊNH CÁC TÁC NHÂN (ACTORS)

| Tác nhân (Actor) | Định danh trong CSDL | Quyền hạn & Vai trò trong hệ thống |
| :--- | :--- | :--- |
| **Khách vãng lai (Guest)** | Chưa có tài khoản | Khách xem thông tin phim đang chiếu, xem trailer, thông tin suất chiếu, menu bắp nước nhưng **chưa thể giữ ghế đặt vé** (bắt buộc chuyển hướng đến trang Đăng nhập). |
| **Khách hàng thành viên (Member)** | `Acounts.Permission = 2`, `Lock = 0` | Đăng ký/Đăng nhập, chọn suất chiếu, chọn ghế ngồi (Thường, VIP, Đôi), chọn bắp nước kèm vé, thanh toán hóa đơn, tra cứu lịch sử vé đã đặt, tự hủy đơn chờ thanh toán. |
| **Quản trị viên (Admin)** | `Acounts.Permission = 1`, `Lock = 0` | Toàn quyền quản trị hệ thống: Quản lý danh mục `Menus`, thêm/sửa/ẩn phim `PageItems`, thiết lập suất chiếu, quản lý bắp nước, xem danh sách đơn và duyệt trạng thái đơn đặt vé. |

---

## 3. SƠ ĐỒ USE CASE HỆ THỐNG (MERMAID)

### 3.1. Sơ đồ Use Case Tổng quát

```mermaid
flowchart LR
    Guest["Khách vãng lai (Guest)"]
    Member["Khách hàng thành viên (Member)"]
    Admin["Quản trị viên (Admin)"]

    subgraph Guest_Actions["Chức năng Khách vãng lai"]
        UC_ViewHome["Xem phim đang chiếu"]
        UC_ViewDetail["Xem chi tiết phim & Trailer"]
        UC_Register["Đăng ký tài khoản"]
        UC_Login["Đăng nhập hệ thống"]
    end

    subgraph Member_Actions["Phân hệ Khách hàng (Member)"]
        UC_SelectShowtime["Chọn ngày & Suất chiếu"]
        UC_SelectSeat["Chọn vị trí ghế ngồi"]
        UC_SelectSnack["Chọn combo bắp nước"]
        UC_Checkout["Thanh toán hóa đơn"]
        UC_OrderHistory["Xem lịch sử & Hủy vé chờ"]
    end

    subgraph Admin_Actions["Phân hệ Quản trị (Admin)"]
        UC_ManageMenus["Quản lý danh mục Menus"]
        UC_ManageMovies["Quản lý phim PageItems"]
        UC_ManageShowtimes["Quản lý Suất chiếu"]
        UC_ManageSnacks["Quản lý Bắp nước"]
        UC_ManageOrders["Duyệt & Quản lý Đơn vé"]
    end

    Guest --> UC_ViewHome
    Guest --> UC_ViewDetail
    Guest --> UC_Register
    Guest --> UC_Login

    Member --> UC_SelectShowtime
    Member --> UC_SelectSeat
    Member --> UC_SelectSnack
    Member --> UC_Checkout
    Member --> UC_OrderHistory

    Admin --> UC_ManageMenus
    Admin --> UC_ManageMovies
    Admin --> UC_ManageShowtimes
    Admin --> UC_ManageSnacks
    Admin --> UC_ManageOrders
```

---

## 4. PHÂN RÃ CHI TIẾT DANH MỤC CHỨC NĂNG

### 4.1. Phân hệ Khách hàng (7 Use Cases)
1. **UC-M01: Duyệt danh sách phim (`Default.aspx`)**
   - Đọc dữ liệu từ bảng `PageItems` (`ItemType = 1`, `Hide = 0`).
   - Lọc phim theo vũ trụ/thể loại từ bảng `Menus` (`ID_MN`).
   - Hiển thị nhãn huy hiệu nổi bật: `NEW`, `HOT`, `3D`, `CLASSIC`.
2. **UC-M02: Xem chi tiết phim & Trailer (`PhimChiTiet.aspx`)**
   - Hiển thị poster kích thước lớn, đạo diễn, diễn viên, thời lượng (phút), giới hạn độ tuổi (P, T13, T16, T18).
   - Nút mở video Trailer trực tiếp trên YouTube.
3. **UC-M03: Chọn suất chiếu & Phòng chiếu**
   - Nhóm lịch chiếu theo từng ngày trong tuần.
   - Hiển thị giờ bắt đầu, loại phòng (`2D, 3D, IMAX`), giá vé cơ bản của từng suất.
4. **UC-M04: Chọn ghế ngồi trực quan (Sơ đồ phòng chiếu)**
   - Hiển thị 80 ghế/phòng (8 hàng A–H x 10 cột).
   - Phân biệt trực quan 3 loại ghế: Ghế thường (A–E), Ghế VIP (F–G), Ghế đôi (H).
   - Tự động khóa các ghế đã bán trong suất chiếu (`DaDat = 1`).
   - Tối đa chọn 8 ghế/đơn hàng; tự động tính tổng tiền vé theo loại ghế:
     $$\text{Giá VIP} = \text{Giá suất} \times 1.2, \quad \text{Giá Đôi} = \text{Giá suất} \times 2$$
5. **UC-M05: Chọn combo bắp nước (`BapNuoc.aspx` & Popup thanh toán)**
   - Lựa chọn bắp rang, nước ngọt hoặc combo ưu đãi tiết kiệm từ bảng `PageItems` (`ItemType = 2`).
   - Cho phép tùy chỉnh số lượng tăng/giảm trực tiếp.
6. **UC-M06: Thanh toán hóa đơn (`ThanhToan.aspx`)**
   - Tổng hợp: Tiền vé + Tiền bắp nước + Phí tiện ích (10.000đ).
   - Xác nhận chuyển đổi trạng thái đơn từ `ChoThanhToan` sang `DaThanhToan`.
7. **UC-M07: Quản lý lịch sử đặt vé (`LichSuDat.aspx`)**
   - Xem toàn bộ danh sách vé đã đặt theo tài khoản cá nhân.
   - Hiển thị mã đơn, tên phim, phòng, suất chiếu, danh sách ghế ngồi (gộp chuỗi bằng `STUFF FOR XML PATH`).
   - Nút Hủy đơn đối với đơn chưa thanh toán (tự động xóa ghế khỏi `ChiTietDatVe` để giải phóng ghế).

---

### 4.2. Phân hệ Quản trị Admin (5 Use Cases)
1. **UC-A01: Xác thực & Phân quyền Quản trị (`DangNhap.aspx`)**
   - Chỉ cho phép tài khoản có `Acounts.Permission = 1` truy cập thư mục `/Admin/`.
   - Chặn các tài khoản bị khóa (`Lock = 1`) hoặc chưa kích hoạt (`Active = 0`).
2. **UC-A02: Quản lý danh mục phim (`Admin/Phim.aspx`)**
   - Xem danh sách phim dạng lưới GridView/Repeater.
   - Thêm phim mới: Nhập tên phim, thể loại (`ID_MN`), năm phát hành, thời lượng, đạo diễn, nhãn phim, độ tuổi, tải lên ảnh poster.
   - Bật/tắt trạng thái ẩn hiện phim (`PageItems.Hide`).
3. **UC-A03: Quản lý sản phẩm bắp nước (`Admin/BapNuoc.aspx`)**
   - Thêm món bắp nước mới: Phân loại (`Bap, Nuoc, Combo`), giá gốc, giá khuyến mãi.
   - Bật/tắt trạng thái đang bán (`ProductConcessions.DangBan`).
4. **UC-A04: Quản lý đơn đặt vé & Doanh thu (`Admin/Don.aspx`)**
   - Xem toàn bộ đơn hàng của tất cả khách hàng.
   - Lọc đơn theo trạng thái: *Tất cả / Chờ thanh toán / Đã thanh toán / Đã hủy*.
   - Nút xử lý duyệt thanh toán nhanh (`pay`) hoặc hủy đơn quá hạn (`cancel`).
5. **UC-A05: Đăng xuất an toàn (`DangXuat.aspx`)**
   - Xóa toàn bộ biến `Session["user"]`, `Session["quyen"]`, giải phóng tài nguyên.

---

## 5. ĐẶC TẢ KỊCH BẢN USE CASE CHI TIẾT (SPECIFICATIONS)

### Use Case Cốt lõi: UC-M04 - Đặt vé & Chọn ghế ngồi trực quan
- **Tác nhân chính:** Khách hàng thành viên (Member).
- **Điều kiện tiên quyết:** Khách hàng đã đăng nhập (`Session["user"] != null`), đã chọn một phim và một suất chiếu hợp lệ.
- **Dữ liệu đầu vào:** Danh sách mã ghế được chọn `hfGhe` (ví dụ: `[12, 13]`).
- **Luồng sự kiện chính (Main Flow):**
  1. Khách hàng bấm chọn suất chiếu tại trang `PhimChiTiet.aspx`.
  2. Hệ thống truy vấn CSDL:
     - Lấy danh sách toàn bộ ghế trong phòng chiếu (`Ghe`).
     - `LEFT JOIN ChiTietDatVe` theo `MaSuat` để xác định ghế đã bán (`DaDat = 1`).
  3. Hệ thống render sơ đồ ghế 8 hàng (A-H), đổi màu trực quan các ghế đã bán (màu xám/đỏ, không click được).
  4. Khách hàng click chọn từ 1 đến 8 ghế còn trống. Giao diện client JavaScript tự động tính tạm tính tổng tiền.
  5. Khách hàng nhấn nút **"ĐẶT VÉ NGAY"**.
  6. Hệ thống mở một `SqlTransaction`:
     - Kiểm tra lại tình trạng ghế xem có bị ai khác đặt trước trong tích tắc vừa rồi không.
     - Tính tổng tiền vé dựa trên quy tắc giá ghế (`GiaGhe`).
     - Thực thi câu lệnh Insert vào bảng `DonDatVe` với trạng thái `ChoThanhToan`.
     - Lặp danh sách ghế, Insert từng ghế vào bảng `ChiTietDatVe`.
     - Thực hiện `Commit Transaction`.
  7. Hệ thống chuyển hướng khách hàng sang trang `ThanhToan.aspx?madon=...`.
- **Luồng rẽ nhánh / Xử lý ngoại lệ (Alternative Flow):**
  - *Ngoại lệ 1 (Chưa đăng nhập):* Hệ thống chuyển hướng sang `DangNhap.aspx?returnUrl=...`.
  - *Ngoại lệ 2 (Xung đột đặt ghế đồng thời):* CSDL bắn mã lỗi UNIQUE `2627/2601`. Hệ thống tự động `Rollback Transaction`, hiển thị thông báo đỏ: *"Có ghế vừa được người khác đặt trước. Vui lòng chọn ghế khác!"* và nạp lại sơ đồ ghế mới nhất.

---

## 6. BẢNG USER STORIES & TIÊU CHÍ NGHIỆM THU (ACCEPTANCE CRITERIA)

| Mã Story | Là một (Actor)... | Tôi muốn (I want to)... | Để tôi có thể (So that)... | Tiêu chí nghiệm thu (Given / When / Then) |
| :---: | :--- | :--- | :--- | :--- |
| **US01** | Khách xem web | Xem danh sách phim đang chiếu kèm trailer | Chọn được bộ phim ưng ý | **Given** Trang chủ mở ra<br>**When** Khách rê chuột vào poster<br>**Then** Thấy nhãn phim (HOT/3D) và nút xem trailer. |
| **US02** | Khách hàng | Chọn ghế ngồi trực tiếp trên sơ đồ rạp | Ngồi đúng vị trí mong muốn cùng bạn bè | **Given** Sơ đồ ghế 80 ghế hiển thị<br>**When** Khách bấm ghế A1, A2<br>**Then** Ghế đổi sang màu đỏ cam, tổng tiền cập nhật tức thì. |
| **US03** | Khách hàng | Mua thêm bắp nước trực tiếp lúc thanh toán | Tiết kiệm thời gian xếp hàng tại rạp | **Given** Hóa đơn vé đang mở<br>**When** Khách chọn "Combo 1 Bắp 1 Nước"<br>**Then** Hóa đơn tự cộng thêm 59.000đ. |
| **US04** | Khách hàng | Tra cứu lịch sử vé đã đặt của mình | Xuất trình mã vé khi đến quầy soát vé | **Given** Khách đã đăng nhập<br>**When** Vào trang `LichSuDat.aspx`<br>**Then** Thấy danh sách vé kèm giờ chiếu, phòng và số ghế. |
| **US05** | Quản trị viên | Thêm phim mới và tải poster lên hệ thống | Cập nhật các bộ phim bom tấn mới nhất | **Given** Đã đăng nhập tài khoản Admin<br>**When** Điền form và bấm "Thêm Phim"<br>**Then** Phim lưu vào `PageItems`, ảnh lưu vào thư mục `Content/images/`. |

---

## 7. MA TRẬN PHÂN QUYỀN TRUY CẬP (ACCESS CONTROL MATRIX)

| Chức năng / Trang web | Khách vãng lai (Guest) | Khách thành viên (Member) | Quản trị viên (Admin) |
| :--- | :---: | :---: | :---: |
| Xem Trang chủ & Lưới phim (`Default.aspx`) | Có quyền (R) | Có quyền (R) | Có quyền (R) |
| Xem chi tiết phim & Lịch chiếu (`PhimChiTiet.aspx`) | Có quyền (R) | Có quyền (R) | Có quyền (R) |
| Đăng ký & Đăng nhập (`DangNhap.aspx`, `DangKy.aspx`) | Toàn quyền (C/R) | Đã đăng nhập | Đã đăng nhập |
| Đặt ghế & Tạo đơn (`btnDat_Click`) | Bị chặn (Chuyển đăng nhập) | Toàn quyền (C/R) | Toàn quyền (C/R) |
| Thanh toán & Bắp nước (`ThanhToan.aspx`) | Bị chặn | Toàn quyền (R/U) | Toàn quyền (R/U) |
| Lịch sử vé cá nhân (`LichSuDat.aspx`) | Bị chặn | Toàn quyền xem/hủy | Toàn quyền xem/hủy |
| Phân hệ Admin (`/Admin/Phim.aspx`, `Don.aspx`) | **Bị chặn tuyệt đối** | **Bị chặn tuyệt đối** | **Toàn quyền (CRUD)** |

---

## 8. CHECKLIST NGHIỆM THU GIAI ĐOẠN 1 (DEFINITION OF DONE - DoD)
- [x] Đã định nghĩa đầy đủ 3 tác nhân: Khách vãng lai, Khách thành viên, Quản trị viên.
- [x] Đã thiết kế Sơ đồ Use Case tổng thể và phân rã 12 Use Cases chi tiết.
- [x] Đã viết kịch bản đặc tả chi tiết cho Use Case quan trọng nhất (Đặt vé & Chọn ghế).
- [x] Đã lập bảng 5 User Stories chuẩn mực kèm tiêu chí kiểm thử Acceptance Criteria.
- [x] Đã xây dựng Ma trận phân quyền kiểm soát an ninh hệ thống.
- [x] Tài liệu sẵn sàng để đưa trực tiếp vào **Mục 3.1 & 3.2 (Chương 3) của Báo Cáo BTL Word**.

---
**KẾT THÚC GIAI ĐOẠN 1 $\rightarrow$ SẴN SÀNG CHUYỂN SANG GIAI ĐOẠN 2: THIẾT KẾ CSDL & MASTERPAGE LAYOUT!**
