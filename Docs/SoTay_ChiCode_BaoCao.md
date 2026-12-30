# SỔ TAY CHI TIẾT TỪNG CÂU LỆNH ĐỂ BÁO CÁO VẤN ĐÁP (ZanepnCinema — 100% LINQ to SQL)

> **Mẹo mở nhanh khi thầy hỏi trên Visual Studio:**
> - Bấm **`Ctrl + T`** (hoặc `Ctrl + ,`) → gõ tên file (VD: `DbContextHelper.cs`, `CINEMA.Extensions.cs`, `Db.cs`, `DangNhap.aspx.cs`, `Admin/Phim.aspx.cs`).
> - Bấm **`Ctrl + G`** → nhập số dòng → nhảy thẳng tới đúng đoạn code để chỉ cho thầy xem.

---

## PHẦN 1: KẾT NỐI & TRUY VẤN CSDL BẰNG LINQ TO SQL

### 1.1. Chuỗi kết nối CSDL (`WebApp/Web.config`, dòng 3–8)
```xml
<connectionStrings>
  <add name="CINEMA"
       connectionString="Data Source=.;Initial Catalog=CINEMA;Integrated Security=True;TrustServerCertificate=True"
       providerName="System.Data.SqlClient" />
  <add name="CINEMAConnectionString"
       connectionString="Data Source=.;Initial Catalog=CINEMA;Integrated Security=True;Encrypt=False"
       providerName="System.Data.SqlClient" />
</connectionStrings>
```
**Giải thích từng thành phần:**
- `name="CINEMA"` / `CINEMAConnectionString`: Tên định danh chuỗi kết nối được `DbContextHelper.GetContext()` đọc từ `ConfigurationManager.ConnectionStrings`.
- `Data Source=.`: Kết nối tới SQL Server chạy trên chính máy hiện tại (`localhost`).
- `Initial Catalog=CINEMA`: Tên cơ sở dữ liệu là `CINEMA`.
- `Integrated Security=True`: Đăng nhập SQL bằng quyền Windows Authentication.

---

### 1.2. Mô hình LINQ to SQL & Khởi tạo DataContext tập trung
Hệ thống truy vấn 100% bằng **LINQ to SQL** thông qua 3 tệp trong `WebApp/App_Code/`:
1. **`CINEMA.designer.cs`**: Sinh từ `Database/LINQ_Model/CINEMA.dbml`, định nghĩa `partial class CINEMADataContext : System.Data.Linq.DataContext` và 11 bảng entity lõi/nghiệp vụ (`Acounts`, `Menus`, `PageItems`, `MovieProfiles`, `ProductConcessions`, `PhongChieus`, `Ghes`, `SuatChieus`, `DonDatVes`, `ChiTietDatVes`, `ChiTietBapNuocs`).
2. **`CINEMA.Extensions.cs`**: Mở rộng `partial class CINEMADataContext`, `partial class Acount`, `partial class DonDatVe` để ánh xạ đầy đủ các cột nâng cấp (`NgaySinh`, `DiemTichLuy`, `HangThanhVien`, `MaCode`, `TienGiam`, `DaCheckIn`, `ThoiGianCheckIn`...) và 4 bảng mở rộng (`MaGiamGias`, `DanhGiaPhims`, `NhatKyAdmins`, `PhanQuyenMenus`).
3. **`DbContextHelper.cs` (dòng 8–18)**:
```csharp
public static class DbContextHelper
{
    public static CINEMADataContext GetContext()
    {
        string connStr = ConfigurationManager.ConnectionStrings["CINEMAConnectionString"] != null
            ? ConfigurationManager.ConnectionStrings["CINEMAConnectionString"].ConnectionString
            : ConfigurationManager.ConnectionStrings["CINEMA"].ConnectionString;

        return new CINEMADataContext(connStr);
    }
}
```
**Giải thích khi thầy hỏi về LINQ to SQL:**
- **Mọi thao tác đọc/ghi CSDL** trên cả 11 trang Khách hàng, 8 trang Admin và lớp `Db.cs` đều bọc trong `using (var db = DbContextHelper.GetContext()) { ... }` để tự động giải phóng kết nối sau khi thực thi.
- **Chống SQL Injection tuyệt đối:** LINQ to SQL tự động biên dịch biểu thức lambda/query (`.Where(...)`, `.FirstOrDefault(...)`, `join ...`) thành câu lệnh SQL có tham số (`@p0`, `@p1`, ...), không bao giờ cộng chuỗi dữ liệu người dùng.
- **Đọc dữ liệu:** Dùng LINQ Query Syntax (`from ... in db.PageItems join ...`) hoặc Method Syntax (`.Where()`, `.OrderBy()`, `.Select()`, `.ToList()`, `.FirstOrDefault()`).
- **Ghi dữ liệu (CRUD):** Dùng `InsertOnSubmit(...)`, cập nhật trực tiếp thuộc tính đối tượng entity, `DeleteOnSubmit(...)` / `DeleteAllOnSubmit(...)`, sau đó gọi **`db.SubmitChanges()`** để lưu xuống SQL Server.

---

### 1.3. Kiến trúc 3 bảng lõi kết hợp bảng mở rộng
- **3 bảng lõi chuẩn đề cương:** `Acounts`, `Menus`, `PageItems`.
- **12 bảng nghiệp vụ mở rộng:** `MovieProfiles` (1–1 với `PageItems` cho phim), `ProductConcessions` (1–1 với `PageItems` cho bắp nước), `PhongChieu`, `Ghe`, `SuatChieu`, `DonDatVe`, `ChiTietDatVe`, `ChiTietBapNuoc`, `MaGiamGia`, `DanhGiaPhim`, `NhatKyAdmin`, `PhanQuyenMenu`.
- Khi truy vấn phim hoặc bắp nước bằng LINQ to SQL, code thực hiện `join` trực tiếp trên các bảng gốc (`db.PageItems` + `db.MovieProfiles` + `db.Menus` hoặc `db.PageItems` + `db.ProductConcessions`), vừa bám sát chuẩn 3 bảng lõi, vừa tường minh kiểu dữ liệu mạnh (strongly-typed).

---

## PHẦN 2: ĐĂNG NHẬP – ĐĂNG KÝ – ĐĂNG XUẤT

### 2.1. Mã hóa mật khẩu bằng SHA-256 (`WebApp/App_Code/Db.cs`, dòng 82–91)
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
- Băm 1 chiều SHA-256 ra chuỗi hex 64 ký tự; không lưu mật khẩu thô trong CSDL.

---

### 2.2. Xử lý Đăng nhập (`WebApp/DangNhap.aspx.cs`)
1. **Chống dò mật khẩu Brute-force:** Dùng `ConcurrentDictionary<string, LoginAttempt> _attempts` khóa tạm 5 phút nếu sai liên tiếp 5 lần trên cặp `tài khoản + IP`.
2. **Truy vấn kiểm tra tài khoản bằng LINQ to SQL:**
```csharp
string hashed = Db.HashMatKhau(pass);
Acount acc;
using (var db = DbContextHelper.GetContext())
{
    acc = db.Acounts.FirstOrDefault(a =>
        (a.Username == input || a.Email == input || a.Phone == input) &&
        a.Password == hashed);
}
```
- Cho phép đăng nhập bằng **Username, Email hoặc Số điện thoại**.
- Kiểm tra `acc.Lock ?? false` và `!(acc.Active ?? true)` để chặn tài khoản bị khóa.
3. **Lưu `Session` & chống Open Redirect:** Lưu `Session["user"]`, `Session["hoten"]`, `Session["quyen"]`; kiểm tra chặt `returnUrl` là đường dẫn nội bộ tương đối trước khi `Response.Redirect`.

---

### 2.3. Đăng ký tài khoản (`WebApp/DangKy.aspx.cs`)
- Kiểm tra hợp lệ: không bỏ trống, khớp mật khẩu xác nhận, tối thiểu 6 ký tự, `Regex` phân loại Email hoặc SĐT Việt Nam.
- Kiểm tra trùng & thêm mới bằng LINQ to SQL:
```csharp
using (var db = DbContextHelper.GetContext())
{
    if (db.Acounts.Any(a => a.Username == user)) { ... return; }
    if (db.Acounts.Any(a => a.Email == emailOrPhone || a.Phone == emailOrPhone)) { ... return; }

    db.Acounts.InsertOnSubmit(new Acount
    {
        Username = user,
        Password = Db.HashMatKhau(pass),
        Fullname = hoTen,
        Permission = 2, // Mặc định Khách hàng
        Email = isEmail ? emailOrPhone : null,
        Phone = isPhone ? emailOrPhone : null,
        Lock = false,
        Active = true,
        CreaDate = DateTime.Now,
        DiemTichLuy = 0,
        HangThanhVien = "Member"
    });
    db.SubmitChanges();
}
```

### 2.4. Đăng xuất (`WebApp/DangXuat.aspx`)
```csharp
Session.Clear();
Session.Abandon();
Response.Redirect("~/Default.aspx");
```

---

## PHẦN 3: PHÂN QUYỀN (CHẶN URL + PHÂN QUYỀN CHI TIẾT TỪNG MENU)

Hệ thống thiết kế **2 tầng phân quyền**:
1. **Theo vai trò** trong `dbo.Acounts` (`Permission = 1`: Admin, `Permission = 2`: Khách hàng).
2. **Chi tiết từng Menu** trong `dbo.PhanQuyenMenu(Username, ID_MN, ChoPhep)` nối với `dbo.Menus` (`Pos = 1`: Menu khách, `Pos = 4`: Menu quản trị).

### 3.1. Lớp cha `AdminPage` chặn truy cập trái phép (`WebApp/App_Code/Db.cs`)
- Cả 8 trang quản trị đều kế thừa `AdminPage`.
- Chặn ngay trong **`OnInit`** (chạy trước `Page_Load` và trước mọi `Button_Click`):
  - Gọi `Db.IsAccountActive(user, out perm)` (truy vấn LINQ `db.Acounts.FirstOrDefault(...)`) kiểm tra tài khoản còn hoạt động và không bị khóa.
  - Gọi `Db.HasAdminMenuAccess(user, currentFile)` kiểm tra quyền đối với đúng file `.aspx` hiện tại qua `Db.GetAllowedAdminMenus(user)` (trả về `List<Menus>`).
  - Gắn `ViewStateUserKey = Session.SessionID` chống tấn công **CSRF**.

### 3.2. Lưu phân quyền từng Menu bằng LINQ Transaction (`WebApp/Admin/TaiKhoan.aspx.cs`)
```csharp
using (var db = DbContextHelper.GetContext())
{
    db.Connection.Open();
    using (var tx = db.Connection.BeginTransaction())
    {
        db.Transaction = tx;
        try
        {
            var oldRows = db.PhanQuyenMenus.Where(p => p.Username == targetUser).ToList();
            if (oldRows.Count > 0)
            {
                db.PhanQuyenMenus.DeleteAllOnSubmit(oldRows);
                db.SubmitChanges();
            }

            foreach (ListItem item in cblAdminMenus.Items)
            {
                db.PhanQuyenMenus.InsertOnSubmit(new PhanQuyenMenu
                {
                    Username = targetUser,
                    ID_MN = long.Parse(item.Value),
                    ChoPhep = isSuper ? true : item.Selected,
                    NgayCapNhat = DateTime.Now
                });
            }
            // Tương tự cho cblUserMenus ...
            db.SubmitChanges();
            tx.Commit();
        }
        catch { if (tx.Connection != null) tx.Rollback(); throw; }
    }
}
```
- **Khóa/Đổi quyền:** Chặn Admin tự khóa/hạ quyền chính mình và chặn khóa/hạ quyền Admin hoạt động cuối cùng bằng `db.Acounts.Any(...)`.
- **Ẩn/hiện Menu động (`WebApp/Site.master.cs`):** `RenderMenu()` truy vấn `db.Menus.Where(m => m.Parent == 0 && m.Pos == 1 && (m.Hide == null || m.Hide == false)).OrderBy(m => m.OrderKey).ToList()` và lọc theo `Db.IsCustomerMenuAllowed(...)`.

---

## PHẦN 4: THÊM – SỬA – XÓA (CRUD) BẰNG LINQ TO SQL

Tất cả các trang CRUD (`Admin/Phim`, `Admin/SuatChieu`, `Admin/BapNuoc`, `Admin/Menus`) đều theo mẫu chuẩn WebForms kết hợp LINQ to SQL (ví dụ điển hình tại **`Admin/Phim.aspx.cs`**):

### 4.1. Đọc danh sách (`Bind`)
```csharp
using (var db = DbContextHelper.GetContext())
{
    var list = (from p in db.PageItems
                join mp in db.MovieProfiles on p.ID_P equals mp.ID_P into mpj
                from mp in mpj.DefaultIfEmpty()
                where p.ItemType == 1
                orderby p.ID_P descending
                select new
                {
                    MaPhim = (int)p.ID_P,
                    TenPhim = p.Title,
                    NamPhatHanh = mp != null ? mp.NamPhatHanh : null,
                    NhanPhim = mp != null ? mp.NhanPhim : "",
                    DoTuoi = mp != null ? mp.DoTuoi : "",
                    An = p.Hide ?? false
                }).ToList();

    rpt.DataSource = list;
    rpt.DataBind();
}
```
- Kiểm tra `if (!IsPostBack) Bind();` trong `Page_Load` để không nạp đè sự kiện nút bấm.

### 4.2. Thêm mới (`InsertOnSubmit`) & Upload ảnh an toàn
- `Db.SaveUploadedImage` kiểm tra dung lượng `<= 2MB`, phần mở rộng (`.jpg/.jpeg/.png/.webp`) và **Magic Bytes** 12 byte đầu file.
- Thêm mới `PageItem` (`ItemType = 1`), gọi `db.SubmitChanges()` để SQL sinh khóa chính `p.ID_P`, sau đó `db.MovieProfiles.InsertOnSubmit(new MovieProfile { ID_P = p.ID_P, ... })` và `db.SubmitChanges()`.

### 4.3. Sửa (`hfEditId`) & Xóa (`DeleteOnSubmit`)
- Khi bấm **Sửa** (`e.CommandName == "sua"`): Truy vấn LINQ theo `ID_P`, nạp dữ liệu lên form, lưu `hfEditId.Value = ma.ToString()`.
- Khi bấm **Lưu cập nhật**: Tìm `PageItem` và `MovieProfile` bằng `FirstOrDefault(...)`, gán giá trị mới, gọi `db.SubmitChanges()` và ghi vết `Db.GhiLogAdmin(...)`.
- Khi bấm **Ẩn/Hiện**: Đảo `p.Hide = !(p.Hide ?? false); db.SubmitChanges();`.
- Khi bấm **Xóa**: Kiểm tra ràng buộc `if (db.SuatChieus.Any(s => s.ID_P == ma)) return;` trước khi gọi `DeleteOnSubmit` cho `MovieProfile` và `PageItem`.

---

## PHẦN 5: CÁC NGHIỆP VỤ TRỌNG TÂM HAY BỊ HỎI NHẤT

### 5.1. Đặt vé + Chống 2 người đặt trùng 1 ghế (`WebApp/PhimChiTiet.aspx.cs`)
```csharp
using (var db = DbContextHelper.GetContext())
{
    db.Connection.Open();
    using (var tx = db.Connection.BeginTransaction())
    {
        db.Transaction = tx;
        try
        {
            // 1. Lấy loại ghế từ db.Ghes và tính lại giá ghế trên Server (chống F12 sửa giá)
            // 2. Lấy giá bắp nước thực tế từ db.PageItems + db.ProductConcessions (ưu tiên GiaKM)
            // 3. Tạo DonDatVe -> db.SubmitChanges() để lấy don.MaDon vừa sinh
            var don = new DonDatVe { Username = user, MaSuat = maSuat, ThoiGianDat = DateTime.Now, TongTien = tongDon, TrangThai = "ChoThanhToan" };
            db.DonDatVes.InsertOnSubmit(don);
            db.SubmitChanges();

            // 4. Lưu ChiTietDatVe (có ràng buộc UNIQUE(MaSuat, MaGhe)) & ChiTietBapNuoc
            ...
            db.SubmitChanges();
            tx.Commit();
        }
        catch (SqlException ex)
        {
            if (tx.Connection != null) tx.Rollback();
            if (ex.Number == 2627 || ex.Number == 2601)
                lblMsg.Text = "⚠️ Ghế vừa được khách hàng khác đặt trước vài giây. Vui lòng chọn ghế khác.";
        }
    }
}
```
- **Transaction đảm bảo tính ACID** khi ghi đồng thời 3 bảng (`DonDatVe`, `ChiTietDatVe`, `ChiTietBapNuoc`).
- Bắt đúng mã lỗi `2627`/`2601` từ ràng buộc `UNIQUE (MaSuat, MaGhe)` để chặn đặt trùng ghế.

### 5.2. Tự động hủy đơn quá 15 phút & giải phóng ghế (`Db.GiaiPhongDonQuaHan`, `Db.cs`)
- Truy vấn `db.DonDatVes.Where(d => d.TrangThai == "ChoThanhToan" && d.ThoiGianDat < DateTime.Now.AddMinutes(-15)).ToList()`.
- Trong `db.Transaction`: chuyển `TrangThai = "DaHuy"`, xóa ghế trong `db.ChiTietDatVes.DeleteAllOnSubmit(...)`, hoàn trả lượt `DaDung` cho các `MaGiamGia` tương ứng rồi `db.SubmitChanges(); tx.Commit();`.

### 5.3. Áp mã Voucher (`ThanhToan.aspx.cs`) & Thanh toán tích điểm (`Db.XuLyDon`, `Db.cs`)
- **Áp mã giảm giá:** Kiểm tra `db.MaGiamGias.FirstOrDefault(v => v.MaCode == code && v.HoatDong && v.HanSuDung >= DateTime.Now && v.DaDung < v.SoLuotToiDa)` trong Transaction; cập nhật `don.MaCode`, `don.TienGiam`, `don.TongTien`, tăng `voucher.DaDung` và `db.SubmitChanges()`.
- **Thanh toán & tích điểm:** Kiểm tra suất chưa qua giờ chiếu (`s.GioBatDau > DateTime.Now`), cập nhật `don.TrangThai = "DaThanhToan"`, cộng phí dịch vụ `10.000đ`, cộng `DiemTichLuy` (`10.000đ = 1 điểm`) và tự nâng hạng (`Member → Silver → Gold → VIP Member`) trên entity `Acount`.

### 5.4. Kiểm tra trùng giờ phòng chiếu (`Admin/SuatChieu.aspx.cs`)
- Truy vấn các suất hiện có trong cùng phòng chiếu (`db.SuatChieus` join `db.MovieProfiles`) và kiểm tra điều kiện giao khoảng thời gian có tính thêm 15 phút dọn phòng:
  `x.GioBatDau < ketThucMoi && x.GioBatDau.AddMinutes((x.ThoiLuong ?? 120) + 15) > gioBatDau`.
- Chặn sửa/xóa suất chiếu nếu `db.ChiTietDatVes.Any(c => c.MaSuat == id)` hoặc `db.DonDatVes.Any(...)`.

### 5.5. Soát vé QR chống quét 2 lần (`Admin/SoatVe.aspx.cs`)
- `ParseMaDon` tách số đơn bằng `Regex`.
- Kiểm tra `TrangThai == "DaThanhToan"`, `!DaCheckIn`, và chưa quá giờ chiếu quá 3 tiếng; sau đó cập nhật `don.DaCheckIn = true; don.ThoiGianCheckIn = DateTime.Now; db.SubmitChanges();` và ghi `NhatKyAdmin`.

### 5.6. Tìm kiếm, Thống kê KPI & Xuất Excel CSV
- **Tìm kiếm & Sắp xếp (`Default.aspx.cs`):** Xây dựng truy vấn LINQ động với `.Where(...)` (`.Contains(...)`) và `switch (sort)` (`.OrderByDescending(...)` / `.OrderBy(...)`).
- **Thống kê KPI & Xuất CSV (`Admin/ThongKe.aspx.cs`):** Tổng hợp doanh thu vé, bắp nước, Top 6 phim, doanh thu 7 ngày gần nhất và tỷ lệ lấp đầy ghế bằng LINQ `.GroupBy(...)`, `.Sum(...)`, `.Count(...)`. Xuất CSV kèm UTF-8 BOM và chống CSV Formula Injection.
- **Nhật ký quản trị (`Db.GhiLogAdmin`):** Ghi vết mọi thao tác Admin vào `db.NhatKyAdmins` bằng `InsertOnSubmit` + `SubmitChanges`.
