using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;

public partial class DangKy : Page
{
    protected void btnRegister_Click(object sender, EventArgs e)
    {
        string user = txtUser.Text.Trim();
        string hoTen = txtHoTen.Text.Trim();
        string emailOrPhone = txtEmail.Text.Trim();
        string pass = txtPass.Text;
        string confirmPass = txtConfirmPass.Text;

        // 1. Kiểm tra các trường trống
        lblMsg.CssClass = "msg";
        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(emailOrPhone) || string.IsNullOrEmpty(pass))
        {
            lblMsg.Text = "Vui lòng điền đầy đủ tất cả các thông tin.";
            return;
        }

        // 2. Kiểm tra khớp mật khẩu
        if (pass != confirmPass)
        {
            lblMsg.Text = "Mật khẩu nhập lại không khớp.";
            return;
        }

        // 2b. Mật khẩu tối thiểu 6 ký tự (đồng bộ với trang đổi mật khẩu)
        if (pass.Length < 6)
        {
            lblMsg.Text = "Mật khẩu phải có ít nhất 6 ký tự.";
            return;
        }

        // 2c. Kiểm tra định dạng Email hoặc Số điện thoại
        bool isEmail = Regex.IsMatch(emailOrPhone, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        bool isPhone = Regex.IsMatch(emailOrPhone, @"^(0|\+84)\d{8,10}$");
        if (!isEmail && !isPhone)
        {
            lblMsg.Text = "Vui lòng nhập Email hợp lệ (vd: abc@gmail.com) hoặc Số điện thoại hợp lệ (vd: 0912345678).";
            return;
        }

        // 3. Kiểm tra xem TenDangNhap đã tồn tại trong CSDL chưa
        DataTable dtCheck = Db.Query("SELECT TenDangNhap FROM TaiKhoan WHERE TenDangNhap = @u", Db.P("@u", user));
        if (dtCheck.Rows.Count > 0)
        {
            lblMsg.Text = "Tên đăng nhập này đã tồn tại. Vui lòng chọn tên khác.";
            return;
        }

        // 3b. Kiểm tra trùng Email/SĐT
        DataTable dtCheck2 = Db.Query("SELECT TenDangNhap FROM TaiKhoan WHERE Email = @c OR SoDienThoai = @c", Db.P("@c", emailOrPhone));
        if (dtCheck2.Rows.Count > 0)
        {
            lblMsg.Text = "Email / số điện thoại này đã được dùng cho tài khoản khác.";
            return;
        }

        // 4. Phân loại Email hoặc Số điện thoại để lưu vào đúng cột tương ứng
        string emailVal = isEmail ? emailOrPhone : null;
        string phoneVal = isPhone ? emailOrPhone : null;

        try
        {
            // Thêm tài khoản mới với quyền mặc định là 2 (khách hàng theo chuẩn bảng Acounts)
            int rowsAffected = Db.Exec(
                "INSERT INTO TaiKhoan (TenDangNhap, MatKhau, HoTen, QuyenHan, Email, SoDienThoai, HoatDong, NgayTao) " +
                "VALUES (@u, @p, @name, 2, @email, @phone, 1, GETDATE())",
                Db.P("@u", user),
                Db.P("@p", Db.HashMatKhau(pass)),
                Db.P("@name", hoTen),
                Db.P("@email", emailVal ?? (object)DBNull.Value),
                Db.P("@phone", phoneVal ?? (object)DBNull.Value)
            );

            if (rowsAffected > 0)
            {
                // Đăng ký thành công -> Thông báo thành công và chuyển ngay sang trang Đăng nhập
                lblMsg.Text = "Đăng ký tài khoản thành công! Đang chuyển sang trang Đăng nhập...";
                lblMsg.CssClass = "msg ok";

                string targetUrl = ResolveUrl("~/DangNhap.aspx?reg=success&u=" + Server.UrlEncode(user));
                string script = "alert('Đăng ký tài khoản thành công!'); window.location.href = '" + HttpUtility.JavaScriptStringEncode(targetUrl) + "';";
                ClientScript.RegisterStartupScript(this.GetType(), "RegSuccess", script, true);
            }
            else
            {
                lblMsg.Text = "Đăng ký không thành công. Vui lòng thử lại.";
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Loi dang ky tai khoan: " + ex.Message);
            lblMsg.Text = "Không thể hoàn tất đăng ký lúc này. Vui lòng thử lại sau.";
        }
    }
}
