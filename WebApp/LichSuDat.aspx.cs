using System;
using System.Data;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class LichSuDat : Page
{
    public int countAll = 0;
    public int countPaid = 0;
    public int countPending = 0;
    public int countCancelled = 0;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null)
        {
            Response.Redirect("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true);
            return;
        }

        if (!IsPostBack)
        {
            Bind();
        }
    }

    public string GetTabClass(string tabKey)
    {
        string currentTab = (Request.QueryString["tab"] ?? "all").ToLower();
        return currentTab == tabKey ? "active" : "";
    }

    public string GetTrangThaiBadge(object tt)
    {
        string s = Convert.ToString(tt);
        if (s == "DaThanhToan")
            return "<span class='badge-status grn'>✓ ĐÃ THANH TOÁN</span>";
        if (s == "ChoThanhToan")
            return "<span class='badge-status yel'>⏳ CHỜ THANH TOÁN</span>";
        if (s == "DaHuy")
            return "<span class='badge-status gry'>✖ ĐÃ HỦY</span>";
        return "<span class='badge-status yel'>" + Db.H(s) + "</span>";
    }

    public string GetFooterNoteClass(object tt)
    {
        string s = Convert.ToString(tt);
        if (s == "DaThanhToan") return "grn";
        if (s == "ChoThanhToan") return "yel";
        return "gry";
    }

    public string GetFooterNoteText(object tt)
    {
        string s = Convert.ToString(tt);
        if (s == "DaThanhToan")
            return "✓ Vé đã được thanh toán thành công. Quý khách vui lòng có mặt tại rạp trước giờ chiếu 15 phút và xuất trình mã QR tại cửa soát vé.";
        if (s == "ChoThanhToan")
            return "⚠️ Đơn vé đang trong thời gian giữ chỗ (15 phút). Vui lòng hoàn tất thanh toán để hệ thống giữ ghế chính thức cho quý khách.";
        return "✖ Đơn vé này đã bị hủy. Ghế ngồi đã được hệ thống giải phóng trở lại sơ đồ phòng chiếu.";
    }

    void Bind()
    {
        Db.GiaiPhongDonQuaHan();
        string user = (string)Session["user"];

        // 1. Thống kê số lượng đơn theo từng trạng thái của người dùng
        DataTable dtCount = Db.Query(
            "SELECT " +
            "  COUNT(*) AS Tong, " +
            "  SUM(CASE WHEN TrangThai='DaThanhToan' THEN 1 ELSE 0 END) AS DaTT, " +
            "  SUM(CASE WHEN TrangThai='ChoThanhToan' THEN 1 ELSE 0 END) AS ChoTT, " +
            "  SUM(CASE WHEN TrangThai='DaHuy' THEN 1 ELSE 0 END) AS DaHuy " +
            "FROM DonDatVe WHERE Username=@u", Db.P("@u", user));

        if (dtCount.Rows.Count > 0)
        {
            DataRow rc = dtCount.Rows[0];
            countAll = rc["Tong"] != DBNull.Value ? Convert.ToInt32(rc["Tong"]) : 0;
            countPaid = rc["DaTT"] != DBNull.Value ? Convert.ToInt32(rc["DaTT"]) : 0;
            countPending = rc["ChoTT"] != DBNull.Value ? Convert.ToInt32(rc["ChoTT"]) : 0;
            countCancelled = rc["DaHuy"] != DBNull.Value ? Convert.ToInt32(rc["DaHuy"]) : 0;
        }

        litCountAll.Text = countAll.ToString();
        litCountPaid.Text = countPaid.ToString();
        litCountPending.Text = countPending.ToString();
        litCountCancelled.Text = countCancelled.ToString();

        // 2. Lọc theo tab đang chọn
        string tab = (Request.QueryString["tab"] ?? "all").ToLower();
        string whereFilter = "WHERE d.Username=@u ";
        if (tab == "paid")
        {
            whereFilter += "AND d.TrangThai='DaThanhToan' ";
        }
        else if (tab == "pending")
        {
            whereFilter += "AND d.TrangThai='ChoThanhToan' ";
        }
        else if (tab == "cancelled")
        {
            whereFilter += "AND d.TrangThai='DaHuy' ";
        }

        // 3. Truy vấn danh sách vé
        string sql =
            "SELECT d.MaDon, d.Username AS TenDangNhap, d.ThoiGianDat, d.TongTien, d.TrangThai, " +
            "p.TenPhim, p.LopPoster, p.TheLoai, p.DuongDanPoster, s.GioBatDau, pc.TenPhong, " +
            "STUFF((SELECT ', ' + g.Hang + CAST(g.SoGhe AS varchar(3)) " +
            "       FROM ChiTietDatVe c JOIN Ghe g ON g.MaGhe = c.MaGhe " +
            "       WHERE c.MaDon = d.MaDon ORDER BY g.Hang, g.SoGhe FOR XML PATH('')), 1, 2, '') AS DanhSachGhe, " +
            "STUFF((SELECT ', ' + CAST(cb.SoLuong AS varchar(3)) + N'x ' + sp.TenSP " +
            "       FROM ChiTietBapNuoc cb JOIN SanPham sp ON sp.MaSP = cb.ID_P " +
            "       WHERE cb.MaDon = d.MaDon ORDER BY cb.MaCTBN FOR XML PATH('')), 1, 2, '') AS DanhSachBapNuoc " +
            "FROM DonDatVe d " +
            "JOIN SuatChieu s ON s.MaSuat = d.MaSuat " +
            "JOIN Phim p ON p.MaPhim = s.ID_P " +
            "JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong " +
            whereFilter +
            "ORDER BY d.MaDon DESC";

        DataTable dt = Db.Query(sql, Db.P("@u", user));
        rpt.DataSource = dt;
        rpt.DataBind();

        pnlEmpty.Visible = dt.Rows.Count == 0;
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int ma;
        if (int.TryParse(Convert.ToString(e.CommandArgument), out ma))
        {
            string user = (string)Session["user"];
            bool ok = Db.XuLyDon(e.CommandName, ma, user);

            if (e.CommandName == "cancel")
            {
                if (ok)
                {
                    lblMsg.Text = "✓ Đã hủy đơn vé #ZNP-" + ma + " thành công. Ghế đã được giải phóng trở lại phòng chiếu!";
                    lblMsg.CssClass = "msg full grn";
                }
                else
                {
                    lblMsg.Text = "⚠️ Không thể hủy đơn vé #ZNP-" + ma + " (đơn đã thanh toán, đã hủy hoặc hết thời gian giữ chỗ).";
                    lblMsg.CssClass = "msg full err";
                }
                lblMsg.Visible = true;
            }
        }
        Bind();
    }
}
