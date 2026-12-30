using System;
using System.Linq;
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
        using (var db = DbContextHelper.GetContext())
        {
            var list = db.Menus
                .OrderBy(m => m.Pos)
                .ThenBy(m => m.Parent)
                .ThenBy(m => m.OrderKey)
                .Select(m => new
                {
                    m.ID_MN,
                    Parent = m.Parent ?? 0,
                    Pos = m.Pos ?? 1,
                    m.Lable,
                    m.UrlLink,
                    OrderKey = m.OrderKey ?? 0,
                    Hide = m.Hide ?? false
                })
                .ToList();

            rpt.DataSource = list;
            rpt.DataBind();
        }
    }

    void LoadParentDropdown()
    {
        using (var db = DbContextHelper.GetContext())
        {
            var roots = db.Menus
                .Where(m => m.Parent == 0 && m.Pos != 4)
                .OrderBy(m => m.OrderKey)
                .Select(m => new { m.ID_MN, m.Lable })
                .ToList();

            ddlParent.Items.Clear();
            ddlParent.Items.Add(new ListItem("-- (0) Menu gốc (Parent = 0) --", "0"));
            foreach (var r in roots)
            {
                ddlParent.Items.Add(new ListItem("#" + r.ID_MN + " - " + r.Lable, r.ID_MN.ToString()));
            }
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
            using (var db = DbContextHelper.GetContext())
            {
                var menu = db.Menus.FirstOrDefault(m => m.ID_MN == editId);
                if (menu != null)
                {
                    menu.Parent = parent;
                    menu.Pos = pos;
                    menu.Lable = lable;
                    menu.UrlLink = url;
                    menu.OrderKey = order;
                    menu.UserTest = user;
                    db.SubmitChanges();
                }
            }

            Db.GhiLogAdmin(user, "Sửa menu", "Cập nhật menu #" + editId + ": " + lable);
            ResetForm();
            lblMsg.Text = "Đã cập nhật danh mục #" + editId + " thành công!";
            lblMsg.CssClass = "msg full grn";
            BindData();
            LoadParentDropdown();
            return;
        }

        using (var db = DbContextHelper.GetContext())
        {
            db.Menus.InsertOnSubmit(new Menus
            {
                Parent = parent,
                Pos = pos,
                Lable = lable,
                UrlLink = url,
                OrderKey = order,
                UserAdd = user,
                UserTest = user,
                Hide = false
            });
            db.SubmitChanges();
        }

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
            using (var db = DbContextHelper.GetContext())
            {
                var r = db.Menus.FirstOrDefault(m => m.ID_MN == id);
                if (r != null)
                {
                    hfEditId.Value = id.ToString();
                    txtLable.Text = r.Lable ?? "";
                    txtUrl.Text = r.UrlLink ?? "";
                    txtOrder.Text = (r.OrderKey ?? 0).ToString();
                    string pVal = (r.Parent ?? 0).ToString();
                    if (ddlParent.Items.FindByValue(pVal) != null) ddlParent.SelectedValue = pVal;
                    string posVal = (r.Pos ?? 1).ToString();
                    if (ddlPos.Items.FindByValue(posVal) != null) ddlPos.SelectedValue = posVal;

                    litFormTitle.Text = "Chỉnh sửa Menu #" + id;
                    btnThem.Text = "Lưu cập nhật Menu";
                    btnHuySua.Visible = true;
                    lblMsg.Text = "Đang chỉnh sửa menu #" + id + ".";
                    lblMsg.CssClass = "msg full";
                }
            }
            return;
        }
        else if (e.CommandName == "toggle")
        {
            using (var db = DbContextHelper.GetContext())
            {
                var m = db.Menus.FirstOrDefault(x => x.ID_MN == id);
                if (m != null)
                {
                    m.Hide = !(m.Hide ?? false);
                    db.SubmitChanges();
                }
            }
            lblMsg.Text = "Đã thay đổi trạng thái Ẩn / Hiện của menu #" + id + ".";
            lblMsg.CssClass = "msg full grn";
        }
        else if (e.CommandName == "xoa")
        {
            using (var db = DbContextHelper.GetContext())
            {
                var m = db.Menus.FirstOrDefault(x => x.ID_MN == id);
                if (m != null && m.Pos == 4)
                {
                    lblMsg.Text = "Không thể xóa Menu Quản trị hệ thống! Hãy phân quyền theo tài khoản tại mục Tài khoản.";
                    lblMsg.CssClass = "msg full err";
                    return;
                }

                if (db.Menus.Any(x => x.Parent == id))
                {
                    lblMsg.Text = "Không thể xóa: Menu này đang chứa các menu con! Vui lòng xóa menu con trước.";
                    lblMsg.CssClass = "msg full err";
                    return;
                }

                if (db.PageItems.Any(x => x.ID_MN == id))
                {
                    lblMsg.Text = "Không thể xóa: Menu này đang được gắn với phim hoặc sản phẩm! Hãy ẩn menu thay vì xóa.";
                    lblMsg.CssClass = "msg full err";
                    return;
                }

                if (m != null)
                {
                    db.Menus.DeleteOnSubmit(m);
                    db.SubmitChanges();
                }
            }
            lblMsg.Text = "Đã xóa menu #" + id + " khỏi CSDL thành công.";
            lblMsg.CssClass = "msg full grn";
        }

        BindData();
        LoadParentDropdown();
    }
}
