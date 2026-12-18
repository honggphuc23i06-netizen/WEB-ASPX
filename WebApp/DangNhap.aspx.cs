using System;
using System.Collections.Concurrent;
using System.Data;
using System.Web.UI;

public partial class DangNhap : Page
{
    private class LoginAttempt
    {
        public int FailCount;
        public DateTime? LockedUntil;
    }

    private static readonly ConcurrentDictionary<string, LoginAttempt> _attempts =
        new ConcurrentDictionary<string, LoginAttempt>(StringComparer.OrdinalIgnoreCase);
    private const int MaxFailCount = 5;
    private const int LockMinutes = 5;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            if (Request.QueryString["reg"] == "success")
            {
                lblMsg.Text = "Đăng ký tài khoản thành công! Vui lòng đăng nhập.";
                lblMsg.CssClass = "msg ok";
                if (!string.IsNullOrEmpty(Request.QueryString["u"]))
                {
                    txtUser.Text = Request.QueryString["u"];
                }
            }
        }
    }

    protected void btnLogin_Click(object sender, EventArgs e)
    {
        lblMsg.CssClass = "msg";
        string input = txtUser.Text.Trim();
        string pass = txtPass.Text;

        if (string.IsNullOrEmpty(input) || string.IsNullOrEmpty(pass))
        {
            lblMsg.Text = "Vui lòng nhập đầy đủ thông tin.";
            return;
        }

        string ip = Request.UserHostAddress ?? "local";
        string key = input.ToLowerInvariant() + "|" + ip;
        if (_attempts.Count > 1000)
        {
            foreach (var kv in _attempts)
            {
                if (!kv.Value.LockedUntil.HasValue || kv.Value.LockedUntil.Value <= DateTime.Now)
                {
                    LoginAttempt tmp;
                    _attempts.TryRemove(kv.Key, out tmp);
                }
            }
        }
        LoginAttempt st;
        if (_attempts.TryGetValue(key, out st) && st.LockedUntil.HasValue && st.LockedUntil.Value > DateTime.Now)
        {
            int mins = (int)Math.Ceiling((st.LockedUntil.Value - DateTime.Now).TotalMinutes);
            lblMsg.Text = "Bạn đã nhập sai quá " + MaxFailCount + " lần. Vui lòng thử lại sau khoảng " + Math.Max(1, mins) + " phút.";
            return;
        }

        // Cho phép đăng nhập bằng TenDangNhap hoặc Email/SoDienThoai
        DataTable dt = Db.Query(
            "SELECT Username AS TenDangNhap, Fullname AS HoTen, Permission AS QuyenHan, ISNULL(Lock, 0) AS BiKhoa, ISNULL(Active, 1) AS KichHoat " +
            "FROM dbo.Acounts " +
            "WHERE (Username=@u OR Email=@u OR Phone=@u) AND Password=@p",
            Db.P("@u", input), Db.P("@p", Db.HashMatKhau(pass)));

        if (dt.Rows.Count == 0)
        {
            var cur = _attempts.AddOrUpdate(
                key,
                _ => new LoginAttempt { FailCount = 1 },
                (_, old) =>
                {
                    if (old.LockedUntil.HasValue && old.LockedUntil.Value <= DateTime.Now)
                        return new LoginAttempt { FailCount = 1 };
                    old.FailCount++;
                    if (old.FailCount >= MaxFailCount)
                        old.LockedUntil = DateTime.Now.AddMinutes(LockMinutes);
                    return old;
                });

            if (cur.LockedUntil.HasValue)
                lblMsg.Text = "Sai quá " + MaxFailCount + " lần liên tiếp. Tài khoản tạm khóa đăng nhập trong " + LockMinutes + " phút.";
            else
                lblMsg.Text = "Sai tên đăng nhập hoặc mật khẩu (còn " + (MaxFailCount - cur.FailCount) + " lần thử).";
            return;
        }

        DataRow r = dt.Rows[0];
        if (Convert.ToBoolean(r["BiKhoa"]) || !Convert.ToBoolean(r["KichHoat"]))
        {
            lblMsg.Text = "Tài khoản này đang bị khóa bởi quản trị viên. Vui lòng liên hệ rạp để được hỗ trợ.";
            return;
        }

        LoginAttempt removed;
        _attempts.TryRemove(key, out removed);

        Session.Clear();
        Session["user"] = Convert.ToString(r["TenDangNhap"]);
        Session["hoten"] = Convert.ToString(r["HoTen"]);
        Session["quyen"] = Convert.ToInt32(r["QuyenHan"]);

        string back = Request.QueryString["returnUrl"];
        Uri relUri;
        bool noiBo = !string.IsNullOrEmpty(back)
            && back.StartsWith("/")
            && !back.StartsWith("//")
            && !back.StartsWith("/\\")
            && back.IndexOf('\r') < 0
            && back.IndexOf('\n') < 0
            && Uri.TryCreate(back, UriKind.Relative, out relUri);
        string firstAdmin = Db.FirstAllowedAdminUrl(Convert.ToString(r["TenDangNhap"]));
        if (noiBo) Response.Redirect(back);
        else if (!string.IsNullOrEmpty(firstAdmin)) Response.Redirect(firstAdmin);
        else Response.Redirect("~/Default.aspx");
    }
}