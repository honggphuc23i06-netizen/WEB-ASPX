using System;
using System.Linq;
using System.Web.UI;

public partial class SiteMaster : MasterPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        bool dangNhap = Session["user"] != null;
        string currentPath = (Request.AppRelativeCurrentExecutionFilePath ?? "") + " " + (Request.CurrentExecutionFilePath ?? "");
        bool isAdminPage = currentPath.IndexOf("/Admin/", StringComparison.OrdinalIgnoreCase) >= 0;

        lnkLogin.Visible = !dangNhap;
        lnkRegister.Visible = !dangNhap;
        lnkLogout.Visible = dangNhap;

        string firstAdminUrl = dangNhap ? Db.FirstAllowedAdminUrl(Convert.ToString(Session["user"])) : null;
        lnkAdmin.Visible = !isAdminPage && !string.IsNullOrEmpty(firstAdminUrl);
        if (!string.IsNullOrEmpty(firstAdminUrl)) lnkAdmin.NavigateUrl = firstAdminUrl;

        if (isAdminPage)
        {
            litNavMenu.Text = "";
        }
        else
        {
            RenderMenu();
        }

        if (dangNhap)
        {
            string tenDangNhap = Convert.ToString(Session["user"]);
            Acount khachHang = null;
            using (var db = DbContextHelper.GetContext())
            {
                khachHang = db.Acounts.FirstOrDefault(a => a.Username == tenDangNhap);
            }

            string hoTen = khachHang == null || string.IsNullOrWhiteSpace(khachHang.Fullname)
                ? Convert.ToString(Session["hoten"])
                : khachHang.Fullname;
            string email = khachHang == null || string.IsNullOrWhiteSpace(khachHang.Email)
                ? "Chưa cập nhật"
                : khachHang.Email;
            string dienThoai = khachHang == null || string.IsNullOrWhiteSpace(khachHang.Phone)
                ? "Chưa cập nhật"
                : khachHang.Phone;
            string ngayTao = khachHang == null || !khachHang.CreaDate.HasValue
                ? "Chưa có thông tin"
                : khachHang.CreaDate.Value.ToString("dd/MM/yyyy");

            litUser.Text =
                "<div class='customer-menu'>" +
                    "<button type='button' class='customer-trigger' aria-expanded='false' aria-controls='customerInfo' onclick='toggleCustomerInfo(event)'>" +
                        "<span class='hello'>Xin chào, " + Db.H(hoTen) + "</span>" +
                        "<span class='customer-avatar' aria-label='Thông tin khách hàng'>" +
                            "<svg viewBox='0 0 24 24' aria-hidden='true'><path d='M12 12a4.25 4.25 0 1 0 0-8.5 4.25 4.25 0 0 0 0 8.5Zm0 2c-4.42 0-8 2.24-8 5v1.5h16V19c0-2.76-3.58-5-8-5Z'/></svg>" +
                        "</span>" +
                    "</button>" +
                    "<section class='customer-popover' id='customerInfo' role='dialog' aria-label='Thông tin khách hàng' hidden>" +
                        "<div class='customer-profile-head'><span class='customer-avatar large' aria-hidden='true'><svg viewBox='0 0 24 24'><path d='M12 12a4.25 4.25 0 1 0 0-8.5 4.25 4.25 0 0 0 0 8.5Zm0 2c-4.42 0-8 2.24-8 5v1.5h16V19c0-2.76-3.58-5-8-5Z'/></svg></span><div><strong>" + Db.H(hoTen) + "</strong><small>Thông tin khách hàng</small></div></div>" +
                        "<div class='customer-details'>" +
                            "<div><span>Tên đăng nhập</span><strong>" + Db.H(tenDangNhap) + "</strong></div>" +
                            "<div><span>Email</span><strong>" + Db.H(email) + "</strong></div>" +
                            "<div><span>Số điện thoại</span><strong>" + Db.H(dienThoai) + "</strong></div>" +
                            "<div><span>Ngày tham gia</span><strong>" + Db.H(ngayTao) + "</strong></div>" +
                        "</div>" +
                        "<a class='customer-bookings' href='" + ResolveUrl("~/TaiKhoan.aspx") + "' style='margin-bottom:8px;background:var(--r);color:#fff;'>👤 Quản lý tài khoản cá nhân <span aria-hidden='true'>→</span></a>" +
                        "<a class='customer-bookings' href='" + ResolveUrl("~/LichSuDat.aspx") + "'>🎟️ Xem vé của tôi <span aria-hidden='true'>→</span></a>" +
                    "</section>" +
                "</div>";
        }
    }

    private void RenderMenu()
    {
        try
        {
            Db.EnsurePhanQuyenMenuSchema();
            string currentUser = Convert.ToString(Session["user"]);
            var overrides = !string.IsNullOrEmpty(currentUser) ? Db.GetMenuPermissionOverrides(currentUser) : null;

            using (var db = DbContextHelper.GetContext())
            {
                var menus = db.Menus
                    .Where(m => m.Parent == 0 && m.Pos == 1 && (m.Hide == null || m.Hide == false))
                    .OrderBy(m => m.OrderKey)
                    .ToList();

                if (menus.Count > 0)
                {
                    var sb = new System.Text.StringBuilder();
                    foreach (var m in menus)
                    {
                        if (!Db.IsCustomerMenuAllowed(currentUser, m.ID_MN, overrides)) continue;

                        string lable = m.Lable ?? "";
                        string rawUrl = m.UrlLink ?? "Default.aspx";
                        string url = FormatUrl(rawUrl);
                        sb.Append("<a href=\"" + System.Web.HttpUtility.HtmlAttributeEncode(url) + "\">" + Db.H(lable) + "</a>");
                    }
                    litNavMenu.Text = sb.ToString();
                    return;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Loi nap Menus tu LINQ: " + ex.Message);
        }

        litNavMenu.Text =
            "<a href='" + ResolveUrl("~/Default.aspx") + "'>Trang chủ</a>" +
            "<a href='" + ResolveUrl("~/Default.aspx#phim") + "'>Phim</a>" +
            "<a href='" + ResolveUrl("~/KhuyenMai.aspx") + "'>Khuyến mãi</a>" +
            "<a href='" + ResolveUrl("~/BapNuoc.aspx") + "'>Bắp nước</a>" +
            "<a href='" + ResolveUrl("~/LichSuDat.aspx") + "'>Vé của tôi</a>";
    }

    private string FormatUrl(string rawUrl)
    {
        if (string.IsNullOrWhiteSpace(rawUrl) || rawUrl == "#") return "#";
        string trimmed = rawUrl.Trim();
        if (trimmed.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("vbscript:", StringComparison.OrdinalIgnoreCase))
            return "#";
        if (trimmed.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
            trimmed.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            return trimmed;
        if (trimmed.StartsWith("~"))
            return ResolveUrl(trimmed);
        if (trimmed.StartsWith("/") && !trimmed.StartsWith("//"))
            return ResolveUrl("~" + trimmed);
        return ResolveUrl("~/" + trimmed.TrimStart('/'));
    }
}
