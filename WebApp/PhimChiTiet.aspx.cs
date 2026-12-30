using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Web.UI;

public partial class PhimChiTiet : Page
{
    class PhimInfoDto
    {
        public int MaPhim { get; set; }
        public string TenPhim { get; set; }
        public string TheLoai { get; set; }
        public string LopPoster { get; set; }
        public string DuongDanPoster { get; set; }
        public string DoTuoi { get; set; }
        public int? NamPhatHanh { get; set; }
        public int? ThoiLuong { get; set; }
        public string DaoDien { get; set; }
        public string MoTa { get; set; }
        public string DuongDanTrailer { get; set; }
    }

    class SuatInfoDto
    {
        public int MaSuat { get; set; }
        public int MaPhong { get; set; }
        public DateTime GioBatDau { get; set; }
        public int GiaVe { get; set; }
        public string DinhDang { get; set; }
        public string TenPhong { get; set; }
    }

    int maPhim, maSuat;
    SuatInfoDto suat;

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!int.TryParse(Request.QueryString["id"], out maPhim))
        {
            Response.Redirect("~/Default.aspx", true);
            return;
        }

        PhimInfoDto f;
        using (var db = DbContextHelper.GetContext())
        {
            f = (from p in db.PageItems
                 join mp in db.MovieProfiles on p.ID_P equals mp.ID_P into mpj
                 from mp in mpj.DefaultIfEmpty()
                 join m in db.Menus on p.ID_MN equals m.ID_MN into mj
                 from m in mj.DefaultIfEmpty()
                 where p.ID_P == maPhim && p.ItemType == 1 && (p.Hide == null || p.Hide == false)
                 select new PhimInfoDto
                 {
                     MaPhim = (int)p.ID_P,
                     TenPhim = p.Title,
                     TheLoai = m != null ? m.Lable : "",
                     LopPoster = mp != null ? mp.LopPoster : "",
                     DuongDanPoster = p.Image,
                     DoTuoi = mp != null ? mp.DoTuoi : "",
                     NamPhatHanh = mp != null ? mp.NamPhatHanh : null,
                     ThoiLuong = mp != null ? mp.ThoiLuong : null,
                     DaoDien = mp != null ? mp.DaoDien : "",
                     MoTa = p.Sumary,
                     DuongDanTrailer = mp != null ? mp.DuongDanTrailer : ""
                 }).FirstOrDefault();
        }

        if (f == null)
        {
            Response.Redirect("~/Default.aspx", true);
            return;
        }

        Title = f.TenPhim;
        litInfo.Text = BuildInfo(f);
        BuildShowtimes();

        if (suat != null)
        {
            pnlSeat.Visible = true;
            BuildSeats();
            BuildConcessions();
            litSumHead.Text =
                "<div class='film-summary-box'>" +
                    "<div class='film-name'>" + Db.H(f.TenPhim) + "</div>" +
                    "<div class='film-meta'>" +
                        "<span>🎬 " + Db.H(suat.TenPhong) + " · " + Db.H(suat.DinhDang) + "</span>" +
                        "<span>🕒 " + suat.GioBatDau.ToString("HH:mm - dd/MM/yyyy") + "</span>" +
                    "</div>" +
                "</div>";
        }

        BuildReviews();
    }

    string BuildInfo(PhimInfoDto f)
    {
        var sb = new StringBuilder();
        string poster = Db.PosterPath(f.TenPhim, f.DuongDanPoster);
        string style = string.IsNullOrEmpty(poster) ? "" :
            " style=\"background-image:url('" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl(poster)) + "')\"";

        sb.Append("<div class='detail'>");
        sb.Append("<div class='poster big " + Db.H(f.LopPoster) + "'" + style + "></div>");
        sb.Append("<div class='dinfo'>");
        sb.Append("<h1>" + Db.H(f.TenPhim) + "</h1>");
        sb.Append("<p class='meta'><span class='age'>" + Db.H(f.DoTuoi) + "</span> · " + Db.H(f.NamPhatHanh) +
                  " · " + Db.H(f.ThoiLuong) + " phút · " + Db.H(f.TheLoai) + "</p>");
        sb.Append("<p><span class='muted'>Đạo diễn:</span> " + Db.H(f.DaoDien) + "</p>");
        sb.Append("<p class='desc'>" + Db.H(f.MoTa) + "</p>");

        string tr = f.DuongDanTrailer ?? "";
        if (tr.StartsWith("http://") || tr.StartsWith("https://"))
        {
            sb.Append("<a class='btn ghost' target='_blank' rel='noopener' href=\"" +
                      System.Web.HttpUtility.HtmlAttributeEncode(tr) + "\">▶ Xem trailer</a>");
        }
        else
        {
            string ytUrl = "https://www.youtube.com/results?search_query=" +
                           System.Web.HttpUtility.UrlEncode(f.TenPhim + " official trailer");
            sb.Append("<a class='btn ghost' target='_blank' rel='noopener' href=\"" +
                      System.Web.HttpUtility.HtmlAttributeEncode(ytUrl) + "\">▶ Xem trailer chính thức</a>");
        }
        sb.Append("</div></div>");
        return sb.ToString();
    }

    void BuildShowtimes()
    {
        int.TryParse(Request.QueryString["suat"], out maSuat);
        List<SuatInfoDto> list;
        using (var db = DbContextHelper.GetContext())
        {
            list = (from s in db.SuatChieus
                    join pc in db.PhongChieus on s.MaPhong equals pc.MaPhong
                    where s.ID_P == maPhim
                    orderby s.GioBatDau
                    select new SuatInfoDto
                    {
                        MaSuat = s.MaSuat,
                        MaPhong = s.MaPhong,
                        GioBatDau = s.GioBatDau,
                        GiaVe = s.GiaVe,
                        DinhDang = s.DinhDang,
                        TenPhong = pc.TenPhong
                    }).ToList();
        }

        if (list.Count == 0)
        {
            litSuat.Text = "<p class='muted'>Phim hiện chưa có suất chiếu.</p>";
            return;
        }

        var sb = new StringBuilder();
        DateTime? ngay = null;
        foreach (var r in list)
        {
            DateTime t = r.GioBatDau;
            if (ngay == null || ngay.Value != t.Date)
            {
                if (ngay != null) sb.Append("</div>");
                sb.Append("<div class='dayrow'><span class='day'>" + t.ToString("dddd, dd/MM/yyyy") + "</span>");
                ngay = t.Date;
            }
            bool daQuaGio = t <= DateTime.Now;
            if (daQuaGio)
            {
                sb.AppendFormat("<span class='slot' style='opacity:.45;cursor:not-allowed;text-decoration:line-through;' title='Suất chiếu đã qua giờ'><b>{0:HH:mm}</b><small>{1} · Đã chiếu</small></span>",
                    t, Db.H(r.TenPhong));
                continue;
            }
            bool act = r.MaSuat == maSuat;
            if (act) suat = r;
            sb.AppendFormat("<a class='slot{0}' href='PhimChiTiet.aspx?id={1}&amp;suat={2}'><b>{3:HH:mm}</b><small>{4} · {5} · {6:N0}đ</small></a>",
                act ? " active" : "", maPhim, r.MaSuat, t, Db.H(r.TenPhong), Db.H(r.DinhDang), r.GiaVe);
        }
        sb.Append("</div>");
        litSuat.Text = sb.ToString();
    }

    void BuildSeats()
    {
        Db.GiaiPhongDonQuaHan();
        int giaSuat = suat.GiaVe;
        using (var db = DbContextHelper.GetContext())
        {
            var takenSeats = new HashSet<int>(
                db.ChiTietDatVes.Where(c => c.MaSuat == maSuat).Select(c => c.MaGhe).ToList());

            var seats = db.Ghes
                .Where(g => g.MaPhong == suat.MaPhong)
                .OrderBy(g => g.Hang)
                .ThenBy(g => g.SoGhe)
                .ToList();

            var sb = new StringBuilder();
            string hangCu = null;
            foreach (var r in seats)
            {
                string hang = r.Hang.ToString();
                if (hang != hangCu)
                {
                    if (hangCu != null) sb.Append("</div>");
                    sb.Append("<div class='srow'><span class='rl'>" + Db.H(hang) + "</span>");
                    hangCu = hang;
                }
                string loai = r.LoaiGhe ?? "Thuong";
                int gia = Db.GiaGhe(giaSuat, loai);
                string cls = "seat " + Db.H(loai.ToLower());
                string ten = hang + r.SoGhe;

                if (takenSeats.Contains(r.MaGhe))
                {
                    sb.AppendFormat("<span class='{0} taken' title='{1} · Đã có người đặt'>{2}</span>", cls, Db.H(ten), r.SoGhe);
                }
                else
                {
                    sb.AppendFormat("<button type='button' class='{0}' data-id='{1}' data-name='{2}' data-price='{3}' title='{2} ({4}) · {3:N0}đ'>{5}</button>",
                        cls, r.MaGhe, Db.H(ten), gia, Db.H(loai), r.SoGhe);
                }
            }
            if (hangCu != null) sb.Append("</div>");
            litGhe.Text = sb.ToString();
        }
    }

    void BuildConcessions()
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
                litConcessions.Text = "<p class='muted'>Hiện chưa có món bắp nước nào.</p>";
                return;
            }

            var sb = new StringBuilder();
            foreach (var r in list)
            {
                bool coKM = r.GiaKM.HasValue;
                int giaBan = Db.GiaBan(r.Gia, r.GiaKM);
                string loaiText = Db.LoaiSPText(r.Loai);

                int phanTramGiam = 0;
                if (coKM && r.Gia > 0)
                    phanTramGiam = (int)Math.Round((1.0 - (double)giaBan / r.Gia) * 100);

                string imgUrl = string.IsNullOrWhiteSpace(r.DuongDanAnh) ? "~/Content/images/combo-bap-nuoc.png" : r.DuongDanAnh;

                sb.Append("<div class='concession-card'>");
                sb.Append("  <div class='concession-img-wrap'>");
                sb.Append("    <img src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl(imgUrl)) + "' alt='" + Db.H(r.TenSP) + "' class='concession-img' onerror=\"this.src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Content/images/combo-bap-nuoc.png")) + "'\" />");
                sb.Append("    <span class='concession-tag tag-" + Db.H(r.Loai).ToLower() + "'>" + Db.H(loaiText) + "</span>");
                if (phanTramGiam > 0)
                    sb.Append("    <span class='concession-discount'>-" + phanTramGiam + "%</span>");
                sb.Append("  </div>");

                sb.Append("  <div class='concession-body'>");
                sb.Append("    <div class='concession-name'>" + Db.H(r.TenSP) + "</div>");
                if (!string.IsNullOrEmpty(r.MoTa))
                    sb.Append("    <div class='concession-desc'>" + Db.H(r.MoTa) + "</div>");

                sb.Append("    <div class='concession-footer'>");
                sb.Append("      <div class='concession-price'>");
                if (coKM)
                    sb.Append("        <span class='price-old'>" + r.Gia.ToString("N0") + "đ</span>");
                sb.Append("        <b class='price-current'>" + giaBan.ToString("N0") + "đ</b>");
                sb.Append("      </div>");

                sb.Append("      <div class='snack-stepper'>");
                sb.Append("        <button type='button' class='snack-btn minus' data-id='" + r.MaSP + "' title='Giảm'>−</button>");
                sb.Append("        <input type='text' readonly id='snack_qty_" + r.MaSP + "' class='snack-qty-input' data-id='" + r.MaSP + "' data-name='" + Db.H(r.TenSP) + "' data-price='" + giaBan + "' value='0' />");
                sb.Append("        <button type='button' class='snack-btn plus' data-id='" + r.MaSP + "' title='Tăng'>+</button>");
                sb.Append("      </div>");
                sb.Append("    </div>");

                sb.Append("  </div>");
                sb.Append("</div>");
            }

            litConcessions.Text = sb.ToString();
        }
    }

    protected void btnDat_Click(object sender, EventArgs e)
    {
        if (Session["user"] == null)
        {
            Response.Redirect("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true);
            return;
        }

        if (suat == null || suat.GioBatDau <= DateTime.Now)
        {
            lblMsg.Text = "Suất chiếu không hợp lệ hoặc đã qua giờ bắt đầu. Vui lòng chọn suất khác.";
            return;
        }

        var ids = new List<int>();
        foreach (string x in (hfGhe.Value ?? "").Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
        {
            int v;
            if (int.TryParse(x.Trim(), out v) && !ids.Contains(v)) ids.Add(v);
        }

        if (ids.Count == 0)
        {
            lblMsg.Text = "Vui lòng chọn ít nhất một ghế ngồi.";
            return;
        }
        if (ids.Count > 8)
        {
            lblMsg.Text = "Tối đa 8 ghế mỗi lần đặt vé.";
            return;
        }

        var snacks = new Dictionary<int, int>();
        if (!string.IsNullOrEmpty(hfBapNuoc.Value))
        {
            string[] items = hfBapNuoc.Value.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string item in items)
            {
                string[] parts = item.Split(':');
                if (parts.Length == 2)
                {
                    int spId, sl;
                    if (int.TryParse(parts[0], out spId) && int.TryParse(parts[1], out sl) && sl > 0)
                    {
                        if (sl > Db.MaxSoLuongBapNuoc)
                        {
                            lblMsg.Text = "Số lượng mỗi món bắp nước tối đa là " + Db.MaxSoLuongBapNuoc + ".";
                            return;
                        }
                        snacks[spId] = sl;
                    }
                }
            }
        }

        Db.GiaiPhongDonQuaHan();

        int maPhong = suat.MaPhong, giaSuat = suat.GiaVe;
        string user = (string)Session["user"];
        int maDonMoi = 0;

        using (var db = DbContextHelper.GetContext())
        {
            db.Connection.Open();
            using (var tx = db.Connection.BeginTransaction())
            {
                db.Transaction = tx;
                try
                {
                    var seatsInRoom = db.Ghes
                        .Where(g => g.MaPhong == maPhong && ids.Contains(g.MaGhe))
                        .ToDictionary(g => g.MaGhe, g => g.LoaiGhe);

                    var giaCacGhe = new List<int>();
                    int tongTienGhe = 0;
                    foreach (int id in ids)
                    {
                        string loai;
                        if (!seatsInRoom.TryGetValue(id, out loai))
                            throw new InvalidOperationException("Ghế #" + id + " không tồn tại trong phòng chiếu.");

                        int gv = Db.GiaGhe(giaSuat, loai);
                        giaCacGhe.Add(gv);
                        tongTienGhe = checked(tongTienGhe + gv);
                    }

                    int tongTienBap = 0;
                    var snackPrices = new Dictionary<int, int>();
                    if (snacks.Count > 0)
                    {
                        var snackIds = snacks.Keys.Select(k => (long)k).ToList();
                        var activeSnacks = (from p in db.PageItems
                                            join pc in db.ProductConcessions on p.ID_P equals pc.ID_P
                                            where snackIds.Contains(p.ID_P) && p.ItemType == 2 && (p.Hide == null || p.Hide == false) && pc.DangBan
                                            select new { p.ID_P, pc.Gia, pc.GiaKM }).ToList();

                        foreach (var sp in activeSnacks)
                        {
                            int key = (int)sp.ID_P;
                            int gBan = Db.GiaBan(sp.Gia, sp.GiaKM);
                            snackPrices[key] = gBan;
                            tongTienBap = checked(tongTienBap + checked(gBan * snacks[key]));
                        }
                    }

                    int tongDon = checked(tongTienGhe + tongTienBap);

                    var don = new DonDatVe
                    {
                        Username = user,
                        MaSuat = maSuat,
                        ThoiGianDat = DateTime.Now,
                        TongTien = tongDon,
                        TrangThai = "ChoThanhToan",
                        TienGiam = 0,
                        DaCheckIn = false
                    };
                    db.DonDatVes.InsertOnSubmit(don);
                    db.SubmitChanges();

                    for (int i = 0; i < ids.Count; i++)
                    {
                        db.ChiTietDatVes.InsertOnSubmit(new ChiTietDatVe
                        {
                            MaDon = don.MaDon,
                            MaSuat = maSuat,
                            MaGhe = ids[i],
                            GiaVe = giaCacGhe[i]
                        });
                    }

                    foreach (var kvp in snacks)
                    {
                        if (snackPrices.ContainsKey(kvp.Key))
                        {
                            db.ChiTietBapNuocs.InsertOnSubmit(new ChiTietBapNuoc
                            {
                                MaDon = don.MaDon,
                                ID_P = kvp.Key,
                                SoLuong = kvp.Value,
                                DonGia = snackPrices[kvp.Key]
                            });
                        }
                    }

                    db.SubmitChanges();
                    tx.Commit();
                    maDonMoi = don.MaDon;
                }
                catch (SqlException ex)
                {
                    if (tx.Connection != null) tx.Rollback();
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        lblMsg.Text = "⚠️ Ghế vừa được khách hàng khác đặt trước vài giây. Vui lòng chọn ghế khác.";
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("Loi dat ve CSDL (" + ex.Number + "): " + ex.Message);
                        lblMsg.Text = "Không thể hoàn tất đặt vé do lỗi cơ sở dữ liệu. Vui lòng thử lại sau.";
                    }
                }
                catch (Exception ex)
                {
                    if (tx.Connection != null) tx.Rollback();
                    System.Diagnostics.Debug.WriteLine("Loi xu ly dat ve: " + ex.Message);
                    lblMsg.Text = "Đã xảy ra lỗi khi xử lý đơn đặt vé. Vui lòng thử lại.";
                }
            }
        }

        if (maDonMoi > 0)
        {
            Response.Redirect("~/ThanhToan.aspx?madon=" + maDonMoi, true);
        }
        else
        {
            BuildSeats();
            BuildConcessions();
        }
    }

    void BuildReviews()
    {
        bool loggedIn = Session["user"] != null;
        pnlReviewForm.Visible = loggedIn;
        litReviewLoginPrompt.Text = loggedIn
            ? ""
            : "<p class='muted' style='margin:0 0 14px;'>Vui lòng <a href='" + ResolveUrl("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl)) + "' style='color:var(--r);font-weight:700;'>đăng nhập</a> để chấm điểm và bình luận phim này.</p>";

        try
        {
            using (var db = DbContextHelper.GetContext())
            {
                var list = (from d in db.DanhGiaPhims
                            join a in db.Acounts on d.Username equals a.Username into aj
                            from a in aj.DefaultIfEmpty()
                            where d.ID_P == maPhim
                            orderby d.NgayTao descending
                            select new
                            {
                                d.Username,
                                HoTen = (a != null && a.Fullname != null && a.Fullname != "") ? a.Fullname : d.Username,
                                d.SoSao,
                                d.NoiDung,
                                d.NgayTao
                            }).ToList();

                if (list.Count == 0)
                {
                    litRatingSummary.Text = "Chưa có đánh giá";
                    litReviews.Text = "<p class='muted'>Hãy là người đầu tiên đánh giá bộ phim này!</p>";
                    return;
                }

                double sum = 0;
                var sb = new StringBuilder();
                foreach (var r in list)
                {
                    int sao = Math.Max(0, Math.Min(5, (int)r.SoSao));
                    sum += sao;
                    string stars = new string('★', sao) + new string('☆', 5 - sao);
                    sb.Append("<div style='padding:12px 0; border-bottom:1px solid var(--line);'>");
                    sb.Append("<div style='display:flex; justify-content:space-between; align-items:center; gap:8px; flex-wrap:wrap;'>");
                    sb.Append("<div><strong>" + Db.H(r.HoTen) + "</strong> <span style='color:#ffd700; margin-left:6px;'>" + stars + "</span></div>");
                    sb.Append("<span class='muted' style='font-size:12px;'>" + r.NgayTao.ToString("HH:mm dd/MM/yyyy") + "</span>");
                    sb.Append("</div>");
                    if (!string.IsNullOrWhiteSpace(r.NoiDung))
                    {
                        sb.Append("<p style='margin:6px 0 0;'>" + Db.H(r.NoiDung) + "</p>");
                    }
                    sb.Append("</div>");
                }

                double avg = sum / list.Count;
                litRatingSummary.Text = avg.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " / 5.0 ★ (" + list.Count + " đánh giá)";
                litReviews.Text = sb.ToString();
            }
        }
        catch
        {
            litRatingSummary.Text = "";
            litReviews.Text = "";
        }
    }

    protected void btnGuiDanhGia_Click(object sender, EventArgs e)
    {
        if (Session["user"] == null)
        {
            Response.Redirect("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true);
            return;
        }

        int sao;
        if (!int.TryParse(ddlSoSao.SelectedValue, out sao) || sao < 1 || sao > 5) sao = 5;
        string noiDung = (txtBinhLuan.Text ?? "").Trim();
        string user = Convert.ToString(Session["user"]);

        using (var db = DbContextHelper.GetContext())
        {
            var exist = db.DanhGiaPhims.FirstOrDefault(d => d.ID_P == maPhim && d.Username == user);
            if (exist != null)
            {
                exist.SoSao = (byte)sao;
                exist.NoiDung = noiDung;
                exist.NgayTao = DateTime.Now;
                lblReviewMsg.Text = "✓ Đã cập nhật đánh giá của bạn cho bộ phim này!";
            }
            else
            {
                db.DanhGiaPhims.InsertOnSubmit(new DanhGiaPhim
                {
                    ID_P = maPhim,
                    Username = user,
                    SoSao = (byte)sao,
                    NoiDung = noiDung,
                    NgayTao = DateTime.Now
                });
                lblReviewMsg.Text = "✓ Cảm ơn bạn đã gửi đánh giá phim!";
            }
            db.SubmitChanges();
        }

        lblReviewMsg.CssClass = "msg ok";
        txtBinhLuan.Text = "";
        BuildReviews();
    }
}
