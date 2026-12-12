using System;
using System.Data;
using System.Data.SqlClient;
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
        DataTable dt = Db.Query("SELECT MaSP, TenSP, Loai, Gia, GiaKM, MoTa, DuongDanAnh FROM SanPham WHERE DangBan=1 AND An=0 ORDER BY CASE Loai WHEN 'Combo' THEN 1 WHEN 'Bap' THEN 2 ELSE 3 END, MaSP ASC");
        if (dt.Rows.Count == 0)
        {
            litDS.Text = "<p class='muted'>Hiện chưa có món bắp nước nào đang bán.</p>";
            return;
        }

        var sb = new StringBuilder();
        sb.Append("<table class='tbl'><tr><th style='width:70px;'>Hình</th><th>Món</th><th>Loại</th><th>Giá</th><th style='width:100px;'>Số lượng</th></tr>");
        foreach (DataRow r in dt.Rows)
        {
            int maSP = (int)r["MaSP"];
            int gia = Convert.ToInt32(r["Gia"]);
            bool coKM = r["GiaKM"] != DBNull.Value;
            int giaBan = Db.GiaBan(r);

            string img = Convert.ToString(r["DuongDanAnh"] ?? "");
            if (string.IsNullOrEmpty(img)) img = "~/Content/images/combo-bap-nuoc.png";

            sb.Append("<tr>");
            sb.Append("<td><img src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl(img)) + "' alt='" + Db.H(r["TenSP"]) + "' style='width:54px;height:54px;object-fit:cover;border-radius:6px;border:1px solid #333;' onerror=\"this.src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Content/images/combo-bap-nuoc.png")) + "'\" /></td>");
            sb.Append("<td><b>" + Db.H(r["TenSP"]) + "</b>");
            if (Convert.ToString(r["MoTa"]) != "")
                sb.Append("<div class='muted' style='font-size:12px;margin-top:2px;'>" + Db.H(r["MoTa"]) + "</div>");
            sb.Append("</td><td>" + Db.H(Db.LoaiSPText(r["Loai"])) + "</td><td>");
            if (coKM)
                sb.Append("<span style='text-decoration:line-through;color:#888;margin-right:6px;'>" + gia.ToString("N0") + "đ</span>" +
                          "<span style='background:#e50914;color:#fff;font-size:10px;padding:2px 5px;border-radius:3px;margin-right:6px;'>KM</span>");
            sb.Append("<b>" + giaBan.ToString("N0") + "đ</b></td>");
            sb.Append("<td><input type='number' min='0' max='" + Db.MaxSoLuongBapNuoc + "' value='0' style='width:60px;padding:6px;border-radius:4px;border:1px solid #333;background:#18181c;color:#fff;' name='sl" + maSP + "' /></td></tr>");
        }
        sb.Append("</table>");
        litDS.Text = sb.ToString();
    }

    void BuildDonList()
    {
        Db.GiaiPhongDonQuaHan();
        string user = (string)Session["user"];
        DataTable dt = Db.Query(
            "SELECT d.MaDon, p.TenPhim, s.GioBatDau FROM DonDatVe d " +
            "JOIN SuatChieu s ON s.MaSuat = d.MaSuat JOIN Phim p ON p.MaPhim = s.ID_P " +
            "WHERE d.Username=@u AND d.TrangThai='ChoThanhToan' ORDER BY d.MaDon DESC", Db.P("@u", user));

        ddlDon.Items.Clear();
        if (dt.Rows.Count == 0)
        {
            ddlDon.Items.Add(new ListItem("(Bạn chưa có đơn vé nào đang chờ thanh toán)", ""));
            btnThem.Enabled = false;
        }
        else
        {
            foreach (DataRow r in dt.Rows)
                ddlDon.Items.Add(new ListItem(
                    "ZNP-" + r["MaDon"] + " · " + Convert.ToString(r["TenPhim"]) + " · " + ((DateTime)r["GioBatDau"]).ToString("HH:mm dd/MM/yyyy"),
                    r["MaDon"].ToString()));
            btnThem.Enabled = true;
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
        DataTable sp = Db.Query("SELECT MaSP, Gia, GiaKM FROM SanPham WHERE DangBan=1 AND An=0");

        int tongThem = 0;
        bool coMon = false;
        bool ok = false;
        using (var cn = new SqlConnection(Db.ConnStr))
        {
            cn.Open();
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    bool orderValid;
                    using (var cmdDon = new SqlCommand(
                        "SELECT COUNT(*) FROM DonDatVe WITH (UPDLOCK, HOLDLOCK) WHERE MaDon=@d AND Username=@u AND TrangThai='ChoThanhToan'", cn, tx))
                    {
                        cmdDon.Parameters.AddWithValue("@d", maDon);
                        cmdDon.Parameters.AddWithValue("@u", user);
                        orderValid = Convert.ToInt32(cmdDon.ExecuteScalar()) > 0;
                    }

                    if (!orderValid)
                    {
                        tx.Rollback();
                        lblMsg.Text = "Đơn không hợp lệ, đã hết hạn giữ chỗ hoặc đã thanh toán.";
                    }
                    else
                    {
                        bool limitExceeded = false;
                        foreach (DataRow r in sp.Rows)
                        {
                            int maSP = (int)r["MaSP"];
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
                            int donGia = Db.GiaBan(r);

                            int existingId = 0;
                            int existingSl = 0;
                            using (var cmdDa = new SqlCommand(
                                "SELECT MaCTBN, SoLuong FROM ChiTietBapNuoc WHERE MaDon=@d AND ID_P=@sp", cn, tx))
                            {
                                cmdDa.Parameters.AddWithValue("@d", maDon);
                                cmdDa.Parameters.AddWithValue("@sp", maSP);
                                using (var rd = cmdDa.ExecuteReader())
                                {
                                    if (rd.Read())
                                    {
                                        existingId = Convert.ToInt32(rd["MaCTBN"]);
                                        existingSl = Convert.ToInt32(rd["SoLuong"]);
                                    }
                                }
                            }

                            if (existingId > 0)
                            {
                                if (existingSl + sl > Db.MaxSoLuongBapNuoc)
                                {
                                    tx.Rollback();
                                    lblMsg.Text = "Tổng số lượng mỗi món tối đa là " + Db.MaxSoLuongBapNuoc + ".";
                                    limitExceeded = true;
                                    break;
                                }
                                using (var cmdUpd = new SqlCommand(
                                    "UPDATE ChiTietBapNuoc SET SoLuong = SoLuong + @sl WHERE MaCTBN=@id", cn, tx))
                                {
                                    cmdUpd.Parameters.AddWithValue("@sl", sl);
                                    cmdUpd.Parameters.AddWithValue("@id", existingId);
                                    cmdUpd.ExecuteNonQuery();
                                }
                            }
                            else
                            {
                                using (var cmdIns = new SqlCommand(
                                    "INSERT INTO ChiTietBapNuoc (MaDon, ID_P, SoLuong, DonGia) VALUES (@d, @sp, @sl, @g)", cn, tx))
                                {
                                    cmdIns.Parameters.AddWithValue("@d", maDon);
                                    cmdIns.Parameters.AddWithValue("@sp", maSP);
                                    cmdIns.Parameters.AddWithValue("@sl", sl);
                                    cmdIns.Parameters.AddWithValue("@g", donGia);
                                    cmdIns.ExecuteNonQuery();
                                }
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
                                using (var cmdTot = new SqlCommand(
                                    "UPDATE DonDatVe SET TongTien = TongTien + @t WHERE MaDon=@d AND Username=@u AND TrangThai='ChoThanhToan'", cn, tx))
                                {
                                    cmdTot.Parameters.AddWithValue("@t", tongThem);
                                    cmdTot.Parameters.AddWithValue("@d", maDon);
                                    cmdTot.Parameters.AddWithValue("@u", user);
                                    if (cmdTot.ExecuteNonQuery() == 0)
                                    {
                                        tx.Rollback();
                                        lblMsg.Text = "Đơn không hợp lệ, đã hết hạn giữ chỗ hoặc đã thanh toán.";
                                    }
                                    else
                                    {
                                        tx.Commit();
                                        ok = true;
                                    }
                                }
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
