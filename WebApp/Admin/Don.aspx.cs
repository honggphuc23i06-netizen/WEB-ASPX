using System;
using System.Linq;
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

        using (var db = DbContextHelper.GetContext())
        {
            var query =
                from d in db.DonDatVes
                join s in db.SuatChieus on d.MaSuat equals s.MaSuat
                join p in db.PageItems on s.ID_P equals p.ID_P
                join pc in db.PhongChieus on s.MaPhong equals pc.MaPhong
                select new
                {
                    d.MaDon,
                    TenDangNhap = d.Username,
                    d.ThoiGianDat,
                    d.TongTien,
                    d.TrangThai,
                    TenPhim = p.Title,
                    s.GioBatDau,
                    pc.TenPhong
                };

            if (!string.IsNullOrEmpty(filter))
                query = query.Where(x => x.TrangThai == filter);

            if (!string.IsNullOrEmpty(kw))
            {
                int maSo;
                if (int.TryParse(kw.Replace("#", "").Replace("ZNP-", "").Replace("znp-", ""), out maSo))
                {
                    query = query.Where(x => x.MaDon == maSo || x.TenDangNhap.Contains(kw) || (x.TenPhim != null && x.TenPhim.Contains(kw)));
                }
                else
                {
                    query = query.Where(x => x.TenDangNhap.Contains(kw) || (x.TenPhim != null && x.TenPhim.Contains(kw)));
                }
            }

            DateTime tuNgay, denNgay;
            if (DateTime.TryParse(txtTuNgay.Text, out tuNgay))
                query = query.Where(x => x.ThoiGianDat >= tuNgay.Date);
            if (DateTime.TryParse(txtDenNgay.Text, out denNgay))
                query = query.Where(x => x.ThoiGianDat < denNgay.Date.AddDays(1));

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
                o.GioBatDau,
                o.TenPhong,
                DanhSachGhe = seatsByOrder.ContainsKey(o.MaDon) ? seatsByOrder[o.MaDon] : "",
                DanhSachBapNuoc = snacksByOrder.ContainsKey(o.MaDon) ? snacksByOrder[o.MaDon] : ""
            }).ToList();

            rpt.DataSource = viewModels;
            rpt.DataBind();
        }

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
        using (var db = DbContextHelper.GetContext())
        {
            var all = db.DonDatVes.Select(d => new { d.TrangThai, d.TongTien }).ToList();
            lblTongDon.Text = all.Count.ToString();
            lblDaTT.Text = all.Count(d => d.TrangThai == "DaThanhToan").ToString();
            lblChoTT.Text = all.Count(d => d.TrangThai == "ChoThanhToan").ToString();
            lblDaHuy.Text = all.Count(d => d.TrangThai == "DaHuy").ToString();
            long doanhThu = all.Where(d => d.TrangThai == "DaThanhToan").Sum(d => (long)d.TongTien);
            lblDoanhThu.Text = string.Format("{0:N0}đ", doanhThu);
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
