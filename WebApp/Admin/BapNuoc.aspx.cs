using System;
using System.Data;
using System.Web.UI.WebControls;

public partial class AdminBapNuoc : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Bind();
    }

    void Bind()
    {
        rpt.DataSource = Db.Query("SELECT MaSP, TenSP, Loai, Gia, GiaKM, An, DuongDanAnh FROM SanPham ORDER BY MaSP DESC");
        rpt.DataBind();
    }

    static object Vn(string s) { return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }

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

        object giaKM = null;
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

        object anhVal = Vn(txtAnh.Text);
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
        string adminUser = Convert.ToString(Session["user"]);

        int editId;
        if (int.TryParse(hfEditId.Value, out editId) && editId > 0)
        {
            Db.Exec(
                "UPDATE SanPham SET TenSP=@ten, Loai=@loai, Gia=@gia, GiaKM=@gkm, MoTa=@mt, DuongDanAnh=@anh WHERE MaSP=@id",
                Db.P("@ten", txtTen.Text.Trim()), Db.P("@loai", ddlLoai.SelectedValue),
                Db.P("@gia", gia), Db.P("@gkm", giaKM), Db.P("@mt", Vn(txtMoTa.Text)),
                Db.P("@anh", anhVal), Db.P("@id", editId));

            Db.GhiLogAdmin(adminUser, "Sửa bắp nước", "Cập nhật món #" + editId + ": " + txtTen.Text.Trim());
            ResetForm();
            lblMsg.Text = "Đã cập nhật món bắp nước #" + editId + " thành công!";
            lblMsg.CssClass = "msg full grn";
            Bind();
            return;
        }

        string tenMon = txtTen.Text.Trim();
        Db.Exec(
            "INSERT INTO SanPham (TenSP, Loai, Gia, GiaKM, MoTa, DuongDanAnh, DangBan, An) " +
            "VALUES (@ten, @loai, @gia, @gkm, @mt, @anh, 1, 0)",
            Db.P("@ten", tenMon), Db.P("@loai", ddlLoai.SelectedValue),
            Db.P("@gia", gia), Db.P("@gkm", giaKM), Db.P("@mt", Vn(txtMoTa.Text)), Db.P("@anh", anhVal));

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
            DataTable dt = Db.Query("SELECT MaSP, TenSP, Loai, Gia, GiaKM, MoTa, DuongDanAnh FROM SanPham WHERE MaSP=@id", Db.P("@id", ma));
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                hfEditId.Value = ma.ToString();
                txtTen.Text = Convert.ToString(r["TenSP"]);
                string loai = Convert.ToString(r["Loai"]);
                if (ddlLoai.Items.FindByValue(loai) != null) ddlLoai.SelectedValue = loai;
                txtGia.Text = Convert.ToString(r["Gia"]);
                txtGiaKM.Text = r["GiaKM"] == DBNull.Value ? "" : Convert.ToString(r["GiaKM"]);
                txtMoTa.Text = Convert.ToString(r["MoTa"]);
                txtAnh.Text = Convert.ToString(r["DuongDanAnh"]);

                litFormTitle.Text = "Chỉnh sửa món bắp nước #" + ma;
                btnThem.Text = "Lưu cập nhật món";
                btnHuySua.Visible = true;
                lblMsg.Text = "Đang chỉnh sửa món #" + ma + ". Hãy thay đổi thông tin và bấm 'Lưu cập nhật món'.";
                lblMsg.CssClass = "msg full";
            }
            return;
        }
        else if (e.CommandName == "an")
        {
            Db.Exec("UPDATE SanPham SET An = CASE WHEN An = 1 THEN 0 ELSE 1 END WHERE MaSP=@id", Db.P("@id", ma));
            lblMsg.Text = "Đã thay đổi trạng thái Ẩn / Bán của món #" + ma + ".";
            lblMsg.CssClass = "msg full grn";
        }
        else if (e.CommandName == "xoa")
        {
            DataTable dtCheck = Db.Query("SELECT COUNT(*) FROM ChiTietBapNuoc WHERE ID_P = @id", Db.P("@id", ma));
            int count = dtCheck.Rows.Count > 0 ? Convert.ToInt32(dtCheck.Rows[0][0]) : 0;
            if (count > 0)
            {
                lblMsg.Text = "Không thể xóa: Món #" + ma + " đã được đặt trong đơn vé của khách hàng! Vui lòng dùng nút 'Ẩn' để ngừng bán.";
                lblMsg.CssClass = "msg full err";
                return;
            }

            Db.Exec("DELETE FROM SanPham WHERE MaSP=@id", Db.P("@id", ma));
            lblMsg.Text = "Đã xóa món bắp nước #" + ma + " thành công.";
            lblMsg.CssClass = "msg full grn";
        }
        Bind();
    }
}
