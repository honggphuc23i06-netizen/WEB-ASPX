using System;
using System.Linq;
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

        using (var db = DbContextHelper.GetContext())
        {
            var statuses = db.DonDatVes
                .Where(d => d.Username == user)
                .Select(d => d.TrangThai)
                .ToList();

            countAll = statuses.Count;
            countPaid = statuses.Count(s => s == "DaThanhToan");
            countPending = statuses.Count(s => s == "ChoThanhToan");
            countCancelled = statuses.Count(s => s == "DaHuy");

            litCountAll.Text = countAll.ToString();
            litCountPaid.Text = countPaid.ToString();
            litCountPending.Text = countPending.ToString();
            litCountCancelled.Text = countCancelled.ToString();

            string tab = (Request.QueryString["tab"] ?? "all").ToLower();

            var query =
                from d in db.DonDatVes
                join s in db.SuatChieus on d.MaSuat equals s.MaSuat
                join p in db.PageItems on s.ID_P equals p.ID_P
                join mp in db.MovieProfiles on p.ID_P equals mp.ID_P into mpj
                from mp in mpj.DefaultIfEmpty()
                join m in db.Menus on p.ID_MN equals m.ID_MN into mj
                from m in mj.DefaultIfEmpty()
                join pc in db.PhongChieus on s.MaPhong equals pc.MaPhong
                where d.Username == user
                select new
                {
                    d.MaDon,
                    TenDangNhap = d.Username,
                    d.ThoiGianDat,
                    d.TongTien,
                    d.TrangThai,
                    TenPhim = p.Title,
                    LopPoster = mp != null ? mp.LopPoster : "",
                    TheLoai = m != null ? m.Lable : "",
                    DuongDanPoster = p.Image,
                    s.GioBatDau,
                    pc.TenPhong
                };

            if (tab == "paid") query = query.Where(x => x.TrangThai == "DaThanhToan");
            else if (tab == "pending") query = query.Where(x => x.TrangThai == "ChoThanhToan");
            else if (tab == "cancelled") query = query.Where(x => x.TrangThai == "DaHuy");

            var orders = query.OrderByDescending(x => x.MaDon).ToList();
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

            var viewModels = orders.Select(o => new
            {
                o.MaDon,
                o.TenDangNhap,
                o.ThoiGianDat,
                o.TongTien,
                o.TrangThai,
                o.TenPhim,
                o.LopPoster,
                o.TheLoai,
                o.DuongDanPoster,
                o.GioBatDau,
                o.TenPhong,
                DanhSachGhe = seatsByOrder.ContainsKey(o.MaDon) ? seatsByOrder[o.MaDon] : "",
                DanhSachBapNuoc = snacksByOrder.ContainsKey(o.MaDon) ? snacksByOrder[o.MaDon] : ""
            }).ToList();

            rpt.DataSource = viewModels;
            rpt.DataBind();

            pnlEmpty.Visible = viewModels.Count == 0;
        }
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
