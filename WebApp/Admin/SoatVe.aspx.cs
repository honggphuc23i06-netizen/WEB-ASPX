using System;
using System.Data;
using System.Text.RegularExpressions;

public partial class AdminSoatVe : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindChecked();
    }

    void BindChecked()
    {
        DataTable dt = Db.Query(
            "SELECT TOP 15 d.MaDon, d.Username AS TenDangNhap, d.ThoiGianCheckIn, p.TenPhim, pc.TenPhong, s.GioBatDau, " +
            "STUFF((SELECT ', ' + g.Hang + CAST(g.SoGhe AS varchar(3)) FROM ChiTietDatVe c JOIN Ghe g ON g.MaGhe=c.MaGhe WHERE c.MaDon=d.MaDon ORDER BY g.Hang, g.SoGhe FOR XML PATH('')), 1, 2, '') AS DanhSachGhe " +
            "FROM DonDatVe d JOIN SuatChieu s ON s.MaSuat=d.MaSuat JOIN Phim p ON p.MaPhim=s.ID_P JOIN PhongChieu pc ON pc.MaPhong=s.MaPhong " +
            "WHERE ISNULL(d.DaCheckIn, 0) = 1 ORDER BY d.ThoiGianCheckIn DESC");
        rptChecked.DataSource = dt;
        rptChecked.DataBind();
        litEmpty.Text = dt.Rows.Count == 0
            ? "<p class='muted' style='margin-top:10px;'>Chưa có vé nào được Check-in vào rạp.</p>"
            : "";
    }

    int ParseMaDon(string raw)
    {
        if (string.IsNullOrWhiteSpace(raw)) return 0;
        Match m = Regex.Match(raw.Trim(), @"(\d+)$");
        int id;
        return m.Success && int.TryParse(m.Groups[1].Value, out id) ? id : 0;
    }

    protected void btnKiemTra_Click(object sender, EventArgs e)
    {
        pnlKetQua.Visible = false;
        btnCheckIn.Visible = false;
        lblMsg.Text = "";

        int maDon = ParseMaDon(txtMaVe.Text);
        if (maDon <= 0)
        {
            lblMsg.Text = "⚠️ Mã vé không hợp lệ. Vui lòng nhập mã số đơn (VD: ZNP-1 hoặc 1).";
            lblMsg.CssClass = "msg full err";
            return;
        }

        LoadTicketInfo(maDon);
    }

    void LoadTicketInfo(int maDon)
    {
        DataTable dt = Db.Query(
            "SELECT d.MaDon, d.Username, d.TongTien, d.TrangThai, ISNULL(d.DaCheckIn, 0) AS DaCheckIn, d.ThoiGianCheckIn, " +
            "       p.TenPhim, pc.TenPhong, s.GioBatDau, " +
            "       STUFF((SELECT ', ' + g.Hang + CAST(g.SoGhe AS varchar(3)) FROM ChiTietDatVe c JOIN Ghe g ON g.MaGhe=c.MaGhe WHERE c.MaDon=d.MaDon ORDER BY g.Hang, g.SoGhe FOR XML PATH('')), 1, 2, '') AS DanhSachGhe, " +
            "       STUFF((SELECT ', ' + CAST(cb.SoLuong AS varchar(3)) + N'x ' + sp.TenSP FROM ChiTietBapNuoc cb JOIN SanPham sp ON sp.MaSP=cb.ID_P WHERE cb.MaDon=d.MaDon ORDER BY cb.MaCTBN FOR XML PATH('')), 1, 2, '') AS DanhSachBapNuoc " +
            "FROM DonDatVe d JOIN SuatChieu s ON s.MaSuat=d.MaSuat JOIN Phim p ON p.MaPhim=s.ID_P JOIN PhongChieu pc ON pc.MaPhong=s.MaPhong " +
            "WHERE d.MaDon = @id", Db.P("@id", maDon));

        if (dt.Rows.Count == 0)
        {
            lblMsg.Text = "❌ Không tìm thấy vé #ZNP-" + maDon + " trong hệ thống!";
            lblMsg.CssClass = "msg full err";
            return;
        }

        DataRow r = dt.Rows[0];
        pnlKetQua.Visible = true;
        hfMaDonCheck.Value = maDon.ToString();
        litMaDon.Text = maDon.ToString();
        litKhach.Text = Db.H(r["Username"]);
        litPhim.Text = Db.H(r["TenPhim"]);
        litSuat.Text = Db.H(r["TenPhong"]) + " · " + (r["GioBatDau"] == DBNull.Value ? "" : Convert.ToDateTime(r["GioBatDau"]).ToString("HH:mm dd/MM/yyyy"));
        litGhe.Text = Db.H(r["DanhSachGhe"]);
        string bap = Convert.ToString(r["DanhSachBapNuoc"]);
        litBap.Text = string.IsNullOrEmpty(bap) ? "Không có" : Db.H(bap);
        litTien.Text = (r["TongTien"] == DBNull.Value ? 0 : Convert.ToInt32(r["TongTien"])).ToString("N0") + "đ";

        string tt = Convert.ToString(r["TrangThai"]);
        bool daCheckIn = Convert.ToBoolean(r["DaCheckIn"]);
        bool quaHanSuat = r["GioBatDau"] != DBNull.Value && Convert.ToDateTime(r["GioBatDau"]).AddHours(3) < DateTime.Now;

        if (tt != "DaThanhToan")
        {
            litBadgeTrangThai.Text = "<span class='badge b-hot' style='position:static;background:#f59e0b;'>⚠️ " + Db.H(Db.TrangThaiText(tt)) + "</span>";
            lblMsg.Text = "⛔ Vé chưa thanh toán hoặc đã bị hủy — KHÔNG hợp lệ để vào rạp!";
            lblMsg.CssClass = "msg full err";
            btnCheckIn.Visible = false;
        }
        else if (daCheckIn)
        {
            string luc = r["ThoiGianCheckIn"] == DBNull.Value ? "" : Convert.ToDateTime(r["ThoiGianCheckIn"]).ToString("HH:mm:ss dd/MM/yyyy");
            litBadgeTrangThai.Text = "<span class='badge b-hot' style='position:static;background:#d92d20;'>⛔ ĐÃ SỬ DỤNG</span>";
            lblMsg.Text = "⛔ CẢNH BÁO: Vé #ZNP-" + maDon + " đã được Check-in vào rạp lúc " + luc + " (không thể dùng lại lần 2)!";
            lblMsg.CssClass = "msg full err";
            btnCheckIn.Visible = false;
        }
        else if (quaHanSuat)
        {
            litBadgeTrangThai.Text = "<span class='badge b-hot' style='position:static;background:#6b7280;'>⌛ ĐÃ QUA SUẤT CHIẾU</span>";
            lblMsg.Text = "⛔ Vé #ZNP-" + maDon + " thuộc suất chiếu đã kết thúc, không thể Check-in!";
            lblMsg.CssClass = "msg full err";
            btnCheckIn.Visible = false;
        }
        else
        {
            litBadgeTrangThai.Text = "<span class='badge b-hot' style='position:static;background:#0f8a4b;'>✓ HỢP LỆ - SẴN SÀNG VÀO RẠP</span>";
            lblMsg.Text = "✅ Vé hợp lệ! Bấm nút bên dưới để xác nhận Check-in cho khách vào phòng chiếu.";
            lblMsg.CssClass = "msg full grn";
            btnCheckIn.Visible = true;
        }
    }

    protected void btnCheckIn_Click(object sender, EventArgs e)
    {
        int maDon;
        if (!int.TryParse(hfMaDonCheck.Value, out maDon) || maDon <= 0) return;

        int rows = Db.Exec(
            "UPDATE dbo.DonDatVe SET DaCheckIn = 1, ThoiGianCheckIn = GETDATE() " +
            "WHERE MaDon = @id AND TrangThai = 'DaThanhToan' AND ISNULL(DaCheckIn, 0) = 0",
            Db.P("@id", maDon));

        if (rows > 0)
        {
            Db.GhiLogAdmin(Convert.ToString(Session["user"]), "Soát vé QR", "Xác nhận Check-in vào rạp cho vé #ZNP-" + maDon);
            LoadTicketInfo(maDon);
            lblMsg.Text = "✅ Đã Check-in thành công vé #ZNP-" + maDon + "! Mời khách vào phòng chiếu.";
            lblMsg.CssClass = "msg full grn";
        }
        else
        {
            LoadTicketInfo(maDon);
        }

        BindChecked();
    }
}
