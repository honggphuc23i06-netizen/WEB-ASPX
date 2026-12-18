using System;
using System.Data;
using System.Web.UI.WebControls;

public partial class AdminMenus : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindData();
            LoadParentDropdown();
        }
    }

    void BindData()
    {
        Db.EnsurePhanQuyenMenuSchema();
        DataTable dt = Db.Query("SELECT ID_MN, Parent, Pos, Lable, UrlLink, OrderKey, Hide FROM Menus ORDER BY Pos, Parent, OrderKey");
        rpt.DataSource = dt;
        rpt.DataBind();
    }

    void LoadParentDropdown()
    {
        DataTable roots = Db.Query("SELECT ID_MN, Lable FROM Menus WHERE Parent = 0 AND Pos <> 4 ORDER BY OrderKey");
        ddlParent.Items.Clear();
        ddlParent.Items.Add(new ListItem("-- (0) Menu gốc (Parent = 0) --", "0"));
        foreach (DataRow r in roots.Rows)
        {
            ddlParent.Items.Add(new ListItem("#" + r["ID_MN"] + " - " + Convert.ToString(r["Lable"]), r["ID_MN"].ToString()));
        }
    }

    protected void btnThem_Click(object sender, EventArgs e)
    {
        string lable = (txtLable.Text ?? "").Trim();
        if (string.IsNullOrEmpty(lable))
        {
            lblMsg.Text = "Vui lòng nhập tên danh mục (Lable).";
            lblMsg.CssClass = "msg full err";
            return;
        }

        long parent = 0;
        long.TryParse(ddlParent.SelectedValue, out parent);

        byte pos = 1;
        byte.TryParse(ddlPos.SelectedValue, out pos);

        long order = 1;
        long.TryParse(txtOrder.Text.Trim(), out order);

        string url = (txtUrl.Text ?? "").Trim();
        if (string.IsNullOrEmpty(url)) url = "Default.aspx";
        if (url.StartsWith("javascript:", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("data:", StringComparison.OrdinalIgnoreCase) ||
            url.StartsWith("vbscript:", StringComparison.OrdinalIgnoreCase))
        {
            lblMsg.Text = "Đường dẫn liên kết không hợp lệ.";
            lblMsg.CssClass = "msg full err";
            return;
        }

        string user = Convert.ToString(Session["user"]) ?? "admin";

        long editId;
        if (long.TryParse(hfEditId.Value, out editId) && editId > 0)
        {
            if (parent == editId) parent = 0;
            Db.Exec(
                "UPDATE Menus SET Parent=@p, Pos=@pos, Lable=@l, UrlLink=@u, OrderKey=@ok, UserTest=@ua WHERE ID_MN=@id",
                Db.P("@p", parent), Db.P("@pos", pos), Db.P("@l", lable),
                Db.P("@u", url), Db.P("@ok", order), Db.P("@ua", user), Db.P("@id", editId));

            Db.GhiLogAdmin(user, "Sửa menu", "Cập nhật menu #" + editId + ": " + lable);
            ResetForm();
            lblMsg.Text = "Đã cập nhật danh mục #" + editId + " thành công!";
            lblMsg.CssClass = "msg full grn";
            BindData();
            LoadParentDropdown();
            return;
        }

        Db.Exec(
            "INSERT INTO Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide) " +
            "VALUES (@p, @pos, @l, @u, @ok, @ua, @ua, 0)",
            Db.P("@p", parent),
            Db.P("@pos", pos),
            Db.P("@l", lable),
            Db.P("@u", url),
            Db.P("@ok", order),
            Db.P("@ua", user));

        Db.GhiLogAdmin(user, "Thêm menu", "Thêm danh mục menu: " + lable);
        lblMsg.Text = "Đã thêm danh mục '" + Db.H(lable) + "' vào CSDL thành công!";
        lblMsg.CssClass = "msg full grn";
        ResetForm();

        BindData();
        LoadParentDropdown();
    }

    void ResetForm()
    {
        hfEditId.Value = "";
        litFormTitle.Text = "Thêm Danh mục Menu mới (Bảng Menus)";
        btnThem.Text = "Thêm Menu vào CSDL";
        btnHuySua.Visible = false;
        txtLable.Text = "";
        txtUrl.Text = "";
        txtOrder.Text = "1";
    }

    protected void btnHuySua_Click(object sender, EventArgs e)
    {
        ResetForm();
        lblMsg.Text = "";
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        long id;
        if (!long.TryParse(Convert.ToString(e.CommandArgument), out id)) return;

        if (e.CommandName == "sua")
        {
            DataTable dt = Db.Query("SELECT ID_MN, Parent, Pos, Lable, UrlLink, OrderKey FROM Menus WHERE ID_MN = @id", Db.P("@id", id));
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                hfEditId.Value = id.ToString();
                txtLable.Text = Convert.ToString(r["Lable"]);
                txtUrl.Text = Convert.ToString(r["UrlLink"]);
                txtOrder.Text = Convert.ToString(r["OrderKey"]);
                string pVal = Convert.ToString(r["Parent"]);
                if (ddlParent.Items.FindByValue(pVal) != null) ddlParent.SelectedValue = pVal;
                string posVal = Convert.ToString(r["Pos"]);
                if (ddlPos.Items.FindByValue(posVal) != null) ddlPos.SelectedValue = posVal;

                litFormTitle.Text = "Chỉnh sửa Menu #" + id;
                btnThem.Text = "Lưu cập nhật Menu";
                btnHuySua.Visible = true;
                lblMsg.Text = "Đang chỉnh sửa menu #" + id + ".";
                lblMsg.CssClass = "msg full";
            }
            return;
        }
        else if (e.CommandName == "toggle")
        {
            Db.Exec("UPDATE Menus SET Hide = CASE WHEN Hide = 1 THEN 0 ELSE 1 END WHERE ID_MN = @id",
                Db.P("@id", id));
            lblMsg.Text = "Đã thay đổi trạng thái Ẩn / Hiện của menu #" + id + ".";
            lblMsg.CssClass = "msg full grn";
        }
        else if (e.CommandName == "xoa")
        {
            DataTable dtPos = Db.Query("SELECT Pos FROM Menus WHERE ID_MN = @id", Db.P("@id", id));
            if (dtPos.Rows.Count > 0 && Convert.ToInt32(dtPos.Rows[0]["Pos"]) == 4)
            {
                lblMsg.Text = "Không thể xóa Menu Quản trị hệ thống! Hãy phân quyền theo tài khoản tại mục Tài khoản.";
                lblMsg.CssClass = "msg full err";
                return;
            }

            DataTable checkChild = Db.Query("SELECT COUNT(*) FROM Menus WHERE Parent = @id", Db.P("@id", id));
            int countChild = checkChild.Rows.Count > 0 ? Convert.ToInt32(checkChild.Rows[0][0]) : 0;
            if (countChild > 0)
            {
                lblMsg.Text = "Không thể xóa: Menu này đang chứa các menu con! Vui lòng xóa menu con trước.";
                lblMsg.CssClass = "msg full err";
                return;
            }

            DataTable checkItems = Db.Query("SELECT COUNT(*) FROM PageItems WHERE ID_MN = @id", Db.P("@id", id));
            int countItems = checkItems.Rows.Count > 0 ? Convert.ToInt32(checkItems.Rows[0][0]) : 0;
            if (countItems > 0)
            {
                lblMsg.Text = "Không thể xóa: Menu này đang được gắn với phim hoặc sản phẩm! Hãy ẩn menu thay vì xóa.";
                lblMsg.CssClass = "msg full err";
                return;
            }

            Db.Exec("DELETE FROM Menus WHERE ID_MN = @id", Db.P("@id", id));
            lblMsg.Text = "Đã xóa menu #" + id + " khỏi CSDL thành công.";
            lblMsg.CssClass = "msg full grn";
        }

        BindData();
        LoadParentDropdown();
    }
}
