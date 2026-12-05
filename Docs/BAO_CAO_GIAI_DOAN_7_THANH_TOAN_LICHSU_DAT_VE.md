# BÁO CÁO HOÀN THÀNH GIAI ĐOẠN 7: QUY TRÌNH THANH TOÁN & QUẢN LÝ LỊCH SỬ ĐẶT VÉ
**Dự án:** Website Đặt Vé Xem Phim Trực Tuyến Zanepn Cinema  
**Học phần:** Lập trình Web (ASP.NET Web Forms & Microsoft SQL Server 2022)  
**Giảng viên hướng dẫn:** Thầy Lương Thái Ngọc — Khoa CNTT, Trường Đại học Đồng Tháp  
**Trạng thái:** Hoàn thành 100% — Đã kiểm thử nghiệp vụ & biên dịch thành công 0 lỗi.

---

## 1. TỔNG QUAN GIAI ĐOẠN 7 TRONG LỘ TRÌNH DỰ ÁN

Giai đoạn 7 hiện thực hóa trọn vẹn chu trình thanh toán hóa đơn và quản trị vòng đời đơn vé của khách hàng từ lúc tạo đơn đến khi vào rạp:
```mermaid
flowchart TD
    G6["<b>Giai đoạn 6</b><br/>Tạo đơn vé ChoThanhToan"] --> TT["<b>ThanhToan.aspx</b><br/>Hóa đơn, Chọn PT thanh toán & QR Code"]
    TT -->|Xác nhận thanh toán| TC["<b>DatVeThanhCong.aspx</b><br/>Vé điện tử E-Ticket & QR Soát vé"]
    TT -->|Để sau| LS["<b>LichSuDat.aspx</b><br/>Quản lý Vé của tôi"]
    TC --> LS
    LS -->|Đơn Chờ thanh toán| TT
    LS -->|Hủy đơn| CANCEL["<b>Hủy đơn & Giải phóng ghế</b><br/>TrangThai='DaHuy' & Xóa ChiTietDatVe"]
```

---

## 2. CHI TIẾT CÁC MÀN HÌNH & CHỨC NĂNG HOÀN THIỆN

### 2.1. Màn hình Thanh toán đơn hàng (`ThanhToan.aspx` & `ThanhToan.aspx.cs`)
1. **Hóa đơn thanh toán chi tiết (Cột trái):**
   - Mã giao dịch: `ZNP-{madon}`.
   - Chi tiết: Tên phim, suất chiếu, phòng chiếu, danh sách ghế đã chọn (`C9, E5...`).
   - Phân tách rõ ràng:
     - Tiền vé xem phim
     - Tiền bắp nước & combo đi kèm (nếu có)
     - Phí tiện ích dịch vụ: `10.000đ`
     - **TỔNG THANH TOÁN** (chữ số cỡ lớn 24px, màu đỏ nổi bật).
2. **Mã QR Code thanh toán động & Logo đối tác:**
   - Mã QR sinh động theo từng đơn hàng: `ZANEPN-PAY-ZNP-{madon}-{tongCong}VND`.
   - Cơ chế fallback: Nếu mất mạng hoặc API bên ngoài lỗi, tự động tải ảnh mã QR nội bộ [`qrcode.png`](file:///d:/NAM_3_HK1/3_LT_WEB-ASPX/File_CUOI/ZanepnCinema%20(1)%20-%20Copy/ZanepnCinema%20(1)%20-%20Copy/Content/images/qrcode.png).
3. **5 Phương thức thanh toán linh hoạt (Cột phải):**
   - 📱 **Ví Điện Tử MoMo:** Hướng dẫn mở ví và quét mã QR.
   - 📱 **Ví Điện Tử ZaloPay:** Quét mã QR code trên điện thoại.
   - 🏦 **Chuyển khoản Ngân hàng (Vietcombank):**
     - Ngân hàng: *Vietcombank (Chi nhánh Đồng Tháp)*
     - Số tài khoản: `1020 3040 50`
     - Chủ tài khoản: `ZANEPN CINEMA VIETNAM`
     - Nội dung chuyển khoản: `ZNP-{madon}`
   - 💳 **Thẻ Quốc tế (Visa / Mastercard / JCB):** Mô phỏng form nhập thẻ tín dụng bảo mật.
   - 🎟️ **Thanh toán tiền mặt tại quầy:** Nhắc nhở giữ mã vé và thanh toán trước 15 phút giờ chiếu.
4. **Nút "XÁC NHẬN THANH TOÁN NGAY":**
   - Cập nhật trạng thái `DonDatVe.TrangThai = 'DaThanhToan'`, cộng phí dịch vụ 10.000đ vào tổng tiền, chuyển hướng sang `DatVeThanhCong.aspx?madon=...`.
5. **Thêm bắp nước bổ sung:** Cho phép khách hàng thêm món bắp nước ngay tại bước thanh toán nếu quên chọn ở bước trước.

---

### 2.2. Màn hình Vé điện tử E-Ticket (`DatVeThanhCong.aspx`)
1. **Giao diện thẻ vé E-Ticket sang trọng:**
   - Huy hiệu `E-TICKET` kèm mã đặt vé `ZNP-{madon}`.
   - Tên phim, thể loại, suất chiếu, phòng chiếu, danh sách ghế ngồi nổi bật bằng badge đỏ.
   - Danh sách combo bắp nước đi kèm (nếu có).
   - Tổng tiền đã thanh toán & Phương thức thanh toán.
2. **Mã QR Soát vé tại rạp:**
   - Mã QR điện tử dùng để nhân viên rạp quét vé vào phòng chiếu.
3. **Nút điều hướng:**
   - 🏠 *Về Trang Chủ*
   - 🎫 *Quản Lý Vé Của Tôi* (`LichSuDat.aspx`)

---

### 2.3. Màn hình Quản lý Vé của tôi (`LichSuDat.aspx` & `LichSuDat.aspx.cs`)
1. **Hệ thống 4 Tab lọc trạng thái tương tác thời gian thực:**
   - 📋 **Tất cả (<countAll>)**
   - 🎟️ **Đã thanh toán (<countPaid>)**
   - ⏳ **Chờ thanh toán (<countPending>)**
   - ✖ **Đã hủy (<countCancelled>)**
   - Số lượng trên từng tab được truy vấn trực tiếp từ CSDL theo tài khoản đang đăng nhập.
2. **Hành động phân nhánh theo trạng thái đơn:**
   - Với đơn **Đã thanh toán (`DaThanhToan`)**:
     - Badge xanh lá `✓ ĐÃ THANH TOÁN`.
     - Nút đỏ: `🎟️ Xem Vé & Mã QR` (chuyển sang `DatVeThanhCong.aspx?madon=...`).
   - Với đơn **Chờ thanh toán (`ChoThanhToan`)**:
     - Badge vàng cam `⏳ CHỜ THANH TOÁN`.
     - Cảnh báo: *Vé đang được giữ chỗ trong 15 phút.*
     - Nút đỏ: `💳 Thanh Toán Ngay` (chuyển sang `ThanhToan.aspx?madon=...`).
     - Nút xám: `❌ Hủy đơn vé` (hộp thoại xác nhận).
   - Với đơn **Đã hủy (`DaHuy`)**:
     - Badge xám `✖ ĐÃ HỦY`.
     - Thông báo: *Đơn vé đã hủy, ghế đã được giải phóng.*
3. **Nghiệp vụ Hủy đơn an toàn (`Db.XuLyDon`):**
   - Chuyển `DonDatVe.TrangThai = 'DaHuy'`.
   - **Xóa bản ghi khỏi bảng `ChiTietDatVe`** để ngay lập tức giải phóng ghế ngồi cho khách hàng khác trên sơ đồ phòng chiếu.

---

## 3. KẾT QUẢ KIỂM THỬ THỰC TẾ GIAI ĐOẠN 7

| Mã kiểm thử | Tình huống kiểm thử | Các bước thực hiện | Kết quả kỳ vọng | Trạng thái |
| :---: | :--- | :--- | :--- | :---: |
| **TC-GD7-01** | Kiểm tra hiển thị hóa đơn `ThanhToan.aspx` | Vào `ThanhToan.aspx?madon=...` | Hiển thị đủ phim, phòng, suất, ghế, bắp nước, phụ phí 10.000đ | **ĐẠT** |
| **TC-GD7-02** | Chuyển đổi phương thức thanh toán | Bấm chọn lần lượt MoMo, Bank, Thẻ, Quầy | Form hướng dẫn tương ứng hiển thị mượt mà | **ĐẠT** |
| **TC-GD7-03** | Xác nhận thanh toán thành công | Nhấn "Xác nhận thanh toán ngay" | Cập nhật `DaThanhToan`, chuyển sang `DatVeThanhCong.aspx` | **ĐẠT** |
| **TC-GD7-04** | Hiển thị E-Ticket & QR vé | Mở trang `DatVeThanhCong.aspx` | Hiển thị mã `ZNP-{madon}`, QR code và thông tin phim | **ĐẠT** |
| **TC-GD7-05** | Thống kê số lượng trên 4 tab | Vào `LichSuDat.aspx` | Các số lượng `Tất cả, Đã TT, Chờ TT, Đã hủy` tính đúng từ SQL | **ĐẠT** |
| **TC-GD7-06** | Lọc theo tab `?tab=paid` | Bấm tab "Đã thanh toán" | Chỉ hiển thị các đơn có trạng thái `DaThanhToan` | **ĐẠT** |
| **TC-GD7-07** | Lọc theo tab `?tab=pending` | Bấm tab "Chờ thanh toán" | Chỉ hiển thị các đơn `ChoThanhToan`, có nút Thanh toán & Hủy | **ĐẠT** |
| **TC-GD7-08** | Tiếp tục thanh toán đơn chờ | Bấm "Thanh toán ngay" tại `LichSuDat.aspx` | Chuyển sang `ThanhToan.aspx?madon=...` đúng đơn | **ĐẠT** |
| **TC-GD7-09** | Hủy đơn vé chờ thanh toán | Bấm "Hủy đơn vé" -> Xác nhận | Đổi `TrangThai = 'DaHuy'`, xóa ghế trong `ChiTietDatVe` | **ĐẠT** |
| **TC-GD7-10** | Kiểm tra giải phóng ghế | Vào lại `PhimChiTiet.aspx` sau khi hủy | Ghế vừa hủy đã chuyển từ `taken` sang ghế trống có thể chọn lại | **ĐẠT** |

---

## 4. KẾT LUẬN & ĐỒNG BỘ DỰ ÁN

- Toàn bộ source code Giai đoạn 7 đã được đồng bộ 100% giữa hai thư mục:
  - Thư mục chính: `File_CUOI\ZanepnCinema (1) - Copy\ZanepnCinema (1) - Copy`
  - Thư mục phụ: `File_CUOI\ZanepnCinema (1) - Copy - Copy\ZanepnCinema (1) - Copy`
- Biên dịch bằng `aspnet_compiler.exe`: **0 lỗi, 0 cảnh báo (Build Succeeded)**.
- Đã sẵn sàng bước vào **Giai đoạn 8 (Bảo mật & Kiểm thử toàn diện)** theo lộ trình dự án!
