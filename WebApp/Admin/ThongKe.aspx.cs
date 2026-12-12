using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;

public partial class AdminThongKe : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadDashboard();
        }
    }

    string BuildDateWhere(string col, List<SqlParameter> ps)
    {
        var conds = new List<string>();
        DateTime tu, den;
        if (DateTime.TryParse(txtTuNgay.Text, out tu))
        {
            conds.Add(col + " >= @tu");
            ps.Add(Db.P("@tu", tu.Date));
        }
        if (DateTime.TryParse(txtDenNgay.Text, out den))
        {
            conds.Add(col + " < @den");
            ps.Add(Db.P("@den", den.Date.AddDays(1)));
        }
        return conds.Count > 0 ? " AND " + string.Join(" AND ", conds) : "";
    }

    void LoadDashboard()
    {
        Db.GiaiPhongDonQuaHan();

        // 1. KPI tổng hợp
        var psKpi = new List<SqlParameter>();
        string dateCond = BuildDateWhere("d.ThoiGianDat", psKpi);

        DataTable dtKpi = Db.Query(
            "SELECT " +
            "  ISNULL(SUM(d.TongTien), 0) AS TongDoanhThu, " +
            "  ISNULL((SELECT SUM(c.GiaVe) FROM ChiTietDatVe c JOIN DonDatVe d2 ON d2.MaDon=c.MaDon WHERE d2.TrangThai='DaThanhToan'" + dateCond.Replace("d.", "d2.") + "), 0) AS DoanhThuVe, " +
            "  ISNULL((SELECT SUM(cb.SoLuong * cb.DonGia) FROM ChiTietBapNuoc cb JOIN DonDatVe d3 ON d3.MaDon=cb.MaDon WHERE d3.TrangThai='DaThanhToan'" + dateCond.Replace("d.", "d3.") + "), 0) AS DoanhThuBap, " +
            "  ISNULL((SELECT COUNT(*) FROM ChiTietDatVe c JOIN DonDatVe d4 ON d4.MaDon=c.MaDon WHERE d4.TrangThai='DaThanhToan'" + dateCond.Replace("d.", "d4.") + "), 0) AS TongVe " +
            "FROM DonDatVe d WHERE d.TrangThai='DaThanhToan'" + dateCond,
            psKpi.ToArray());

        int tongVe = 0;
        if (dtKpi.Rows.Count > 0)
        {
            DataRow r = dtKpi.Rows[0];
            litTongDoanhThu.Text = string.Format("{0:N0}đ", r["TongDoanhThu"]);
            litDoanhThuVe.Text = string.Format("{0:N0}đ", r["DoanhThuVe"]);
            litDoanhThuBap.Text = string.Format("{0:N0}đ", r["DoanhThuBap"]);
            tongVe = Convert.ToInt32(r["TongVe"]);
            litTongVe.Text = tongVe.ToString("N0") + " vé";
        }

        DataTable dtUsers = Db.Query("SELECT COUNT(*) FROM dbo.Acounts WHERE Permission = 2");
        litTongKhach.Text = (dtUsers.Rows.Count > 0 ? Convert.ToInt32(dtUsers.Rows[0][0]) : 0).ToString("N0");

        var psCap = new List<SqlParameter>();
        string dateCondCap = BuildDateWhere("s.GioBatDau", psCap);
        DataTable dtCap = Db.Query(
            "SELECT ISNULL(SUM(ISNULL(NULLIF(pc.SucChua, 0), 80)), 0) " +
            "FROM dbo.SuatChieu s " +
            "LEFT JOIN (SELECT MaPhong, COUNT(*) AS SucChua FROM dbo.Ghe GROUP BY MaPhong) pc ON pc.MaPhong = s.MaPhong " +
            "WHERE 1=1" + dateCondCap,
            psCap.ToArray());
        int tongSucChua = dtCap.Rows.Count > 0 ? Convert.ToInt32(dtCap.Rows[0][0]) : 0;
        double tyLe = tongSucChua > 0 ? Math.Min(100.0, tongVe * 100.0 / tongSucChua) : 0;
        litTyLeLapDay.Text = tyLe.ToString("0.0") + "%";

        // 2. Biểu đồ Top Phim
        var psPhim = new List<SqlParameter>();
        string dateCondPhim = BuildDateWhere("d.ThoiGianDat", psPhim);
        DataTable dtPhim = Db.Query(
            "SELECT TOP 6 p.TenPhim, COUNT(DISTINCT d.MaDon) AS SoDon, ISNULL(SUM(d.TongTien), 0) AS DoanhThu " +
            "FROM DonDatVe d JOIN SuatChieu s ON s.MaSuat=d.MaSuat JOIN Phim p ON p.MaPhim=s.ID_P " +
            "WHERE d.TrangThai='DaThanhToan'" + dateCondPhim + " " +
            "GROUP BY p.TenPhim ORDER BY DoanhThu DESC",
            psPhim.ToArray());

        litChartPhim.Text = RenderBarChart(dtPhim, "TenPhim", "DoanhThu", "SoDon", "đơn", "#e50914");

        // 3. Biểu đồ Doanh thu theo ngày
        var psNgay = new List<SqlParameter>();
        string dateCondNgay = BuildDateWhere("d.ThoiGianDat", psNgay);
        DataTable dtNgay = Db.Query(
            "SELECT TOP 7 CONVERT(varchar(10), d.ThoiGianDat, 103) AS Ngay, COUNT(*) AS SoDon, ISNULL(SUM(d.TongTien), 0) AS DoanhThu " +
            "FROM DonDatVe d WHERE d.TrangThai='DaThanhToan'" + dateCondNgay + " " +
            "GROUP BY CONVERT(varchar(10), d.ThoiGianDat, 103), CAST(d.ThoiGianDat AS date) " +
            "ORDER BY CAST(d.ThoiGianDat AS date) DESC",
            psNgay.ToArray());

        litChartNgay.Text = RenderBarChart(dtNgay, "Ngay", "DoanhThu", "SoDon", "đơn", "#3b82f6");

        // 4. Nhật ký Admin
        try
        {
            DataTable dtLog = Db.Query("SELECT TOP 20 ThoiGian, Username, HanhDong, ChiTiet FROM dbo.NhatKyAdmin ORDER BY MaLog DESC");
            rptLog.DataSource = dtLog;
            rptLog.DataBind();
            litLogEmpty.Text = dtLog.Rows.Count == 0
                ? "<p class='muted' style='margin-top:10px;'>Chưa có nhật ký thao tác quản trị nào.</p>"
                : "";
        }
        catch
        {
            litLogEmpty.Text = "<p class='muted'>Chưa khởi tạo bảng NhatKyAdmin.</p>";
        }
    }

    string RenderBarChart(DataTable dt, string labelCol, string valCol, string subCol, string subUnit, string color)
    {
        if (dt.Rows.Count == 0)
            return "<p class='muted'>Chưa có dữ liệu doanh thu trong khoảng thời gian này.</p>";

        long maxVal = 1;
        foreach (DataRow r in dt.Rows)
        {
            long v = Convert.ToInt64(r[valCol]);
            if (v > maxVal) maxVal = v;
        }

        var sb = new StringBuilder();
        foreach (DataRow r in dt.Rows)
        {
            long v = Convert.ToInt64(r[valCol]);
            int pct = (int)Math.Max(4, Math.Round(v * 100.0 / maxVal));
            sb.Append("<div style='margin-bottom:12px;'>");
            sb.Append("<div style='display:flex; justify-content:space-between; font-size:13px; margin-bottom:4px;'>");
            sb.Append("<span><b>" + Db.H(r[labelCol]) + "</b> <span class='muted'>(" + r[subCol] + " " + subUnit + ")</span></span>");
            sb.Append("<strong style='color:" + color + ";'>" + v.ToString("N0") + "đ</strong>");
            sb.Append("</div>");
            sb.Append("<div style='height:10px; background:var(--card2); border-radius:999px; overflow:hidden;'>");
            sb.Append("<div style='height:100%; width:" + pct + "%; background:" + color + "; border-radius:999px;'></div>");
            sb.Append("</div></div>");
        }
        return sb.ToString();
    }

    protected void btnLoc_Click(object sender, EventArgs e)
    {
        LoadDashboard();
    }

    protected void btnExportCsv_Click(object sender, EventArgs e)
    {
        var ps = new List<SqlParameter>();
        string cond = BuildDateWhere("d.ThoiGianDat", ps);
        string sql = Db.DonSelect + "WHERE 1=1" + cond + " ORDER BY d.MaDon DESC";
        DataTable dt = Db.Query(sql, ps.ToArray());

        var sb = new StringBuilder();
        sb.AppendLine("MaDon,KhachHang,ThoiGianDat,TenPhim,PhongChieu,GioBatDau,GheNgoi,BapNuoc,TongTien,TrangThai");
        foreach (DataRow r in dt.Rows)
        {
            sb.AppendLine(string.Join(",",
                Csv(r["MaDon"]),
                Csv(r["TenDangNhap"]),
                Csv(r["ThoiGianDat"] == DBNull.Value ? "" : Convert.ToDateTime(r["ThoiGianDat"]).ToString("dd/MM/yyyy HH:mm")),
                Csv(r["TenPhim"]),
                Csv(r["TenPhong"]),
                Csv(r["GioBatDau"] == DBNull.Value ? "" : Convert.ToDateTime(r["GioBatDau"]).ToString("dd/MM/yyyy HH:mm")),
                Csv(r["DanhSachGhe"]),
                Csv(r["DanhSachBapNuoc"]),
                Csv(r["TongTien"]),
                Csv(Db.TrangThaiText(r["TrangThai"]))));
        }

        Db.GhiLogAdmin(Convert.ToString(Session["user"]), "Xuất báo cáo", "Xuất file CSV danh sách " + dt.Rows.Count + " đơn vé");

        Response.Clear();
        Response.ContentType = "text/csv; charset=utf-8";
        Response.AddHeader("Content-Disposition", "attachment; filename=BaoCao_DoanhThu_ZanepnCinema_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".csv");
        byte[] bom = Encoding.UTF8.GetPreamble();
        Response.BinaryWrite(bom);
        Response.Write(sb.ToString());
        Response.End();
    }

    static string Csv(object o)
    {
        string s = Convert.ToString(o ?? "");
        if (s.Length > 0 && (s[0] == '=' || s[0] == '+' || s[0] == '-' || s[0] == '@' || s[0] == '\t' || s[0] == '\r'))
            s = "'" + s;
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }
}
