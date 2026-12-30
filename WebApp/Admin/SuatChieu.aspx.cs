using System;
using System.Linq;
using System.Web.UI.WebControls;

public partial class AdminSuatChieu : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            LoadDropdowns();
            txtGioBatDau.Text = DateTime.Today.AddDays(1).AddHours(19).AddMinutes(30).ToString("yyyy-MM-ddTHH:mm");
            Bind();
        }
    }

    void LoadDropdowns()
    {
        using (var db = DbContextHelper.GetContext())
        {
            var phimList = db.PageItems
                .Where(p => p.ItemType == 1 && (p.Hide == null || p.Hide == false))
                .OrderBy(p => p.Title)
                .Select(p => new { MaPhim = (int)p.ID_P, TenPhim = p.Title })
                .ToList();

            ddlPhim.Items.Clear();
            foreach (var r in phimList)
                ddlPhim.Items.Add(new ListItem("#" + r.MaPhim + " - " + r.TenPhim, r.MaPhim.ToString()));

            var phongList = db.PhongChieus
                .OrderBy(pc => pc.MaPhong)
                .Select(pc => new { pc.MaPhong, pc.TenPhong, pc.LoaiPhong })
                .ToList();

            ddlPhong.Items.Clear();
            foreach (var r in phongList)
                ddlPhong.Items.Add(new ListItem(r.TenPhong + " (" + r.LoaiPhong + ")", r.MaPhong.ToString()));
        }
    }

    void Bind()
    {
        using (var db = DbContextHelper.GetContext())
        {
            var list = (from s in db.SuatChieus
                        join p in db.PageItems on s.ID_P equals p.ID_P
                        join pc in db.PhongChieus on s.MaPhong equals pc.MaPhong
                        orderby s.GioBatDau descending
                        select new
                        {
                            s.MaSuat,
                            TenPhim = p.Title,
                            pc.TenPhong,
                            s.GioBatDau,
                            s.DinhDang,
                            s.GiaVe,
                            SoVeDaBan = db.ChiTietDatVes.Count(c => c.MaSuat == s.MaSuat)
                        }).ToList();

            rpt.DataSource = list;
            rpt.DataBind();
        }
    }

    protected void btnThem_Click(object sender, EventArgs e)
    {
        if (ddlPhim.Items.Count == 0 || ddlPhong.Items.Count == 0)
        {
            lblMsg.Text = "Hệ thống chưa có phim hoặc phòng chiếu.";
            lblMsg.CssClass = "msg full err";
            return;
        }

        DateTime gioBatDau;
        if (!DateTime.TryParse(txtGioBatDau.Text.Trim(), out gioBatDau))
        {
            lblMsg.Text = "Thời gian bắt đầu không hợp lệ (định dạng: yyyy-MM-ddTHH:mm).";
            lblMsg.CssClass = "msg full err";
            return;
        }

        int giaVe;
        if (!int.TryParse(txtGiaVe.Text.Trim(), out giaVe) || giaVe <= 0)
        {
            lblMsg.Text = "Giá vé phải là số nguyên dương lớn hơn 0.";
            lblMsg.CssClass = "msg full err";
            return;
        }

        long maPhim;
        int maPhong;
        if (!long.TryParse(ddlPhim.SelectedValue, out maPhim) || !int.TryParse(ddlPhong.SelectedValue, out maPhong))
        {
            lblMsg.Text = "Phim hoặc phòng chiếu không hợp lệ.";
            lblMsg.CssClass = "msg full err";
            return;
        }
        string dinhDang = ddlDinhDang.SelectedValue;

        int editId;
        bool isEdit = int.TryParse(hfEditId.Value, out editId) && editId > 0;
        string adminUser = Convert.ToString(Session["user"]);

        using (var db = DbContextHelper.GetContext())
        {
            int thoiLuongMoi = db.MovieProfiles
                .Where(mp => mp.ID_P == maPhim)
                .Select(mp => mp.ThoiLuong)
                .FirstOrDefault() ?? 120;
            DateTime ketThucMoi = gioBatDau.AddMinutes(thoiLuongMoi + 15);

            db.Connection.Open();
            using (var tx = db.Connection.BeginTransaction())
            {
                db.Transaction = tx;
                try
                {
                    var existingInRoom = (from s in db.SuatChieus
                                          join mp in db.MovieProfiles on s.ID_P equals mp.ID_P into mpj
                                          from mp in mpj.DefaultIfEmpty()
                                          where s.MaPhong == maPhong && (!isEdit || s.MaSuat != editId)
                                          select new
                                          {
                                              s.GioBatDau,
                                              ThoiLuong = mp != null ? mp.ThoiLuong : null
                                          }).ToList();

                    bool biTrung = existingInRoom.Any(x =>
                        x.GioBatDau < ketThucMoi &&
                        x.GioBatDau.AddMinutes((x.ThoiLuong ?? 120) + 15) > gioBatDau);

                    if (biTrung)
                    {
                        tx.Rollback();
                        lblMsg.Text = "Phòng chiếu này đã có suất chiếu trùng khung giờ (kể cả thời gian dọn phòng 15 phút).";
                        lblMsg.CssClass = "msg full err";
                        return;
                    }

                    if (isEdit)
                    {
                        bool daCoVe = db.ChiTietDatVes.Any(c => c.MaSuat == editId) ||
                                      db.DonDatVes.Any(d => d.MaSuat == editId && (d.TrangThai == "ChoThanhToan" || d.TrangThai == "DaThanhToan"));
                        if (daCoVe)
                        {
                            tx.Rollback();
                            lblMsg.Text = "Không thể chỉnh sửa suất chiếu đã có đơn đặt vé!";
                            lblMsg.CssClass = "msg full err";
                            return;
                        }

                        var suat = db.SuatChieus.FirstOrDefault(s => s.MaSuat == editId);
                        if (suat != null)
                        {
                            suat.ID_P = maPhim;
                            suat.MaPhong = maPhong;
                            suat.GioBatDau = gioBatDau;
                            suat.DinhDang = dinhDang;
                            suat.GiaVe = giaVe;
                        }
                    }
                    else
                    {
                        int nextId = (db.SuatChieus.Max(s => (int?)s.MaSuat) ?? 0) + 1;
                        db.SuatChieus.InsertOnSubmit(new SuatChieu
                        {
                            MaSuat = nextId,
                            ID_P = maPhim,
                            MaPhong = maPhong,
                            GioBatDau = gioBatDau,
                            DinhDang = dinhDang,
                            GiaVe = giaVe
                        });
                    }

                    db.SubmitChanges();
                    tx.Commit();
                }
                catch
                {
                    if (tx.Connection != null) tx.Rollback();
                    throw;
                }
            }
        }

        if (isEdit)
        {
            Db.GhiLogAdmin(adminUser, "Sửa suất chiếu", "Cập nhật suất chiếu #" + editId);
            lblMsg.Text = "Đã cập nhật suất chiếu #" + editId + " thành công!";
        }
        else
        {
            Db.GhiLogAdmin(adminUser, "Thêm suất chiếu", "Tạo suất chiếu mới cho phim #" + maPhim + " lúc " + gioBatDau.ToString("HH:mm dd/MM/yyyy"));
            lblMsg.Text = "Đã tạo suất chiếu mới thành công!";
        }
        lblMsg.CssClass = "msg full grn";
        ResetForm();
        Bind();
    }

    void ResetForm()
    {
        hfEditId.Value = "";
        litFormTitle.Text = "Tạo suất chiếu mới";
        btnThem.Text = "Thêm suất chiếu";
        btnHuySua.Visible = false;
        txtGioBatDau.Text = DateTime.Today.AddDays(1).AddHours(19).AddMinutes(30).ToString("yyyy-MM-ddTHH:mm");
        txtGiaVe.Text = "90000";
        if (ddlPhim.Items.Count > 0) ddlPhim.SelectedIndex = 0;
        if (ddlPhong.Items.Count > 0) ddlPhong.SelectedIndex = 0;
        if (ddlDinhDang.Items.Count > 0) ddlDinhDang.SelectedIndex = 0;
    }

    protected void btnHuySua_Click(object sender, EventArgs e)
    {
        ResetForm();
        lblMsg.Text = "";
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int maSuat;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out maSuat)) return;

        if (e.CommandName == "sua")
        {
            using (var db = DbContextHelper.GetContext())
            {
                var r = db.SuatChieus.FirstOrDefault(s => s.MaSuat == maSuat);
                if (r != null)
                {
                    hfEditId.Value = maSuat.ToString();
                    string pId = r.ID_P.ToString();
                    if (ddlPhim.Items.FindByValue(pId) != null) ddlPhim.SelectedValue = pId;
                    string phId = r.MaPhong.ToString();
                    if (ddlPhong.Items.FindByValue(phId) != null) ddlPhong.SelectedValue = phId;
                    txtGioBatDau.Text = r.GioBatDau.ToString("yyyy-MM-ddTHH:mm");
                    string dd = r.DinhDang ?? "";
                    if (ddlDinhDang.Items.FindByValue(dd) != null) ddlDinhDang.SelectedValue = dd;
                    txtGiaVe.Text = r.GiaVe.ToString();

                    litFormTitle.Text = "Chỉnh sửa suất chiếu #" + maSuat;
                    btnThem.Text = "Lưu cập nhật suất chiếu";
                    btnHuySua.Visible = true;
                    lblMsg.Text = "Đang chỉnh sửa suất chiếu #" + maSuat + ".";
                    lblMsg.CssClass = "msg full";
                }
            }
            return;
        }
        else if (e.CommandName == "xoa")
        {
            using (var db = DbContextHelper.GetContext())
            {
                if (db.ChiTietDatVes.Any(c => c.MaSuat == maSuat) || db.DonDatVes.Any(d => d.MaSuat == maSuat))
                {
                    lblMsg.Text = "Không thể xóa: Suất chiếu này đã có đơn đặt vé trong hệ thống!";
                    lblMsg.CssClass = "msg full err";
                    return;
                }

                var suat = db.SuatChieus.FirstOrDefault(s => s.MaSuat == maSuat);
                if (suat != null)
                {
                    db.SuatChieus.DeleteOnSubmit(suat);
                    db.SubmitChanges();
                }
            }

            Db.GhiLogAdmin(Convert.ToString(Session["user"]), "Xóa suất chiếu", "Xóa suất chiếu #" + maSuat);
            lblMsg.Text = "Đã xóa suất chiếu thành công.";
            lblMsg.CssClass = "msg full grn";
            Bind();
        }
    }
}
