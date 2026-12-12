using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;

public partial class ThanhToan : Page
{
    public int maDon;
    public int tongCongFinal = 0;
    public int soGiayConLai = 900;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (Session["user"] == null) { Response.Redirect("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true); return; }
        if (!int.TryParse(Request.QueryString["madon"], out maDon)) { Response.Redirect("~/Default.aspx", true); return; }

        Db.GiaiPhongDonQuaHan();

        // Chỉ cho xem/thao tác nếu đơn thuộc về chính người đang đăng nhập và còn đang chờ thanh toán
        DataTable kt = Db.Query(
            "SELECT TrangThai FROM DonDatVe WHERE MaDon=@id AND Username=@u",
            Db.P("@id", maDon), Db.P("@u", (string)Session["user"]));
        if (kt.Rows.Count == 0) { Response.Redirect("~/LichSuDat.aspx", true); return; }
        if (Convert.ToString(kt.Rows[0]["TrangThai"]) != "ChoThanhToan") { Response.Redirect("~/LichSuDat.aspx", true); return; }

        if (!IsPostBack)
        {
            LoadDonHang();
        }
    }

    void LoadDonHang()
    {
        DataTable dt = Db.Query(
            "SELECT d.*, DATEDIFF(SECOND, GETDATE(), DATEADD(MINUTE, @phut, d.ThoiGianDat)) AS SoGiayConLai, p.TenPhim, s.GioBatDau, pc.TenPhong, " +
            "(SELECT COUNT(*) FROM ChiTietDatVe c WHERE c.MaDon = d.MaDon) AS SoLuongVe, " +
            "(SELECT ISNULL(SUM(c.GiaVe),0) FROM ChiTietDatVe c WHERE c.MaDon = d.MaDon) AS TienVe, " +
            "STUFF((SELECT ', ' + g.Hang + CAST(g.SoGhe AS varchar(3)) FROM ChiTietDatVe c JOIN Ghe g ON g.MaGhe = c.MaGhe WHERE c.MaDon = d.MaDon ORDER BY g.Hang, g.SoGhe FOR XML PATH('')), 1, 2, '') AS DanhSachGhe, " +
            "ISNULL((SELECT SUM(cb.SoLuong*cb.DonGia) FROM ChiTietBapNuoc cb WHERE cb.MaDon=d.MaDon),0) AS TienBapNuoc, " +
            "STUFF((SELECT ', ' + CAST(cb.SoLuong AS varchar(3)) + N'x ' + sp.TenSP FROM ChiTietBapNuoc cb JOIN SanPham sp ON sp.MaSP=cb.ID_P WHERE cb.MaDon=d.MaDon ORDER BY cb.MaCTBN FOR XML PATH('')), 1, 2, '') AS DanhSachBapNuoc " +
            "FROM DonDatVe d JOIN SuatChieu s ON s.MaSuat=d.MaSuat JOIN Phim p ON p.MaPhim=s.ID_P JOIN PhongChieu pc ON pc.MaPhong=s.MaPhong WHERE d.MaDon=@id",
            Db.P("@phut", Db.PhutGiuCho), Db.P("@id", maDon));

        if (dt.Rows.Count > 0)
        {
            DataRow r = dt.Rows[0];
            soGiayConLai = r["SoGiayConLai"] == DBNull.Value ? 0 : Math.Max(0, Convert.ToInt32(r["SoGiayConLai"]));
            litTenPhim.Text = Server.HtmlEncode(r["TenPhim"].ToString());
            litSuatChieu.Text = ((DateTime)r["GioBatDau"]).ToString("HH:mm · dddd, dd/MM/yyyy");
            litPhong.Text = Server.HtmlEncode(r["TenPhong"].ToString());

            int sl = Convert.ToInt32(r["SoLuongVe"]);
            string ghe = Convert.ToString(r["DanhSachGhe"]);
            litSoLuong.Text = sl + " vé (" + Server.HtmlEncode(ghe) + ")";

            int tienVe = Convert.ToInt32(r["TienVe"]);
            int tienBapNuoc = Convert.ToInt32(r["TienBapNuoc"]);
            litTienVe.Text = tienVe.ToString("N0") + "đ";

            phTienBapNuoc.Visible = tienBapNuoc > 0;
            phBapNuoc.Visible = tienBapNuoc > 0;
            if (tienBapNuoc > 0)
            {
                litTienBapNuoc.Text = tienBapNuoc.ToString("N0") + "đ";
                litBapNuocDaChon.Text = Server.HtmlEncode(Convert.ToString(r["DanhSachBapNuoc"]));
            }

            int tienGiam = (dt.Columns.Contains("TienGiam") && r["TienGiam"] != DBNull.Value) ? Convert.ToInt32(r["TienGiam"]) : 0;
            string maCode = (dt.Columns.Contains("MaCode") && r["MaCode"] != DBNull.Value) ? Convert.ToString(r["MaCode"]) : "";
            phGiamGia.Visible = tienGiam > 0;
            if (tienGiam > 0)
            {
                litMaVoucher.Text = Server.HtmlEncode(maCode);
                litTienGiam.Text = tienGiam.ToString("N0") + "đ";
            }

            int tongCong = Math.Max(0, tienVe + tienBapNuoc - tienGiam) + Db.PhiDichVu;
            tongCongFinal = tongCong;
            litTongCong.Text = tongCong.ToString("N0") + "đ";
            litTongCongBot.Text = tongCong.ToString("N0") + "đ";
        }

        BuildCombo();
    }

    protected void btnApDungVoucher_Click(object sender, EventArgs e)
    {
        string code = (txtVoucher.Text ?? "").Trim().ToUpperInvariant();
        if (string.IsNullOrEmpty(code))
        {
            lblVoucherMsg.Text = "⚠️ Vui lòng nhập mã giảm giá.";
            lblVoucherMsg.ForeColor = System.Drawing.Color.OrangeRed;
            LoadDonHang();
            return;
        }

        bool redirectLichSu = false;
        string user = (string)Session["user"];
        using (var cn = new SqlConnection(Db.ConnStr))
        {
            cn.Open();
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    bool donFound = false;
                    int tongHienTai = 0;
                    string maCu = null;
                    using (var cmdDon = new SqlCommand(
                        "SELECT TongTien, MaCode FROM dbo.DonDatVe WHERE MaDon=@d AND Username=@u AND TrangThai='ChoThanhToan'", cn, tx))
                    {
                        cmdDon.Parameters.AddWithValue("@d", maDon);
                        cmdDon.Parameters.AddWithValue("@u", user);
                        using (var rd = cmdDon.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                donFound = true;
                                tongHienTai = Convert.ToInt32(rd["TongTien"]);
                                maCu = rd["MaCode"] == DBNull.Value ? null : Convert.ToString(rd["MaCode"]);
                            }
                        }
                    }

                    if (!donFound)
                    {
                        tx.Rollback();
                        redirectLichSu = true;
                    }
                    else if (!string.IsNullOrEmpty(maCu))
                    {
                        tx.Rollback();
                        lblVoucherMsg.Text = "⚠️ Đơn vé này đã áp dụng mã " + Db.H(maCu) + " rồi.";
                        lblVoucherMsg.ForeColor = System.Drawing.Color.OrangeRed;
                    }
                    else
                    {
                        bool voucherFound = false;
                        string loaiGiam = null;
                        int giaTri = 0, donToiThieu = 0;
                        using (var cmdV = new SqlCommand(
                            "SELECT LoaiGiam, GiaTri, DonToiThieu FROM dbo.MaGiamGia WITH (UPDLOCK, HOLDLOCK) " +
                            "WHERE MaCode=@c AND HoatDong=1 AND HanSuDung >= GETDATE() AND DaDung < SoLuotToiDa", cn, tx))
                        {
                            cmdV.Parameters.AddWithValue("@c", code);
                            using (var rd = cmdV.ExecuteReader())
                            {
                                if (rd.Read())
                                {
                                    voucherFound = true;
                                    loaiGiam = Convert.ToString(rd["LoaiGiam"]);
                                    giaTri = Convert.ToInt32(rd["GiaTri"]);
                                    donToiThieu = Convert.ToInt32(rd["DonToiThieu"]);
                                }
                            }
                        }

                        if (!voucherFound)
                        {
                            tx.Rollback();
                            lblVoucherMsg.Text = "⚠️ Mã giảm giá không tồn tại, đã hết hạn hoặc hết lượt sử dụng.";
                            lblVoucherMsg.ForeColor = System.Drawing.Color.OrangeRed;
                        }
                        else if (tongHienTai < donToiThieu)
                        {
                            tx.Rollback();
                            lblVoucherMsg.Text = "⚠️ Mã " + Db.H(code) + " chỉ áp dụng cho đơn từ " + donToiThieu.ToString("N0") + "đ trở lên.";
                            lblVoucherMsg.ForeColor = System.Drawing.Color.OrangeRed;
                        }
                        else
                        {
                            int tienGiam = loaiGiam == "PhanTram"
                                ? (int)Math.Round(tongHienTai * giaTri / 100.0)
                                : Math.Min(giaTri, tongHienTai);

                            using (var cmdUpdDon = new SqlCommand(
                                "UPDATE dbo.DonDatVe SET MaCode=@c, TienGiam=@g, TongTien = CASE WHEN TongTien >= @g THEN TongTien - @g ELSE 0 END " +
                                "WHERE MaDon=@d AND Username=@u AND TrangThai='ChoThanhToan'", cn, tx))
                            {
                                cmdUpdDon.Parameters.AddWithValue("@c", code);
                                cmdUpdDon.Parameters.AddWithValue("@g", tienGiam);
                                cmdUpdDon.Parameters.AddWithValue("@d", maDon);
                                cmdUpdDon.Parameters.AddWithValue("@u", user);
                                cmdUpdDon.ExecuteNonQuery();
                            }

                            using (var cmdUpdV = new SqlCommand(
                                "UPDATE dbo.MaGiamGia SET DaDung = DaDung + 1 WHERE MaCode=@c", cn, tx))
                            {
                                cmdUpdV.Parameters.AddWithValue("@c", code);
                                cmdUpdV.ExecuteNonQuery();
                            }

                            tx.Commit();
                            lblVoucherMsg.Text = "✓ Áp dụng mã " + Db.H(code) + " thành công! Giảm " + tienGiam.ToString("N0") + "đ.";
                            lblVoucherMsg.ForeColor = System.Drawing.Color.LimeGreen;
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

        if (redirectLichSu)
        {
            Response.Redirect("~/LichSuDat.aspx", true);
            return;
        }

        LoadDonHang();
    }

    void BuildCombo()
    {
        DataTable dt = Db.Query(
            "SELECT MaSP, TenSP, Loai, Gia, GiaKM, MoTa, DuongDanAnh FROM SanPham " +
            "WHERE DangBan=1 AND An=0 " +
            "ORDER BY CASE Loai WHEN 'Combo' THEN 1 WHEN 'Bap' THEN 2 ELSE 3 END, MaSP ASC");
        if (dt.Rows.Count == 0) { phCombo.Visible = false; return; }

        var sb = new StringBuilder();
        foreach (DataRow r in dt.Rows)
        {
            int maSP = (int)r["MaSP"];
            int gia = Convert.ToInt32(r["Gia"]);
            bool coKM = r["GiaKM"] != DBNull.Value;
            int giaBan = Db.GiaBan(r);
            int giam = coKM && gia > 0 ? (int)Math.Round((1.0 - (double)giaBan / gia) * 100) : 0;

            string img = Convert.ToString(r["DuongDanAnh"] ?? "");
            if (string.IsNullOrEmpty(img)) img = "~/Content/images/combo-bap-nuoc.png";

            sb.Append("<div style='background:#222228;border:1px solid #333;border-radius:8px;padding:12px 14px;display:flex;justify-content:space-between;align-items:center;gap:12px;margin-bottom:10px;flex-wrap:wrap;'>");
            sb.Append("<div style='display:flex;align-items:center;gap:12px;'><img src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl(img)) + "' alt='" + Db.H(r["TenSP"]) + "' style='width:52px;height:52px;object-fit:cover;border-radius:6px;border:1px solid #444;flex-shrink:0;' onerror=\"this.src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Content/images/combo-bap-nuoc.png")) + "'\" />");
            sb.Append("<div><b style='color:#fff;'>" + Db.H(r["TenSP"]) + "</b> <span style='background:#333;color:#bbb;font-size:11px;padding:2px 6px;border-radius:3px;margin-left:4px;'>" + Db.H(Db.LoaiSPText(r["Loai"])) + "</span>");
            if (giam > 0)
            {
                sb.Append(" <span style='background:#e50914;color:#fff;font-size:11px;padding:2px 6px;border-radius:3px;margin-left:4px;'>-" + giam + "%</span>");
            }
            if (!string.IsNullOrEmpty(Convert.ToString(r["MoTa"])))
            {
                sb.Append("<div class='muted' style='font-size:12px;margin-top:4px;'>" + Db.H(r["MoTa"]) + "</div>");
            }
            sb.Append("<div style='margin-top:6px;'>");
            if (coKM)
            {
                sb.Append("<span style='text-decoration:line-through;color:#888;font-size:13px;margin-right:8px;'>" + gia.ToString("N0") + "đ</span>");
            }
            sb.Append("<b style='color:#e50914;font-size:16px;'>" + giaBan.ToString("N0") + "đ</b></div></div></div>");
            sb.Append("<div style='display:flex;align-items:center;gap:6px;'><label class='muted' style='font-size:12px;'>SL</label>" +
                      "<input type='number' min='0' max='20' value='0' name='sl" + maSP + "' style='width:55px;padding:6px;border-radius:4px;border:1px solid #333;background:#18181c;color:#fff;text-align:center;' /></div>");
            sb.Append("</div>");
        }
        litCombo.Text = sb.ToString();
        phCombo.Visible = true;
    }

    protected void btnThemBapNuoc_Click(object sender, EventArgs e)
    {
        string user = (string)Session["user"];
        DataTable dt = Db.Query("SELECT MaSP, Gia, GiaKM FROM SanPham WHERE DangBan=1 AND An=0");

        bool orderInvalid = false;
        using (var cn = new SqlConnection(Db.ConnStr))
        {
            cn.Open();
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    using (var chk = new SqlCommand(
                        "SELECT COUNT(*) FROM DonDatVe WITH (UPDLOCK, HOLDLOCK) WHERE MaDon=@d AND Username=@u AND TrangThai='ChoThanhToan'", cn, tx))
                    {
                        chk.Parameters.AddWithValue("@d", maDon);
                        chk.Parameters.AddWithValue("@u", user);
                        if (Convert.ToInt32(chk.ExecuteScalar()) == 0)
                        {
                            tx.Rollback();
                            orderInvalid = true;
                        }
                    }

                    if (!orderInvalid)
                    {
                        int tongThem = 0;
                        foreach (DataRow r in dt.Rows)
                        {
                            int maSP = (int)r["MaSP"];
                            int sl;
                            if (!int.TryParse(Request.Form["sl" + maSP], out sl) || sl <= 0 || sl > Db.MaxSoLuongBapNuoc) continue;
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
                                int addSl = Math.Min(sl, Math.Max(0, Db.MaxSoLuongBapNuoc - existingSl));
                                if (addSl <= 0) continue;
                                sl = addSl;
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

                        if (tongThem > 0)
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
                                    orderInvalid = true;
                                }
                            }
                        }

                        if (!orderInvalid) tx.Commit();
                    }
                }
                catch
                {
                    if (tx.Connection != null) tx.Rollback();
                    throw;
                }
            }
        }

        if (orderInvalid)
        {
            Response.Redirect("~/LichSuDat.aspx", true);
            return;
        }

        LoadDonHang();
    }

    protected void btnThanhToanNgay_Click(object sender, EventArgs e)
    {
        // Cập nhật trạng thái DaThanhToan và tính thêm phụ phí dịch vụ 10.000đ (kiểm tra đúng chủ đơn)
        bool ok = Db.XuLyDon("pay", maDon, (string)Session["user"]);
        if (ok)
            Response.Redirect("~/DatVeThanhCong.aspx?madon=" + maDon, true);
        else
            Response.Redirect("~/LichSuDat.aspx", true);
    }
}
