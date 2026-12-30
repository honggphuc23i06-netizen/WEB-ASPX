using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public partial class AdminThongKe : AdminPage
{
    class ChartItem
    {
        public string Label { get; set; }
        public long Value { get; set; }
        public int SubCount { get; set; }
    }

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadDashboard();
        }
    }

    void ParseDateRange(out DateTime? tu, out DateTime? denExclusive)
    {
        tu = null;
        denExclusive = null;
        DateTime t, d;
        if (DateTime.TryParse(txtTuNgay.Text, out t)) tu = t.Date;
        if (DateTime.TryParse(txtDenNgay.Text, out d)) denExclusive = d.Date.AddDays(1);
    }

    void LoadDashboard()
    {
        Db.GiaiPhongDonQuaHan();

        DateTime? tu, denEx;
        ParseDateRange(out tu, out denEx);

        using (var db = DbContextHelper.GetContext())
        {
            // 1. KPI tổng hợp bằng LINQ to SQL
            var paidOrdersQuery = db.DonDatVes.Where(d => d.TrangThai == "DaThanhToan");
            if (tu.HasValue) paidOrdersQuery = paidOrdersQuery.Where(d => d.ThoiGianDat >= tu.Value);
            if (denEx.HasValue) paidOrdersQuery = paidOrdersQuery.Where(d => d.ThoiGianDat < denEx.Value);

            var paidOrders = paidOrdersQuery.Select(d => new { d.MaDon, d.TongTien, d.ThoiGianDat, d.MaSuat }).ToList();
            var paidIds = paidOrders.Select(d => d.MaDon).ToList();

            long tongDoanhThu = paidOrders.Sum(d => (long)d.TongTien);

            long doanhThuVe = 0;
            int tongVe = 0;
            long doanhThuBap = 0;
            if (paidIds.Count > 0)
            {
                var veList = db.ChiTietDatVes
                    .Where(c => paidIds.Contains(c.MaDon))
                    .Select(c => c.GiaVe)
                    .ToList();
                tongVe = veList.Count;
                doanhThuVe = veList.Sum(g => (long)g);

                doanhThuBap = db.ChiTietBapNuocs
                    .Where(cb => paidIds.Contains(cb.MaDon))
                    .Select(cb => (long)cb.SoLuong * cb.DonGia)
                    .ToList()
                    .Sum();
            }

            litTongDoanhThu.Text = string.Format("{0:N0}đ", tongDoanhThu);
            litDoanhThuVe.Text = string.Format("{0:N0}đ", doanhThuVe);
            litDoanhThuBap.Text = string.Format("{0:N0}đ", doanhThuBap);
            litTongVe.Text = tongVe.ToString("N0") + " vé";

            int tongKhach = db.Acounts.Count(a => a.Permission == 2);
            litTongKhach.Text = tongKhach.ToString("N0");

            var suatQuery = db.SuatChieus.AsQueryable();
            if (tu.HasValue) suatQuery = suatQuery.Where(s => s.GioBatDau >= tu.Value);
            if (denEx.HasValue) suatQuery = suatQuery.Where(s => s.GioBatDau < denEx.Value);

            var roomCapacities = db.Ghes
                .GroupBy(g => g.MaPhong)
                .ToDictionary(g => g.Key, g => g.Count());

            int tongSucChua = suatQuery
                .Select(s => s.MaPhong)
                .ToList()
                .Sum(maPhong => (roomCapacities.ContainsKey(maPhong) && roomCapacities[maPhong] > 0) ? roomCapacities[maPhong] : 80);

            double tyLe = tongSucChua > 0 ? Math.Min(100.0, tongVe * 100.0 / tongSucChua) : 0;
            litTyLeLapDay.Text = tyLe.ToString("0.0") + "%";

            // 2. Biểu đồ Top Phim
            var phimData = (from d in paidOrdersQuery
                            join s in db.SuatChieus on d.MaSuat equals s.MaSuat
                            join p in db.PageItems on s.ID_P equals p.ID_P
                            select new { TenPhim = p.Title, d.MaDon, d.TongTien })
                           .ToList()
                           .GroupBy(x => x.TenPhim ?? "Không rõ")
                           .Select(g => new ChartItem
                           {
                               Label = g.Key,
                               SubCount = g.Select(x => x.MaDon).Distinct().Count(),
                               Value = g.Sum(x => (long)x.TongTien)
                           })
                           .OrderByDescending(x => x.Value)
                           .Take(6)
                           .ToList();

            litChartPhim.Text = RenderBarChart(phimData, "đơn", "#e50914");

            // 3. Biểu đồ Doanh thu theo ngày
            var ngayData = paidOrders
                .GroupBy(d => d.ThoiGianDat.Date)
                .OrderByDescending(g => g.Key)
                .Take(7)
                .Select(g => new ChartItem
                {
                    Label = g.Key.ToString("dd/MM/yyyy"),
                    SubCount = g.Count(),
                    Value = g.Sum(x => (long)x.TongTien)
                })
                .ToList();

            litChartNgay.Text = RenderBarChart(ngayData, "đơn", "#3b82f6");

            // 4. Nhật ký Admin
            try
            {
                var logs = db.NhatKyAdmins
                    .OrderByDescending(l => l.MaLog)
                    .Take(20)
                    .Select(l => new
                    {
                        l.ThoiGian,
                        l.Username,
                        l.HanhDong,
                        l.ChiTiet
                    })
                    .ToList();

                rptLog.DataSource = logs;
                rptLog.DataBind();
                litLogEmpty.Text = logs.Count == 0
                    ? "<p class='muted' style='margin-top:10px;'>Chưa có nhật ký thao tác quản trị nào.</p>"
                    : "";
            }
            catch
            {
                litLogEmpty.Text = "<p class='muted'>Chưa khởi tạo bảng NhatKyAdmin.</p>";
            }
        }
    }

    string RenderBarChart(List<ChartItem> items, string subUnit, string color)
    {
        if (items.Count == 0)
            return "<p class='muted'>Chưa có dữ liệu doanh thu trong khoảng thời gian này.</p>";

        long maxVal = Math.Max(1, items.Max(x => x.Value));

        var sb = new StringBuilder();
        foreach (var r in items)
        {
            int pct = (int)Math.Max(4, Math.Round(r.Value * 100.0 / maxVal));
            sb.Append("<div style='margin-bottom:12px;'>");
            sb.Append("<div style='display:flex; justify-content:space-between; font-size:13px; margin-bottom:4px;'>");
            sb.Append("<span><b>" + Db.H(r.Label) + "</b> <span class='muted'>(" + r.SubCount + " " + subUnit + ")</span></span>");
            sb.Append("<strong style='color:" + color + ";'>" + r.Value.ToString("N0") + "đ</strong>");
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
        DateTime? tu, denEx;
        ParseDateRange(out tu, out denEx);

        var sb = new StringBuilder();
        sb.AppendLine("MaDon,KhachHang,ThoiGianDat,TenPhim,PhongChieu,GioBatDau,GheNgoi,BapNuoc,TongTien,TrangThai");
        int count = 0;

        using (var db = DbContextHelper.GetContext())
        {
            var query = from d in db.DonDatVes
                        join s in db.SuatChieus on d.MaSuat equals s.MaSuat
                        join p in db.PageItems on s.ID_P equals p.ID_P
                        join pc in db.PhongChieus on s.MaPhong equals pc.MaPhong
                        select new
                        {
                            d.MaDon,
                            TenDangNhap = d.Username,
                            d.ThoiGianDat,
                            TenPhim = p.Title,
                            pc.TenPhong,
                            s.GioBatDau,
                            d.TongTien,
                            d.TrangThai
                        };

            if (tu.HasValue) query = query.Where(x => x.ThoiGianDat >= tu.Value);
            if (denEx.HasValue) query = query.Where(x => x.ThoiGianDat < denEx.Value);

            var orders = query.OrderByDescending(x => x.MaDon).ToList();
            count = orders.Count;
            var orderIds = orders.Select(o => o.MaDon).ToList();

            var seatsByOrder = (from c in db.ChiTietDatVes
                                join g in db.Ghes on c.MaGhe equals g.MaGhe
                                where orderIds.Contains(c.MaDon)
                                orderby g.Hang, g.SoGhe
                                select new { c.MaDon, Seat = g.Hang.ToString() + g.SoGhe })
                               .ToList()
                               .GroupBy(x => x.MaDon)
                               .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.Seat)));

            var snacksByOrder = (from cb in db.ChiTietBapNuocs
                                 join sp in db.PageItems on cb.ID_P equals sp.ID_P
                                 where orderIds.Contains(cb.MaDon)
                                 orderby cb.MaCTBN
                                 select new { cb.MaDon, cb.SoLuong, TenSP = sp.Title })
                                .ToList()
                                .GroupBy(x => x.MaDon)
                                .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.SoLuong + "x " + x.TenSP)));

            foreach (var r in orders)
            {
                string ghe = seatsByOrder.ContainsKey(r.MaDon) ? seatsByOrder[r.MaDon] : "";
                string bap = snacksByOrder.ContainsKey(r.MaDon) ? snacksByOrder[r.MaDon] : "";
                sb.AppendLine(string.Join(",",
                    Csv(r.MaDon),
                    Csv(r.TenDangNhap),
                    Csv(r.ThoiGianDat.ToString("dd/MM/yyyy HH:mm")),
                    Csv(r.TenPhim),
                    Csv(r.TenPhong),
                    Csv(r.GioBatDau.ToString("dd/MM/yyyy HH:mm")),
                    Csv(ghe),
                    Csv(bap),
                    Csv(r.TongTien),
                    Csv(Db.TrangThaiText(r.TrangThai))));
            }
        }

        Db.GhiLogAdmin(Convert.ToString(Session["user"]), "Xuất báo cáo", "Xuất file CSV danh sách " + count + " đơn vé");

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
