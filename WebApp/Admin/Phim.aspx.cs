using System;
using System.Data;
using System.Web.UI.WebControls;

public partial class AdminPhim : AdminPage
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack) Bind();
    }

    void Bind()
    {
        rpt.DataSource = Db.Query("SELECT MaPhim, TenPhim, NamPhatHanh, NhanPhim, DoTuoi, An FROM Phim ORDER BY MaPhim DESC");
        rpt.DataBind();
    }

    static object Vn(string s) { return string.IsNullOrWhiteSpace(s) ? null : s.Trim(); }

    protected void btnThem_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTen.Text))
        {
            lblMsg.Text = "Vui lòng nhập tên phim.";
            lblMsg.CssClass = "msg full err";
            return;
        }

        object nam = null, tl = null;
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

        object thuongHieu = Vn(txtThuongHieu.Text) ?? "Marvel";
        object posterVal = Vn(txtPoster.Text);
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
        string adminUser = Convert.ToString(Session["user"]);

        int editId;
        if (int.TryParse(hfEditId.Value, out editId) && editId > 0)
        {
            Db.Exec(
                "UPDATE Phim SET ThuongHieu=@th, TenPhim=@ten, TheLoai=@loai, NhanPhim=@nhan, NamPhatHanh=@nam, " +
                "LopPoster=@lop, ThoiLuong=@tl, DaoDien=@dd, MoTa=@mt, DoTuoi=@tuoi, DuongDanPoster=@poster " +
                "WHERE MaPhim=@id",
                Db.P("@th", thuongHieu),
                Db.P("@ten", txtTen.Text.Trim()),
                Db.P("@loai", Vn(txtLoai.Text)),
                Db.P("@nhan", Vn(ddlNhan.SelectedValue)), Db.P("@nam", nam), Db.P("@lop", ddlPoster.SelectedValue),
                Db.P("@tl", tl), Db.P("@dd", Vn(txtDaoDien.Text)), Db.P("@mt", Vn(txtMoTa.Text)),
                Db.P("@tuoi", ddlTuoi.SelectedValue), Db.P("@poster", posterVal),
                Db.P("@id", editId));

            Db.GhiLogAdmin(adminUser, "Sửa phim", "Cập nhật phim #" + editId + ": " + txtTen.Text.Trim());
            ResetForm();
            lblMsg.Text = "Đã cập nhật thông tin phim #" + editId + " thành công!";
            lblMsg.CssClass = "msg full grn";
            Bind();
            return;
        }

        string tenMoi = txtTen.Text.Trim();
        Db.Exec(
            "INSERT INTO Phim (ThuongHieu, TenPhim, TheLoai, NhanPhim, NamPhatHanh, LopPoster, ThoiLuong, DaoDien, MoTa, DoTuoi, DuongDanPoster, DangChieu, An) " +
            "VALUES (@th, @ten, @loai, @nhan, @nam, @lop, @tl, @dd, @mt, @tuoi, @poster, 1, 0)",
            Db.P("@th", thuongHieu),
            Db.P("@ten", tenMoi), Db.P("@loai", Vn(txtLoai.Text)),
            Db.P("@nhan", Vn(ddlNhan.SelectedValue)), Db.P("@nam", nam), Db.P("@lop", ddlPoster.SelectedValue),
            Db.P("@tl", tl), Db.P("@dd", Vn(txtDaoDien.Text)), Db.P("@mt", Vn(txtMoTa.Text)),
            Db.P("@tuoi", ddlTuoi.SelectedValue), Db.P("@poster", posterVal));

        Db.GhiLogAdmin(adminUser, "Thêm phim", "Thêm phim mới: " + tenMoi);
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
            DataTable dt = Db.Query("SELECT * FROM Phim WHERE MaPhim=@id", Db.P("@id", ma));
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                hfEditId.Value = ma.ToString();
                txtTen.Text = Convert.ToString(r["TenPhim"]);
                txtThuongHieu.Text = Convert.ToString(r["ThuongHieu"]);
                txtLoai.Text = Convert.ToString(r["TheLoai"]);
                txtDaoDien.Text = Convert.ToString(r["DaoDien"]);
                txtNam.Text = r["NamPhatHanh"] == DBNull.Value ? "" : Convert.ToString(r["NamPhatHanh"]);
                txtTL.Text = r["ThoiLuong"] == DBNull.Value ? "" : Convert.ToString(r["ThoiLuong"]);
                txtPoster.Text = Convert.ToString(r["DuongDanPoster"]);
                txtMoTa.Text = Convert.ToString(r["MoTa"]);

                string nhan = Convert.ToString(r["NhanPhim"]);
                if (ddlNhan.Items.FindByValue(nhan) != null) ddlNhan.SelectedValue = nhan;
                string tuoi = Convert.ToString(r["DoTuoi"]);
                if (ddlTuoi.Items.FindByValue(tuoi) != null) ddlTuoi.SelectedValue = tuoi;
                string lop = Convert.ToString(r["LopPoster"]);
                if (ddlPoster.Items.FindByValue(lop) != null) ddlPoster.SelectedValue = lop;

                litFormTitle.Text = "Chỉnh sửa phim #" + ma;
                btnThem.Text = "Lưu cập nhật phim";
                btnHuySua.Visible = true;
                lblMsg.Text = "Đang chỉnh sửa phim #" + ma + ". Hãy thay đổi thông tin và bấm 'Lưu cập nhật phim'.";
                lblMsg.CssClass = "msg full";
            }
            return;
        }
        else if (e.CommandName == "an")
        {
            Db.Exec("UPDATE Phim SET An = CASE WHEN An = 1 THEN 0 ELSE 1 END WHERE MaPhim=@id", Db.P("@id", ma));
            lblMsg.Text = "Đã thay đổi trạng thái Ẩn / Hiện của phim #" + ma + ".";
            lblMsg.CssClass = "msg full grn";
        }
        else if (e.CommandName == "xoa")
        {
            DataTable dtCheck = Db.Query("SELECT COUNT(*) FROM SuatChieu WHERE ID_P = @id", Db.P("@id", ma));
            int count = dtCheck.Rows.Count > 0 ? Convert.ToInt32(dtCheck.Rows[0][0]) : 0;
            if (count > 0)
            {
                lblMsg.Text = "Không thể xóa: Phim #" + ma + " đã có suất chiếu trong hệ thống! Vui lòng dùng nút 'Ẩn' để ngừng chiếu.";
                lblMsg.CssClass = "msg full err";
                return;
            }

            Db.Exec("DELETE FROM Phim WHERE MaPhim=@id", Db.P("@id", ma));
            lblMsg.Text = "Đã xóa phim #" + ma + " thành công.";
            lblMsg.CssClass = "msg full grn";
        }
        Bind();
    }
}
