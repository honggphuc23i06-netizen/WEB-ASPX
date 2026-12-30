using System;
using System.Collections.Concurrent;
using System.Linq;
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

        string hashed = Db.HashMatKhau(pass);
        Acount acc;
        using (var db = DbContextHelper.GetContext())
        {
            acc = db.Acounts.FirstOrDefault(a =>
                (a.Username == input || a.Email == input || a.Phone == input) &&
                a.Password == hashed);
        }

        if (acc == null)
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

        bool biKhoa = acc.Lock ?? false;
        bool kichHoat = acc.Active ?? true;
        if (biKhoa || !kichHoat)
        {
            lblMsg.Text = "Tài khoản này đang bị khóa bởi quản trị viên. Vui lòng liên hệ rạp để được hỗ trợ.";
            return;
        }

        LoginAttempt removed;
        _attempts.TryRemove(key, out removed);

        Session.Clear();
        Session["user"] = acc.Username;
        Session["hoten"] = acc.Fullname ?? acc.Username;
        Session["quyen"] = (int)(acc.Permission ?? 2);

        string back = Request.QueryString["returnUrl"];
        Uri relUri;
        bool noiBo = !string.IsNullOrEmpty(back)
            && back.StartsWith("/")
            && !back.StartsWith("//")
            && !back.StartsWith("/\\")
            && back.IndexOf('\r') < 0
            && back.IndexOf('\n') < 0
            && Uri.TryCreate(back, UriKind.Relative, out relUri);
        string firstAdmin = Db.FirstAllowedAdminUrl(acc.Username);
        if (noiBo) Response.Redirect(back);
        else if (!string.IsNullOrEmpty(firstAdmin)) Response.Redirect(firstAdmin);
        else Response.Redirect("~/Default.aspx");
    }
}
