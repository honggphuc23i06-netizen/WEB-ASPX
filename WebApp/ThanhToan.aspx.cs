using System;
using System.Linq;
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

        string user = (string)Session["user"];
        using (var db = DbContextHelper.GetContext())
        {
            var don = db.DonDatVes.FirstOrDefault(d => d.MaDon == maDon && d.Username == user);
            if (don == null || don.TrangThai != "ChoThanhToan")
            {
                Response.Redirect("~/LichSuDat.aspx", true);
                return;
            }
        }

        if (!IsPostBack)
        {
            LoadDonHang();
        }
    }

    void LoadDonHang()
    {
        using (var db = DbContextHelper.GetContext())
        {
            var info = (from d in db.DonDatVes
                        join s in db.SuatChieus on d.MaSuat equals s.MaSuat
                        join p in db.PageItems on s.ID_P equals p.ID_P
                        join pc in db.PhongChieus on s.MaPhong equals pc.MaPhong
                        where d.MaDon == maDon
                        select new
                        {
                            d.MaDon,
                            d.ThoiGianDat,
                            d.TienGiam,
                            d.MaCode,
                            TenPhim = p.Title,
                            s.GioBatDau,
                            pc.TenPhong
                        }).FirstOrDefault();

            if (info != null)
            {
                double secs = (info.ThoiGianDat.AddMinutes(Db.PhutGiuCho) - DateTime.Now).TotalSeconds;
                soGiayConLai = Math.Max(0, (int)Math.Floor(secs));

                litTenPhim.Text = Server.HtmlEncode(info.TenPhim ?? "");
                litSuatChieu.Text = info.GioBatDau.ToString("HH:mm · dddd, dd/MM/yyyy");
                litPhong.Text = Server.HtmlEncode(info.TenPhong ?? "");

                var seats = (from c in db.ChiTietDatVes
                             join g in db.Ghes on c.MaGhe equals g.MaGhe
                             where c.MaDon == maDon
                             orderby g.Hang, g.SoGhe
                             select new { g.Hang, g.SoGhe, c.GiaVe }).ToList();

                int sl = seats.Count;
                string ghe = string.Join(", ", seats.Select(x => x.Hang.ToString() + x.SoGhe));
                int tienVe = seats.Sum(x => x.GiaVe);
                litSoLuong.Text = sl + " vé (" + Server.HtmlEncode(ghe) + ")";
                litTienVe.Text = tienVe.ToString("N0") + "đ";

                var snacks = (from cb in db.ChiTietBapNuocs
                              join sp in db.PageItems on cb.ID_P equals sp.ID_P
                              where cb.MaDon == maDon
                              orderby cb.MaCTBN
                              select new { cb.SoLuong, cb.DonGia, TenSP = sp.Title }).ToList();

                int tienBapNuoc = snacks.Sum(x => x.SoLuong * x.DonGia);
                string dsBapNuoc = string.Join(", ", snacks.Select(x => x.SoLuong + "x " + x.TenSP));

                phTienBapNuoc.Visible = tienBapNuoc > 0;
                phBapNuoc.Visible = tienBapNuoc > 0;
                if (tienBapNuoc > 0)
                {
                    litTienBapNuoc.Text = tienBapNuoc.ToString("N0") + "đ";
                    litBapNuocDaChon.Text = Server.HtmlEncode(dsBapNuoc);
                }

                int tienGiam = info.TienGiam;
                string maCode = info.MaCode ?? "";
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
                        redirectLichSu = true;
                    }
                    else if (!string.IsNullOrEmpty(don.MaCode))
                    {
                        tx.Rollback();
                        lblVoucherMsg.Text = "⚠️ Đơn vé này đã áp dụng mã " + Db.H(don.MaCode) + " rồi.";
                        lblVoucherMsg.ForeColor = System.Drawing.Color.OrangeRed;
                    }
                    else
                    {
                        var voucher = db.MaGiamGias.FirstOrDefault(v =>
                            v.MaCode == code &&
                            v.HoatDong &&
                            v.HanSuDung >= DateTime.Now &&
                            v.DaDung < v.SoLuotToiDa);

                        if (voucher == null)
                        {
                            tx.Rollback();
                            lblVoucherMsg.Text = "⚠️ Mã giảm giá không tồn tại, đã hết hạn hoặc hết lượt sử dụng.";
                            lblVoucherMsg.ForeColor = System.Drawing.Color.OrangeRed;
                        }
                        else if (don.TongTien < voucher.DonToiThieu)
                        {
                            tx.Rollback();
                            lblVoucherMsg.Text = "⚠️ Mã " + Db.H(code) + " chỉ áp dụng cho đơn từ " + voucher.DonToiThieu.ToString("N0") + "đ trở lên.";
                            lblVoucherMsg.ForeColor = System.Drawing.Color.OrangeRed;
                        }
                        else
                        {
                            int tienGiam = voucher.LoaiGiam == "PhanTram"
                                ? (int)Math.Round(don.TongTien * voucher.GiaTri / 100.0)
                                : Math.Min(voucher.GiaTri, don.TongTien);

                            don.MaCode = code;
                            don.TienGiam = tienGiam;
                            don.TongTien = don.TongTien >= tienGiam ? don.TongTien - tienGiam : 0;
                            voucher.DaDung = voucher.DaDung + 1;

                            db.SubmitChanges();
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

            if (list.Count == 0) { phCombo.Visible = false; return; }

            var sb = new StringBuilder();
            foreach (var r in list)
            {
                bool coKM = r.GiaKM.HasValue;
                int giaBan = Db.GiaBan(r.Gia, r.GiaKM);
                int giam = coKM && r.Gia > 0 ? (int)Math.Round((1.0 - (double)giaBan / r.Gia) * 100) : 0;
                string img = string.IsNullOrWhiteSpace(r.DuongDanAnh) ? "~/Content/images/combo-bap-nuoc.png" : r.DuongDanAnh;

                sb.Append("<div style='background:#222228;border:1px solid #333;border-radius:8px;padding:12px 14px;display:flex;justify-content:space-between;align-items:center;gap:12px;margin-bottom:10px;flex-wrap:wrap;'>");
                sb.Append("<div style='display:flex;align-items:center;gap:12px;'><img src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl(img)) + "' alt='" + Db.H(r.TenSP) + "' style='width:52px;height:52px;object-fit:cover;border-radius:6px;border:1px solid #444;flex-shrink:0;' onerror=\"this.src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Content/images/combo-bap-nuoc.png")) + "'\" />");
                sb.Append("<div><b style='color:#fff;'>" + Db.H(r.TenSP) + "</b> <span style='background:#333;color:#bbb;font-size:11px;padding:2px 6px;border-radius:3px;margin-left:4px;'>" + Db.H(Db.LoaiSPText(r.Loai)) + "</span>");
                if (giam > 0)
                    sb.Append(" <span style='background:#e50914;color:#fff;font-size:11px;padding:2px 6px;border-radius:3px;margin-left:4px;'>-" + giam + "%</span>");
                if (!string.IsNullOrEmpty(r.MoTa))
                    sb.Append("<div class='muted' style='font-size:12px;margin-top:4px;'>" + Db.H(r.MoTa) + "</div>");
                sb.Append("<div style='margin-top:6px;'>");
                if (coKM)
                    sb.Append("<span style='text-decoration:line-through;color:#888;font-size:13px;margin-right:8px;'>" + r.Gia.ToString("N0") + "đ</span>");
                sb.Append("<b style='color:#e50914;font-size:16px;'>" + giaBan.ToString("N0") + "đ</b></div></div></div>");
                sb.Append("<div style='display:flex;align-items:center;gap:6px;'><label class='muted' style='font-size:12px;'>SL</label>" +
                          "<input type='number' min='0' max='20' value='0' name='sl" + r.MaSP + "' style='width:55px;padding:6px;border-radius:4px;border:1px solid #333;background:#18181c;color:#fff;text-align:center;' /></div>");
                sb.Append("</div>");
            }
            litCombo.Text = sb.ToString();
            phCombo.Visible = true;
        }
    }

    protected void btnThemBapNuoc_Click(object sender, EventArgs e)
    {
        string user = (string)Session["user"];
        bool orderInvalid = false;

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
                        orderInvalid = true;
                    }
                    else
                    {
                        var products = (from p in db.PageItems
                                        join pc in db.ProductConcessions on p.ID_P equals pc.ID_P
                                        where p.ItemType == 2 && (p.Hide == null || p.Hide == false) && pc.DangBan
                                        select new { p.ID_P, pc.Gia, pc.GiaKM }).ToList();

                        int tongThem = 0;
                        foreach (var sp in products)
                        {
                            int maSP = (int)sp.ID_P;
                            int sl;
                            if (!int.TryParse(Request.Form["sl" + maSP], out sl) || sl <= 0 || sl > Db.MaxSoLuongBapNuoc) continue;
                            int donGia = Db.GiaBan(sp.Gia, sp.GiaKM);

                            var existing = db.ChiTietBapNuocs.FirstOrDefault(c => c.MaDon == maDon && c.ID_P == sp.ID_P);
                            if (existing != null)
                            {
                                int addSl = Math.Min(sl, Math.Max(0, Db.MaxSoLuongBapNuoc - existing.SoLuong));
                                if (addSl <= 0) continue;
                                sl = addSl;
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

                        if (tongThem > 0)
                        {
                            don.TongTien = checked(don.TongTien + tongThem);
                        }

                        db.SubmitChanges();
                        tx.Commit();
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
        bool ok = Db.XuLyDon("pay", maDon, (string)Session["user"]);
        if (ok)
            Response.Redirect("~/DatVeThanhCong.aspx?madon=" + maDon, true);
        else
            Response.Redirect("~/LichSuDat.aspx", true);
    }
}
