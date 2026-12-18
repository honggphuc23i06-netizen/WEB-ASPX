using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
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
        string sql =
            "SELECT a.Username, a.Fullname, a.Email, a.Phone, ISNULL(a.Permission, 2) AS Permission, " +
            "       ISNULL(a.Lock, 0) AS BiKhoa, ISNULL(a.DiemTichLuy, 0) AS DiemTichLuy, " +
            "       ISNULL(NULLIF(a.HangThanhVien, N''), N'Member') AS HangThanhVien, " +
            "       (SELECT COUNT(*) FROM dbo.DonDatVe d WHERE d.Username = a.Username AND d.TrangThai = 'DaThanhToan') AS SoDon " +
            "FROM dbo.Acounts a ";

        DataTable dt;
        if (!string.IsNullOrEmpty(kw))
        {
            sql += "WHERE a.Username LIKE @kw OR a.Fullname LIKE @kw OR a.Email LIKE @kw OR a.Phone LIKE @kw ";
            sql += "ORDER BY a.Permission ASC, a.CreaDate DESC";
            dt = Db.Query(sql, Db.P("@kw", "%" + kw + "%"));
        }
        else
        {
            sql += "ORDER BY a.Permission ASC, a.CreaDate DESC";
            dt = Db.Query(sql);
        }

        dt.Columns.Add("MenuSummary", typeof(string));
        int totalAdminMenus = Convert.ToInt32(Db.Query("SELECT COUNT(*) FROM dbo.Menus WHERE Pos = 4 AND Hide = 0").Rows[0][0]);
        foreach (DataRow r in dt.Rows)
        {
            string u = Convert.ToString(r["Username"]);
            int allowedAdmin = Db.GetAllowedAdminMenus(u).Rows.Count;
            if (allowedAdmin == totalAdminMenus && totalAdminMenus > 0)
                r["MenuSummary"] = "Toàn quyền (" + allowedAdmin + "/" + totalAdminMenus + " menu QT)";
            else if (allowedAdmin > 0)
                r["MenuSummary"] = "Cấp " + allowedAdmin + "/" + totalAdminMenus + " menu QT";
            else
                r["MenuSummary"] = "Chỉ menu Khách hàng";
        }

        rpt.DataSource = dt;
        rpt.DataBind();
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
        DataTable dtUser = Db.Query("SELECT Username, Fullname, ISNULL(Permission, 2) AS Permission FROM dbo.Acounts WHERE Username = @u", Db.P("@u", targetUser));
        if (dtUser.Rows.Count == 0) return;

        int perm = Convert.ToInt32(dtUser.Rows[0]["Permission"]);
        bool isSuper = Db.IsSuperAdmin(targetUser, perm);
        var overrides = Db.GetMenuPermissionOverrides(targetUser);

        hfTargetUser.Value = targetUser;
        litTargetUser.Text = Db.H(targetUser) + " (" + Db.H(dtUser.Rows[0]["Fullname"]) + ")";

        // 1. Nạp danh sách Menu Quản trị (Pos = 4)
        DataTable dtAdmin = Db.Query("SELECT ID_MN, Lable, UrlLink FROM dbo.Menus WHERE Pos = 4 AND Hide = 0 ORDER BY OrderKey ASC");
        cblAdminMenus.Items.Clear();
        foreach (DataRow r in dtAdmin.Rows)
        {
            long idMn = Convert.ToInt64(r["ID_MN"]);
            var item = new ListItem(Convert.ToString(r["Lable"]) + " (" + Convert.ToString(r["UrlLink"]) + ")", idMn.ToString());
            if (isSuper)
                item.Selected = true;
            else if (overrides.ContainsKey(idMn))
                item.Selected = overrides[idMn];
            else
                item.Selected = (perm == 1);
            cblAdminMenus.Items.Add(item);
        }

        // 2. Nạp danh sách Menu Khách hàng (Pos = 1)
        DataTable dtUserMenus = Db.Query("SELECT ID_MN, Lable, UrlLink FROM dbo.Menus WHERE Parent = 0 AND Pos = 1 AND Hide = 0 ORDER BY OrderKey ASC");
        cblUserMenus.Items.Clear();
        foreach (DataRow r in dtUserMenus.Rows)
        {
            long idMn = Convert.ToInt64(r["ID_MN"]);
            var item = new ListItem(Convert.ToString(r["Lable"]) + " (" + Convert.ToString(r["UrlLink"]) + ")", idMn.ToString());
            item.Selected = Db.IsCustomerMenuAllowed(targetUser, idMn, overrides);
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

    protected void btnLuuQuyenMenu_Click(object sender, EventArgs e)
    {
        string targetUser = (hfTargetUser.Value ?? "").Trim();
        string currentAdmin = Convert.ToString(Session["user"]);
        if (string.IsNullOrEmpty(targetUser)) return;

        int perm;
        Db.IsAccountActive(targetUser, out perm);
        bool isSuper = Db.IsSuperAdmin(targetUser, perm);

        int adminCount = 0;
        using (var cn = new SqlConnection(Db.ConnStr))
        {
            cn.Open();
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    using (var cmdDel = new SqlCommand("DELETE FROM dbo.PhanQuyenMenu WHERE Username = @u", cn, tx))
                    {
                        cmdDel.Parameters.AddWithValue("@u", targetUser);
                        cmdDel.ExecuteNonQuery();
                    }

                    foreach (ListItem item in cblAdminMenus.Items)
                    {
                        long idMn = long.Parse(item.Value);
                        bool allow = isSuper ? true : item.Selected;
                        if (allow) adminCount++;
                        using (var cmdIns = new SqlCommand(
                            "INSERT INTO dbo.PhanQuyenMenu (Username, ID_MN, ChoPhep, NgayCapNhat) VALUES (@u, @m, @c, GETDATE())", cn, tx))
                        {
                            cmdIns.Parameters.AddWithValue("@u", targetUser);
                            cmdIns.Parameters.AddWithValue("@m", idMn);
                            cmdIns.Parameters.AddWithValue("@c", allow);
                            cmdIns.ExecuteNonQuery();
                        }
                    }

                    foreach (ListItem item in cblUserMenus.Items)
                    {
                        long idMn = long.Parse(item.Value);
                        using (var cmdIns = new SqlCommand(
                            "INSERT INTO dbo.PhanQuyenMenu (Username, ID_MN, ChoPhep, NgayCapNhat) VALUES (@u, @m, @c, GETDATE())", cn, tx))
                        {
                            cmdIns.Parameters.AddWithValue("@u", targetUser);
                            cmdIns.Parameters.AddWithValue("@m", idMn);
                            cmdIns.Parameters.AddWithValue("@c", item.Selected);
                            cmdIns.ExecuteNonQuery();
                        }
                    }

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

        Db.Exec("DELETE FROM dbo.PhanQuyenMenu WHERE Username = @u", Db.P("@u", targetUser));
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

        if (e.CommandName == "lock")
        {
            DataTable dtOther = Db.Query(
                "SELECT COUNT(*) AS Cnt FROM dbo.Acounts WHERE Permission=1 AND ISNULL(Lock,0)=0 AND ISNULL(Active,1)=1 AND Username<>@u",
                Db.P("@u", targetUser));
            DataTable dtTarget = Db.Query(
                "SELECT COUNT(*) AS Cnt FROM dbo.Acounts WHERE Username=@u AND Permission=1 AND ISNULL(Lock,0)=0 AND ISNULL(Active,1)=1",
                Db.P("@u", targetUser));
            if (Convert.ToInt32(dtTarget.Rows[0]["Cnt"]) > 0 && Convert.ToInt32(dtOther.Rows[0]["Cnt"]) == 0)
            {
                lblMsg.Text = "Không thể khóa tài khoản Quản trị viên hoạt động cuối cùng!";
                lblMsg.CssClass = "msg full err";
                return;
            }
            Db.Exec("UPDATE dbo.Acounts SET Lock = CASE WHEN ISNULL(Lock, 0) = 1 THEN 0 ELSE 1 END WHERE Username = @u", Db.P("@u", targetUser));
            Db.GhiLogAdmin(currentAdmin, "Khóa/Mở tài khoản", "Thay đổi trạng thái khóa của tài khoản: " + targetUser);
            lblMsg.Text = "Đã cập nhật trạng thái khóa cho tài khoản '" + Db.H(targetUser) + "'.";
            lblMsg.CssClass = "msg full grn";
        }
        else if (e.CommandName == "role")
        {
            DataTable dtOther = Db.Query(
                "SELECT COUNT(*) AS Cnt FROM dbo.Acounts WHERE Permission=1 AND ISNULL(Lock,0)=0 AND ISNULL(Active,1)=1 AND Username<>@u",
                Db.P("@u", targetUser));
            DataTable dtTarget = Db.Query(
                "SELECT COUNT(*) AS Cnt FROM dbo.Acounts WHERE Username=@u AND Permission=1 AND ISNULL(Lock,0)=0 AND ISNULL(Active,1)=1",
                Db.P("@u", targetUser));
            if (Convert.ToInt32(dtTarget.Rows[0]["Cnt"]) > 0 && Convert.ToInt32(dtOther.Rows[0]["Cnt"]) == 0)
            {
                lblMsg.Text = "Không thể hạ quyền tài khoản Quản trị viên hoạt động cuối cùng!";
                lblMsg.CssClass = "msg full err";
                return;
            }
            Db.Exec("UPDATE dbo.Acounts SET Permission = CASE WHEN ISNULL(Permission, 2) = 1 THEN 2 ELSE 1 END WHERE Username = @u", Db.P("@u", targetUser));
            Db.GhiLogAdmin(currentAdmin, "Phân quyền tài khoản", "Chuyển đổi quyền Admin/Khách cho tài khoản: " + targetUser);
            lblMsg.Text = "Đã cập nhật quyền hạn cho tài khoản '" + Db.H(targetUser) + "'.";
            lblMsg.CssClass = "msg full grn";
        }

        Bind();
    }
}
