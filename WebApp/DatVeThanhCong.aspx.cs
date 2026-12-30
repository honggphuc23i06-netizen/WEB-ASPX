using System;
using System.Linq;

public partial class DatVeThanhCong : System.Web.UI.Page
{
    public int maDon;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null) { Response.Redirect("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true); return; }
        if (!int.TryParse(Request.QueryString["madon"], out maDon)) { Response.Redirect("~/Default.aspx", true); return; }

        if (!IsPostBack)
        {
            string user = (string)Session["user"];
            using (var db = DbContextHelper.GetContext())
            {
                var info = (from d in db.DonDatVes
                            join s in db.SuatChieus on d.MaSuat equals s.MaSuat
                            join p in db.PageItems on s.ID_P equals p.ID_P
                            join pc in db.PhongChieus on s.MaPhong equals pc.MaPhong
                            where d.MaDon == maDon && d.Username == user && d.TrangThai == "DaThanhToan"
                            select new
                            {
                                d.MaDon,
                                d.TongTien,
                                TenPhim = p.Title,
                                s.GioBatDau,
                                pc.TenPhong
                            }).FirstOrDefault();

                if (info == null) { Response.Redirect("~/LichSuDat.aspx", true); return; }

                var gheList = (from c in db.ChiTietDatVes
                               join g in db.Ghes on c.MaGhe equals g.MaGhe
                               where c.MaDon == maDon
                               orderby g.Hang, g.SoGhe
                               select g.Hang.ToString() + g.SoGhe).ToList();

                var bapList = (from cb in db.ChiTietBapNuocs
                               join sp in db.PageItems on cb.ID_P equals sp.ID_P
                               where cb.MaDon == maDon
                               orderby cb.MaCTBN
                               select cb.SoLuong + "x " + sp.Title).ToList();

                litMaDon.Text = info.MaDon.ToString();
                litTenPhim.Text = Server.HtmlEncode(info.TenPhim ?? "");
                litSuatChieu.Text = info.GioBatDau.ToString("HH:mm, dd/MM/yyyy");
                litPhong.Text = Server.HtmlEncode(info.TenPhong ?? "");
                litDanhSachGhe.Text = Server.HtmlEncode(string.Join(", ", gheList));
                litTongTien.Text = info.TongTien.ToString("N0") + "đ";

                string bapNuoc = string.Join(", ", bapList);
                if (!string.IsNullOrEmpty(bapNuoc))
                {
                    phBapNuoc.Visible = true;
                    litBapNuoc.Text = Server.HtmlEncode(bapNuoc);
                }
            }
        }
    }
}
