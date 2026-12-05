using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

public partial class _Default : Page
{
    // Hiển thị đầy đủ các sản phẩm phim đang chiếu ra trang chủ
    const int SoPhimBanDau = 12;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (IsPostBack) return;

        string q = Request.QueryString["q"];
        string cat = Request.QueryString["cat"];
        string nhan = Request.QueryString["nhan"];
        string sort = Request.QueryString["sort"];

        if (!string.IsNullOrWhiteSpace(q))
        {
            txtSearch.Text = q.Trim();
            btnReset.Visible = true;
        }
        if (!string.IsNullOrWhiteSpace(sort) && ddlSort.Items.FindByValue(sort) != null)
        {
            ddlSort.SelectedValue = sort;
            btnReset.Visible = true;
        }

        LoadPhim(q, cat, nhan, sort);
    }

    void LoadPhim(string q, string cat, string nhan, string sort)
    {
        string sql = "SELECT * FROM Phim WHERE DangChieu = 1 AND An = 0";
        var ps = new List<SqlParameter>();

        if (!string.IsNullOrWhiteSpace(q))
        {
            sql += " AND (TenPhim LIKE @q OR TheLoai LIKE @q OR DaoDien LIKE @q OR MoTa LIKE @q)";
            ps.Add(Db.P("@q", "%" + q.Trim() + "%"));
        }
        if (!string.IsNullOrWhiteSpace(cat))
        {
            sql += " AND (ThuongHieu LIKE @cat OR TheLoai LIKE @cat)";
            ps.Add(Db.P("@cat", "%" + cat.Trim() + "%"));
        }
        if (!string.IsNullOrWhiteSpace(nhan))
        {
            sql += " AND NhanPhim = @nhan";
            ps.Add(Db.P("@nhan", nhan.Trim()));
        }

        bool hasFilter = !string.IsNullOrWhiteSpace(q) || !string.IsNullOrWhiteSpace(cat) || !string.IsNullOrWhiteSpace(nhan);
        switch (sort)
        {
            case "newest": sql += " ORDER BY NamPhatHanh DESC, MaPhim DESC"; break;
            case "name": sql += " ORDER BY TenPhim ASC"; break;
            case "duration": sql += " ORDER BY ThoiLuong DESC, MaPhim DESC"; break;
            default: sql += hasFilter ? " ORDER BY MaPhim DESC" : " ORDER BY MaPhim ASC"; break;
        }

        DataTable dt = Db.Query(sql, ps.ToArray());

        rptPhim.DataSource = dt;
        rptPhim.DataBind();

        bool hasData = dt.Rows.Count > 0;
        pnlNoResult.Visible = !hasData;

        if (hasFilter)
        {
            pnlMore.Visible = false;
            lblKetQua.Visible = true;
            string tieuDeFilter = !string.IsNullOrWhiteSpace(q) ? ("từ khóa \"" + Db.H(q) + "\"")
                                : !string.IsNullOrWhiteSpace(cat) ? ("thể loại \"" + Db.H(cat) + "\"")
                                : ("nhãn \"" + Db.H(nhan) + "\"");
            lblKetQua.Text = "Tìm thấy <strong>" + dt.Rows.Count + "</strong> phim theo " + tieuDeFilter + ".";
        }
        else
        {
            lblKetQua.Visible = false;
            pnlMore.Visible = dt.Rows.Count > SoPhimBanDau;
        }

        DataTable dtCount = Db.Query("SELECT COUNT(*) FROM Phim WHERE DangChieu = 1 AND An = 0");
        int tongPhim = dtCount.Rows.Count > 0 ? Convert.ToInt32(dtCount.Rows[0][0]) : 0;
        lnkAll.Text = "Tất cả (" + tongPhim + ")";
        litTongPhimNote.Text = tongPhim.ToString();

        HighlightTags(cat, nhan);
    }

    void HighlightTags(string cat, string nhan)
    {
        string c = (cat ?? "").ToLowerInvariant();
        string n = (nhan ?? "").ToUpperInvariant();

        lnkAll.CssClass = (string.IsNullOrEmpty(c) && string.IsNullOrEmpty(n) && string.IsNullOrEmpty(txtSearch.Text)) ? "tag-btn active" : "tag-btn";
        lnkMarvel.CssClass = c.Contains("marvel") ? "tag-btn active" : "tag-btn";
        lnkHot.CssClass = n == "HOT" ? "tag-btn active" : "tag-btn";
        lnk3D.CssClass = n == "3D" ? "tag-btn active" : "tag-btn";
        lnkClassic.CssClass = n == "CLASSIC" ? "tag-btn active" : "tag-btn";
    }

    void RedirectWithFilters()
    {
        var parts = new List<string>();
        string q = (txtSearch.Text ?? "").Trim();
        string cat = Request.QueryString["cat"];
        string nhan = Request.QueryString["nhan"];
        string sort = ddlSort.SelectedValue;

        if (!string.IsNullOrEmpty(q)) parts.Add("q=" + Server.UrlEncode(q));
        if (!string.IsNullOrEmpty(cat)) parts.Add("cat=" + Server.UrlEncode(cat));
        if (!string.IsNullOrEmpty(nhan)) parts.Add("nhan=" + Server.UrlEncode(nhan));
        if (!string.IsNullOrEmpty(sort)) parts.Add("sort=" + Server.UrlEncode(sort));

        string qs = parts.Count > 0 ? ("?" + string.Join("&", parts)) : "";
        Response.Redirect("~/Default.aspx" + qs + "#phim");
    }

    protected void btnSearch_Click(object sender, EventArgs e)
    {
        RedirectWithFilters();
    }

    protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
    {
        RedirectWithFilters();
    }

    protected void btnReset_Click(object sender, EventArgs e)
    {
        Response.Redirect("~/Default.aspx#phim");
    }

    protected string Extra(int index)
    {
        bool hasFilter = !string.IsNullOrEmpty(Request.QueryString["q"]) || 
                         !string.IsNullOrEmpty(Request.QueryString["cat"]) || 
                         !string.IsNullOrEmpty(Request.QueryString["nhan"]);
        if (hasFilter) return "";
        return index >= SoPhimBanDau ? " more" : "";
    }

    protected string PosterStyle(object title, object path)
    {
        string s = Db.PosterPath(Convert.ToString(title), Convert.ToString(path));
        if (string.IsNullOrWhiteSpace(s)) return "";
        return "background-image:url('" + HttpUtility.HtmlAttributeEncode(ResolveUrl(s)) + "')";
    }

    protected string Badge(object nhan)
    {
        string s = Convert.ToString(nhan);
        if (string.IsNullOrWhiteSpace(s)) return "";
        string css = System.Text.RegularExpressions.Regex.Replace(s.ToLowerInvariant(), "[^a-z0-9_-]", "");
        return "<span class='badge b-" + css + "'>" + Db.H(s) + "</span>";
    }
}