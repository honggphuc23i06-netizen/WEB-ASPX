using System;
using System.Linq;
using System.Web.UI.WebControls;

public partial class AdminPhim : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Bind();
    }

    void Bind()
    {
        using (var db = DbContextHelper.GetContext())
        {
            var list = (from p in db.PageItems
                        join mp in db.MovieProfiles on p.ID_P equals mp.ID_P into mpj
                        from mp in mpj.DefaultIfEmpty()
                        where p.ItemType == 1
                        orderby p.ID_P descending
                        select new
                        {
                            MaPhim = (int)p.ID_P,
                            TenPhim = p.Title,
                            NamPhatHanh = mp != null ? mp.NamPhatHanh : null,
                            NhanPhim = mp != null ? mp.NhanPhim : "",
                            DoTuoi = mp != null ? mp.DoTuoi : "",
                            An = p.Hide ?? false
                        }).ToList();

            rpt.DataSource = list;
            rpt.DataBind();
        }
    }

    static string Vn(string s) { return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }

    protected void btnThem_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTen.Text))
        {
            lblMsg.Text = "Vui lòng nhập tên phim.";
            lblMsg.CssClass = "msg full err";
            return;
        }

        int? nam = null, tl = null;
        int v;
        if (!string.IsNullOrWhiteSpace(txtNam.Text))
        {
            if (!int.TryParse(txtNam.Text, out v) || v < 1900 || v > 2100)
            {
                lblMsg.Text = "Năm phát hành không hợp lệ (1900 - 2100).";
                lblMsg.CssClass = "msg full err";
                return;
            }
            nam = v;
        }
        if (!string.IsNullOrWhiteSpace(txtTL.Text))
        {
            if (!int.TryParse(txtTL.Text, out v) || v <= 0)
            {
                lblMsg.Text = "Thời lượng không hợp lệ (phải lớn hơn 0).";
                lblMsg.CssClass = "msg full err";
                return;
            }
            tl = v;
        }

        string thuongHieu = Vn(txtThuongHieu.Text) ?? "Marvel";
        string posterVal = Vn(txtPoster.Text);
        if (fuPoster.HasFile)
        {
            string uploadErr;
            string saved = Db.SaveUploadedImage(fuPoster.PostedFile, "poster", out uploadErr);
            if (!string.IsNullOrEmpty(uploadErr))
            {
                lblMsg.Text = uploadErr;
                lblMsg.CssClass = "msg full err";
                return;
            }
            if (!string.IsNullOrEmpty(saved)) posterVal = saved;
        }

        string adminUser = Convert.ToString(Session["user"]) ?? "admin";
        string tenPhim = txtTen.Text.Trim();
        string theLoai = Vn(txtLoai.Text);
        string nhanPhim = Vn(ddlNhan.SelectedValue);
        string lopPoster = ddlPoster.SelectedValue;
        string daoDien = Vn(txtDaoDien.Text);
        string moTa = Vn(txtMoTa.Text);
        string doTuoi = ddlTuoi.SelectedValue;

        int editId;
        if (int.TryParse(hfEditId.Value, out editId) && editId > 0)
        {
            using (var db = DbContextHelper.GetContext())
            {
                var p = db.PageItems.FirstOrDefault(x => x.ID_P == editId && x.ItemType == 1);
                if (p != null)
                {
                    p.Title = tenPhim;
                    if (moTa != null) p.Sumary = moTa;
                    if (posterVal != null) p.Image = posterVal;
                    if (theLoai != null)
                    {
                        var mn = db.Menus.FirstOrDefault(m => m.Lable == theLoai);
                        if (mn != null) p.ID_MN = mn.ID_MN;
                    }
                    p.ModiDate = DateTime.Now;

                    var mp = db.MovieProfiles.FirstOrDefault(x => x.ID_P == editId);
                    if (mp == null)
                    {
                        db.MovieProfiles.InsertOnSubmit(new MovieProfile
                        {
                            ID_P = editId,
                            ThuongHieu = thuongHieu,
                            NhanPhim = nhanPhim,
                            NamPhatHanh = nam,
                            LopPoster = lopPoster,
                            ThoiLuong = tl,
                            DaoDien = daoDien,
                            DoTuoi = doTuoi,
                            DangChieu = true
                        });
                    }
                    else
                    {
                        mp.ThuongHieu = thuongHieu;
                        mp.NhanPhim = nhanPhim;
                        mp.NamPhatHanh = nam;
                        mp.LopPoster = lopPoster;
                        mp.ThoiLuong = tl;
                        mp.DaoDien = daoDien;
                        mp.DoTuoi = doTuoi;
                    }
                    db.SubmitChanges();
                }
            }

            Db.GhiLogAdmin(adminUser, "Sửa phim", "Cập nhật phim #" + editId + ": " + tenPhim);
            ResetForm();
            lblMsg.Text = "Đã cập nhật thông tin phim #" + editId + " thành công!";
            lblMsg.CssClass = "msg full grn";
            Bind();
            return;
        }

        using (var db = DbContextHelper.GetContext())
        {
            long? idMn = null;
            if (theLoai != null)
                idMn = db.Menus.Where(m => m.Lable == theLoai).Select(m => (long?)m.ID_MN).FirstOrDefault();
            if (!idMn.HasValue)
                idMn = db.Menus.Where(m => m.ID_MN == 3).Select(m => (long?)m.ID_MN).FirstOrDefault();

            long nextOrder = (db.PageItems.Where(x => x.ItemType == 1).Max(x => x.OrderKey) ?? 0) + 1;

            var p = new PageItem
            {
                ID_MN = idMn,
                Title = tenPhim,
                Sumary = moTa ?? tenPhim,
                Contents = "Đạo diễn: " + (daoDien ?? "Đang cập nhật") + ". Thời lượng: " + (tl ?? 120) + " phút.",
                Image = posterVal ?? "~/Content/images/the-avengers.png",
                CreaDate = DateTime.Now,
                ModiDate = DateTime.Now,
                OrderKey = nextOrder,
                UserAdd = adminUser,
                Hide = false,
                ItemType = 1
            };
            db.PageItems.InsertOnSubmit(p);
            db.SubmitChanges();

            db.MovieProfiles.InsertOnSubmit(new MovieProfile
            {
                ID_P = p.ID_P,
                ThuongHieu = thuongHieu,
                NhanPhim = nhanPhim,
                NamPhatHanh = nam,
                LopPoster = lopPoster ?? "poster-1",
                ThoiLuong = tl,
                DaoDien = daoDien,
                DoTuoi = doTuoi ?? "T13",
                DangChieu = true
            });
            db.SubmitChanges();
        }

        Db.GhiLogAdmin(adminUser, "Thêm phim", "Thêm phim mới: " + tenPhim);
        ResetForm();
        lblMsg.Text = "Đã thêm phim mới thành công vào hệ thống!";
        lblMsg.CssClass = "msg full grn";
        Bind();
    }

    void ResetForm()
    {
        hfEditId.Value = "";
        litFormTitle.Text = "Thêm phim mới (Bảng PageItems & MovieProfiles)";
        btnThem.Text = "Thêm phim vào hệ thống";
        btnHuySua.Visible = false;
        txtTen.Text = txtThuongHieu.Text = txtLoai.Text = txtDaoDien.Text = txtNam.Text = txtTL.Text = txtMoTa.Text = txtPoster.Text = "";
        if (ddlNhan.Items.Count > 0) ddlNhan.SelectedIndex = 0;
        if (ddlPoster.Items.Count > 0) ddlPoster.SelectedIndex = 0;
        if (ddlTuoi.Items.Count > 0) ddlTuoi.SelectedIndex = 0;
    }

    protected void btnHuySua_Click(object sender, EventArgs e)
    {
        ResetForm();
        lblMsg.Text = "";
    }

    protected void rpt_ItemCommand(object source, RepeaterCommandEventArgs e)
    {
        int ma;
        if (!int.TryParse(Convert.ToString(e.CommandArgument), out ma)) return;

        if (e.CommandName == "sua")
        {
            using (var db = DbContextHelper.GetContext())
            {
                var r = (from p in db.PageItems
                         join mp in db.MovieProfiles on p.ID_P equals mp.ID_P into mpj
                         from mp in mpj.DefaultIfEmpty()
                         join m in db.Menus on p.ID_MN equals m.ID_MN into mj
                         from m in mj.DefaultIfEmpty()
                         where p.ID_P == ma && p.ItemType == 1
                         select new
                         {
                             TenPhim = p.Title,
                             ThuongHieu = mp != null ? mp.ThuongHieu : "",
                             TheLoai = m != null ? m.Lable : "",
                             DaoDien = mp != null ? mp.DaoDien : "",
                             NamPhatHanh = mp != null ? mp.NamPhatHanh : null,
                             ThoiLuong = mp != null ? mp.ThoiLuong : null,
                             DuongDanPoster = p.Image,
                             MoTa = p.Sumary,
                             NhanPhim = mp != null ? mp.NhanPhim : "",
                             DoTuoi = mp != null ? mp.DoTuoi : "",
                             LopPoster = mp != null ? mp.LopPoster : ""
                         }).FirstOrDefault();

                if (r != null)
                {
                    hfEditId.Value = ma.ToString();
                    txtTen.Text = r.TenPhim ?? "";
                    txtThuongHieu.Text = r.ThuongHieu ?? "";
                    txtLoai.Text = r.TheLoai ?? "";
                    txtDaoDien.Text = r.DaoDien ?? "";
                    txtNam.Text = r.NamPhatHanh.HasValue ? r.NamPhatHanh.Value.ToString() : "";
                    txtTL.Text = r.ThoiLuong.HasValue ? r.ThoiLuong.Value.ToString() : "";
                    txtPoster.Text = r.DuongDanPoster ?? "";
                    txtMoTa.Text = r.MoTa ?? "";

                    if (ddlNhan.Items.FindByValue(r.NhanPhim ?? "") != null) ddlNhan.SelectedValue = r.NhanPhim ?? "";
                    if (ddlTuoi.Items.FindByValue(r.DoTuoi ?? "") != null) ddlTuoi.SelectedValue = r.DoTuoi ?? "";
                    if (ddlPoster.Items.FindByValue(r.LopPoster ?? "") != null) ddlPoster.SelectedValue = r.LopPoster ?? "";

                    litFormTitle.Text = "Chỉnh sửa phim #" + ma;
                    btnThem.Text = "Lưu cập nhật phim";
                    btnHuySua.Visible = true;
                    lblMsg.Text = "Đang chỉnh sửa phim #" + ma + ". Hãy thay đổi thông tin và bấm 'Lưu cập nhật phim'.";
                    lblMsg.CssClass = "msg full";
                }
            }
            return;
        }
        else if (e.CommandName == "an")
        {
            using (var db = DbContextHelper.GetContext())
            {
                var p = db.PageItems.FirstOrDefault(x => x.ID_P == ma && x.ItemType == 1);
                if (p != null)
                {
                    p.Hide = !(p.Hide ?? false);
                    p.ModiDate = DateTime.Now;
                    db.SubmitChanges();
                }
            }
            lblMsg.Text = "Đã thay đổi trạng thái Ẩn / Hiện của phim #" + ma + ".";
            lblMsg.CssClass = "msg full grn";
        }
        else if (e.CommandName == "xoa")
        {
            using (var db = DbContextHelper.GetContext())
            {
                if (db.SuatChieus.Any(s => s.ID_P == ma))
                {
                    lblMsg.Text = "Không thể xóa: Phim #" + ma + " đã có suất chiếu trong hệ thống! Vui lòng dùng nút 'Ẩn' để ngừng chiếu.";
                    lblMsg.CssClass = "msg full err";
                    return;
                }

                var mp = db.MovieProfiles.FirstOrDefault(x => x.ID_P == ma);
                if (mp != null) db.MovieProfiles.DeleteOnSubmit(mp);

                var p = db.PageItems.FirstOrDefault(x => x.ID_P == ma && x.ItemType == 1);
                if (p != null) db.PageItems.DeleteOnSubmit(p);

                db.SubmitChanges();
            }
            lblMsg.Text = "Đã xóa phim #" + ma + " thành công.";
            lblMsg.CssClass = "msg full grn";
        }
        Bind();
    }
}
