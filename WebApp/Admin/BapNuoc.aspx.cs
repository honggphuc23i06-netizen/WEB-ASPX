using System;
using System.Linq;
using System.Web.UI.WebControls;

public partial class AdminBapNuoc : AdminPage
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
                        join pc in db.ProductConcessions on p.ID_P equals pc.ID_P into pcj
                        from pc in pcj.DefaultIfEmpty()
                        where p.ItemType == 2
                        orderby p.ID_P descending
                        select new
                        {
                            MaSP = (int)p.ID_P,
                            TenSP = p.Title,
                            Loai = pc != null ? pc.Loai : "Combo",
                            Gia = pc != null ? pc.Gia : 0,
                            GiaKM = pc != null ? pc.GiaKM : null,
                            An = p.Hide ?? false,
                            DuongDanAnh = p.Image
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
            lblMsg.Text = "Vui lòng nhập tên món.";
            lblMsg.CssClass = "msg full err";
            return;
        }

        int gia;
        if (!int.TryParse(txtGia.Text.Trim(), out gia) || gia < 0)
        {
            lblMsg.Text = "Giá gốc không hợp lệ (phải là số nguyên không âm).";
            lblMsg.CssClass = "msg full err";
            return;
        }

        int? giaKM = null;
        if (!string.IsNullOrWhiteSpace(txtGiaKM.Text))
        {
            int gkm;
            if (!int.TryParse(txtGiaKM.Text.Trim(), out gkm) || gkm < 0 || gkm > gia)
            {
                lblMsg.Text = "Giá khuyến mãi không hợp lệ (phải nhỏ hơn hoặc bằng giá gốc).";
                lblMsg.CssClass = "msg full err";
                return;
            }
            giaKM = gkm;
        }

        string anhVal = Vn(txtAnh.Text);
        if (fuAnh.HasFile)
        {
            string uploadErr;
            string saved = Db.SaveUploadedImage(fuAnh.PostedFile, "snack", out uploadErr);
            if (!string.IsNullOrEmpty(uploadErr))
            {
                lblMsg.Text = uploadErr;
                lblMsg.CssClass = "msg full err";
                return;
            }
            if (!string.IsNullOrEmpty(saved)) anhVal = saved;
        }

        string adminUser = Convert.ToString(Session["user"]) ?? "admin";
        string tenMon = txtTen.Text.Trim();
        string loai = ddlLoai.SelectedValue;
        string moTa = Vn(txtMoTa.Text);

        int editId;
        if (int.TryParse(hfEditId.Value, out editId) && editId > 0)
        {
            using (var db = DbContextHelper.GetContext())
            {
                var p = db.PageItems.FirstOrDefault(x => x.ID_P == editId && x.ItemType == 2);
                if (p != null)
                {
                    p.Title = tenMon;
                    p.Sumary = moTa ?? p.Sumary;
                    if (anhVal != null) p.Image = anhVal;
                    p.ModiDate = DateTime.Now;

                    var pc = db.ProductConcessions.FirstOrDefault(x => x.ID_P == editId);
                    if (pc == null)
                    {
                        db.ProductConcessions.InsertOnSubmit(new ProductConcession
                        {
                            ID_P = editId,
                            Loai = loai,
                            Gia = gia,
                            GiaKM = giaKM,
                            DangBan = true
                        });
                    }
                    else
                    {
                        pc.Loai = loai;
                        pc.Gia = gia;
                        pc.GiaKM = giaKM;
                    }
                    db.SubmitChanges();
                }
            }

            Db.GhiLogAdmin(adminUser, "Sửa bắp nước", "Cập nhật món #" + editId + ": " + tenMon);
            ResetForm();
            lblMsg.Text = "Đã cập nhật món bắp nước #" + editId + " thành công!";
            lblMsg.CssClass = "msg full grn";
            Bind();
            return;
        }

        using (var db = DbContextHelper.GetContext())
        {
            long? menuBapId = db.Menus.Where(m => m.UrlLink == "BapNuoc.aspx").Select(m => (long?)m.ID_MN).FirstOrDefault();
            long nextOrder = (db.PageItems.Where(x => x.ItemType == 2).Max(x => x.OrderKey) ?? 0) + 1;

            var p = new PageItem
            {
                ID_MN = menuBapId,
                Title = tenMon,
                Sumary = moTa ?? tenMon,
                Contents = moTa ?? tenMon,
                Image = anhVal ?? "~/Content/images/combo-bap-nuoc.png",
                CreaDate = DateTime.Now,
                ModiDate = DateTime.Now,
                OrderKey = nextOrder,
                UserAdd = adminUser,
                Hide = false,
                ItemType = 2
            };
            db.PageItems.InsertOnSubmit(p);
            db.SubmitChanges();

            db.ProductConcessions.InsertOnSubmit(new ProductConcession
            {
                ID_P = p.ID_P,
                Loai = loai,
                Gia = gia,
                GiaKM = giaKM,
                DangBan = true
            });
            db.SubmitChanges();
        }

        Db.GhiLogAdmin(adminUser, "Thêm bắp nước", "Thêm món mới: " + tenMon);
        ResetForm();
        lblMsg.Text = "Đã thêm món bắp nước mới thành công!";
        lblMsg.CssClass = "msg full grn";
        Bind();
    }

    void ResetForm()
    {
        hfEditId.Value = "";
        litFormTitle.Text = "Thêm món bắp nước mới (Bảng PageItems & ProductConcessions)";
        btnThem.Text = "Thêm món bắp nước";
        btnHuySua.Visible = false;
        txtTen.Text = txtGia.Text = txtGiaKM.Text = txtMoTa.Text = txtAnh.Text = "";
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
                         join pc in db.ProductConcessions on p.ID_P equals pc.ID_P into pcj
                         from pc in pcj.DefaultIfEmpty()
                         where p.ID_P == ma && p.ItemType == 2
                         select new
                         {
                             TenSP = p.Title,
                             Loai = pc != null ? pc.Loai : "Combo",
                             Gia = pc != null ? pc.Gia : 0,
                             GiaKM = pc != null ? pc.GiaKM : null,
                             MoTa = p.Sumary,
                             DuongDanAnh = p.Image
                         }).FirstOrDefault();

                if (r != null)
                {
                    hfEditId.Value = ma.ToString();
                    txtTen.Text = r.TenSP ?? "";
                    if (ddlLoai.Items.FindByValue(r.Loai) != null) ddlLoai.SelectedValue = r.Loai;
                    txtGia.Text = r.Gia.ToString();
                    txtGiaKM.Text = r.GiaKM.HasValue ? r.GiaKM.Value.ToString() : "";
                    txtMoTa.Text = r.MoTa ?? "";
                    txtAnh.Text = r.DuongDanAnh ?? "";

                    litFormTitle.Text = "Chỉnh sửa món bắp nước #" + ma;
                    btnThem.Text = "Lưu cập nhật món";
                    btnHuySua.Visible = true;
                    lblMsg.Text = "Đang chỉnh sửa món #" + ma + ". Hãy thay đổi thông tin và bấm 'Lưu cập nhật món'.";
                    lblMsg.CssClass = "msg full";
                }
            }
            return;
        }
        else if (e.CommandName == "an")
        {
            using (var db = DbContextHelper.GetContext())
            {
                var p = db.PageItems.FirstOrDefault(x => x.ID_P == ma && x.ItemType == 2);
                if (p != null)
                {
                    p.Hide = !(p.Hide ?? false);
                    p.ModiDate = DateTime.Now;
                    db.SubmitChanges();
                }
            }
            lblMsg.Text = "Đã thay đổi trạng thái Ẩn / Bán của món #" + ma + ".";
            lblMsg.CssClass = "msg full grn";
        }
        else if (e.CommandName == "xoa")
        {
            using (var db = DbContextHelper.GetContext())
            {
                if (db.ChiTietBapNuocs.Any(c => c.ID_P == ma))
                {
                    lblMsg.Text = "Không thể xóa: Món #" + ma + " đã được đặt trong đơn vé của khách hàng! Vui lòng dùng nút 'Ẩn' để ngừng bán.";
                    lblMsg.CssClass = "msg full err";
                    return;
                }

                var pc = db.ProductConcessions.FirstOrDefault(x => x.ID_P == ma);
                if (pc != null) db.ProductConcessions.DeleteOnSubmit(pc);

                var p = db.PageItems.FirstOrDefault(x => x.ID_P == ma && x.ItemType == 2);
                if (p != null) db.PageItems.DeleteOnSubmit(p);

                db.SubmitChanges();
            }
            lblMsg.Text = "Đã xóa món bắp nước #" + ma + " thành công.";
            lblMsg.CssClass = "msg full grn";
        }
        Bind();
    }
}
