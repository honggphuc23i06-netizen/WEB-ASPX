using System;
using System.Collections.Generic;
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
                        "DECLARE @Expired TABLE (MaDon int, MaCode nvarchar(30) NULL); " +
                        "UPDATE DonDatVe SET TrangThai = 'DaHuy' " +
                        "OUTPUT INSERTED.MaDon, INSERTED.MaCode INTO @Expired " +
                        "WHERE TrangThai = 'ChoThanhToan' AND ThoiGianDat < DATEADD(MINUTE, -@phut, GETDATE()); " +
                        "DELETE FROM ChiTietDatVe WHERE MaDon IN (SELECT MaDon FROM @Expired); " +
                        "UPDATE mg SET DaDung = CASE WHEN mg.DaDung >= e.Cnt THEN mg.DaDung - e.Cnt ELSE 0 END " +
                        "FROM dbo.MaGiamGia mg " +
                        "JOIN (SELECT MaCode, COUNT(*) AS Cnt FROM @Expired WHERE MaCode IS NOT NULL GROUP BY MaCode) e ON e.MaCode = mg.MaCode;",
                        cn, tx))
                    {
                        cmd.Parameters.AddWithValue("@phut", PhutGiuCho);
                        cmd.ExecuteNonQuery();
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
                            "WHERE MaDon=@d AND TrangThai='ChoThanhToan' " +
                            "AND EXISTS (SELECT 1 FROM dbo.SuatChieu s WHERE s.MaSuat = DonDatVe.MaSuat AND s.GioBatDau > GETDATE())" + dk,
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
                        if (tx.Connection != null) tx.Rollback();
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
                        bool cancelled = false;
                        string maCode = null;
                        using (var cmdUpd = new SqlCommand(
                            "UPDATE DonDatVe SET TrangThai='DaHuy' " +
                            "OUTPUT INSERTED.MaCode " +
                            "WHERE MaDon=@d AND TrangThai='ChoThanhToan'" + dk,
                            cn, tx))
                        {
                            cmdUpd.Parameters.Add(P("@d", maDon));
                            if (user != null) cmdUpd.Parameters.Add(P("@u", user));
                            using (var rd = cmdUpd.ExecuteReader())
                            {
                                if (rd.Read())
                                {
                                    cancelled = true;
                                    maCode = rd["MaCode"] == DBNull.Value ? null : Convert.ToString(rd["MaCode"]);
                                }
                            }
                        }
                        if (cancelled)
                        {
                            using (var cmdDel = new SqlCommand("DELETE FROM ChiTietDatVe WHERE MaDon=@d", cn, tx))
                            {
                                cmdDel.Parameters.Add(P("@d", maDon));
                                cmdDel.ExecuteNonQuery();
                            }
                            if (!string.IsNullOrEmpty(maCode))
                            {
                                using (var cmdV = new SqlCommand(
                                    "UPDATE dbo.MaGiamGia SET DaDung = CASE WHEN DaDung > 0 THEN DaDung - 1 ELSE 0 END WHERE MaCode=@c",
                                    cn, tx))
                                {
                                    cmdV.Parameters.Add(P("@c", maCode));
                                    cmdV.ExecuteNonQuery();
                                }
                            }
                        }
                        tx.Commit();
                        return cancelled;
                    }
                    catch
                    {
                        if (tx.Connection != null) tx.Rollback();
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

        byte[] header = new byte[12];
        int read = file.InputStream.Read(header, 0, header.Length);
        file.InputStream.Position = 0;
        bool validHeader = false;
        if (read >= 3 && (ext == ".jpg" || ext == ".jpeg"))
            validHeader = header[0] == 0xFF && header[1] == 0xD8 && header[2] == 0xFF;
        else if (read >= 8 && ext == ".png")
            validHeader = header[0] == 0x89 && header[1] == 0x50 && header[2] == 0x4E && header[3] == 0x47;
        else if (read >= 12 && ext == ".webp")
            validHeader = header[0] == 0x52 && header[1] == 0x49 && header[2] == 0x46 && header[3] == 0x46
                       && header[8] == 0x57 && header[9] == 0x45 && header[10] == 0x42 && header[11] == 0x50;

        if (!validHeader)
        {
            error = "Nội dung tệp tải lên không phải là ảnh hợp lệ.";
            return null;
        }

        string safePrefix = System.Text.RegularExpressions.Regex.Replace(prefix ?? "img", "[^a-zA-Z0-9_-]", "");
        string fileName = safePrefix + "-" + DateTime.Now.ToString("yyyyMMddHHmmss") + "-" + Guid.NewGuid().ToString("N").Substring(0, 6) + ext;
        string folder = HttpContext.Current.Server.MapPath("~/Content/images/");
        if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
        file.SaveAs(Path.Combine(folder, fileName));
        return "~/Content/images/" + fileName;
    }

    // =========================================================================
    // PHÂN QUYỀN TÀI KHOẢN ĐẾN TỪNG MENU (dbo.PhanQuyenMenu + dbo.Menus)
    // =========================================================================
    private static readonly object _pqLock = new object();
    private static bool _pqInitialized = false;

    public static void EnsurePhanQuyenMenuSchema()
    {
        if (_pqInitialized) return;
        lock (_pqLock)
        {
            if (_pqInitialized) return;
            try
            {
                Exec(
                    "IF OBJECT_ID(N'dbo.PhanQuyenMenu', N'U') IS NULL " +
                    "CREATE TABLE dbo.PhanQuyenMenu (" +
                    "  Username varchar(50) NOT NULL FOREIGN KEY REFERENCES dbo.Acounts(Username) ON DELETE CASCADE, " +
                    "  ID_MN bigint NOT NULL FOREIGN KEY REFERENCES dbo.Menus(ID_MN) ON DELETE CASCADE, " +
                    "  ChoPhep bit NOT NULL DEFAULT 1, " +
                    "  NgayCapNhat datetime NOT NULL DEFAULT GETDATE(), " +
                    "  CONSTRAINT PK_PhanQuyenMenu PRIMARY KEY (Username, ID_MN)" +
                    ");");

                string[,] adminMenus = new string[,]
                {
                    { "📊 Thống kê",       "Admin/ThongKe.aspx",   "1" },
                    { "📷 Soát vé QR",     "Admin/SoatVe.aspx",    "2" },
                    { "🎬 Quản lý Phim",   "Admin/Phim.aspx",      "3" },
                    { "🕒 Suất chiếu",     "Admin/SuatChieu.aspx", "4" },
                    { "📂 Danh mục Menu",  "Admin/Menus.aspx",     "5" },
                    { "🎫 Đơn đặt vé",     "Admin/Don.aspx",       "6" },
                    { "🍿 Bắp nước",       "Admin/BapNuoc.aspx",   "7" },
                    { "👥 Tài khoản",      "Admin/TaiKhoan.aspx",  "8" }
                };

                for (int i = 0; i < adminMenus.GetLength(0); i++)
                {
                    Exec(
                        "IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Pos = 4 AND UrlLink = @u) " +
                        "INSERT INTO dbo.Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide) " +
                        "VALUES (0, 4, @l, @u, @ok, 'admin', 'admin', 0)",
                        P("@l", adminMenus[i, 0]),
                        P("@u", adminMenus[i, 1]),
                        P("@ok", int.Parse(adminMenus[i, 2])));
                }

                _pqInitialized = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Loi khoi tao PhanQuyenMenu: " + ex.Message);
            }
        }
    }

    public static bool IsAccountActive(string username, out int permission)
    {
        permission = 2;
        if (string.IsNullOrEmpty(username)) return false;
        DataTable dt = Query(
            "SELECT ISNULL(Permission, 2) AS Permission, ISNULL(Lock, 0) AS BiKhoa, ISNULL(Active, 1) AS KichHoat " +
            "FROM dbo.Acounts WHERE Username = @u",
            P("@u", username));
        if (dt.Rows.Count == 0) return false;
        DataRow r = dt.Rows[0];
        if (Convert.ToBoolean(r["BiKhoa"]) || !Convert.ToBoolean(r["KichHoat"])) return false;
        permission = Convert.ToInt32(r["Permission"]);
        return true;
    }

    public static Dictionary<long, bool> GetMenuPermissionOverrides(string username)
    {
        EnsurePhanQuyenMenuSchema();
        var map = new Dictionary<long, bool>();
        if (string.IsNullOrEmpty(username)) return map;
        DataTable dt = Query("SELECT ID_MN, ChoPhep FROM dbo.PhanQuyenMenu WHERE Username = @u", P("@u", username));
        foreach (DataRow r in dt.Rows)
            map[Convert.ToInt64(r["ID_MN"])] = Convert.ToBoolean(r["ChoPhep"]);
        return map;
    }

    public static bool IsSuperAdmin(string username, int permission)
    {
        return permission == 1 && string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase);
    }

    public static DataTable GetAllowedAdminMenus(string username)
    {
        EnsurePhanQuyenMenuSchema();
        DataTable all = Query("SELECT ID_MN, Lable, UrlLink, OrderKey FROM dbo.Menus WHERE Pos = 4 AND Hide = 0 ORDER BY OrderKey ASC");
        DataTable res = all.Clone();
        int perm;
        if (!IsAccountActive(username, out perm)) return res;

        bool isSuper = IsSuperAdmin(username, perm);
        var overrides = GetMenuPermissionOverrides(username);

        foreach (DataRow r in all.Rows)
        {
            long idMn = Convert.ToInt64(r["ID_MN"]);
            bool allowed;
            if (isSuper)
                allowed = true;
            else if (overrides.ContainsKey(idMn))
                allowed = overrides[idMn];
            else
                allowed = (perm == 1);

            if (allowed) res.ImportRow(r);
        }
        return res;
    }

    public static bool HasAdminMenuAccess(string username, string pageFileName)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(pageFileName)) return false;
        DataTable allowed = GetAllowedAdminMenus(username);
        string target = "Admin/" + pageFileName.Trim();
        foreach (DataRow r in allowed.Rows)
        {
            string url = Convert.ToString(r["UrlLink"] ?? "").Trim();
            if (string.Equals(url, target, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(url, pageFileName.Trim(), StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    public static string FirstAllowedAdminUrl(string username)
    {
        DataTable allowed = GetAllowedAdminMenus(username);
        if (allowed.Rows.Count == 0) return null;
        string url = Convert.ToString(allowed.Rows[0]["UrlLink"] ?? "").Trim();
        if (string.IsNullOrEmpty(url)) return null;
        return "~/" + url.TrimStart('~', '/');
    }

    public static bool IsCustomerMenuAllowed(string username, long idMn, Dictionary<long, bool> overrides)
    {
        if (string.IsNullOrEmpty(username) || overrides == null) return true;
        bool val;
        if (overrides.TryGetValue(idMn, out val)) return val;
        return true;
    }
}

public class AdminPage : System.Web.UI.Page
{
    protected override void OnInit(EventArgs e)
    {
        base.OnInit(e);
        string user = Convert.ToString(Session["user"]);
        int perm;
        if (string.IsNullOrEmpty(user) || !Db.IsAccountActive(user, out perm))
        {
            Session.Clear();
            Response.Redirect("~/DangNhap.aspx", true);
            return;
        }

        string currentFile = Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath ?? Request.Path ?? "");
        if (!Db.HasAdminMenuAccess(user, currentFile))
        {
            string firstUrl = Db.FirstAllowedAdminUrl(user);
            if (!string.IsNullOrEmpty(firstUrl))
                Response.Redirect(firstUrl, true);
            else
                Response.Redirect("~/DangNhap.aspx", true);
            return;
        }

        if (Session != null && !string.IsNullOrEmpty(Session.SessionID))
            ViewStateUserKey = Session.SessionID;
    }

    public string RenderAdminSubnav()
    {
        string user = Convert.ToString(Session["user"]);
        string currentFile = Path.GetFileName(Request.AppRelativeCurrentExecutionFilePath ?? Request.Path ?? "");
        DataTable dt = Db.GetAllowedAdminMenus(user);
        var sb = new StringBuilder();
        sb.Append("<div class='subnav'>");
        foreach (DataRow r in dt.Rows)
        {
            string url = Convert.ToString(r["UrlLink"] ?? "").Trim();
            string file = Path.GetFileName(url);
            string label = Convert.ToString(r["Lable"] ?? "");
            bool active = string.Equals(file, currentFile, StringComparison.OrdinalIgnoreCase);
            sb.Append("<a" + (active ? " class='on'" : "") + " href='" + HttpUtility.HtmlAttributeEncode(file) + "'>" + Db.H(label) + "</a>");
        }
        sb.Append("</div>");
        return sb.ToString();
    }
}
