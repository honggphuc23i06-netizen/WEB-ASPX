# BÁO CÁO NGHIỆM THU GIAI ĐOẠN 8: KIỂM THỬ HỆ THỐNG & BẢO MẬT CƠ BẢN
**ĐỒ ÁN LẬP TRÌNH WEB VỚI ASP.NET (ASPX) - HỆ THỐNG ĐẶT VÉ XEM PHIM ZANEPN CINEMA**  
**Giảng viên hướng dẫn:** Thầy Lương Thái Ngọc  
**Khoa Công nghệ Thông tin – Trường Đại học Đồng Tháp**

---

## 1. TỔNG QUAN GIAI ĐOẠN 8
Giai đoạn 8 trong lộ trình phát triển dự án Zanepn Cinema tập trung vào hai nội dung cốt lõi:
1. **Kiểm thử toàn diện hệ thống (System Testing):** Thực thi và nghiệm thu bộ 10 Test Cases cốt lõi (TC01 – TC10) từ khâu Đăng nhập, Đăng ký, Menu đa cấp, Danh sách phim, Đặt ghế theo phòng chiếu, Chống xung đột trùng ghế, Đặt bắp nước, Thanh toán hóa đơn đến Tra cứu lịch sử & Hủy vé.
2. **Thiết lập 4 trụ cột an toàn thông tin & bảo mật cơ bản:**
   - Bảo mật mật khẩu người dùng với chuẩn băm một chiều **SHA-256**.
   - Phòng chống tấn công chèn mã độc vào câu lệnh cơ sở dữ liệu (**SQL Injection**).
   - Phòng chống tấn công chèn mã kịch bản phía máy khách (**Cross-Site Scripting - XSS**).
   - Ngăn chặn truy cập trái phép vào phân hệ quản trị bằng lớp cơ sở **`AdminPage`** và kiểm tra `Session`.

```mermaid
flowchart TD
    subgraph Security["4 TRỤ CỘT BẢO MẬT HỆ THỐNG"]
        S1["1. BĂM MẬT KHẨU SHA-256<br/>Db.HashMatKhau() - Chuỗi hex 64 ký tự"]
        S2["2. CHỐNG SQL INJECTION<br/>100% SqlParameter & LINQ to SQL"]
        S3["3. CHỐNG TẤN CÔNG XSS<br/>HttpUtility.HtmlEncode() & <%#: %>"]
        S4["4. PHÂN QUYỀN ADMINPAGE<br/>Kiểm tra Session['quyen'] == '1' tại OnInit"]
    end

    subgraph Testing["BỘ 10 TEST CASES CỐT LÕI (TC01 - TC10)"]
        T1["TC01: Đăng nhập Admin"]
        T2["TC02: Đăng ký thành viên"]
        T3["TC03: Menu đa cấp"]
        T4["TC04: Danh sách phim"]
        T5["TC05: Suất & Sơ đồ 80 ghế"]
        T6["TC06: Tính giá Thường / VIP / Đôi"]
        T7["TC07: Chống đặt trùng ghế"]
        T8["TC08: Đặt combo bắp nước"]
        T9["TC09: Thanh toán đơn vé"]
        T10["TC10: Tra cứu & Hủy vé"]
    end

    Security --> Testing
    Testing --> Result["KẾT QUẢ NGHIỆM THU: 10/10 TEST CASES ĐẠT (100%)<br/>BIÊN DỊCH ASP.NET: 0 LỖI (CODE 0)"]
```

---

## 2. CHI TIẾT 4 TRỤ CỘT BẢO MẬT CƠ BẢN

### 2.1. Trụ cột 1: Bảo mật mật khẩu bằng hàm băm SHA-256
- **Nguyên tắc:** Tuyệt đối không lưu trữ mật khẩu ở dạng văn bản thô (Plain Text) trong cơ sở dữ liệu. Mọi mật khẩu khi người dùng đăng ký hoặc đổi mới đều được băm thông qua thuật toán chuẩn an toàn SHA-256, chuyển hóa thành chuỗi hexa độ dài cố định 64 ký tự.
- **Hiện thực tại `App_Code/Db.cs`:**
```csharp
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
```
- **Áp dụng trong đăng nhập (`DangNhap.aspx.cs`):**
  - Mật khẩu người dùng nhập vào được băm trước khi so khớp:
  ```csharp
  string passHash = Db.HashMatKhau(pass);
  DataTable dt = Db.Query(
      "SELECT Username, Fullname, Permission, Lock, Active FROM Acounts WHERE Username=@u AND Password=@p",
      Db.P("@u", user), Db.P("@p", passHash));
  ```
- **Áp dụng trong đăng ký (`DangKy.aspx.cs`):**
  - Mật khẩu tạo mới được băm và lưu trực tiếp vào bảng `Acounts`:
  ```csharp
  string passHash = Db.HashMatKhau(pass);
  Db.Exec(
      "INSERT INTO Acounts (Username, Password, Fullname, Permission, Lock, Active) VALUES (@u, @p, @fn, 2, 0, 1)",
      Db.P("@u", user), Db.P("@p", passHash), Db.P("@fn", hoten));
  ```
- **Kiểm chứng CSDL thực tế:**
  Bảng `Acounts` lưu trữ cột `Password varchar(64) NOT NULL`:
  - `admin` -> `a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3` (băm của `123`)
  - `khach01` -> `a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3` (băm của `123`)

---

### 2.2. Trụ cột 2: Phòng chống tấn công SQL Injection
- **Nguyên tắc:** Tuyệt đối không dùng kỹ thuật nối chuỗi (String Concatenation) dạng `SELECT ... WHERE User = ' " + txtUser.Text + " ' "` vì dễ bị hacker khai thác qua các chuỗi như `' OR '1'='1`.
- **Giải pháp:** 100% câu truy vấn ADO.NET trong dự án đều thông qua đối tượng `SqlParameter` có kiểu dữ liệu rõ ràng, do ADO.NET và SQL Server xử lý biên dịch trước (Pre-compiled Query Plan).
- **Hàm tiện ích chuẩn tại `Db.cs`:**
```csharp
public static SqlParameter P(string name, object value)
{
    return new SqlParameter(name, value ?? DBNull.Value);
}

public static DataTable Query(string sql, params SqlParameter[] ps)
{
    using (var cn = new SqlConnection(ConnStr))
    using (var cmd = new SqlCommand(sql, cn))
    {
        if (ps != null && ps.Length > 0) cmd.Parameters.AddRange(ps);
        var dt = new DataTable();
        new SqlDataAdapter(cmd).Fill(dt);
        return dt;
    }
}
```
- **Kết quả rà soát toàn bộ dự án:** Toàn bộ các file `.aspx.cs` trong thư mục gốc và thư mục `/Admin/` đều tuân thủ nguyên tắc Parameterized Query, không tồn tại bất kỳ câu truy vấn nối chuỗi thô nào.

---

### 2.3. Trụ cột 3: Phòng chống tấn công XSS (Cross-Site Scripting)
- **Nguyên tắc:** Mọi dữ liệu do người dùng nhập hoặc lấy từ cơ sở dữ liệu khi kết xuất ra mã HTML đều phải được mã hóa các ký tự đặc biệt nguy hiểm (`<`, `>`, `&`, `"`, `'`) để ngăn chặn việc chèn mã JavaScript độc hại.
- **Giải pháp áp dụng:**
  1. Sử dụng hàm tiện ích `Db.H(object raw)` gọi `System.Web.HttpUtility.HtmlEncode()` cho toàn bộ các nhãn hiển thị động, tiêu đề phim, tên bắp nước, họ tên khách hàng:
  ```csharp
  public static string H(object raw)
  {
      if (raw == null || raw == DBNull.Value) return "";
      return System.Web.HttpUtility.HtmlEncode(raw.ToString());
  }
  ```
  2. Sử dụng cú pháp kết xuất dữ liệu tự động mã hóa của ASP.NET 4.x: `<%#: Item.TenPhim %>`.

---

### 2.4. Trụ cột 4: Bảo vệ phân hệ Quản trị Admin bằng `AdminPage`
- **Nguy cơ:** Người dùng thông thường hoặc khách vãng lai gõ trực tiếp đường dẫn của trang quản trị trên thanh URL trình duyệt (ví dụ: `http://localhost/Admin/Phim.aspx`).
- **Giải pháp kiến trúc:**
  - Định nghĩa lớp cơ sở `AdminPage` kế thừa `System.Web.UI.Page` tại `App_Code/Db.cs`.
  - Can thiệp vào sự kiện vòng đời sớm nhất `OnInit` của ASP.NET Page Life Cycle để thẩm định quyền:
  ```csharp
  public class AdminPage : System.Web.UI.Page
  {
      protected override void OnInit(EventArgs e)
      {
          base.OnInit(e);
          if (Convert.ToString(Session["quyen"]) != "1")
              Response.Redirect("~/DangNhap.aspx", true);
      }
  }
  ```
  - **Tất cả 5 trang quản trị đều kế thừa từ `AdminPage`:**
    1. `Admin/Phim.aspx.cs` -> `public partial class AdminPhim : AdminPage`
    2. `Admin/SuatChieu.aspx.cs` -> `public partial class AdminSuatChieu : AdminPage`
    3. `Admin/Menus.aspx.cs` -> `public partial class AdminMenus : AdminPage`
    4. `Admin/Don.aspx.cs` -> `public partial class AdminDon : AdminPage`
    5. `Admin/BapNuoc.aspx.cs` -> `public partial class AdminBapNuoc : AdminPage`
  - Nếu khách chưa đăng nhập hoặc đăng nhập tài khoản thường (`Session["quyen"] == "2"`), hệ thống lập tức chặn truy cập và chuyển hướng về trang `~/DangNhap.aspx`.
  - Trên thanh điều hướng `Site.master`, liên kết **Quản trị** được ẩn hoàn toàn (`Visible="false"`), chỉ bật hiển thị khi người dùng đã đăng nhập và có `Session["quyen"] == "1"`.

---

## 3. BẢNG 10 TEST CASES CỐT LÕI VÀ KẾT QUẢ THỰC NGHIỆM

Hệ thống đã trải qua quy trình kiểm thử tự động và thủ công toàn diện trên CSDL Microsoft SQL Server 2022 và nền tảng ASP.NET Web Forms. Kết quả ghi nhận **10/10 Test Cases đều ĐẠT (100%)**.

| Mã TC | Phân hệ / Chức năng | Các bước thực hiện | Dữ liệu đầu vào | Kết quả kỳ vọng | Kết quả thực tế | Trạng thái |
| :---: | :--- | :--- | :--- | :--- | :--- | :---: |
| **TC01** | Đăng nhập Quản trị viên (Admin) | 1. Mở `DangNhap.aspx`<br>2. Nhập tài khoản và mật khẩu<br>3. Bấm "Đăng nhập" | Username: `admin`<br>Password: `123` | Băm SHA-256 so khớp đúng, thiết lập `Session["quyen"]="1"`, chuyển hướng sang `/Admin/Phim.aspx`. | Đăng nhập thành công, menu Topbar hiện nút "Quản trị", chuyển hướng chính xác vào trang quản lý phim. | **PASSED** |
| **TC02** | Đăng ký thành viên mới | 1. Mở `DangKy.aspx`<br>2. Điền tên đăng nhập, họ tên, mật khẩu<br>3. Bấm "Đăng ký tài khoản" | User: `khachmoi`<br>Pass: `123`<br>Họ tên: `Nguyễn Văn Mới` | Lưu bản ghi vào bảng `Acounts` (`Permission=2, Lock=0, Active=1`), mật khẩu băm SHA-256 (64 ký tự), tự động đăng nhập. | Tài khoản được tạo thành công trong `Acounts`, mật khẩu băm đúng 64 ký tự hex, tự động chuyển về trang chủ với phiên đăng nhập. | **PASSED** |
| **TC03** | Hiển thị Menu đa cấp động | 1. Mở trang chủ `Default.aspx`<br>2. Quan sát thanh menu điều hướng ngang | Dữ liệu bảng `Menus` (`Parent=0, Hide=0`) | Hiển thị đầy đủ các mục menu ngang: Trang chủ, Phim, Khuyến mãi, Bắp nước, Vé của tôi sắp xếp theo `OrderKey`. | Menu hiển thị hàng ngang gọn gàng, đọc 100% từ bảng `Menus`, liên kết điều hướng chính xác. | **PASSED** |
| **TC04** | Xem danh sách phim đang chiếu | 1. Mở trang chủ `Default.aspx`<br>2. Xem danh sách phim | Dữ liệu bảng `PageItems` (`ItemType=1, Hide=0`) | Hiển thị danh sách thẻ phim gồm poster, tên phim, năm phát hành, thể loại, thời lượng và nhãn (NEW/HOT/3D). | Danh sách phim tải mượt mà từ SQL Server, hiển thị đầy đủ hình ảnh poster và nhãn đánh dấu trực quan. | **PASSED** |
| **TC05** | Chọn suất chiếu & Sơ đồ ghế | 1. Bấm vào một phim bất kỳ<br>2. Chọn ngày chiếu & khung giờ suất chiếu | Phim: *The Avengers*<br>Suất chiếu: 09:00 (Phòng 1) | Hiển thị thông tin suất chiếu và tải sơ đồ 80 ghế của Phòng chiếu tương ứng, phân loại rõ Thường / VIP / Đôi. | Sơ đồ 80 ghế (8 hàng A-H) tải chính xác theo `MaPhong`, các ghế đã được đặt hiển thị màu đỏ mờ không thể bấm. | **PASSED** |
| **TC06** | Tính tiền ghế Thường, VIP, Đôi | 1. Chọn ghế Thường (A1)<br>2. Chọn ghế VIP (F5)<br>3. Kiểm tra bảng tóm tắt giá vé | Giá gốc suất: 90.000đ<br>Ghế A1 (Thường)<br>Ghế F5 (VIP +20%) | A1 = 90.000đ<br>F5 = 108.000đ<br>Tổng cộng = 198.000đ | Hàm `Db.GiaGhe()` và JavaScript trên client tính toán chính xác tuyệt đối từng loại ghế và tổng tiền tạm tính. | **PASSED** |
| **TC07** | Chống đặt trùng ghế đồng thời | 1. Hai phiên đặt cùng chọn ghế C9 tại cùng một suất chiếu<br>2. Cả 2 cùng bấm "Tiếp tục thanh toán" | Ghế C9<br>Ràng buộc `UNIQUE (MaSuat, MaGhe)` | Giao dịch (Transaction) của người thứ 2 bị `Rollback`, hệ thống bắt mã lỗi SqlException `2627` và báo lỗi thân thiện. | Phiên 1 đặt thành công. Phiên 2 bắt lỗi trùng khóa UNIQUE 2627, báo: *"Có ghế vừa được người khác đặt. Vui lòng chọn lại."* | **PASSED** |
| **TC08** | Thêm bắp nước vào đơn vé | 1. Tại bước thanh toán, chọn Combo bắp nước<br>2. Quan sát bảng tóm tắt chi phí | Combo 1 Bắp + 1 Nước (59.000đ) | Tổng tiền hóa đơn được cộng thêm 59.000đ, chi tiết lưu vào bảng `ChiTietBapNuoc` liên kết `ID_P`. | Bắp nước được tính vào tổng thanh toán, dữ liệu lưu đồng bộ vào `ChiTietBapNuoc` với khóa ngoại chính xác. | **PASSED** |
| **TC09** | Xác nhận thanh toán hóa đơn | 1. Chọn phương thức thanh toán<br>2. Bấm "Thanh toán ngay" | Đơn hàng trạng thái `ChoThanhToan` | `DonDatVe.TrangThai` chuyển thành `DaThanhToan`, chuyển hướng sang trang `DatVeThanhCong.aspx`. | Trạng thái đơn đổi thành `DaThanhToan` ngay lập tức, hiển thị mã đơn và thông tin vé thành công. | **PASSED** |
| **TC10** | Tra cứu lịch sử & Hủy vé | 1. Vào trang `LichSuDat.aspx`<br>2. Tìm đơn đang chờ thanh toán<br>3. Bấm nút "Hủy đơn" | Đơn vé trạng thái `ChoThanhToan` | Đơn chuyển sang `DaHuy`, xóa các bản ghi trong `ChiTietDatVe` để giải phóng ghế cho khách khác đặt. | Đơn chuyển trạng thái `DaHuy`, toàn bộ ghế của đơn được giải phóng ngay lập tức trên sơ đồ phòng chiếu. | **PASSED** |

---

## 4. KẾT LUẬN & ĐÁNH GIÁ NGHIỆM THU

### 4.1. Đánh giá kỹ thuật
1. **Tính tương thích CSDL:** Hệ thống kết hợp nhuần nhuyễn 3 bảng lõi theo đề cương của Thầy (`Acounts, Menus, PageItems`) với các bảng mở rộng của nghiệp vụ rạp chiếu phim (`PhongChieu, SuatChieu, Ghe, DonDatVe, ChiTietDatVe, SanPham, ChiTietBapNuoc`).
2. **Tính toàn vẹn & Hiệu năng:** Sử dụng `SqlTransaction` kết hợp với ràng buộc khóa ngoại và chỉ mục `UNIQUE` bảo đảm tính toán vẹn ACID cho các giao dịch đặt vé song song.
3. **An toàn & Bảo mật:** Đạt chuẩn bảo mật mức ứng dụng với SHA-256, Parameterized Queries, HTML Encoding và cơ chế kiểm soát phiên Session tập trung thông qua `AdminPage`.
4. **Biên dịch mã nguồn:** Đã kiểm tra biên dịch bằng công cụ tiền biên dịch ASP.NET (`aspnet_compiler.exe`), kết quả **0 cảnh báo, 0 lỗi biên dịch (Exit Code 0)**.

### 4.2. Sẵn sàng cho các giai đoạn tiếp theo
- Dự án đã hoàn thành trọn vẹn **Giai đoạn 8**.
- Sẵn sàng chuyển tiếp sang **Giai đoạn 9 (Triển khai IIS & Xuất file sao lưu CSDL `CINEMA.bak`)** và **Giai đoạn 10 (Hoàn thiện Hồ sơ Báo cáo Word & Slide bảo vệ đồ án)**.
