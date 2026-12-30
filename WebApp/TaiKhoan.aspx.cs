using System;
using System.Linq;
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
        using (var db = DbContextHelper.GetContext())
        {
            var r = db.Acounts.FirstOrDefault(a => a.Username == username);
            if (r == null)
            {
                Response.Redirect("~/DangNhap.aspx", true);
                return;
            }

            string hoTen = string.IsNullOrWhiteSpace(r.Fullname) ? username : r.Fullname;
            string email = r.Email ?? "";
            string phone = r.Phone ?? "";
            string diaChi = r.DiaChi ?? "";
            string hangThanhVien = string.IsNullOrWhiteSpace(r.HangThanhVien) ? "VIP Member" : r.HangThanhVien;
            int diem = r.DiemTichLuy ?? 0;
            DateTime creaDate = r.CreaDate ?? DateTime.Now;

            txtHoTen.Text = hoTen;
            txtEmail.Text = email;
            txtPhone.Text = phone;
            txtDiaChi.Text = diaChi;

            if (r.NgaySinh.HasValue)
            {
                txtNgaySinh.Text = r.NgaySinh.Value.ToString("yyyy-MM-dd");
            }

            string gioiTinh = (r.GioiTinh ?? "Nam").Trim();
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

            string initials = GetInitials(hoTen);
            litAvatarInitials.Text = Db.H(initials);
            litTopFullName.Text = Db.H(hoTen);
            litTopBadge.Text = Db.H(hangThanhVien);

            litCardTier.Text = Db.H(hangThanhVien.ToUpper());
            litCardNumber.Text = BuildMemberCardNumber(username);
            litCardHolder.Text = Db.H(hoTen.ToUpper());
            litCardSince.Text = creaDate.ToString("MM/yyyy");
            litDiemTichLuy.Text = diem.ToString("N0");

            chkVeEmail.Checked = r.NotifyVeEmail ?? true;
            chkKhuyenMai.Checked = r.NotifyKhuyenMai ?? true;
            chkSinhNhat.Checked = r.NotifySinhNhat ?? true;

            var paidOrders = db.DonDatVes
                .Where(d => d.Username == username && d.TrangThai == "DaThanhToan")
                .Select(d => d.TongTien)
                .ToList();

            int tongVe = paidOrders.Count;
            long tongTien = paidOrders.Sum(t => (long)t);

            litTongVe.Text = tongVe.ToString("N0");
            litTongChiTieu.Text = tongTien.ToString("N0") + " đ";
        }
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

        DateTime? ngaySinhVal = null;
        if (!string.IsNullOrWhiteSpace(txtNgaySinh.Text))
        {
            DateTime ns;
            if (DateTime.TryParse(txtNgaySinh.Text, out ns))
                ngaySinhVal = ns.Date;
        }

        using (var db = DbContextHelper.GetContext())
        {
            var acc = db.Acounts.FirstOrDefault(a => a.Username == username);
            if (acc != null)
            {
                acc.Fullname = hoTen;
                acc.Phone = phone;
                acc.NgaySinh = ngaySinhVal;
                acc.GioiTinh = gioiTinh;
                acc.DiaChi = diaChi;
                db.SubmitChanges();
            }
        }

        Session["hoten"] = hoTen;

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

        using (var db = DbContextHelper.GetContext())
        {
            var acc = db.Acounts.FirstOrDefault(a => a.Username == username);
            if (acc == null)
            {
                ShowPasswordAlert("Tài khoản không tồn tại.", false);
                return;
            }

            string dbPass = acc.Password ?? "";
            string hashCu = Db.HashMatKhau(mkCu);

            if (!string.Equals(dbPass, hashCu, StringComparison.OrdinalIgnoreCase))
            {
                ShowPasswordAlert("Mật khẩu hiện tại không chính xác.", false);
                return;
            }

            acc.Password = Db.HashMatKhau(mkMoi);
            db.SubmitChanges();
        }

        txtMatKhauCu.Text = "";
        txtMatKhauMoi.Text = "";
        txtMatKhauMoiXacNhan.Text = "";

        ShowPasswordAlert("Đổi mật khẩu thành công! Mật khẩu mới đã được mã hóa an toàn.", true);
    }

    protected void btnLuuNotify_Click(object sender, EventArgs e)
    {
        hfActiveTab.Value = "tab-notify";
        string username = Convert.ToString(Session["user"]);

        using (var db = DbContextHelper.GetContext())
        {
            var acc = db.Acounts.FirstOrDefault(a => a.Username == username);
            if (acc != null)
            {
                acc.NotifyVeEmail = chkVeEmail.Checked;
                acc.NotifyKhuyenMai = chkKhuyenMai.Checked;
                acc.NotifySinhNhat = chkSinhNhat.Checked;
                db.SubmitChanges();
            }
        }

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
