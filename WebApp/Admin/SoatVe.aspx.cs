using System;
using System.Linq;
using System.Text.RegularExpressions;

public partial class AdminSoatVe : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) BindChecked();
    }

    void BindChecked()
    {
        using (var db = DbContextHelper.GetContext())
        {
            var checkedOrders = (from d in db.DonDatVes
                                 join s in db.SuatChieus on d.MaSuat equals s.MaSuat
                                 join p in db.PageItems on s.ID_P equals p.ID_P
                                 join pc in db.PhongChieus on s.MaPhong equals pc.MaPhong
                                 where d.DaCheckIn
                                 orderby d.ThoiGianCheckIn descending
                                 select new
                                 {
                                     d.MaDon,
                                     TenDangNhap = d.Username,
                                     d.ThoiGianCheckIn,
                                     TenPhim = p.Title,
                                     pc.TenPhong,
                                     s.GioBatDau
                                 }).Take(15).ToList();

            var orderIds = checkedOrders.Select(x => x.MaDon).ToList();
            var seatsByOrder = (from c in db.ChiTietDatVes
                                join g in db.Ghes on c.MaGhe equals g.MaGhe
                                where orderIds.Contains(c.MaDon)
                                orderby g.Hang, g.SoGhe
                                select new { c.MaDon, Seat = g.Hang.ToString() + g.SoGhe })
                               .ToList()
                               .GroupBy(x => x.MaDon)
                               .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.Seat)));

            var viewModels = checkedOrders.Select(o => new
            {
                o.MaDon,
                o.TenDangNhap,
                o.ThoiGianCheckIn,
                o.TenPhim,
                o.TenPhong,
                o.GioBatDau,
                DanhSachGhe = seatsByOrder.ContainsKey(o.MaDon) ? seatsByOrder[o.MaDon] : ""
            }).ToList();

            rptChecked.DataSource = viewModels;
            rptChecked.DataBind();
            litEmpty.Text = viewModels.Count == 0
                ? "<p class='muted' style='margin-top:10px;'>Chưa có vé nào được Check-in vào rạp.</p>"
                : "";
        }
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
        using (var db = DbContextHelper.GetContext())
        {
            var r = (from d in db.DonDatVes
                     join s in db.SuatChieus on d.MaSuat equals s.MaSuat
                     join p in db.PageItems on s.ID_P equals p.ID_P
                     join pc in db.PhongChieus on s.MaPhong equals pc.MaPhong
                     where d.MaDon == maDon
                     select new
                     {
                         d.MaDon,
                         d.Username,
                         d.TongTien,
                         d.TrangThai,
                         d.DaCheckIn,
                         d.ThoiGianCheckIn,
                         TenPhim = p.Title,
                         pc.TenPhong,
                         s.GioBatDau
                     }).FirstOrDefault();

            if (r == null)
            {
                lblMsg.Text = "❌ Không tìm thấy vé #ZNP-" + maDon + " trong hệ thống!";
                lblMsg.CssClass = "msg full err";
                return;
            }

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

            pnlKetQua.Visible = true;
            hfMaDonCheck.Value = maDon.ToString();
            litMaDon.Text = maDon.ToString();
            litKhach.Text = Db.H(r.Username);
            litPhim.Text = Db.H(r.TenPhim);
            litSuat.Text = Db.H(r.TenPhong) + " · " + r.GioBatDau.ToString("HH:mm dd/MM/yyyy");
            litGhe.Text = Db.H(string.Join(", ", gheList));
            string bap = string.Join(", ", bapList);
            litBap.Text = string.IsNullOrEmpty(bap) ? "Không có" : Db.H(bap);
            litTien.Text = r.TongTien.ToString("N0") + "đ";

            bool quaHanSuat = r.GioBatDau.AddHours(3) < DateTime.Now;

            if (r.TrangThai != "DaThanhToan")
            {
                litBadgeTrangThai.Text = "<span class='badge b-hot' style='position:static;background:#f59e0b;'>⚠️ " + Db.H(Db.TrangThaiText(r.TrangThai)) + "</span>";
                lblMsg.Text = "⛔ Vé chưa thanh toán hoặc đã bị hủy — KHÔNG hợp lệ để vào rạp!";
                lblMsg.CssClass = "msg full err";
                btnCheckIn.Visible = false;
            }
            else if (r.DaCheckIn)
            {
                string luc = r.ThoiGianCheckIn.HasValue ? r.ThoiGianCheckIn.Value.ToString("HH:mm:ss dd/MM/yyyy") : "";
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
    }

    protected void btnCheckIn_Click(object sender, EventArgs e)
    {
        int maDon;
        if (!int.TryParse(hfMaDonCheck.Value, out maDon) || maDon <= 0) return;

        bool updated = false;
        using (var db = DbContextHelper.GetContext())
        {
            var don = db.DonDatVes.FirstOrDefault(d =>
                d.MaDon == maDon && d.TrangThai == "DaThanhToan" && !d.DaCheckIn);
            if (don != null)
            {
                don.DaCheckIn = true;
                don.ThoiGianCheckIn = DateTime.Now;
                db.SubmitChanges();
                updated = true;
            }
        }

        if (updated)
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
