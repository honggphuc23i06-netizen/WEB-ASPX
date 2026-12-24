using System;
using System.Data;
using System.Data.SqlClient;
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
        DataTable dtPhim = Db.Query("SELECT MaPhim, TenPhim FROM Phim WHERE An = 0 ORDER BY TenPhim");
        ddlPhim.Items.Clear();
        foreach (DataRow r in dtPhim.Rows)
        {
            ddlPhim.Items.Add(new ListItem("#" + r["MaPhim"] + " - " + Convert.ToString(r["TenPhim"]), Convert.ToString(r["MaPhim"])));
        }

        DataTable dtPhong = Db.Query("SELECT MaPhong, TenPhong, LoaiPhong FROM PhongChieu ORDER BY MaPhong");
        ddlPhong.Items.Clear();
        foreach (DataRow r in dtPhong.Rows)
        {
            ddlPhong.Items.Add(new ListItem(Convert.ToString(r["TenPhong"]) + " (" + Convert.ToString(r["LoaiPhong"]) + ")", Convert.ToString(r["MaPhong"])));
        }
    }

    void Bind()
    {
        DataTable dt = Db.Query(
            "SELECT s.MaSuat, p.TenPhim, pc.TenPhong, s.GioBatDau, s.DinhDang, s.GiaVe, " +
            "       (SELECT COUNT(*) FROM ChiTietDatVe c WHERE c.MaSuat = s.MaSuat) AS SoVeDaBan " +
            "FROM SuatChieu s " +
            "JOIN Phim p ON p.MaPhim = s.ID_P " +
            "JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong " +
            "ORDER BY s.GioBatDau DESC");
        rpt.DataSource = dt;
        rpt.DataBind();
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

        // Lấy thời lượng phim (mặc định 120 phút nếu chưa có) để kiểm tra trùng lịch phòng chiếu
        DataTable dtTL = Db.Query("SELECT ThoiLuong FROM Phim WHERE MaPhim = @p", Db.P("@p", maPhim));
        int thoiLuongMoi = (dtTL.Rows.Count > 0 && dtTL.Rows[0]["ThoiLuong"] != DBNull.Value)
            ? Convert.ToInt32(dtTL.Rows[0]["ThoiLuong"])
            : 120;
        DateTime ketThucMoi = gioBatDau.AddMinutes(thoiLuongMoi + 15);

        int editId;
        bool isEdit = int.TryParse(hfEditId.Value, out editId) && editId > 0;
        string adminUser = Convert.ToString(Session["user"]);

        using (var cn = new SqlConnection(Db.ConnStr))
        {
            cn.Open();
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    using (var cmdTrung = new SqlCommand(
                        "SELECT COUNT(*) FROM SuatChieu s WITH (UPDLOCK, HOLDLOCK) " +
                        "LEFT JOIN Phim p ON p.MaPhim = s.ID_P " +
                        "WHERE s.MaPhong = @ph " +
                        "  AND (@editId = 0 OR s.MaSuat <> @editId) " +
                        "  AND s.GioBatDau < @ketThucMoi " +
                        "  AND DATEADD(MINUTE, ISNULL(p.ThoiLuong, 120) + 15, s.GioBatDau) > @gioMoi",
                        cn, tx))
                    {
                        cmdTrung.Parameters.AddWithValue("@ph", maPhong);
                        cmdTrung.Parameters.AddWithValue("@editId", isEdit ? editId : 0);
                        cmdTrung.Parameters.AddWithValue("@gioMoi", gioBatDau);
                        cmdTrung.Parameters.AddWithValue("@ketThucMoi", ketThucMoi);
                        if (Convert.ToInt32(cmdTrung.ExecuteScalar()) > 0)
                        {
                            tx.Rollback();
                            lblMsg.Text = "Phòng chiếu này đã có suất chiếu trùng khung giờ (kể cả thời gian dọn phòng 15 phút).";
                            lblMsg.CssClass = "msg full err";
                            return;
                        }
                    }

                    if (isEdit)
                    {
                        using (var cmdBooked = new SqlCommand(
                            "SELECT (SELECT COUNT(*) FROM ChiTietDatVe WHERE MaSuat=@ms) + (SELECT COUNT(*) FROM DonDatVe WHERE MaSuat=@ms AND TrangThai IN ('ChoThanhToan','DaThanhToan'))",
                            cn, tx))
                        {
                            cmdBooked.Parameters.AddWithValue("@ms", editId);
                            if (Convert.ToInt32(cmdBooked.ExecuteScalar()) > 0)
                            {
                                tx.Rollback();
                                lblMsg.Text = "Không thể chỉnh sửa suất chiếu đã có đơn đặt vé!";
                                lblMsg.CssClass = "msg full err";
                                return;
                            }
                        }
                        using (var cmdUpd = new SqlCommand(
                            "UPDATE SuatChieu SET ID_P=@p, MaPhong=@ph, GioBatDau=@gio, DinhDang=@dd, GiaVe=@gv WHERE MaSuat=@ms", cn, tx))
                        {
                            cmdUpd.Parameters.AddWithValue("@p", maPhim);
                            cmdUpd.Parameters.AddWithValue("@ph", maPhong);
                            cmdUpd.Parameters.AddWithValue("@gio", gioBatDau);
                            cmdUpd.Parameters.AddWithValue("@dd", dinhDang);
                            cmdUpd.Parameters.AddWithValue("@gv", giaVe);
                            cmdUpd.Parameters.AddWithValue("@ms", editId);
                            cmdUpd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        int nextId;
                        using (var cmdNext = new SqlCommand(
                            "SELECT ISNULL(MAX(MaSuat), 0) + 1 FROM SuatChieu WITH (UPDLOCK, HOLDLOCK)", cn, tx))
                        {
                            nextId = Convert.ToInt32(cmdNext.ExecuteScalar());
                        }

                        using (var cmdIns = new SqlCommand(
                            "INSERT INTO SuatChieu (MaSuat, ID_P, MaPhong, GioBatDau, DinhDang, GiaVe) " +
                            "VALUES (@ms, @p, @ph, @gio, @dd, @gv)", cn, tx))
                        {
                            cmdIns.Parameters.AddWithValue("@ms", nextId);
                            cmdIns.Parameters.AddWithValue("@p", maPhim);
                            cmdIns.Parameters.AddWithValue("@ph", maPhong);
                            cmdIns.Parameters.AddWithValue("@gio", gioBatDau);
                            cmdIns.Parameters.AddWithValue("@dd", dinhDang);
                            cmdIns.Parameters.AddWithValue("@gv", giaVe);
                            cmdIns.ExecuteNonQuery();
                        }
                    }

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
            DataTable dt = Db.Query("SELECT MaSuat, ID_P, MaPhong, GioBatDau, DinhDang, GiaVe FROM SuatChieu WHERE MaSuat = @s", Db.P("@s", maSuat));
            if (dt.Rows.Count > 0)
            {
                DataRow r = dt.Rows[0];
                hfEditId.Value = maSuat.ToString();
                string pId = Convert.ToString(r["ID_P"]);
                if (ddlPhim.Items.FindByValue(pId) != null) ddlPhim.SelectedValue = pId;
                string phId = Convert.ToString(r["MaPhong"]);
                if (ddlPhong.Items.FindByValue(phId) != null) ddlPhong.SelectedValue = phId;
                txtGioBatDau.Text = r["GioBatDau"] == DBNull.Value ? "" : ((DateTime)r["GioBatDau"]).ToString("yyyy-MM-ddTHH:mm");
                string dd = Convert.ToString(r["DinhDang"]);
                if (ddlDinhDang.Items.FindByValue(dd) != null) ddlDinhDang.SelectedValue = dd;
                txtGiaVe.Text = Convert.ToString(r["GiaVe"]);

                litFormTitle.Text = "Chỉnh sửa suất chiếu #" + maSuat;
                btnThem.Text = "Lưu cập nhật suất chiếu";
                btnHuySua.Visible = true;
                lblMsg.Text = "Đang chỉnh sửa suất chiếu #" + maSuat + ".";
                lblMsg.CssClass = "msg full";
            }
            return;
        }
        else if (e.CommandName == "xoa")
        {
            DataTable dtCheck = Db.Query(
                "SELECT (SELECT COUNT(*) FROM ChiTietDatVe WHERE MaSuat = @s) + (SELECT COUNT(*) FROM DonDatVe WHERE MaSuat = @s)",
                Db.P("@s", maSuat));
            int count = dtCheck.Rows.Count > 0 ? Convert.ToInt32(dtCheck.Rows[0][0]) : 0;
            if (count > 0)
            {
                lblMsg.Text = "Không thể xóa: Suất chiếu này đã có đơn đặt vé trong hệ thống!";
                lblMsg.CssClass = "msg full err";
                return;
            }

            Db.Exec("DELETE FROM SuatChieu WHERE MaSuat = @s", Db.P("@s", maSuat));
            Db.GhiLogAdmin(Convert.ToString(Session["user"]), "Xóa suất chiếu", "Xóa suất chiếu #" + maSuat);
            lblMsg.Text = "Đã xóa suất chiếu thành công.";
            lblMsg.CssClass = "msg full grn";
            Bind();
        }
    }
}
