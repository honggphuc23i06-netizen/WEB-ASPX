using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;

public partial class _Default : Page
{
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
        using (var db = DbContextHelper.GetContext())
        {
            var baseQuery =
                from p in db.PageItems
                join mp in db.MovieProfiles on p.ID_P equals mp.ID_P
                join m in db.Menus on p.ID_MN equals m.ID_MN into mj
                from m in mj.DefaultIfEmpty()
                where p.ItemType == 1 && (p.Hide == null || p.Hide == false) && mp.DangChieu
                select new
                {
                    MaPhim = (int)p.ID_P,
                    TenPhim = p.Title,
                    TheLoai = m != null ? m.Lable : "",
                    ThuongHieu = mp.ThuongHieu,
                    NhanPhim = mp.NhanPhim,
                    NamPhatHanh = mp.NamPhatHanh,
                    LopPoster = mp.LopPoster,
                    ThoiLuong = mp.ThoiLuong,
                    DaoDien = mp.DaoDien,
                    MoTa = p.Sumary,
                    DoTuoi = mp.DoTuoi,
                    DuongDanPoster = p.Image
                };

            int tongPhim = baseQuery.Count();

            var filtered = baseQuery;
            if (!string.IsNullOrWhiteSpace(q))
            {
                string kw = q.Trim();
                filtered = filtered.Where(x =>
                    (x.TenPhim != null && x.TenPhim.Contains(kw)) ||
                    (x.TheLoai != null && x.TheLoai.Contains(kw)) ||
                    (x.DaoDien != null && x.DaoDien.Contains(kw)) ||
                    (x.MoTa != null && x.MoTa.Contains(kw)));
            }
            if (!string.IsNullOrWhiteSpace(cat))
            {
                string c = cat.Trim();
                filtered = filtered.Where(x =>
                    (x.ThuongHieu != null && x.ThuongHieu.Contains(c)) ||
                    (x.TheLoai != null && x.TheLoai.Contains(c)));
            }
            if (!string.IsNullOrWhiteSpace(nhan))
            {
                string n = nhan.Trim();
                filtered = filtered.Where(x => x.NhanPhim == n);
            }

            bool hasFilter = !string.IsNullOrWhiteSpace(q) || !string.IsNullOrWhiteSpace(cat) || !string.IsNullOrWhiteSpace(nhan);
            switch (sort)
            {
                case "newest":
                    filtered = filtered.OrderByDescending(x => x.NamPhatHanh).ThenByDescending(x => x.MaPhim);
                    break;
                case "name":
                    filtered = filtered.OrderBy(x => x.TenPhim);
                    break;
                case "duration":
                    filtered = filtered.OrderByDescending(x => x.ThoiLuong).ThenByDescending(x => x.MaPhim);
                    break;
                default:
                    filtered = hasFilter ? filtered.OrderByDescending(x => x.MaPhim) : filtered.OrderBy(x => x.MaPhim);
                    break;
            }

            var list = filtered.ToList();

            rptPhim.DataSource = list;
            rptPhim.DataBind();

            pnlNoResult.Visible = list.Count == 0;

            if (hasFilter)
            {
                pnlMore.Visible = false;
                lblKetQua.Visible = true;
                string tieuDeFilter = !string.IsNullOrWhiteSpace(q) ? ("từ khóa \"" + Db.H(q) + "\"")
                                    : !string.IsNullOrWhiteSpace(cat) ? ("thể loại \"" + Db.H(cat) + "\"")
                                    : ("nhãn \"" + Db.H(nhan) + "\"");
                lblKetQua.Text = "Tìm thấy <strong>" + list.Count + "</strong> phim theo " + tieuDeFilter + ".";
            }
            else
            {
                lblKetQua.Visible = false;
                pnlMore.Visible = list.Count > SoPhimBanDau;
            }

            lnkAll.Text = "Tất cả (" + tongPhim + ")";
            litTongPhimNote.Text = tongPhim.ToString();
        }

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
