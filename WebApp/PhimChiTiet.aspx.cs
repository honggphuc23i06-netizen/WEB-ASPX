using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI;

public partial class PhimChiTiet : Page
{
    int maPhim, maSuat;
    DataRow suat;   // Suất chiếu đang chọn

    protected void Page_Load(object sender, EventArgs e)
    {
        if (!int.TryParse(Request.QueryString["id"], out maPhim))
        {
            Response.Redirect("~/Default.aspx", true);
            return;
        }

        DataTable p = Db.Query("SELECT * FROM Phim WHERE MaPhim=@id AND An=0", Db.P("@id", maPhim));
        if (p.Rows.Count == 0)
        {
            Response.Redirect("~/Default.aspx", true);
            return;
        }

        DataRow f = p.Rows[0];
        Title = Convert.ToString(f["TenPhim"]);
        litInfo.Text = BuildInfo(f);
        BuildShowtimes();

        if (suat != null)
        {
            pnlSeat.Visible = true;
            BuildSeats();
            BuildConcessions();
            litSumHead.Text =
                "<div class='film-summary-box'>" +
                    "<div class='film-name'>" + Db.H(f["TenPhim"]) + "</div>" +
                    "<div class='film-meta'>" +
                        "<span>🎬 " + Db.H(suat["TenPhong"]) + " · " + Db.H(suat["DinhDang"]) + "</span>" +
                        "<span>🕒 " + ((DateTime)suat["GioBatDau"]).ToString("HH:mm - dd/MM/yyyy") + "</span>" +
                    "</div>" +
                "</div>";
        }

        BuildReviews();
    }

    string BuildInfo(DataRow f)
    {
        var sb = new StringBuilder();
        string poster = Db.PosterPath(Convert.ToString(f["TenPhim"]), Convert.ToString(f["DuongDanPoster"]));
        string style = string.IsNullOrEmpty(poster) ? "" :
            " style=\"background-image:url('" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl(poster)) + "')\"";
        
        sb.Append("<div class='detail'>");
        sb.Append("<div class='poster big " + Db.H(f["LopPoster"]) + "'" + style + "></div>");
        sb.Append("<div class='dinfo'>");
        sb.Append("<h1>" + Db.H(f["TenPhim"]) + "</h1>");
        sb.Append("<p class='meta'><span class='age'>" + Db.H(f["DoTuoi"]) + "</span> · " + Db.H(f["NamPhatHanh"]) +
                  " · " + Db.H(f["ThoiLuong"]) + " phút · " + Db.H(f["TheLoai"]) + "</p>");
        sb.Append("<p><span class='muted'>Đạo diễn:</span> " + Db.H(f["DaoDien"]) + "</p>");
        sb.Append("<p class='desc'>" + Db.H(f["MoTa"]) + "</p>");

        string tr = Convert.ToString(f["DuongDanTrailer"]);
        if (tr.StartsWith("http://") || tr.StartsWith("https://"))
        {
            sb.Append("<a class='btn ghost' target='_blank' rel='noopener' href=\"" +
                      System.Web.HttpUtility.HtmlAttributeEncode(tr) + "\">▶ Xem trailer</a>");
        }
        else
        {
            string ytUrl = "https://www.youtube.com/results?search_query=" +
                           System.Web.HttpUtility.UrlEncode(Convert.ToString(f["TenPhim"]) + " official trailer");
            sb.Append("<a class='btn ghost' target='_blank' rel='noopener' href=\"" +
                      System.Web.HttpUtility.HtmlAttributeEncode(ytUrl) + "\">▶ Xem trailer chính thức</a>");
        }
        sb.Append("</div></div>");
        return sb.ToString();
    }

    void BuildShowtimes()
    {
        int.TryParse(Request.QueryString["suat"], out maSuat);
        DataTable s = Db.Query(
            "SELECT s.MaSuat, s.MaPhong, s.GioBatDau, s.GiaVe, s.DinhDang, pc.TenPhong " +
            "FROM SuatChieu s JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong " +
            "WHERE s.ID_P=@id ORDER BY s.GioBatDau", Db.P("@id", maPhim));

        if (s.Rows.Count == 0)
        {
            litSuat.Text = "<p class='muted'>Phim hiện chưa có suất chiếu.</p>";
            return;
        }

        var sb = new StringBuilder();
        DateTime? ngay = null;
        foreach (DataRow r in s.Rows)
        {
            DateTime t = (DateTime)r["GioBatDau"];
            if (ngay == null || ngay.Value != t.Date)
            {
                if (ngay != null) sb.Append("</div>");
                sb.Append("<div class='dayrow'><span class='day'>" + t.ToString("dddd, dd/MM/yyyy") + "</span>");
                ngay = t.Date;
            }
            int ms = (int)r["MaSuat"];
            bool daQuaGio = t <= DateTime.Now;
            if (daQuaGio)
            {
                sb.AppendFormat("<span class='slot' style='opacity:.45;cursor:not-allowed;text-decoration:line-through;' title='Suất chiếu đã qua giờ'><b>{0:HH:mm}</b><small>{1} · Đã chiếu</small></span>",
                    t, Db.H(r["TenPhong"]));
                continue;
            }
            bool act = ms == maSuat;
            if (act) suat = r;
            sb.AppendFormat("<a class='slot{0}' href='PhimChiTiet.aspx?id={1}&amp;suat={2}'><b>{3:HH:mm}</b><small>{4} · {5} · {6:N0}đ</small></a>",
                act ? " active" : "", maPhim, ms, t, Db.H(r["TenPhong"]), Db.H(r["DinhDang"]), r["GiaVe"]);
        }
        sb.Append("</div>");
        litSuat.Text = sb.ToString();
    }

    void BuildSeats()
    {
        Db.GiaiPhongDonQuaHan();
        int giaSuat = (int)suat["GiaVe"];
        DataTable g = Db.Query(
            "SELECT g.MaGhe, g.Hang, g.SoGhe, g.LoaiGhe, " +
            "CASE WHEN c.MaGhe IS NULL THEN 0 ELSE 1 END AS DaDat " +
            "FROM Ghe g LEFT JOIN ChiTietDatVe c ON c.MaGhe = g.MaGhe AND c.MaSuat = @s " +
            "WHERE g.MaPhong = @p ORDER BY g.Hang, g.SoGhe",
            Db.P("@s", maSuat), Db.P("@p", (int)suat["MaPhong"]));

        var sb = new StringBuilder();
        string hangCu = null;
        foreach (DataRow r in g.Rows)
        {
            string hang = Convert.ToString(r["Hang"]);
            if (hang != hangCu)
            {
                if (hangCu != null) sb.Append("</div>");
                sb.Append("<div class='srow'><span class='rl'>" + Db.H(hang) + "</span>");
                hangCu = hang;
            }
            string loai = Convert.ToString(r["LoaiGhe"]);
            int gia = Db.GiaGhe(giaSuat, loai);
            string cls = "seat " + Db.H(loai.ToLower());
            string ten = hang + r["SoGhe"];

            if (Convert.ToInt32(r["DaDat"]) == 1)
            {
                sb.AppendFormat("<span class='{0} taken' title='{1} · Đã có người đặt'>{2}</span>", cls, Db.H(ten), Db.H(r["SoGhe"]));
            }
            else
            {
                sb.AppendFormat("<button type='button' class='{0}' data-id='{1}' data-name='{2}' data-price='{3}' title='{2} ({4}) · {3:N0}đ'>{5}</button>",
                    cls, r["MaGhe"], Db.H(ten), gia, Db.H(loai), Db.H(r["SoGhe"]));
            }
        }
        if (hangCu != null) sb.Append("</div>");
        litGhe.Text = sb.ToString();
    }

    void BuildConcessions()
    {
        DataTable dt = Db.Query(
            "SELECT MaSP, TenSP, Loai, Gia, GiaKM, MoTa, DuongDanAnh " +
            "FROM SanPham WHERE DangBan=1 AND An=0 " +
            "ORDER BY CASE Loai WHEN 'Combo' THEN 1 WHEN 'Bap' THEN 2 ELSE 3 END, MaSP ASC");

        if (dt.Rows.Count == 0)
        {
            litConcessions.Text = "<p class='muted'>Hiện chưa có món bắp nước nào.</p>";
            return;
        }

        var sb = new StringBuilder();
        foreach (DataRow r in dt.Rows)
        {
            int maSP = (int)r["MaSP"];
            string ten = Convert.ToString(r["TenSP"]);
            int giaGoc = Convert.ToInt32(r["Gia"]);
            bool coKM = r["GiaKM"] != DBNull.Value;
            int giaBan = Db.GiaBan(r);
            string loaiText = Db.LoaiSPText(r["Loai"]);

            int phanTramGiam = 0;
            if (coKM && giaGoc > 0)
            {
                phanTramGiam = (int)Math.Round((1.0 - (double)giaBan / giaGoc) * 100);
            }

            string imgUrl = Convert.ToString(r["DuongDanAnh"]);
            if (string.IsNullOrEmpty(imgUrl)) imgUrl = "~/Content/images/combo-bap-nuoc.png";

            sb.Append("<div class='concession-card'>");
            sb.Append("  <div class='concession-img-wrap'>");
            sb.Append("    <img src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl(imgUrl)) + "' alt='" + Db.H(ten) + "' class='concession-img' onerror=\"this.src='" + System.Web.HttpUtility.HtmlAttributeEncode(ResolveUrl("~/Content/images/combo-bap-nuoc.png")) + "'\" />");
            sb.Append("    <span class='concession-tag tag-" + Db.H(r["Loai"]).ToLower() + "'>" + Db.H(loaiText) + "</span>");
            if (phanTramGiam > 0)
            {
                sb.Append("    <span class='concession-discount'>-" + phanTramGiam + "%</span>");
            }
            sb.Append("  </div>");

            sb.Append("  <div class='concession-body'>");
            sb.Append("    <div class='concession-name'>" + Db.H(ten) + "</div>");
            if (!string.IsNullOrEmpty(Convert.ToString(r["MoTa"])))
            {
                sb.Append("    <div class='concession-desc'>" + Db.H(r["MoTa"]) + "</div>");
            }

            sb.Append("    <div class='concession-footer'>");
            sb.Append("      <div class='concession-price'>");
            if (coKM)
            {
                sb.Append("        <span class='price-old'>" + giaGoc.ToString("N0") + "đ</span>");
            }
            sb.Append("        <b class='price-current'>" + giaBan.ToString("N0") + "đ</b>");
            sb.Append("      </div>");

            sb.Append("      <div class='snack-stepper'>");
            sb.Append("        <button type='button' class='snack-btn minus' data-id='" + maSP + "' title='Giảm'>−</button>");
            sb.Append("        <input type='text' readonly id='snack_qty_" + maSP + "' class='snack-qty-input' data-id='" + maSP + "' data-name='" + Db.H(ten) + "' data-price='" + giaBan + "' value='0' />");
            sb.Append("        <button type='button' class='snack-btn plus' data-id='" + maSP + "' title='Tăng'>+</button>");
            sb.Append("      </div>");
            sb.Append("    </div>");

            sb.Append("  </div>");
            sb.Append("</div>");
        }

        litConcessions.Text = sb.ToString();
    }

    protected void btnDat_Click(object sender, EventArgs e)
    {
        if (Session["user"] == null)
        {
            Response.Redirect("~/DangNhap.aspx?returnUrl=" + Server.UrlEncode(Request.RawUrl), true);
            return;
        }

        if (suat == null || (DateTime)suat["GioBatDau"] <= DateTime.Now)
        {
            lblMsg.Text = "Suất chiếu không hợp lệ hoặc đã qua giờ bắt đầu. Vui lòng chọn suất khác.";
            return;
        }

        // 1. Phân tích danh sách ghế đã chọn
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

        // 2. Phân tích bắp nước đã chọn (định dạng: MaSP:SoLuong,MaSP:SoLuong)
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

        int maPhong = (int)suat["MaPhong"], giaSuat = (int)suat["GiaVe"];
        string user = (string)Session["user"];
        int maDonMoi = 0;

        using (var cn = new SqlConnection(Db.ConnStr))
        {
            cn.Open();
            using (SqlTransaction tx = cn.BeginTransaction())
            {
                try
                {
                    // 3. Tính tiền từng ghế theo loại (Thường / VIP / Đôi)
                    var giaCacGhe = new List<int>();
                    int tongTienGhe = 0;
                    foreach (int id in ids)
                    {
                        var c = new SqlCommand("SELECT LoaiGhe FROM Ghe WHERE MaGhe=@g AND MaPhong=@p", cn, tx);
                        c.Parameters.AddWithValue("@g", id);
                        c.Parameters.AddWithValue("@p", maPhong);
                        object loai = c.ExecuteScalar();
                        if (loai == null || loai == DBNull.Value) throw new InvalidOperationException("Ghế #" + id + " không tồn tại trong phòng chiếu.");

                        int gv = Db.GiaGhe(giaSuat, Convert.ToString(loai));
                        giaCacGhe.Add(gv);
                        tongTienGhe = checked(tongTienGhe + gv);
                    }

                    // 4. Tính tiền bắp nước từ bảng SanPham
                    int tongTienBap = 0;
                    var snackPrices = new Dictionary<int, int>();
                    foreach (var kvp in snacks)
                    {
                        var cSp = new SqlCommand("SELECT Gia, GiaKM FROM SanPham WHERE MaSP=@sp AND DangBan=1 AND An=0", cn, tx);
                        cSp.Parameters.AddWithValue("@sp", kvp.Key);
                        using (var reader = cSp.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int gGoc = Convert.ToInt32(reader["Gia"]);
                                int gBan = reader["GiaKM"] != DBNull.Value ? Convert.ToInt32(reader["GiaKM"]) : gGoc;
                                snackPrices[kvp.Key] = gBan;
                                tongTienBap = checked(tongTienBap + checked(gBan * kvp.Value));
                            }
                        }
                    }

                    int tongDon = checked(tongTienGhe + tongTienBap);

                    // 5. Thêm đơn hàng vào DonDatVe (Sử dụng Username để tương thích khóa chính Acounts)
                    var ins = new SqlCommand(
                        "INSERT INTO DonDatVe (Username, MaSuat, TongTien, TrangThai) " +
                        "OUTPUT INSERTED.MaDon VALUES (@u, @s, @t, 'ChoThanhToan')", cn, tx);
                    ins.Parameters.AddWithValue("@u", user);
                    ins.Parameters.AddWithValue("@s", maSuat);
                    ins.Parameters.AddWithValue("@t", tongDon);
                    int maDon = (int)ins.ExecuteScalar();

                    // 6. Thêm chi tiết ghế vào ChiTietDatVe (Kiểm tra UNIQUE constraint chống trùng ghế)
                    for (int i = 0; i < ids.Count; i++)
                    {
                        var d = new SqlCommand(
                            "INSERT INTO ChiTietDatVe (MaDon, MaSuat, MaGhe, GiaVe) VALUES (@d, @s, @g, @gv)", cn, tx);
                        d.Parameters.AddWithValue("@d", maDon);
                        d.Parameters.AddWithValue("@s", maSuat);
                        d.Parameters.AddWithValue("@g", ids[i]);
                        d.Parameters.AddWithValue("@gv", giaCacGhe[i]);
                        d.ExecuteNonQuery();
                    }

                    // 7. Thêm chi tiết bắp nước vào ChiTietBapNuoc (Sử dụng ID_P chuẩn Thầy)
                    foreach (var kvp in snacks)
                    {
                        if (snackPrices.ContainsKey(kvp.Key))
                        {
                            var b = new SqlCommand(
                                "INSERT INTO ChiTietBapNuoc (MaDon, ID_P, SoLuong, DonGia) VALUES (@d, @sp, @sl, @g)", cn, tx);
                            b.Parameters.AddWithValue("@d", maDon);
                            b.Parameters.AddWithValue("@sp", kvp.Key);
                            b.Parameters.AddWithValue("@sl", kvp.Value);
                            b.Parameters.AddWithValue("@g", snackPrices[kvp.Key]);
                            b.ExecuteNonQuery();
                        }
                    }

                    // 8. Commit Transaction thành công!
                    tx.Commit();
                    maDonMoi = maDon;
                }
                catch (SqlException ex)
                {
                    if (tx.Connection != null) tx.Rollback();
                    // Mã lỗi 2627 / 2601: Ràng buộc UNIQUE (MaSuat, MaGhe) bị vi phạm khi 2 khách đặt cùng 1 ghế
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
            // Chuyển hướng sang bước thanh toán hóa đơn
            Response.Redirect("~/ThanhToan.aspx?madon=" + maDonMoi, true);
        }
        else
        {
            // Refresh lại sơ đồ ghế và danh mục bắp nước nếu xảy ra lỗi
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
            DataTable dt = Db.Query(
                "SELECT d.Username, ISNULL(NULLIF(a.Fullname, N''), d.Username) AS HoTen, d.SoSao, d.NoiDung, d.NgayTao " +
                "FROM dbo.DanhGiaPhim d LEFT JOIN dbo.Acounts a ON a.Username = d.Username " +
                "WHERE d.ID_P = @id ORDER BY d.NgayTao DESC",
                Db.P("@id", maPhim));

            if (dt.Rows.Count == 0)
            {
                litRatingSummary.Text = "Chưa có đánh giá";
                litReviews.Text = "<p class='muted'>Hãy là người đầu tiên đánh giá bộ phim này!</p>";
                return;
            }

            double sum = 0;
            var sb = new StringBuilder();
            foreach (DataRow r in dt.Rows)
            {
                int sao = Math.Max(0, Math.Min(5, Convert.ToInt32(r["SoSao"])));
                sum += sao;
                string stars = new string('★', sao) + new string('☆', 5 - sao);
                sb.Append("<div style='padding:12px 0; border-bottom:1px solid var(--line);'>");
                sb.Append("<div style='display:flex; justify-content:space-between; align-items:center; gap:8px; flex-wrap:wrap;'>");
                sb.Append("<div><strong>" + Db.H(r["HoTen"]) + "</strong> <span style='color:#ffd700; margin-left:6px;'>" + stars + "</span></div>");
                sb.Append("<span class='muted' style='font-size:12px;'>" + Convert.ToDateTime(r["NgayTao"]).ToString("HH:mm dd/MM/yyyy") + "</span>");
                sb.Append("</div>");
                if (!string.IsNullOrWhiteSpace(Convert.ToString(r["NoiDung"])))
                {
                    sb.Append("<p style='margin:6px 0 0;'>" + Db.H(r["NoiDung"]) + "</p>");
                }
                sb.Append("</div>");
            }

            double avg = sum / dt.Rows.Count;
            litRatingSummary.Text = avg.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " / 5.0 ★ (" + dt.Rows.Count + " đánh giá)";
            litReviews.Text = sb.ToString();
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

        DataTable exist = Db.Query("SELECT MaDG FROM dbo.DanhGiaPhim WHERE ID_P=@p AND Username=@u", Db.P("@p", maPhim), Db.P("@u", user));
        if (exist.Rows.Count > 0)
        {
            Db.Exec("UPDATE dbo.DanhGiaPhim SET SoSao=@s, NoiDung=@nd, NgayTao=GETDATE() WHERE ID_P=@p AND Username=@u",
                Db.P("@s", sao), Db.P("@nd", noiDung), Db.P("@p", maPhim), Db.P("@u", user));
            lblReviewMsg.Text = "✓ Đã cập nhật đánh giá của bạn cho bộ phim này!";
        }
        else
        {
            Db.Exec("INSERT INTO dbo.DanhGiaPhim (ID_P, Username, SoSao, NoiDung) VALUES (@p, @u, @s, @nd)",
                Db.P("@p", maPhim), Db.P("@u", user), Db.P("@s", sao), Db.P("@nd", noiDung));
            lblReviewMsg.Text = "✓ Cảm ơn bạn đã gửi đánh giá phim!";
        }
        lblReviewMsg.CssClass = "msg ok";
        txtBinhLuan.Text = "";
        BuildReviews();
    }
}
