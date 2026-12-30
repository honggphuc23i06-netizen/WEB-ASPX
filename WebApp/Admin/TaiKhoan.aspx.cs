using System;
using System.Linq;
using System.Web.UI.WebControls;

public partial class AdminTaiKhoan : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Bind();
    }

    void Bind()
    {
        Db.EnsurePhanQuyenMenuSchema();
        string kw = (txtTim.Text ?? "").Trim();

        using (var db = DbContextHelper.GetContext())
        {
            var query = db.Acounts.AsQueryable();
            if (!string.IsNullOrEmpty(kw))
            {
                query = query.Where(a =>
                    a.Username.Contains(kw) ||
                    (a.Fullname != null && a.Fullname.Contains(kw)) ||
                    (a.Email != null && a.Email.Contains(kw)) ||
                    (a.Phone != null && a.Phone.Contains(kw)));
            }

            var accounts = query
                .OrderBy(a => a.Permission ?? 2)
                .ThenByDescending(a => a.CreaDate)
                .Select(a => new
                {
                    a.Username,
                    a.Fullname,
                    a.Email,
                    a.Phone,
                    Permission = (int)(a.Permission ?? 2),
                    BiKhoa = a.Lock ?? false,
                    DiemTichLuy = a.DiemTichLuy ?? 0,
                    HangThanhVien = (a.HangThanhVien == null || a.HangThanhVien == "") ? "Member" : a.HangThanhVien,
                    SoDon = db.DonDatVes.Count(d => d.Username == a.Username && d.TrangThai == "DaThanhToan")
                })
                .ToList();

            int totalAdminMenus = db.Menus.Count(m => m.Pos == 4 && (m.Hide == null || m.Hide == false));

            var viewModels = accounts.Select(a =>
            {
                int allowedAdmin = Db.GetAllowedAdminMenus(a.Username).Count;
                string summary;
                if (allowedAdmin == totalAdminMenus && totalAdminMenus > 0)
                    summary = "Toàn quyền (" + allowedAdmin + "/" + totalAdminMenus + " menu QT)";
                else if (allowedAdmin > 0)
                    summary = "Cấp " + allowedAdmin + "/" + totalAdminMenus + " menu QT";
                else
                    summary = "Chỉ menu Khách hàng";

                return new
                {
                    a.Username,
                    a.Fullname,
                    a.Email,
                    a.Phone,
                    a.Permission,
                    a.BiKhoa,
                    a.DiemTichLuy,
                    a.HangThanhVien,
                    a.SoDon,
                    MenuSummary = summary
                };
            }).ToList();

            rpt.DataSource = viewModels;
            rpt.DataBind();
        }
    }

    protected void btnTim_Click(object sender, EventArgs e) { Bind(); }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        txtTim.Text = "";
        Bind();
    }

    void OpenMenuPermissions(string targetUser)
    {
        Db.EnsurePhanQuyenMenuSchema();
        using (var db = DbContextHelper.GetContext())
        {
            var acc = db.Acounts.FirstOrDefault(a => a.Username == targetUser);
            if (acc == null) return;

            int perm = acc.Permission ?? 2;
            bool isSuper = Db.IsSuperAdmin(targetUser, perm);
            var overrides = Db.GetMenuPermissionOverrides(targetUser);

            hfTargetUser.Value = targetUser;
            litTargetUser.Text = Db.H(targetUser) + " (" + Db.H(acc.Fullname) + ")";

            var adminMenus = db.Menus
                .Where(m => m.Pos == 4 && (m.Hide == null || m.Hide == false))
                .OrderBy(m => m.OrderKey)
                .ToList();

            cblAdminMenus.Items.Clear();
            foreach (var r in adminMenus)
            {
                var item = new ListItem((r.Lable ?? "") + " (" + (r.UrlLink ?? "") + ")", r.ID_MN.ToString());
                if (isSuper)
                    item.Selected = true;
                else if (overrides.ContainsKey(r.ID_MN))
                    item.Selected = overrides[r.ID_MN];
                else
                    item.Selected = (perm == 1);
                cblAdminMenus.Items.Add(item);
            }

            var userMenus = db.Menus
                .Where(m => m.Parent == 0 && m.Pos == 1 && (m.Hide == null || m.Hide == false))
                .OrderBy(m => m.OrderKey)
                .ToList();

            cblUserMenus.Items.Clear();
            foreach (var r in userMenus)
            {
                var item = new ListItem((r.Lable ?? "") + " (" + (r.UrlLink ?? "") + ")", r.ID_MN.ToString());
                item.Selected = Db.IsCustomerMenuAllowed(targetUser, r.ID_MN, overrides);
                cblUserMenus.Items.Add(item);
            }

            pnlPhanQuyen.Visible = true;
            if (isSuper)
            {
                lblMsg.Text = "Lưu ý: Tài khoản quản trị gốc 'admin' luôn giữ toàn quyền tất cả Menu Quản trị để tránh mất quyền truy cập hệ thống.";
                lblMsg.CssClass = "msg full";
            }
            else
            {
                lblMsg.Text = "";
            }
        }
    }

    protected void btnLuuQuyenMenu_Click(object sender, EventArgs e)
    {
        string targetUser = (hfTargetUser.Value ?? "").Trim();
        string currentAdmin = Convert.ToString(Session["user"]);
        if (string.IsNullOrEmpty(targetUser)) return;

        int perm;
        Db.IsAccountActive(targetUser, out perm);
        bool isSuper = Db.IsSuperAdmin(targetUser, perm);

        int adminCount = 0;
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

                    DateTime now = DateTime.Now;
                    foreach (ListItem item in cblAdminMenus.Items)
                    {
                        long idMn = long.Parse(item.Value);
                        bool allow = isSuper ? true : item.Selected;
                        if (allow) adminCount++;
                        db.PhanQuyenMenus.InsertOnSubmit(new PhanQuyenMenu
                        {
                            Username = targetUser,
                            ID_MN = idMn,
                            ChoPhep = allow,
                            NgayCapNhat = now
                        });
                    }

                    foreach (ListItem item in cblUserMenus.Items)
                    {
                        long idMn = long.Parse(item.Value);
                        db.PhanQuyenMenus.InsertOnSubmit(new PhanQuyenMenu
                        {
                            Username = targetUser,
                            ID_MN = idMn,
                            ChoPhep = item.Selected,
                            NgayCapNhat = now
                        });
                    }

                    db.SubmitChanges();
                    tx.Commit();
                }
                catch
                {
                    if (tx.Connection != null) tx.Rollback();
                    throw;
                }
            }
        }

        Db.GhiLogAdmin(currentAdmin, "Phân quyền Menu", "Cập nhật phân quyền từng menu cho tài khoản '" + targetUser + "' (" + adminCount + " menu Quản trị)");
        lblMsg.Text = "✓ Đã lưu phân quyền từng Menu cho tài khoản '" + Db.H(targetUser) + "' thành công!";
        lblMsg.CssClass = "msg full grn";
        pnlPhanQuyen.Visible = false;
        Bind();
    }

    protected void btnResetQuyenMenu_Click(object sender, EventArgs e)
    {
        string targetUser = (hfTargetUser.Value ?? "").Trim();
        string currentAdmin = Convert.ToString(Session["user"]);
        if (string.IsNullOrEmpty(targetUser)) return;

        using (var db = DbContextHelper.GetContext())
        {
            var rows = db.PhanQuyenMenus.Where(p => p.Username == targetUser).ToList();
            if (rows.Count > 0)
            {
                db.PhanQuyenMenus.DeleteAllOnSubmit(rows);
                db.SubmitChanges();
            }
        }

        Db.GhiLogAdmin(currentAdmin, "Đặt lại quyền Menu", "Đặt lại phân quyền menu mặc định cho tài khoản '" + targetUser + "'");
        lblMsg.Text = "✓ Đã đặt lại quyền Menu mặc định theo vai trò cho tài khoản '" + Db.H(targetUser) + "'.";
        lblMsg.CssClass = "msg full grn";
        pnlPhanQuyen.Visible = false;
        Bind();
    }

    protected void btnDongPhanQuyen_Click(object sender, EventArgs e)
    {
        pnlPhanQuyen.Visible = false;
        lblMsg.Text = "";
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string targetUser = Convert.ToString(e.CommandArgument);
        string currentAdmin = Convert.ToString(Session["user"]);

        if (string.IsNullOrEmpty(targetUser)) return;

        if (e.CommandName == "menu")
        {
            OpenMenuPermissions(targetUser);
            return;
        }

        if (string.Equals(targetUser, currentAdmin, StringComparison.OrdinalIgnoreCase))
        {
            lblMsg.Text = "Không thể tự khóa hoặc tự hạ quyền tài khoản Quản trị viên đang đăng nhập!";
            lblMsg.CssClass = "msg full err";
            return;
        }

        using (var db = DbContextHelper.GetContext())
        {
            var acc = db.Acounts.FirstOrDefault(a => a.Username == targetUser);
            if (acc == null) return;

            bool isTargetActiveAdmin = (acc.Permission ?? 2) == 1 && !(acc.Lock ?? false) && (acc.Active ?? true);
            bool hasOtherActiveAdmin = db.Acounts.Any(a =>
                a.Username != targetUser &&
                a.Permission == 1 &&
                (a.Lock == null || a.Lock == false) &&
                (a.Active == null || a.Active == true));

            if (e.CommandName == "lock")
            {
                if (isTargetActiveAdmin && !hasOtherActiveAdmin)
                {
                    lblMsg.Text = "Không thể khóa tài khoản Quản trị viên hoạt động cuối cùng!";
                    lblMsg.CssClass = "msg full err";
                    return;
                }
                acc.Lock = !(acc.Lock ?? false);
                db.SubmitChanges();
                Db.GhiLogAdmin(currentAdmin, "Khóa/Mở tài khoản", "Thay đổi trạng thái khóa của tài khoản: " + targetUser);
                lblMsg.Text = "Đã cập nhật trạng thái khóa cho tài khoản '" + Db.H(targetUser) + "'.";
                lblMsg.CssClass = "msg full grn";
            }
            else if (e.CommandName == "role")
            {
                if (isTargetActiveAdmin && !hasOtherActiveAdmin)
                {
                    lblMsg.Text = "Không thể hạ quyền tài khoản Quản trị viên hoạt động cuối cùng!";
                    lblMsg.CssClass = "msg full err";
                    return;
                }
                acc.Permission = (byte)((acc.Permission ?? 2) == 1 ? 2 : 1);
                db.SubmitChanges();
                Db.GhiLogAdmin(currentAdmin, "Phân quyền tài khoản", "Chuyển đổi quyền Admin/Khách cho tài khoản: " + targetUser);
                lblMsg.Text = "Đã cập nhật quyền hạn cho tài khoản '" + Db.H(targetUser) + "'.";
                lblMsg.CssClass = "msg full grn";
            }
        }

        Bind();
    }
}
