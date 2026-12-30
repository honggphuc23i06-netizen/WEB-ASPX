using System;
using System.Linq;
using System.Text;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class BapNuoc : Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null)
        {
            Response.Redirect("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true);
            return;
        }
        if (!IsPostBack)
        {
            BuildList();
            BuildDonList();
        }
    }

    void BuildList()
    {
        using (var db = DbContextHelper.GetContext())
        {
            var list = (from p in db.PageItems
                        join pc in db.ProductConcessions on p.ID_P equals pc.ID_P
                        where p.ItemType == 2 && (p.Hide == null || p.Hide == false) && pc.DangBan
                        orderby (pc.Loai == "Combo" ? 1 : (pc.Loai == "Bap" ? 2 : 3)), p.ID_P
                        select new
                        {
                            MaSP = (int)p.ID_P,
                            TenSP = p.Title,
                            pc.Loai,
                            pc.Gia,
                            pc.GiaKM,
                            MoTa = p.Sumary,
                            DuongDanAnh = p.Image
                        }).ToList();

            if (list.Count == 0)
            {
                litDS.Text = "<p class='muted'>Hiện chưa có món bắp nước nào đang bán.</p>";
                return;
            }

            var sb = new StringBuilder();
            sb.Append("<table class='tbl'><tr><th style='width:70px;'>Hình</th><th>Món</th><th>Loại</th><th>Giá</th><th style='width:100px;'>Số lượng</th></tr>");
            foreach (var r in list)
            {
                bool coKM = r.GiaKM.HasValue;
                int giaBan = Db.GiaBan(r.Gia, r.GiaKM);
                string img = string.IsNullOrWhiteSpace(r.DuongDanAnh) ? "~/Content/images/combo-bap-nuoc.png" : r.DuongDanAnh;

                sb.Append("<tr>");
                sb.Append("<td><img src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl(img)) + "' alt='" + Db.H(r.TenSP) + "' style='width:54px;height:54px;object-fit:cover;border-radius:6px;border:1px solid #333;' onerror=\"this.src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Content/images/combo-bap-nuoc.png")) + "'\" /></td>");
                sb.Append("<td><b>" + Db.H(r.TenSP) + "</b>");
                if (!string.IsNullOrWhiteSpace(r.MoTa))
                    sb.Append("<div class='muted' style='font-size:12px;margin-top:2px;'>" + Db.H(r.MoTa) + "</div>");
                sb.Append("</td><td>" + Db.H(Db.LoaiSPText(r.Loai)) + "</td><td>");
                if (coKM)
                    sb.Append("<span style='text-decoration:line-through;color:#888;margin-right:6px;'>" + r.Gia.ToString("N0") + "đ</span>" +
                              "<span style='background:#e50914;color:#fff;font-size:10px;padding:2px 5px;border-radius:3px;margin-right:6px;'>KM</span>");
                sb.Append("<b>" + giaBan.ToString("N0") + "đ</b></td>");
                sb.Append("<td><input type='number' min='0' max='" + Db.MaxSoLuongBapNuoc + "' value='0' style='width:60px;padding:6px;border-radius:4px;border:1px solid #333;background:#18181c;color:#fff;' name='sl" + r.MaSP + "' /></td></tr>");
            }
            sb.Append("</table>");
            litDS.Text = sb.ToString();
        }
    }

    void BuildDonList()
    {
        Db.GiaiPhongDonQuaHan();
        string user = (string)Session["user"];
        using (var db = DbContextHelper.GetContext())
        {
            var list = (from d in db.DonDatVes
                        join s in db.SuatChieus on d.MaSuat equals s.MaSuat
                        join p in db.PageItems on s.ID_P equals p.ID_P
                        where d.Username == user && d.TrangThai == "ChoThanhToan"
                        orderby d.MaDon descending
                        select new
                        {
                            d.MaDon,
                            TenPhim = p.Title,
                            s.GioBatDau
                        }).ToList();

            ddlDon.Items.Clear();
            if (list.Count == 0)
            {
                ddlDon.Items.Add(new ListItem("(Bạn chưa có đơn vé nào đang chờ thanh toán)", ""));
                btnThem.Enabled = false;
            }
            else
            {
                foreach (var r in list)
                    ddlDon.Items.Add(new ListItem(
                        "ZNP-" + r.MaDon + " · " + r.TenPhim + " · " + r.GioBatDau.ToString("HH:mm dd/MM/yyyy"),
                        r.MaDon.ToString()));
                btnThem.Enabled = true;
            }
        }
    }

    protected void btnThem_Click(object sender, EventArgs e)
    {
        int maDon;
        if (!int.TryParse(ddlDon.SelectedValue, out maDon))
        {
            lblMsg.Text = "Bạn chưa có đơn vé nào để gắn bắp nước vào. Vui lòng đặt vé trước.";
            BuildList(); BuildDonList();
            return;
        }

        Db.GiaiPhongDonQuaHan();
        string user = (string)Session["user"];
        bool ok = false;

        using (var db = DbContextHelper.GetContext())
        {
            db.Connection.Open();
            using (var tx = db.Connection.BeginTransaction())
            {
                db.Transaction = tx;
                try
                {
                    var don = db.DonDatVes.FirstOrDefault(d =>
                        d.MaDon == maDon && d.Username == user && d.TrangThai == "ChoThanhToan");

                    if (don == null)
                    {
                        tx.Rollback();
                        lblMsg.Text = "Đơn không hợp lệ, đã hết hạn giữ chỗ hoặc đã thanh toán.";
                    }
                    else
                    {
                        var products = (from p in db.PageItems
                                        join pc in db.ProductConcessions on p.ID_P equals pc.ID_P
                                        where p.ItemType == 2 && (p.Hide == null || p.Hide == false) && pc.DangBan
                                        select new { p.ID_P, pc.Gia, pc.GiaKM }).ToList();

                        int tongThem = 0;
                        bool coMon = false;
                        bool limitExceeded = false;

                        foreach (var sp in products)
                        {
                            int maSP = (int)sp.ID_P;
                            int sl;
                            if (!int.TryParse(Request.Form["sl" + maSP], out sl) || sl <= 0) continue;
                            if (sl > Db.MaxSoLuongBapNuoc)
                            {
                                tx.Rollback();
                                lblMsg.Text = "Số lượng mỗi món tối đa là " + Db.MaxSoLuongBapNuoc + ".";
                                limitExceeded = true;
                                break;
                            }

                            coMon = true;
                            int donGia = Db.GiaBan(sp.Gia, sp.GiaKM);

                            var existing = db.ChiTietBapNuocs.FirstOrDefault(c => c.MaDon == maDon && c.ID_P == sp.ID_P);
                            if (existing != null)
                            {
                                if (existing.SoLuong + sl > Db.MaxSoLuongBapNuoc)
                                {
                                    tx.Rollback();
                                    lblMsg.Text = "Tổng số lượng mỗi món tối đa là " + Db.MaxSoLuongBapNuoc + ".";
                                    limitExceeded = true;
                                    break;
                                }
                                existing.SoLuong += sl;
                            }
                            else
                            {
                                db.ChiTietBapNuocs.InsertOnSubmit(new ChiTietBapNuoc
                                {
                                    MaDon = maDon,
                                    ID_P = sp.ID_P,
                                    SoLuong = sl,
                                    DonGia = donGia
                                });
                            }

                            tongThem = checked(tongThem + checked(sl * donGia));
                        }

                        if (!limitExceeded)
                        {
                            if (!coMon)
                            {
                                tx.Rollback();
                                lblMsg.Text = "Vui lòng chọn ít nhất một món.";
                            }
                            else
                            {
                                don.TongTien = checked(don.TongTien + tongThem);
                                db.SubmitChanges();
                                tx.Commit();
                                ok = true;
                            }
                        }
                    }
                }
                catch
                {
                    if (tx.Connection != null) tx.Rollback();
                    throw;
                }
            }
        }

        if (!ok)
        {
            BuildList();
            BuildDonList();
            return;
        }

        Response.Redirect("~/ThanhToan.aspx?madon=" + maDon, true);
    }
}
