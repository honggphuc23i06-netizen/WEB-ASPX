using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;

public partial class AdminDon : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            Bind();
        }
    }

    void Bind()
    {
        Db.GiaiPhongDonQuaHan();
        string filter = ddlTrangThai.SelectedValue;
        string kw = (txtTimDon.Text ?? "").Trim();

        var conds = new List<string>();
        var ps = new List<SqlParameter>();

        if (!string.IsNullOrEmpty(filter))
        {
            conds.Add("d.TrangThai = @st");
            ps.Add(Db.P("@st", filter));
        }
        if (!string.IsNullOrEmpty(kw))
        {
            int maSo;
            if (int.TryParse(kw.Replace("#", "").Replace("ZNP-", "").Replace("znp-", ""), out maSo))
            {
                conds.Add("(d.MaDon = @ma OR d.Username LIKE @kw OR p.TenPhim LIKE @kw)");
                ps.Add(Db.P("@ma", maSo));
                ps.Add(Db.P("@kw", "%" + kw + "%"));
            }
            else
            {
                conds.Add("(d.Username LIKE @kw OR p.TenPhim LIKE @kw)");
                ps.Add(Db.P("@kw", "%" + kw + "%"));
            }
        }
        DateTime tuNgay, denNgay;
        if (DateTime.TryParse(txtTuNgay.Text, out tuNgay))
        {
            conds.Add("d.ThoiGianDat >= @tu");
            ps.Add(Db.P("@tu", tuNgay.Date));
        }
        if (DateTime.TryParse(txtDenNgay.Text, out denNgay))
        {
            conds.Add("d.ThoiGianDat < @den");
            ps.Add(Db.P("@den", denNgay.Date.AddDays(1)));
        }

        string sql = Db.DonSelect;
        if (conds.Count > 0)
        {
            sql += "WHERE " + string.Join(" AND ", conds) + " ";
        }
        sql += "ORDER BY d.MaDon DESC";

        rpt.DataSource = Db.Query(sql, ps.ToArray());
        rpt.DataBind();
        LoadThongKe();
    }

    protected void btnLoc_Click(object sender, EventArgs e)
    {
        Bind();
    }

    protected void btnResetLoc_Click(object sender, EventArgs e)
    {
        txtTimDon.Text = "";
        txtTuNgay.Text = "";
        txtDenNgay.Text = "";
        ddlTrangThai.SelectedIndex = 0;
        Bind();
    }

    void LoadThongKe()
    {
        DataTable dt = Db.Query(
            "SELECT " +
            "  COUNT(*) AS TongDon, " +
            "  SUM(CASE WHEN TrangThai='DaThanhToan' THEN 1 ELSE 0 END) AS DaThanhToan, " +
            "  SUM(CASE WHEN TrangThai='ChoThanhToan' THEN 1 ELSE 0 END) AS ChoThanhToan, " +
            "  SUM(CASE WHEN TrangThai='DaHuy' THEN 1 ELSE 0 END) AS DaHuy, " +
            "  ISNULL(SUM(CASE WHEN TrangThai='DaThanhToan' THEN TongTien ELSE 0 END), 0) AS DoanhThu " +
            "FROM DonDatVe");
        if (dt.Rows.Count > 0)
        {
            DataRow r = dt.Rows[0];
            lblTongDon.Text = Convert.ToString(r["TongDon"]);
            lblDaTT.Text = Convert.ToString(r["DaThanhToan"]);
            lblChoTT.Text = Convert.ToString(r["ChoThanhToan"]);
            lblDaHuy.Text = Convert.ToString(r["DaHuy"]);
            lblDoanhThu.Text = string.Format("{0:N0}đ", r["DoanhThu"]);
        }
    }

    protected void ddlTrangThai_SelectedIndexChanged(object sender, EventArgs e)
    {
        Bind();
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int ma;
        if (int.TryParse(Convert.ToString(e.CommandArgument), out ma))
        {
            bool ok = Db.XuLyDon(e.CommandName, ma, null);
            string adminUser = Convert.ToString(Session["user"]);
            if (e.CommandName == "pay")
            {
                if (ok)
                {
                    Db.GhiLogAdmin(adminUser, "Duyệt thanh toán", "Xác nhận thanh toán đơn vé #" + ma);
                    lblMsg.Text = "Đã xác nhận thanh toán đơn vé #" + ma + " thành công!";
                    lblMsg.CssClass = "msg full grn";
                }
                else
                {
                    lblMsg.Text = "Không thể xác nhận thanh toán đơn vé #" + ma + " (đơn không còn ở trạng thái Chờ thanh toán).";
                    lblMsg.CssClass = "msg full err";
                }
            }
            else if (e.CommandName == "cancel")
            {
                if (ok)
                {
                    Db.GhiLogAdmin(adminUser, "Hủy đơn vé", "Hủy đơn vé #" + ma + " và giải phóng ghế");
                    lblMsg.Text = "Đã hủy đơn vé #" + ma + " và giải phóng ghế thành công!";
                    lblMsg.CssClass = "msg full grn";
                }
                else
                {
                    lblMsg.Text = "Không thể hủy đơn vé #" + ma + " (đơn không còn ở trạng thái Chờ thanh toán).";
                    lblMsg.CssClass = "msg full err";
                }
            }
        }
        Bind();
    }
}
