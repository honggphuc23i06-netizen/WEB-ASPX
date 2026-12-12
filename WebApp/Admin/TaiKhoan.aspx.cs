using System;
using System.Data;
using System.Web.UI.WebControls;

public partial class AdminTaiKhoan : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Bind();
    }

    void Bind()
    {
        string kw = (txtTim.Text ?? "").Trim();
        string sql =
            "SELECT a.Username, a.Fullname, a.Email, a.Phone, ISNULL(a.Permission, 2) AS Permission, " +
            "       ISNULL(a.Lock, 0) AS BiKhoa, ISNULL(a.DiemTichLuy, 0) AS DiemTichLuy, " +
            "       ISNULL(NULLIF(a.HangThanhVien, N''), N'Member') AS HangThanhVien, " +
            "       (SELECT COUNT(*) FROM dbo.DonDatVe d WHERE d.Username = a.Username AND d.TrangThai = 'DaThanhToan') AS SoDon " +
            "FROM dbo.Acounts a ";

        if (!string.IsNullOrEmpty(kw))
        {
            sql += "WHERE a.Username LIKE @kw OR a.Fullname LIKE @kw OR a.Email LIKE @kw OR a.Phone LIKE @kw ";
            sql += "ORDER BY a.Permission ASC, a.CreaDate DESC";
            rpt.DataSource = Db.Query(sql, Db.P("@kw", "%" + kw + "%"));
        }
        else
        {
            sql += "ORDER BY a.Permission ASC, a.CreaDate DESC";
            rpt.DataSource = Db.Query(sql);
        }
        rpt.DataBind();
    }

    protected void btnTim_Click(object sender, EventArgs e) { Bind(); }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        txtTim.Text = "";
        Bind();
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        string targetUser = Convert.ToString(e.CommandArgument);
        string currentAdmin = Convert.ToString(Session["user"]);

        if (string.IsNullOrEmpty(targetUser)) return;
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
