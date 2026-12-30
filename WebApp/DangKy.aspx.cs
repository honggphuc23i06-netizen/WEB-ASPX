using System;
using System.Linq;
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

        lblMsg.CssClass = "msg";
        if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(hoTen) || string.IsNullOrEmpty(emailOrPhone) || string.IsNullOrEmpty(pass))
        {
            lblMsg.Text = "Vui lòng điền đầy đủ tất cả các thông tin.";
            return;
        }

        if (pass != confirmPass)
        {
            lblMsg.Text = "Mật khẩu nhập lại không khớp.";
            return;
        }

        if (pass.Length < 6)
        {
            lblMsg.Text = "Mật khẩu phải có ít nhất 6 ký tự.";
            return;
        }

        bool isEmail = Regex.IsMatch(emailOrPhone, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        bool isPhone = Regex.IsMatch(emailOrPhone, @"^(0|\+84)\d{8,10}$");
        if (!isEmail && !isPhone)
        {
            lblMsg.Text = "Vui lòng nhập Email hợp lệ (vd: abc@gmail.com) hoặc Số điện thoại hợp lệ (vd: 0912345678).";
            return;
        }

        try
        {
            using (var db = DbContextHelper.GetContext())
            {
                if (db.Acounts.Any(a => a.Username == user))
                {
                    lblMsg.Text = "Tên đăng nhập này đã tồn tại. Vui lòng chọn tên khác.";
                    return;
                }

                if (db.Acounts.Any(a => a.Email == emailOrPhone || a.Phone == emailOrPhone))
                {
                    lblMsg.Text = "Email / số điện thoại này đã được dùng cho tài khoản khác.";
                    return;
                }

                db.Acounts.InsertOnSubmit(new Acount
                {
                    Username = user,
                    Password = Db.HashMatKhau(pass),
                    Fullname = hoTen,
                    Permission = 2,
                    Email = isEmail ? emailOrPhone : null,
                    Phone = isPhone ? emailOrPhone : null,
                    Lock = false,
                    Active = true,
                    CreaDate = DateTime.Now,
                    DiemTichLuy = 0,
                    HangThanhVien = "Member",
                    NotifyVeEmail = true,
                    NotifyKhuyenMai = true,
                    NotifySinhNhat = true
                });
                db.SubmitChanges();
            }

            lblMsg.Text = "Đăng ký tài khoản thành công! Đang chuyển sang trang Đăng nhập...";
            lblMsg.CssClass = "msg ok";

            string targetUrl = ResolveUrl("~/DangNhap.aspx?reg=success&u=" + Server.UrlEncode(user));
            string script = "alert('Đăng ký tài khoản thành công!'); window.location.href = '" + HttpUtility.JavaScriptStringEncode(targetUrl) + "';";
            ClientScript.RegisterStartupScript(this.GetType(), "RegSuccess", script, true);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Loi dang ky tai khoan: " + ex.Message);
            lblMsg.Text = "Không thể hoàn tất đăng ký lúc này. Vui lòng thử lại sau.";
        }
    }
}
