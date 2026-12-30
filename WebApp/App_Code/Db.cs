using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

/// <summary>Lớp truy cập dữ liệu và tiện ích dùng chung (100% LINQ to SQL qua CINEMADataContext).</summary>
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

    /// <summary>Quy tắc giá ghế: Thường = giá suất, VIP = +20%, Đôi = x2.</summary>
    public static int GiaGhe(int giaSuat, string loaiGhe)
    {
        if (loaiGhe == "VIP") return giaSuat * 12 / 10;
        if (loaiGhe == "Doi") return giaSuat * 2;
        return giaSuat;
    }

    public static string H(object o)
    {
        return HttpUtility.HtmlEncode(Convert.ToString(o));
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
    public static int GiaBan(int gia, int? giaKM)
    {
        return giaKM.HasValue ? giaKM.Value : gia;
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

    /// <summary>Tự động hủy các đơn chờ thanh toán quá thời gian giữ chỗ và giải phóng ghế (LINQ to SQL).</summary>
    public static void GiaiPhongDonQuaHan()
    {
        using (var db = DbContextHelper.GetContext())
        {
            DateTime han = DateTime.Now.AddMinutes(-PhutGiuCho);
            var expired = db.DonDatVes
                .Where(d => d.TrangThai == "ChoThanhToan" && d.ThoiGianDat < han)
                .ToList();

            if (expired.Count == 0) return;

            db.Connection.Open();
            using (var tx = db.Connection.BeginTransaction())
            {
                db.Transaction = tx;
                try
                {
                    var expiredIds = expired.Select(d => d.MaDon).ToList();
                    foreach (var d in expired)
                        d.TrangThai = "DaHuy";

                    var seatsToRelease = db.ChiTietDatVes
                        .Where(c => expiredIds.Contains(c.MaDon))
                        .ToList();
                    if (seatsToRelease.Count > 0)
                        db.ChiTietDatVes.DeleteAllOnSubmit(seatsToRelease);

                    var voucherCounts = expired
                        .Where(d => !string.IsNullOrEmpty(d.MaCode))
                        .GroupBy(d => d.MaCode)
                        .Select(g => new { Code = g.Key, Count = g.Count() })
                        .ToList();

                    foreach (var vc in voucherCounts)
                    {
                        var mg = db.MaGiamGias.FirstOrDefault(m => m.MaCode == vc.Code);
                        if (mg != null)
                            mg.DaDung = mg.DaDung >= vc.Count ? mg.DaDung - vc.Count : 0;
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
    }

    /// <summary>Duyệt thanh toán hoặc hủy đơn đặt vé (LINQ to SQL).</summary>
    public static bool XuLyDon(string lenh, int maDon, string user)
    {
        if (lenh != "pay" && lenh != "cancel") return false;

        using (var db = DbContextHelper.GetContext())
        {
            db.Connection.Open();
            using (var tx = db.Connection.BeginTransaction())
            {
                db.Transaction = tx;
                try
                {
                    var don = db.DonDatVes.FirstOrDefault(d =>
                        d.MaDon == maDon &&
                        d.TrangThai == "ChoThanhToan" &&
                        (user == null || d.Username == user));

                    if (don == null)
                    {
                        tx.Rollback();
                        return false;
                    }

                    if (lenh == "pay")
                    {
                        var suat = db.SuatChieus.FirstOrDefault(s => s.MaSuat == don.MaSuat && s.GioBatDau > DateTime.Now);
                        if (suat == null)
                        {
                            tx.Rollback();
                            return false;
                        }

                        don.TrangThai = "DaThanhToan";
                        don.TongTien = don.TongTien + PhiDichVu;

                        var acc = db.Acounts.FirstOrDefault(a => a.Username == don.Username);
                        if (acc != null)
                        {
                            int diemCong = Math.Max(1, don.TongTien / 10000);
                            int tongDiem = (acc.DiemTichLuy ?? 0) + diemCong;
                            acc.DiemTichLuy = tongDiem;
                            if (tongDiem >= 500) acc.HangThanhVien = "VIP Member";
                            else if (tongDiem >= 300) acc.HangThanhVien = "Gold Member";
                            else if (tongDiem >= 100) acc.HangThanhVien = "Silver Member";
                            else if (string.IsNullOrWhiteSpace(acc.HangThanhVien)) acc.HangThanhVien = "Member";
                        }

                        db.SubmitChanges();
                        tx.Commit();
                        return true;
                    }
                    else
                    {
                        don.TrangThai = "DaHuy";

                        var chiTietGhe = db.ChiTietDatVes.Where(c => c.MaDon == maDon).ToList();
                        if (chiTietGhe.Count > 0)
                            db.ChiTietDatVes.DeleteAllOnSubmit(chiTietGhe);

                        if (!string.IsNullOrEmpty(don.MaCode))
                        {
                            var mg = db.MaGiamGias.FirstOrDefault(m => m.MaCode == don.MaCode);
                            if (mg != null && mg.DaDung > 0)
                                mg.DaDung = mg.DaDung - 1;
                        }

                        db.SubmitChanges();
                        tx.Commit();
                        return true;
                    }
                }
                catch
                {
                    if (tx.Connection != null) tx.Rollback();
                    throw;
                }
            }
        }
    }

    /// <summary>Ghi nhật ký thao tác của Quản trị viên (Audit Log) bằng LINQ to SQL.</summary>
    public static void GhiLogAdmin(string username, string hanhDong, string chiTiet)
    {
        try
        {
            using (var db = DbContextHelper.GetContext())
            {
                db.NhatKyAdmins.InsertOnSubmit(new NhatKyAdmin
                {
                    Username = string.IsNullOrEmpty(username) ? "admin" : username,
                    HanhDong = hanhDong ?? "",
                    ChiTiet = chiTiet ?? "",
                    ThoiGian = DateTime.Now
                });
                db.SubmitChanges();
            }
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
                using (var db = DbContextHelper.GetContext())
                {
                    db.ExecuteCommand(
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

                    var existingUrls = new HashSet<string>(
                        db.Menus.Where(m => m.Pos == 4).Select(m => m.UrlLink).ToList(),
                        StringComparer.OrdinalIgnoreCase);

                    bool added = false;
                    for (int i = 0; i < adminMenus.GetLength(0); i++)
                    {
                        string url = adminMenus[i, 1];
                        if (!existingUrls.Contains(url))
                        {
                            db.Menus.InsertOnSubmit(new Menus
                            {
                                Parent = 0,
                                Pos = 4,
                                Lable = adminMenus[i, 0],
                                UrlLink = url,
                                OrderKey = long.Parse(adminMenus[i, 2]),
                                UserAdd = "admin",
                                UserTest = "admin",
                                Hide = false
                            });
                            added = true;
                        }
                    }
                    if (added) db.SubmitChanges();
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
        using (var db = DbContextHelper.GetContext())
        {
            var acc = db.Acounts.FirstOrDefault(a => a.Username == username);
            if (acc == null) return false;
            bool biKhoa = acc.Lock ?? false;
            bool kichHoat = acc.Active ?? true;
            if (biKhoa || !kichHoat) return false;
            permission = acc.Permission ?? 2;
            return true;
        }
    }

    public static Dictionary<long, bool> GetMenuPermissionOverrides(string username)
    {
        EnsurePhanQuyenMenuSchema();
        var map = new Dictionary<long, bool>();
        if (string.IsNullOrEmpty(username)) return map;
        using (var db = DbContextHelper.GetContext())
        {
            var rows = db.PhanQuyenMenus
                .Where(p => p.Username == username)
                .Select(p => new { p.ID_MN, p.ChoPhep })
                .ToList();
            foreach (var r in rows)
                map[r.ID_MN] = r.ChoPhep;
        }
        return map;
    }

    public static bool IsSuperAdmin(string username, int permission)
    {
        return permission == 1 && string.Equals(username, "admin", StringComparison.OrdinalIgnoreCase);
    }

    public static List<Menus> GetAllowedAdminMenus(string username)
    {
        EnsurePhanQuyenMenuSchema();
        var res = new List<Menus>();
        int perm;
        if (!IsAccountActive(username, out perm)) return res;

        bool isSuper = IsSuperAdmin(username, perm);
        var overrides = GetMenuPermissionOverrides(username);

        using (var db = DbContextHelper.GetContext())
        {
            var all = db.Menus
                .Where(m => m.Pos == 4 && (m.Hide == null || m.Hide == false))
                .OrderBy(m => m.OrderKey)
                .ToList();

            foreach (var m in all)
            {
                bool allowed;
                if (isSuper)
                    allowed = true;
                else if (overrides.ContainsKey(m.ID_MN))
                    allowed = overrides[m.ID_MN];
                else
                    allowed = (perm == 1);

                if (allowed) res.Add(m);
            }
        }
        return res;
    }

    public static bool HasAdminMenuAccess(string username, string pageFileName)
    {
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(pageFileName)) return false;
        var allowed = GetAllowedAdminMenus(username);
        string target = "Admin/" + pageFileName.Trim();
        string fileTrim = pageFileName.Trim();
        return allowed.Any(m =>
        {
            string url = (m.UrlLink ?? "").Trim();
            return string.Equals(url, target, StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(url, fileTrim, StringComparison.OrdinalIgnoreCase);
        });
    }

    public static string FirstAllowedAdminUrl(string username)
    {
        var allowed = GetAllowedAdminMenus(username);
        if (allowed.Count == 0) return null;
        string url = (allowed[0].UrlLink ?? "").Trim();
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
        var menus = Db.GetAllowedAdminMenus(user);
        var sb = new StringBuilder();
        sb.Append("<div class='subnav'>");
        foreach (var m in menus)
        {
            string url = (m.UrlLink ?? "").Trim();
            string file = Path.GetFileName(url);
            string label = m.Lable ?? "";
            bool active = string.Equals(file, currentFile, StringComparison.OrdinalIgnoreCase);
            sb.Append("<a" + (active ? " class='on'" : "") + " href='" + HttpUtility.HtmlAttributeEncode(file) + "'>" + Db.H(label) + "</a>");
        }
        sb.Append("</div>");
        return sb.ToString();
    }
}
