using System;
using System.Data;
using System.Web.UI;

public partial class TaiKhoan : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null)
        {
            Response.Redirect("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true);
            return;
        }

        if (!IsPostBack)
        {
            LoadUserData();
        }
    }

    static string BuildMemberCardNumber(string username)
    {
        string hash = Db.HashMatKhau((username ?? "").ToLowerInvariant());
        uint val = Convert.ToUInt32(hash.Substring(0, 8), 16);
        uint num = (val % 90000000U) + 10000000U;
        return "ZNP-" + num.ToString().Insert(4, "-");
    }

    void LoadUserData()
    {
        string username = Convert.ToString(Session["user"]);
        DataTable dt = Db.Query(
            "SELECT Username, Fullname, Email, Phone, NgaySinh, GioiTinh, DiaChi, DiemTichLuy, HangThanhVien, CreaDate, " +
            "       ISNULL(NotifyVeEmail, 1) AS NotifyVeEmail, ISNULL(NotifyKhuyenMai, 1) AS NotifyKhuyenMai, ISNULL(NotifySinhNhat, 1) AS NotifySinhNhat " +
            "FROM dbo.Acounts WHERE Username=@u",
            Db.P("@u", username));

        if (dt.Rows.Count == 0)
        {
            Response.Redirect("~/DangNhap.aspx", true);
            return;
        }

        DataRow r = dt.Rows[0];
        string hoTen = Convert.ToString(r["Fullname"] ?? "");
        if (string.IsNullOrWhiteSpace(hoTen)) hoTen = username;

        string email = Convert.ToString(r["Email"] ?? "");
        string phone = Convert.ToString(r["Phone"] ?? "");
        string diaChi = Convert.ToString(r["DiaChi"] ?? "");
        string hangThanhVien = Convert.ToString(r["HangThanhVien"] ?? "VIP Member");
        if (string.IsNullOrWhiteSpace(hangThanhVien)) hangThanhVien = "VIP Member";

        int diem = r["DiemTichLuy"] != DBNull.Value ? Convert.ToInt32(r["DiemTichLuy"]) : 0;
        DateTime creaDate = r["CreaDate"] != DBNull.Value ? Convert.ToDateTime(r["CreaDate"]) : DateTime.Now;

        // Điền vào form Profile
        txtHoTen.Text = hoTen;
        txtEmail.Text = email;
        txtPhone.Text = phone;
        txtDiaChi.Text = diaChi;

        if (r["NgaySinh"] != DBNull.Value)
        {
            txtNgaySinh.Text = Convert.ToDateTime(r["NgaySinh"]).ToString("yyyy-MM-dd");
        }

        string gioiTinh = Convert.ToString(r["GioiTinh"] ?? "Nam").Trim();
        if (gioiTinh.Equals("Nữ", StringComparison.OrdinalIgnoreCase))
        {
            rbNu.Checked = true;
            rbNam.Checked = false;
            rbKhac.Checked = false;
        }
        else if (gioiTinh.Equals("Khác", StringComparison.OrdinalIgnoreCase))
        {
            rbKhac.Checked = true;
            rbNam.Checked = false;
            rbNu.Checked = false;
        }
        else
        {
            rbNam.Checked = true;
            rbNu.Checked = false;
            rbKhac.Checked = false;
        }

        // Tạo ký tự Avatar viết tắt
        string initials = GetInitials(hoTen);
        litAvatarInitials.Text = Db.H(initials);
        litTopFullName.Text = Db.H(hoTen);
        litTopBadge.Text = Db.H(hangThanhVien);

        // Tab Thẻ Thành Viên
        litCardTier.Text = Db.H(hangThanhVien.ToUpper());
        litCardNumber.Text = BuildMemberCardNumber(username);
        litCardHolder.Text = Db.H(hoTen.ToUpper());
        litCardSince.Text = creaDate.ToString("MM/yyyy");
        litDiemTichLuy.Text = diem.ToString("N0");

        // Tab Cài đặt thông báo
        chkVeEmail.Checked = Convert.ToBoolean(r["NotifyVeEmail"]);
        chkKhuyenMai.Checked = Convert.ToBoolean(r["NotifyKhuyenMai"]);
        chkSinhNhat.Checked = Convert.ToBoolean(r["NotifySinhNhat"]);

        // Lấy thống kê đơn vé
        DataTable dtDon = Db.Query(
            "SELECT COUNT(DISTINCT d.MaDon) AS TongDon, ISNULL(SUM(d.TongTien), 0) AS TongTien " +
            "FROM dbo.DonDatVe d WHERE d.Username=@u AND d.TrangThai='DaThanhToan'",
            Db.P("@u", username));

        int tongVe = 0;
        long tongTien = 0;
        if (dtDon.Rows.Count > 0)
        {
            tongVe = Convert.ToInt32(dtDon.Rows[0]["TongDon"]);
            tongTien = Convert.ToInt64(dtDon.Rows[0]["TongTien"]);
        }

        litTongVe.Text = tongVe.ToString("N0");
        litTongChiTieu.Text = tongTien.ToString("N0") + " đ";
    }

    string GetInitials(string fullName)
    {
        if (string.IsNullOrWhiteSpace(fullName)) return "Z";
        string[] parts = fullName.Trim().Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length == 1) return parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
        return (parts[0][0].ToString() + parts[parts.Length - 1][0].ToString()).ToUpper();
    }

    protected void btnLuuProfile_Click(object sender, EventArgs e)
    {
        hfActiveTab.Value = "tab-profile";
        string username = Convert.ToString(Session["user"]);

        string hoTen = txtHoTen.Text.Trim();
        if (string.IsNullOrWhiteSpace(hoTen))
        {
            ShowProfileAlert("Vui lòng nhập họ và tên của bạn.", false);
            return;
        }

        string phone = txtPhone.Text.Trim();
        string diaChi = txtDiaChi.Text.Trim();
        string gioiTinh = rbNu.Checked ? "Nữ" : (rbKhac.Checked ? "Khác" : "Nam");

        object ngaySinhVal = DBNull.Value;
        if (!string.IsNullOrWhiteSpace(txtNgaySinh.Text))
        {
            DateTime ns;
            if (DateTime.TryParse(txtNgaySinh.Text, out ns))
            {
                ngaySinhVal = ns.Date;
            }
        }

        // Lưu trực tiếp vào Database
        Db.Exec(
            "UPDATE dbo.Acounts SET Fullname=@ten, Phone=@sdt, NgaySinh=@ns, GioiTinh=@gt, DiaChi=@dc " +
            "WHERE Username=@u",
            Db.P("@ten", hoTen),
            Db.P("@sdt", phone),
            Db.P("@ns", ngaySinhVal),
            Db.P("@gt", gioiTinh),
            Db.P("@dc", diaChi),
            Db.P("@u", username)
        );

        // Cập nhật session tên người dùng
        Session["hoten"] = hoTen;

        // Cập nhật lại UI Header & Avatar
        litAvatarInitials.Text = Db.H(GetInitials(hoTen));
        litTopFullName.Text = Db.H(hoTen);
        litCardHolder.Text = Db.H(hoTen.ToUpper());

        ShowProfileAlert("Đã lưu cập nhật thông tin cá nhân vào cơ sở dữ liệu thành công!", true);
    }

    protected void btnDoiMatKhau_Click(object sender, EventArgs e)
    {
        hfActiveTab.Value = "tab-password";
        string username = Convert.ToString(Session["user"]);

        string mkCu = txtMatKhauCu.Text;
        string mkMoi = txtMatKhauMoi.Text;
        string mkXacNhan = txtMatKhauMoiXacNhan.Text;

        if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi) || string.IsNullOrEmpty(mkXacNhan))
        {
            ShowPasswordAlert("Vui lòng điền đầy đủ mật khẩu hiện tại và mật khẩu mới.", false);
            return;
        }

        if (mkMoi.Length < 6)
        {
            ShowPasswordAlert("Mật khẩu mới phải có ít nhất 6 ký tự.", false);
            return;
        }

        if (mkMoi != mkXacNhan)
        {
            ShowPasswordAlert("Xác nhận mật khẩu mới không trùng khớp.", false);
            return;
        }

        // Kiểm tra mật khẩu cũ trong Database
        DataTable dt = Db.Query("SELECT Password FROM dbo.Acounts WHERE Username=@u", Db.P("@u", username));
        if (dt.Rows.Count == 0)
        {
            ShowPasswordAlert("Tài khoản không tồn tại.", false);
            return;
        }

        string dbPass = Convert.ToString(dt.Rows[0]["Password"] ?? "");
        string hashCu = Db.HashMatKhau(mkCu);

        if (!string.Equals(dbPass, hashCu, StringComparison.OrdinalIgnoreCase))
        {
            ShowPasswordAlert("Mật khẩu hiện tại không chính xác.", false);
            return;
        }

        // Cập nhật mật khẩu băm mới vào DB
        string hashMoi = Db.HashMatKhau(mkMoi);
        Db.Exec("UPDATE dbo.Acounts SET Password=@p WHERE Username=@u", Db.P("@p", hashMoi), Db.P("@u", username));

        txtMatKhauCu.Text = "";
        txtMatKhauMoi.Text = "";
        txtMatKhauMoiXacNhan.Text = "";

        ShowPasswordAlert("Đổi mật khẩu thành công! Mật khẩu mới đã được mã hóa an toàn.", true);
    }

    protected void btnLuuNotify_Click(object sender, EventArgs e)
    {
        hfActiveTab.Value = "tab-notify";
        string username = Convert.ToString(Session["user"]);

        Db.Exec(
            "UPDATE dbo.Acounts SET NotifyVeEmail=@v, NotifyKhuyenMai=@km, NotifySinhNhat=@sn WHERE Username=@u",
            Db.P("@v", chkVeEmail.Checked),
            Db.P("@km", chkKhuyenMai.Checked),
            Db.P("@sn", chkSinhNhat.Checked),
            Db.P("@u", username));

        pnlMsgNotify.Visible = true;
        pnlMsgNotify.CssClass = "alert-box success";
        litMsgNotify.Text = "✅ Đã lưu cấu hình thông báo tài khoản vào cơ sở dữ liệu thành công!";
    }

    void ShowProfileAlert(string msg, bool isSuccess)
    {
        pnlMsgProfile.Visible = true;
        pnlMsgProfile.CssClass = isSuccess ? "alert-box success" : "alert-box error";
        litMsgProfile.Text = (isSuccess ? "✅ " : "⚠️ ") + Db.H(msg);
    }

    void ShowPasswordAlert(string msg, bool isSuccess)
    {
        pnlMsgPassword.Visible = true;
        pnlMsgPassword.CssClass = isSuccess ? "alert-box success" : "alert-box error";
        litMsgPassword.Text = (isSuccess ? "✅ " : "⚠️ ") + Db.H(msg);
    }
}
