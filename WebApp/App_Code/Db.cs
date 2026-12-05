using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Web;

/// <summary>Lớp truy cập dữ liệu dùng chung (ADO.NET, truy vấn có tham số).</summary>
public static class Db
{
    public static string PosterPath(string title, string savedPath)
    {
        if (!string.IsNullOrWhiteSpace(savedPath)) return savedPath;
        switch ((title ?? "").Trim().ToLowerInvariant())
        {
            case "iron man": return "~/Content/images/iron-man.png";
            case "the avengers": return "~/Content/images/the-avengers.png";
            case "guardians of the galaxy": return "~/Content/images/Guardians-of-the-Galaxy-(2014).png";
            case "doctor strange": return "~/Content/images/Doctor-Strange-(2016).png";
            case "black panther": return "~/Content/images/Black-Panther-(2018).png";
            case "avengers: infinity war": return "~/Content/images/Avengers-Infinity-War-(2018).png";
            case "avengers: endgame": return "~/Content/images/Avengers-Endgame-(2019).png";
            case "spider-man: no way home": return "~/Content/images/Spider-Man-No-Way-Home-(2021).png";
            case "shang-chi and the legend of the ten rings": return "~/Content/images/Shang-Chi-and-the-Legend-of-the-Ten-Rings-(2021).png";
            case "deadpool & wolverine": return "~/Content/images/Deadpool-&-Wolverine-(2024).png";
            case "avatar: fire and ash": return "~/Content/images/Avatar-Fire-and-Ash-(2025).png";
            case "f1": return "~/Content/images/F1-(2025).png";
            default: return "";
        }
    }

    public const int PhiDichVu = 10000;
    public const int MaxSoLuongBapNuoc = 20;
    public const int PhutGiuCho = 15;

    public static string ConnStr
    {
        get { return ConfigurationManager.ConnectionStrings["CINEMA"].ConnectionString; }
    }

    public static SqlParameter P(string name, object value)
    {
        return new SqlParameter(name, value ?? DBNull.Value);
    }

    public static DataTable Query(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnStr))
        using (var cmd = new SqlCommand(sql, cn))
        using (var da = new SqlDataAdapter(cmd))
        {
            cmd.Parameters.AddRange(ps);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }
    }

    public static int Exec(string sql, params SqlParameter[] ps)
    {
        using (var cn = new SqlConnection(ConnStr))
        using (var cmd = new SqlCommand(sql, cn))
        {
            cmd.Parameters.AddRange(ps);
            cn.Open();
            return cmd.ExecuteNonQuery();
        }
    }

    /// <summary>Quy tắc giá ghế: Thường = giá suất, VIP = +20%, Đôi = x2.</summary>
    public static int GiaGhe(int giaSuat, string loaiGhe)
    {
        if (loaiGhe == "VIP") return giaSuat * 12 / 10;
        if (loaiGhe == "Doi") return giaSuat * 2;
        return giaSuat;
    }

    public static string H(object o)
    {
        return System.Web.HttpUtility.HtmlEncode(Convert.ToString(o));
    }

    public static string TrangThaiText(object tt)
    {
        switch (Convert.ToString(tt))
        {
            case "DaThanhToan": return "Đã thanh toán";
            case "DaHuy": return "Đã hủy";
            default: return "Chờ thanh toán";
        }
    }

    /// <summary>Tên hiển thị của loại sản phẩm bắp nước (Bap/Nuoc/Combo).</summary>
    public static string LoaiSPText(object loai)
    {
        switch (Convert.ToString(loai))
        {
            case "Bap": return "Bắp";
            case "Nuoc": return "Nước";
            default: return "Combo";
        }
    }

    /// <summary>Giá bán thực tế của một sản phẩm bắp nước: ưu tiên GiaKM nếu có.</summary>
    public static int GiaBan(DataRow r)
    {
        return r["GiaKM"] == DBNull.Value ? Convert.ToInt32(r["Gia"]) : Convert.ToInt32(r["GiaKM"]);
    }

    /// <summary>Băm mật khẩu bằng SHA-256 (chuỗi hex 64 ký tự) để không lưu mật khẩu thô trong DB.</summary>
    public static string HashMatKhau(string matKhauTho)
    {
        using (SHA256 sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(matKhauTho ?? ""));
            StringBuilder sb = new StringBuilder(bytes.Length * 2);
            foreach (byte b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }

    public const string DonSelect =
        "SELECT d.MaDon, d.Username AS TenDangNhap, d.ThoiGianDat, d.TongTien, d.TrangThai, " +
        "p.TenPhim, s.GioBatDau, pc.TenPhong, " +
        "STUFF((SELECT ', ' + g.Hang + CAST(g.SoGhe AS varchar(3)) " +
        "       FROM ChiTietDatVe c JOIN Ghe g ON g.MaGhe = c.MaGhe " +
        "       WHERE c.MaDon = d.MaDon ORDER BY g.Hang, g.SoGhe FOR XML PATH('')), 1, 2, '') AS DanhSachGhe, " +
        "STUFF((SELECT ', ' + CAST(cb.SoLuong AS varchar(3)) + N'x ' + sp.TenSP " +
        "       FROM ChiTietBapNuoc cb JOIN SanPham sp ON sp.MaSP = cb.ID_P " +
        "       WHERE cb.MaDon = d.MaDon ORDER BY cb.MaCTBN FOR XML PATH('')), 1, 2, '') AS DanhSachBapNuoc, " +
        "ISNULL((SELECT SUM(cb.SoLuong * cb.DonGia) FROM ChiTietBapNuoc cb WHERE cb.MaDon = d.MaDon), 0) AS TienBapNuoc " +
        "FROM DonDatVe d " +
        "JOIN SuatChieu s ON s.MaSuat = d.MaSuat " +
        "JOIN Phim p ON p.MaPhim = s.ID_P " +
        "JOIN PhongChieu pc ON pc.MaPhong = s.MaPhong ";

    /// <summary>Tự động hủy các đơn chờ thanh toán quá thời gian giữ chỗ và giải phóng ghế.</summary>
    public static void GiaiPhongDonQuaHan()
    {
        using (var cn = new SqlConnection(ConnStr))
        {
            cn.Open();
            using (var tx = cn.BeginTransaction())
            {
                try
                {
                    using (var cmd = new SqlCommand(
                        "DECLARE @Expired TABLE (MaDon int); " +
                        "UPDATE DonDatVe SET TrangThai = 'DaHuy' " +
                        "OUTPUT INSERTED.MaDon INTO @Expired " +
                        "WHERE TrangThai = 'ChoThanhToan' AND ThoiGianDat < DATEADD(MINUTE, -@phut, GETDATE()); " +
                        "DELETE FROM ChiTietDatVe WHERE MaDon IN (SELECT MaDon FROM @Expired);",
                        cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@phut", PhutGiuCho);
                        cmd.ExecuteNonQuery();
                    }
                    tx.Commit();
                }
                catch
                {
                    tx.Rollback();
                    throw;
                }
            }
        }
    }

    public static bool XuLyDon(string lenh, int maDon, string user)
    {
        string dk = user == null ? "" : " AND Username=@u";
        if (lenh == "pay")
        {
            using (var cn = new SqlConnection(ConnStr))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        string chuDon = null;
                        int tongSauPhi = 0;
                        using (var cmdPay = new SqlCommand(
                            "UPDATE DonDatVe SET TrangThai='DaThanhToan', TongTien = TongTien + @phi " +
                            "OUTPUT INSERTED.Username, INSERTED.TongTien " +
                            "WHERE MaDon=@d AND TrangThai='ChoThanhToan'" + dk,
                            cn, tx))
                        {
                            cmdPay.Parameters.Add(P("@phi", PhiDichVu));
                            cmdPay.Parameters.Add(P("@d", maDon));
                            if (user != null) cmdPay.Parameters.Add(P("@u", user));
                            using (var rd = cmdPay.ExecuteReader())
                            {
                                if (rd.Read())
                                {
                                    chuDon = Convert.ToString(rd["Username"]);
                                    tongSauPhi = Convert.ToInt32(rd["TongTien"]);
                                }
                            }
                        }

                        if (!string.IsNullOrEmpty(chuDon))
                        {
                            // Tích điểm thành viên (10.000đ = 1 điểm) và tự động nâng hạng
                            int diemCong = Math.Max(1, tongSauPhi / 10000);
                            using (var cmdPts = new SqlCommand(
                                "UPDATE dbo.Acounts " +
                                "SET DiemTichLuy = ISNULL(DiemTichLuy, 0) + @pts, " +
                                "    HangThanhVien = CASE " +
                                "        WHEN ISNULL(DiemTichLuy, 0) + @pts >= 500 THEN N'VIP Member' " +
                                "        WHEN ISNULL(DiemTichLuy, 0) + @pts >= 300 THEN N'Gold Member' " +
                                "        WHEN ISNULL(DiemTichLuy, 0) + @pts >= 100 THEN N'Silver Member' " +
                                "        ELSE ISNULL(NULLIF(HangThanhVien, N''), N'Member') END " +
                                "WHERE Username = @u", cn, tx))
                            {
                                cmdPts.Parameters.Add(P("@pts", diemCong));
                                cmdPts.Parameters.Add(P("@u", chuDon));
                                cmdPts.ExecuteNonQuery();
                            }
                        }

                        tx.Commit();
                        return !string.IsNullOrEmpty(chuDon);
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
        else if (lenh == "cancel")
        {
            using (var cn = new SqlConnection(ConnStr))
            {
                cn.Open();
                using (var tx = cn.BeginTransaction())
                {
                    try
                    {
                        int rows;
                        using (var cmdUpd = new SqlCommand(
                            "UPDATE DonDatVe SET TrangThai='DaHuy' WHERE MaDon=@d AND TrangThai='ChoThanhToan'" + dk,
                            cn, tx))
                        {
                            cmdUpd.Parameters.Add(P("@d", maDon));
                            if (user != null) cmdUpd.Parameters.Add(P("@u", user));
                            rows = cmdUpd.ExecuteNonQuery();
                        }
                        if (rows > 0)
                        {
                            using (var cmdDel = new SqlCommand("DELETE FROM ChiTietDatVe WHERE MaDon=@d", cn, tx))
                            {
                                cmdDel.Parameters.Add(P("@d", maDon));
                                cmdDel.ExecuteNonQuery();
                            }
                        }
                        tx.Commit();
                        return rows > 0;
                    }
                    catch
                    {
                        tx.Rollback();
                        throw;
                    }
                }
            }
        }
        return false;
    }

    /// <summary>Ghi nhật ký thao tác của Quản trị viên (Audit Log).</summary>
    public static void GhiLogAdmin(string username, string hanhDong, string chiTiet)
    {
        try
        {
            Exec(
                "INSERT INTO dbo.NhatKyAdmin (Username, HanhDong, ChiTiet) VALUES (@u, @hd, @ct)",
                P("@u", string.IsNullOrEmpty(username) ? "admin" : username),
                P("@hd", hanhDong ?? ""),
                P("@ct", chiTiet ?? ""));
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("Khong the ghi NhatKyAdmin: " + ex.Message);
        }
    }

    /// <summary>Lưu ảnh upload an toàn (chỉ cho phép .jpg/.jpeg/.png/.webp, tối đa 2MB).</summary>
    public static string SaveUploadedImage(HttpPostedFile file, string prefix, out string error)
    {
        error = null;
        if (file == null || file.ContentLength == 0) return null;

        const int maxBytes = 2 * 1024 * 1024;
        if (file.ContentLength > maxBytes)
        {
            error = "Ảnh tải lên vượt quá dung lượng tối đa 2MB.";
            return null;
        }

        string ext = (Path.GetExtension(file.FileName) ?? "").ToLowerInvariant();
        if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp")
        {
            error = "Chỉ hỗ trợ định dạng ảnh .jpg, .jpeg, .png hoặc .webp.";
            return null;
        }

        string safePrefix = System.Text.RegularExpressions.Regex.Replace(prefix ?? "img", "[^a-zA-Z0-9_-]", "");
        string fileName = safePrefix + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6) + ext;
        string folder = HttpContext.Current.Server.MapPath("~/Content/images/");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        file.SaveAs(Path.Combine(folder, fileName));
        return "~/Content/images/" + fileName;
    }
}

public class AdminPage : System.Web.UI.Page
{
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        if (Convert.ToString(Session["quyen"]) != "1")
            Response.Redirect("~/DangNhap.aspx", true);
    }
}
