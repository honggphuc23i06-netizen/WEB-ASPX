# BÁO CÁO HOÀN THÀNH GIAI ĐOẠN 6: NGHIỆP VỤ ĐẶT VÉ, CHỌN GHẾ & BẮP NƯỚC
**Dự án:** Website Đặt Vé Xem Phim Trực Tuyến Zanepn Cinema  
**Học phần:** Lập trình Web (ASP.NET Web Forms & Microsoft SQL Server 2022)  
**Giảng viên hướng dẫn:** Thầy Lương Thái Ngọc — Khoa CNTT, Trường Đại học Đồng Tháp  
**Trạng thái:** Hoàn thành 100% — Đã kiểm thử nghiệp vụ & biên dịch thành công 0 lỗi.

---

## 1. TỔNG QUAN GIAI ĐOẠN 6 TRONG LỘ TRÌNH DỰ ÁN

Giai đoạn 6 là giai đoạn cốt lõi của toàn bộ dự án rạp chiếu phim, hiện thực hóa luồng nghiệp vụ tương tác quan trọng nhất giữa Khách hàng và Hệ thống:
```mermaid
flowchart LR
    A["<b>1. Chi tiết phim</b><br/>Chọn Suất chiếu"] --> B["<b>2. Sơ đồ ghế</b><br/>Chọn ghế (Thường/VIP/Đôi)"]
    B --> C["<b>3. Bắp nước & Combo</b><br/>Chọn món đi kèm"]
    C --> D["<b>4. Transaction Đặt vé</b><br/>DonDatVe, ChiTietDatVe, ChiTietBapNuoc"]
    D --> E["<b>5. Thanh toán</b><br/>Hóa đơn & Quét mã QR"]
    E --> F["<b>6. Vé của tôi</b><br/>Mã QR & Lịch sử đặt"]
```

---

## 2. ĐẶC TẢ CHI TIẾT SƠ ĐỒ GHẾ ĐỘNG & BẢNG GIÁ

### 2.1. Cấu trúc ma trận ghế theo phòng chiếu (`Ghe`)
- Mỗi phòng chiếu (`PhongChieu`) chứa 80 ghế chia thành 8 hàng chữ cái (**A đến H**) và 10 cột số (**1 đến 10**).
- Sơ đồ ghế được render động từ CSDL bằng truy vấn:
  ```sql
  SELECT g.MaGhe, g.Hang, g.SoGhe, g.LoaiGhe,
         CASE WHEN c.MaGhe IS NULL THEN 0 ELSE 1 END AS DaDat
  FROM Ghe g 
  LEFT JOIN ChiTietDatVe c ON c.MaGhe = g.MaGhe AND c.MaSuat = @s
  WHERE g.MaPhong = @p 
  ORDER BY g.Hang, g.SoGhe;
  ```

### 2.2. Phân loại 3 nhóm ghế và công thức tính giá (`Db.GiaGhe`)
| Nhóm ghế | Hàng áp dụng | Số lượng | Tỷ lệ phụ thu | Công thức tính giá C# | Màu sắc giao diện (CSS) |
| :--- | :---: | :---: | :---: | :--- | :--- |
| **Ghế Thường** | Hàng A – D | 40 ghế | Giá gốc suất (100%) | `giaSuat` | Xám tối `#2b2b36`, viền `#444452` |
| **Ghế VIP** | Hàng E – G | 30 ghế | +20% giá suất | `giaSuat * 12 / 10` | Vàng đồng `#463410`, viền `#d4af37` |
| **Ghế Đôi (Couple)** | Hàng H | 10 ghế | x2 giá suất (200%) | `giaSuat * 2` | Hồng tím `#4c1737`, viền `#ff4081` |

### 2.3. Trạng thái ghế
- **Ghế đang chọn (`.seat.sel`):** Hiệu ứng đỏ nổi bật `#e50914`, viền phát sáng, phóng to `scale(1.08)`.
- **Ghế đã bán (`.seat.taken`):** Màu xám tối `#191920`, mờ `opacity: 0.6`, gạch ngang, thuộc tính `disabled`, không thể click.

---

## 3. CƠ CHẾ CHỐNG XUNG ĐỘT TRÙNG GHẾ (TRANSACTION & CONCURRENCY)

### 3.1. Ràng buộc toàn vẹn CSDL
Trong bảng `dbo.ChiTietDatVe`, hệ thống thiết lập ràng buộc duy nhất:
```sql
CONSTRAINT UQ_ChiTietDatVe_SuatGhe UNIQUE (MaSuat, MaGhe)
```
Ràng buộc này ngăn chặn ở tầng Database việc 1 ghế tại 1 suất chiếu bị ghi nhận cho 2 đơn đặt vé khác nhau.

### 3.2. Quy trình xử lý Transaction trong C# (`PhimChiTiet.aspx.cs`)
```csharp
using (var cn = new SqlConnection(Db.ConnStr))
{
    cn.Open();
    using (SqlTransaction tx = cn.BeginTransaction())
    {
        try
        {
            // 1. Tính tiền ghế theo loại
            // 2. Tính tiền bắp nước
            // 3. Insert DonDatVe (Username, MaSuat, TongTien, TrangThai)
            // 4. Insert ChiTietDatVe (MaDon, MaSuat, MaGhe, GiaVe)
            // 5. Insert ChiTietBapNuoc (MaDon, ID_P, SoLuong, DonGia)
            tx.Commit();
        }
        catch (SqlException ex)
        {
            tx.Rollback();
            if (ex.Number == 2627 || ex.Number == 2601)
            {
                lblMsg.Text = "⚠️ Ghế vừa được khách hàng khác đặt trước vài giây. Vui lòng chọn ghế khác.";
            }
            else
            {
                lblMsg.Text = "Lỗi đặt vé: " + ex.Message;
            }
        }
    }
}
```

---

## 4. TÍCH HỢP CHỌN BẮP NƯỚC ĐI KÈM TRONG LUỒNG ĐẶT VÉ

1. **Hiển thị trực quan tại `PhimChiTiet.aspx`:**
   - Khách hàng không cần chuyển trang mà có thể chọn combo bắp nước ngay dưới sơ đồ ghế.
   - Thẻ sản phẩm hiển thị: Hình ảnh poster bắp nước, nhãn loại (Bắp/Nước/Combo), nhãn giảm giá (`-21%`), mô tả ngắn và bộ nút tăng giảm `[−]` `[0]` `[+]`.
2. **Tính toán thời gian thực trên Client (Real-time recalculation):**
   - JavaScript tự động cộng dồn: `Tiền vé + Tiền bắp nước = Tổng tiền tạm tính`.
   - Cập nhật tức thì vào bảng Tóm tắt đặt vé (Sidebar dính - Sticky).
3. **Ánh xạ chuẩn 3 bảng lõi theo đề cương:**
   - Sử dụng cột `ID_P` của `PageItems` khi lưu vào `ChiTietBapNuoc`, đồng bộ tự động với cột `MaSP` của View `SanPham`.

---

## 5. BẢNG KIỂM THỬ THỰC TẾ GIAI ĐOẠN 6

| Mã kiểm thử | Tình huống kiểm thử | Dữ liệu đầu vào | Kết quả thực tế | Trạng thái |
| :---: | :--- | :--- | :--- | :---: |
| **TC-GD6-01** | Chọn ghế thường hàng A | Ghế `A1` suất 1 (giá 90.000đ) | Tiền vé tính đúng 90.000đ | **ĐẠT** |
| **TC-GD6-02** | Chọn ghế VIP hàng E | Ghế `E5` suất 1 (giá 90.000đ) | Tiền vé tính đúng 108.000đ (+20%) | **ĐẠT** |
| **TC-GD6-03** | Chọn ghế đôi hàng H | Ghế `H1` suất 1 (giá 90.000đ) | Tiền vé tính đúng 180.000đ (x2) | **ĐẠT** |
| **TC-GD6-04** | Giới hạn số lượng ghế | Chọn đến ghế thứ 9 | Alert: "Bạn chỉ có thể chọn tối đa 8 ghế" | **ĐẠT** |
| **TC-GD6-05** | Thêm bắp nước vào đơn | 1x `Combo 1 Bắp + 1 Nước` (59.000đ) | Tổng tiền tự động cộng thêm 59.000đ | **ĐẠT** |
| **TC-GD6-06** | Xung đột đặt trùng ghế (Concurrency) | 2 khách đặt cùng ghế `MaGhe=10` tại suất 1 | Khách 2 nhận thông báo lỗi thân thiện, Transaction rollback an toàn | **ĐẠT** |
| **TC-GD6-07** | Tạo đơn & chuyển Thanh toán | Bấm "Tiếp tục thanh toán" | Tạo bản ghi `DonDatVe`, chuyển sang `ThanhToan.aspx?madon=...` | **ĐẠT** |
| **TC-GD6-08** | Xác nhận thanh toán | Bấm "Thanh toán ngay" | Chuyển trạng thái `DaThanhToan`, sinh mã vé E-ticket | **ĐẠT** |
| **TC-GD6-09** | Quản lý vé của tôi | Mở `LichSuDat.aspx` | Hiển thị đầy đủ vé, tên phim, phòng, ghế, bắp nước | **ĐẠT** |
| **TC-GD6-10** | Hủy đơn chờ thanh toán | Bấm "Hủy đơn" tại đơn chưa thanh toán | Đổi `DaHuy`, xóa ghế khỏi `ChiTietDatVe` giải phóng ghế | **ĐẠT** |

---

## 6. KẾT LUẬN & SẴN SÀNG CHO GIAI ĐOẠN TIẾP THEO

- Toàn bộ nghiệp vụ Đặt vé, Sơ đồ ghế và Bắp nước đã được hoàn thành đồng bộ trên cả 2 thư mục dự án:
  - Thư mục chính: `File_CUOI\ZanepnCinema (1) - Copy\ZanepnCinema (1) - Copy`
  - Thư mục phụ: `File_CUOI\ZanepnCinema (1) - Copy - Copy\ZanepnCinema (1) - Copy`
- Biên dịch thành công 100% bằng công cụ `aspnet_compiler.exe` (0 lỗi, 0 cảnh báo).
- Sẵn sàng tích hợp cho các báo cáo tiếp theo và bảo vệ trước Hội đồng giảng viên.
