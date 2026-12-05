-- ============================================================================
-- CƠ SỞ DỮ LIỆU: CINEMA (ZANEPN CINEMA)
-- Chuẩn hóa theo Đề cương & Bài giảng Thầy Lương Thái Ngọc (ĐH Đồng Tháp)
-- 3 BẢNG LÕI: Acounts, Menus, PageItems (giữ nguyên 100% cấu trúc của Thầy)
-- BẢNG MỞ RỘNG: Nghiệp vụ Rạp Chiếu Phim (Phim, Suất Chiếu, Phòng, Ghế, Đơn Đặt Vé)
-- VIEW TƯƠNG THÍCH: Đảm bảo mã nguồn ASP.NET hiện tại hoạt động 100% không lỗi
-- ============================================================================

SET NOCOUNT ON;
GO

IF DB_ID(N'CINEMA') IS NULL
    CREATE DATABASE CINEMA;
GO

USE CINEMA;
GO

-- =====================================================
-- 1. XÓA CÁC ĐỐI TƯỢNG CŨ (NẾU ĐÃ TỒN TẠI)
-- =====================================================
-- Xóa Views tương thích nếu có
IF OBJECT_ID(N'dbo.TaiKhoan', N'V') IS NOT NULL DROP VIEW dbo.TaiKhoan;
IF OBJECT_ID(N'dbo.Phim', N'V')     IS NOT NULL DROP VIEW dbo.Phim;
IF OBJECT_ID(N'dbo.SanPham', N'V')  IS NOT NULL DROP VIEW dbo.SanPham;

-- Xóa bảng nghiệp vụ con trước
IF OBJECT_ID(N'dbo.ChiTietBapNuoc',     N'U') IS NOT NULL DROP TABLE dbo.ChiTietBapNuoc;
IF OBJECT_ID(N'dbo.ChiTietDatVe',       N'U') IS NOT NULL DROP TABLE dbo.ChiTietDatVe;
IF OBJECT_ID(N'dbo.DonDatVe',           N'U') IS NOT NULL DROP TABLE dbo.DonDatVe;
IF OBJECT_ID(N'dbo.Ghe',                N'U') IS NOT NULL DROP TABLE dbo.Ghe;
IF OBJECT_ID(N'dbo.SuatChieu',          N'U') IS NOT NULL DROP TABLE dbo.SuatChieu;
IF OBJECT_ID(N'dbo.PhongChieu',         N'U') IS NOT NULL DROP TABLE dbo.PhongChieu;
IF OBJECT_ID(N'dbo.ProductConcessions', N'U') IS NOT NULL DROP TABLE dbo.ProductConcessions;
IF OBJECT_ID(N'dbo.MovieProfiles',      N'U') IS NOT NULL DROP TABLE dbo.MovieProfiles;

-- Xóa 3 bảng lõi cũ nếu có
IF OBJECT_ID(N'dbo.PageItems',          N'U') IS NOT NULL DROP TABLE dbo.PageItems;
IF OBJECT_ID(N'dbo.Menus',              N'U') IS NOT NULL DROP TABLE dbo.Menus;
IF OBJECT_ID(N'dbo.Acounts',            N'U') IS NOT NULL DROP TABLE dbo.Acounts;

-- Xóa bảng cũ thời kỳ đầu (nếu còn)
IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NOT NULL DROP TABLE dbo.TaiKhoan;
IF OBJECT_ID(N'dbo.Phim',     N'U') IS NOT NULL DROP TABLE dbo.Phim;
IF OBJECT_ID(N'dbo.SanPham',  N'U') IS NOT NULL DROP TABLE dbo.SanPham;
GO

-- =====================================================
-- 2. TẠO 3 BẢNG LÕI CHUẨN ĐỀ CƯƠNG & BÀI GIẢNG CỦA THẦY
-- =====================================================

-- BẢNG LÕI 1: Acounts (Quản lý tài khoản người dùng và quản trị viên)
-- Cột theo đúng 100% hình ảnh bài giảng của Thầy
CREATE TABLE dbo.Acounts (
    Username    varchar(50)   NOT NULL PRIMARY KEY,
    Password    nvarchar(64)  NULL,                 -- Lưu mã băm SHA-256 an toàn
    Fullname    nvarchar(100) NULL,
    Permission  tinyint       NULL DEFAULT 2,       -- 1 = Admin, 2 = Khách hàng (Member)
    Email       varchar(50)   NULL,
    Lock        bit           NULL DEFAULT 0,       -- 0 = Hoạt động bình thường, 1 = Bị khóa
    Active      bit           NULL DEFAULT 1,       -- 1 = Đã kích hoạt
    Phone       varchar(15)   NULL,                 -- Cột mở rộng lưu số điện thoại
    CreaDate    datetime      NULL DEFAULT (GETDATE()),
    NgaySinh    date          NULL,                 -- Hồ sơ cá nhân khách hàng
    GioiTinh    nvarchar(10)  NULL DEFAULT N'Nam',
    DiaChi      nvarchar(255) NULL,
    DiemTichLuy int           NULL DEFAULT 0,
    HangThanhVien nvarchar(50)NULL DEFAULT N'VIP Member',
    NotifyVeEmail bit         NULL DEFAULT 1,
    NotifyKhuyenMai bit       NULL DEFAULT 1,
    NotifySinhNhat bit        NULL DEFAULT 1
);
GO

-- BẢNG LÕI 2: Menus (Quản lý cấu trúc cây danh mục & điều hướng)
-- Cột theo đúng 100% hình ảnh bài giảng của Thầy (chú ý giữ đúng chính tả 'Lable')
CREATE TABLE dbo.Menus (
    ID_MN       bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Parent      bigint        NULL DEFAULT 0,       -- 0 = Danh mục gốc, >0 = Danh mục con
    Pos         tinyint       NULL DEFAULT 1,       -- 1 = Menu Header, 2 = Sidebar/Thể loại, 3 = Footer
    Lable       nvarchar(200) NULL,                 -- Tên hiển thị của Menu/Thể loại
    UrlLink     varchar(200)  NULL,                 -- Đường dẫn liên kết
    OrderKey    bigint        NULL DEFAULT 0,       -- Thứ tự sắp xếp hiển thị
    UserAdd     varchar(50)   NULL,                 -- Người tạo danh mục
    UserTest    varchar(50)   NULL,                 -- Người phê duyệt
    Hide        bit           NULL DEFAULT 0        -- 0 = Hiển thị, 1 = Ẩn
);
GO

-- BẢNG LÕI 3: PageItems (Quản lý các đối tượng nội dung: Phim, Bắp nước, Bài viết)
-- Cột theo đúng 100% hình ảnh bài giảng của Thầy (chú ý giữ đúng chính tả 'Sumary')
CREATE TABLE dbo.PageItems (
    ID_P        bigint IDENTITY(1,1) NOT NULL PRIMARY KEY,
    ID_MN       bigint        NULL FOREIGN KEY REFERENCES dbo.Menus(ID_MN),
    Title       nvarchar(200) NULL,                 -- Tiêu đề: Tên Phim hoặc Tên Sản Phẩm bắp nước
    Sumary      nvarchar(500) NULL,                 -- Tóm tắt phim / mô tả ngắn sản phẩm
    Contents    ntext         NULL,                 -- Nội dung chi tiết phim, giới thiệu
    CreaDate    smalldatetime NULL DEFAULT (GETDATE()),
    ModiDate    smalldatetime NULL DEFAULT (GETDATE()),
    OrderKey    bigint        NULL DEFAULT 0,
    UserAdd     varchar(50)   NULL,
    UserTest    varchar(50)   NULL,
    Hide        bit           NULL DEFAULT 0,       -- 0 = Hiển thị, 1 = Ẩn
    Image       varchar(100)  NULL,                 -- Tên file ảnh / poster đại diện
    ItemType    tinyint       NULL DEFAULT 1        -- 1 = Phim chiếu rạp, 2 = Bắp nước, 3 = Tin tức
);
GO

-- =====================================================
-- 3. CÁC BẢNG MỞ RỘNG NGHIỆP VỤ RẠP CHIẾU PHIM
-- =====================================================

-- Bảng mở rộng 1: MovieProfiles (Thuộc tính chi tiết của Phim chiếu rạp)
-- Quan hệ 1-1 với PageItems qua khóa chính ID_P
CREATE TABLE dbo.MovieProfiles (
    ID_P            bigint        NOT NULL PRIMARY KEY FOREIGN KEY REFERENCES dbo.PageItems(ID_P) ON DELETE CASCADE,
    ThuongHieu      nvarchar(50)  NULL,                 -- Marvel, DC, Warner Bros...
    NhanPhim        varchar(10)   NULL,                 -- NEW, HOT, 3D, CLASSIC
    NamPhatHanh     int           NULL,
    LopPoster       varchar(20)   NULL,                 -- poster-1 ... poster-4 (class CSS)
    ThoiLuong       int           NULL,                 -- Thời lượng (phút)
    DaoDien         nvarchar(100) NULL,
    DoTuoi          varchar(5)    NULL,                 -- P, T13, T16, T18
    DuongDanTrailer nvarchar(300) NULL,
    DangChieu       bit           NOT NULL DEFAULT 1
);
GO

-- Bảng mở rộng 2: ProductConcessions (Thuộc tính giá & loại của Bắp nước)
-- Quan hệ 1-1 với PageItems qua khóa chính ID_P
CREATE TABLE dbo.ProductConcessions (
    ID_P            bigint        NOT NULL PRIMARY KEY FOREIGN KEY REFERENCES dbo.PageItems(ID_P) ON DELETE CASCADE,
    Loai            varchar(10)   NOT NULL DEFAULT 'Combo', -- Bap / Nuoc / Combo
    Gia             int           NOT NULL DEFAULT 0,       -- Giá gốc
    GiaKM           int           NULL,                     -- Giá khuyến mãi
    DangBan         bit           NOT NULL DEFAULT 1
);
GO

-- Bảng mở rộng 3: PhongChieu (Phòng chiếu phim)
CREATE TABLE dbo.PhongChieu (
    MaPhong   int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    TenPhong  nvarchar(20)  NOT NULL UNIQUE,
    LoaiPhong varchar(10)   NOT NULL DEFAULT '2D',       -- 2D / 3D / IMAX
    HoatDong  bit           NOT NULL DEFAULT 1
);
GO

-- Bảng mở rộng 4: Ghe (Sơ đồ ghế trong phòng chiếu)
CREATE TABLE dbo.Ghe (
    MaGhe    int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaPhong  int          NOT NULL FOREIGN KEY REFERENCES dbo.PhongChieu(MaPhong),
    Hang     char(1)      NOT NULL,                      -- A, B, C...
    SoGhe    int          NOT NULL,                      -- 1, 2, 3...
    LoaiGhe  varchar(10)  NOT NULL DEFAULT 'Thuong',     -- Thuong / VIP / Doi
    CONSTRAINT UQ_Ghe_ViTri UNIQUE (MaPhong, Hang, SoGhe)
);
GO

-- Bảng mở rộng 5: SuatChieu (Lịch chiếu phim theo phòng và khung giờ)
CREATE TABLE dbo.SuatChieu (
    MaSuat     int           NOT NULL PRIMARY KEY,
    ID_P       bigint        NOT NULL FOREIGN KEY REFERENCES dbo.PageItems(ID_P),
    MaPhong    int           NOT NULL FOREIGN KEY REFERENCES dbo.PhongChieu(MaPhong),
    GioBatDau  smalldatetime NOT NULL,
    GiaVe      int           NOT NULL,
    DinhDang   varchar(10)   NULL                        -- 2D / 3D / IMAX
);
GO

-- Bảng mở rộng 6: DonDatVe (Đơn đặt vé của khách hàng)
CREATE TABLE dbo.DonDatVe (
    MaDon        int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    Username     varchar(50)  NOT NULL FOREIGN KEY REFERENCES dbo.Acounts(Username),
    MaSuat       int          NOT NULL FOREIGN KEY REFERENCES dbo.SuatChieu(MaSuat),
    ThoiGianDat  datetime     NOT NULL DEFAULT (GETDATE()),
    TongTien     int          NOT NULL DEFAULT 0,
    TrangThai    varchar(15)  NOT NULL DEFAULT 'ChoThanhToan' -- ChoThanhToan / DaThanhToan / DaHuy
);
GO

-- Bảng mở rộng 7: ChiTietDatVe (Ghế đặt trong từng suất)
CREATE TABLE dbo.ChiTietDatVe (
    MaChiTiet int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaDon     int    NOT NULL FOREIGN KEY REFERENCES dbo.DonDatVe(MaDon),
    MaSuat    int    NOT NULL FOREIGN KEY REFERENCES dbo.SuatChieu(MaSuat),
    MaGhe     int    NOT NULL FOREIGN KEY REFERENCES dbo.Ghe(MaGhe),
    GiaVe     int    NOT NULL,
    CONSTRAINT UQ_ChiTietDatVe_SuatGhe UNIQUE (MaSuat, MaGhe)
);
GO

-- Bảng mở rộng 8: ChiTietBapNuoc (Bắp nước đi kèm trong đơn vé)
CREATE TABLE dbo.ChiTietBapNuoc (
    MaCTBN   int IDENTITY(1,1) NOT NULL PRIMARY KEY,
    MaDon    int    NOT NULL FOREIGN KEY REFERENCES dbo.DonDatVe(MaDon),
    ID_P     bigint NOT NULL FOREIGN KEY REFERENCES dbo.PageItems(ID_P),
    SoLuong  int    NOT NULL,
    DonGia   int    NOT NULL
);
GO

-- Tạo Index tăng tốc truy vấn
CREATE INDEX IX_PageItems_ID_MN ON dbo.PageItems (ID_MN, ItemType, Hide);
CREATE INDEX IX_SuatChieu_ID_P  ON dbo.SuatChieu (ID_P, GioBatDau);
CREATE INDEX IX_DonDatVe_User   ON dbo.DonDatVe  (Username);
GO

-- =====================================================
-- 4. VIEWS TƯƠNG THÍCH NGƯỢC (BACKWARD COMPATIBILITY)
-- Giúp toàn bộ mã C# hiện có chạy 100% không cần viết lại câu SQL
-- =====================================================

-- View TaiKhoan ánh xạ 1-1 với Acounts
CREATE VIEW dbo.TaiKhoan AS
SELECT 
    Username   AS TenDangNhap,
    Password   AS MatKhau,
    Fullname   AS HoTen,
    Permission AS QuyenHan,
    Email      AS Email,
    Phone      AS SoDienThoai,
    CAST(CASE WHEN ISNULL(Lock, 0) = 0 AND ISNULL(Active, 1) = 1 THEN 1 ELSE 0 END AS bit) AS HoatDong,
    ISNULL(CreaDate, GETDATE()) AS NgayTao,
    NgaySinh,
    GioiTinh,
    DiaChi,
    ISNULL(DiemTichLuy, 0) AS DiemTichLuy,
    ISNULL(HangThanhVien, N'VIP Member') AS HangThanhVien
FROM dbo.Acounts;
GO

-- Trigger INSTEAD OF INSERT cho View TaiKhoan
CREATE TRIGGER trg_TaiKhoan_Insert ON dbo.TaiKhoan
INSTEAD OF INSERT
AS
BEGIN
    INSERT INTO dbo.Acounts (Username, Password, Fullname, Permission, Email, Phone, Lock, Active, CreaDate)
    SELECT 
        i.TenDangNhap,
        i.MatKhau,
        i.HoTen,
        ISNULL(i.QuyenHan, 2),
        i.Email,
        i.SoDienThoai,
        CASE WHEN i.HoatDong = 1 THEN 0 ELSE 1 END,
        ISNULL(i.HoatDong, 1),
        ISNULL(i.NgayTao, GETDATE())
    FROM inserted i;
END;
GO

-- View Phim ánh xạ từ PageItems và MovieProfiles
CREATE VIEW dbo.Phim AS
SELECT 
    CAST(p.ID_P AS int)          AS MaPhim,
    mp.ThuongHieu                AS ThuongHieu,
    p.Title                      AS TenPhim,
    m.Lable                      AS TheLoai,
    mp.NhanPhim                  AS NhanPhim,
    mp.NamPhatHanh               AS NamPhatHanh,
    mp.LopPoster                 AS LopPoster,
    mp.ThoiLuong                 AS ThoiLuong,
    mp.DaoDien                   AS DaoDien,
    p.Sumary                     AS MoTa,
    mp.DoTuoi                    AS DoTuoi,
    p.Image                      AS DuongDanPoster,
    mp.DuongDanTrailer           AS DuongDanTrailer,
    ISNULL(mp.DangChieu, 1)      AS DangChieu,
    ISNULL(p.Hide, 0)            AS An,
    ISNULL(p.CreaDate, GETDATE())AS NgayTao
FROM dbo.PageItems p
LEFT JOIN dbo.MovieProfiles mp ON mp.ID_P = p.ID_P
LEFT JOIN dbo.Menus m ON m.ID_MN = p.ID_MN
WHERE p.ItemType = 1;
GO

-- Trigger INSTEAD OF cho View Phim (Hỗ trợ Thêm, Sửa, Xóa phim trong Admin)
IF OBJECT_ID(N'dbo.trg_Phim_IO', N'TR') IS NOT NULL DROP TRIGGER dbo.trg_Phim_IO;
GO
CREATE TRIGGER dbo.trg_Phim_IO
ON dbo.Phim
INSTEAD OF INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- XỬ LÝ DELETE
    IF NOT EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        DELETE FROM dbo.ChiTietDatVe WHERE MaSuat IN (SELECT MaSuat FROM dbo.SuatChieu WHERE ID_P IN (SELECT MaPhim FROM deleted));
        DELETE FROM dbo.ChiTietBapNuoc WHERE MaDon IN (SELECT MaDon FROM dbo.DonDatVe WHERE MaSuat IN (SELECT MaSuat FROM dbo.SuatChieu WHERE ID_P IN (SELECT MaPhim FROM deleted)));
        DELETE FROM dbo.DonDatVe WHERE MaSuat IN (SELECT MaSuat FROM dbo.SuatChieu WHERE ID_P IN (SELECT MaPhim FROM deleted));
        DELETE FROM dbo.SuatChieu WHERE ID_P IN (SELECT MaPhim FROM deleted);
        DELETE FROM dbo.MovieProfiles WHERE ID_P IN (SELECT MaPhim FROM deleted);
        DELETE FROM dbo.PageItems WHERE ID_P IN (SELECT MaPhim FROM deleted);
        RETURN;
    END

    -- XỬ LÝ UPDATE
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        UPDATE p
        SET 
            p.Title = i.TenPhim,
            p.Sumary = ISNULL(i.MoTa, p.Sumary),
            p.Image = ISNULL(i.DuongDanPoster, p.Image),
            p.Hide = i.An,
            p.ModiDate = GETDATE()
        FROM dbo.PageItems p
        JOIN inserted i ON p.ID_P = i.MaPhim;

        UPDATE mp
        SET 
            mp.ThuongHieu = ISNULL(i.ThuongHieu, mp.ThuongHieu),
            mp.NhanPhim = i.NhanPhim,
            mp.NamPhatHanh = i.NamPhatHanh,
            mp.LopPoster = ISNULL(i.LopPoster, mp.LopPoster),
            mp.ThoiLuong = i.ThoiLuong,
            mp.DaoDien = i.DaoDien,
            mp.DoTuoi = ISNULL(i.DoTuoi, mp.DoTuoi),
            mp.DangChieu = ISNULL(i.DangChieu, mp.DangChieu)
        FROM dbo.MovieProfiles mp
        JOIN inserted i ON mp.ID_P = i.MaPhim;

        INSERT INTO dbo.MovieProfiles (ID_P, ThuongHieu, NhanPhim, NamPhatHanh, LopPoster, ThoiLuong, DaoDien, DoTuoi, DangChieu)
        SELECT i.MaPhim, ISNULL(i.ThuongHieu, N'Marvel'), i.NhanPhim, i.NamPhatHanh, ISNULL(i.LopPoster, 'poster-1'), i.ThoiLuong, i.DaoDien, ISNULL(i.DoTuoi, 'T13'), ISNULL(i.DangChieu, 1)
        FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM dbo.MovieProfiles mp WHERE mp.ID_P = i.MaPhim);
        RETURN;
    END

    -- XỬ LÝ INSERT
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
    BEGIN
        DECLARE @c_ten nvarchar(250), @c_loai nvarchar(100), @c_nhan nvarchar(50);
        DECLARE @c_nam int, @c_lop nvarchar(50), @c_tl int, @c_dd nvarchar(150), @c_mt nvarchar(max);
        DECLARE @c_tuoi nvarchar(10), @c_poster nvarchar(300), @c_th nvarchar(100);
        DECLARE @c_dangchieu bit, @c_an bit;
        DECLARE @new_id bigint;

        DECLARE cur CURSOR LOCAL FAST_FORWARD FOR
            SELECT TenPhim, TheLoai, NhanPhim, NamPhatHanh, LopPoster, ThoiLuong, DaoDien, MoTa, DoTuoi, DuongDanPoster, ISNULL(ThuongHieu, N'Marvel'), ISNULL(DangChieu, 1), ISNULL(An, 0)
            FROM inserted;

        OPEN cur;
        FETCH NEXT FROM cur INTO @c_ten, @c_loai, @c_nhan, @c_nam, @c_lop, @c_tl, @c_dd, @c_mt, @c_tuoi, @c_poster, @c_th, @c_dangchieu, @c_an;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            DECLARE @id_mn bigint = ISNULL((SELECT TOP 1 ID_MN FROM dbo.Menus WHERE Lable = @c_loai), 3);

            INSERT INTO dbo.PageItems (ID_MN, Title, Sumary, Contents, Image, CreaDate, ModiDate, OrderKey, UserAdd, Hide, ItemType)
            VALUES (
                @id_mn,
                @c_ten,
                ISNULL(@c_mt, @c_ten),
                N'Đạo diễn: ' + ISNULL(@c_dd, N'Đang cập nhật') + N'. Thời lượng: ' + CAST(ISNULL(@c_tl, 120) AS nvarchar(10)) + N' phút.',
                ISNULL(@c_poster, '~/Content/images/the-avengers.png'),
                GETDATE(), GETDATE(),
                ISNULL((SELECT MAX(OrderKey) + 1 FROM dbo.PageItems WHERE ItemType = 1), 1),
                'admin',
                @c_an,
                1
            );

            SET @new_id = SCOPE_IDENTITY();

            INSERT INTO dbo.MovieProfiles (ID_P, ThuongHieu, NhanPhim, NamPhatHanh, LopPoster, ThoiLuong, DaoDien, DoTuoi, DangChieu)
            VALUES (
                @new_id,
                @c_th,
                @c_nhan,
                @c_nam,
                ISNULL(@c_lop, 'poster-1'),
                @c_tl,
                @c_dd,
                ISNULL(@c_tuoi, 'T13'),
                @c_dangchieu
            );

            FETCH NEXT FROM cur INTO @c_ten, @c_loai, @c_nhan, @c_nam, @c_lop, @c_tl, @c_dd, @c_mt, @c_tuoi, @c_poster, @c_th, @c_dangchieu, @c_an;
        END

        CLOSE cur;
        DEALLOCATE cur;
    END
END;
GO

-- View SanPham ánh xạ từ PageItems và ProductConcessions
CREATE VIEW dbo.SanPham AS
SELECT 
    CAST(p.ID_P AS int)          AS MaSP,
    p.Title                      AS TenSP,
    ISNULL(pc.Loai, 'Combo')     AS Loai,
    ISNULL(pc.Gia, 0)            AS Gia,
    pc.GiaKM                     AS GiaKM,
    p.Sumary                     AS MoTa,
    p.Image                      AS DuongDanAnh,
    ISNULL(pc.DangBan, 1)        AS DangBan,
    ISNULL(p.Hide, 0)            AS An,
    ISNULL(p.CreaDate, GETDATE())AS NgayTao
FROM dbo.PageItems p
LEFT JOIN dbo.ProductConcessions pc ON pc.ID_P = p.ID_P
WHERE p.ItemType = 2;
GO

-- Trigger INSTEAD OF cho View SanPham (Hỗ trợ Thêm, Sửa, Xóa bắp nước trong Admin)
IF OBJECT_ID(N'dbo.trg_SanPham_IO', N'TR') IS NOT NULL DROP TRIGGER dbo.trg_SanPham_IO;
GO
CREATE TRIGGER dbo.trg_SanPham_IO
ON dbo.SanPham
INSTEAD OF INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- XỬ LÝ DELETE
    IF NOT EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        DELETE FROM dbo.ChiTietBapNuoc WHERE ID_P IN (SELECT MaSP FROM deleted);
        DELETE FROM dbo.ProductConcessions WHERE ID_P IN (SELECT MaSP FROM deleted);
        DELETE FROM dbo.PageItems WHERE ID_P IN (SELECT MaSP FROM deleted);
        RETURN;
    END

    -- XỬ LÝ UPDATE
    IF EXISTS (SELECT * FROM inserted) AND EXISTS (SELECT * FROM deleted)
    BEGIN
        UPDATE p
        SET 
            p.Title = i.TenSP,
            p.Sumary = ISNULL(i.MoTa, p.Sumary),
            p.Image = ISNULL(i.DuongDanAnh, p.Image),
            p.Hide = i.An,
            p.ModiDate = GETDATE()
        FROM dbo.PageItems p
        JOIN inserted i ON p.ID_P = i.MaSP;

        UPDATE pc
        SET 
            pc.Loai = ISNULL(i.Loai, pc.Loai),
            pc.Gia = ISNULL(i.Gia, pc.Gia),
            pc.GiaKM = i.GiaKM,
            pc.DangBan = ISNULL(i.DangBan, pc.DangBan)
        FROM dbo.ProductConcessions pc
        JOIN inserted i ON pc.ID_P = i.MaSP;

        INSERT INTO dbo.ProductConcessions (ID_P, Loai, Gia, GiaKM, DangBan)
        SELECT i.MaSP, ISNULL(i.Loai, 'Combo'), ISNULL(i.Gia, 0), i.GiaKM, ISNULL(i.DangBan, 1)
        FROM inserted i
        WHERE NOT EXISTS (SELECT 1 FROM dbo.ProductConcessions pc WHERE pc.ID_P = i.MaSP);
        RETURN;
    END

    -- XỬ LÝ INSERT
    IF EXISTS (SELECT * FROM inserted) AND NOT EXISTS (SELECT * FROM deleted)
    BEGIN
        DECLARE @s_ten nvarchar(250), @s_loai nvarchar(50), @s_gia decimal(18,0), @s_gkm decimal(18,0);
        DECLARE @s_mt nvarchar(max), @s_anh nvarchar(300), @s_dangban bit, @s_an bit;
        DECLARE @new_sp_id bigint;

        DECLARE curSP CURSOR LOCAL FAST_FORWARD FOR
            SELECT TenSP, ISNULL(Loai, 'Combo'), ISNULL(Gia, 0), GiaKM, MoTa, DuongDanAnh, ISNULL(DangBan, 1), ISNULL(An, 0)
            FROM inserted;

        OPEN curSP;
        FETCH NEXT FROM curSP INTO @s_ten, @s_loai, @s_gia, @s_gkm, @s_mt, @s_anh, @s_dangban, @s_an;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            INSERT INTO dbo.PageItems (ID_MN, Title, Sumary, Contents, Image, CreaDate, ModiDate, OrderKey, UserAdd, Hide, ItemType)
            VALUES (
                5,
                @s_ten,
                ISNULL(@s_mt, @s_ten),
                @s_mt,
                ISNULL(@s_anh, '~/Content/images/combo-bap-nuoc.png'),
                GETDATE(), GETDATE(),
                ISNULL((SELECT MAX(OrderKey) + 1 FROM dbo.PageItems WHERE ItemType = 2), 1),
                'admin',
                @s_an,
                2
            );

            SET @new_sp_id = SCOPE_IDENTITY();

            INSERT INTO dbo.ProductConcessions (ID_P, Loai, Gia, GiaKM, DangBan)
            VALUES (
                @new_sp_id,
                @s_loai,
                @s_gia,
                @s_gkm,
                @s_dangban
            );

            FETCH NEXT FROM curSP INTO @s_ten, @s_loai, @s_gia, @s_gkm, @s_mt, @s_anh, @s_dangban, @s_an;
        END

        CLOSE curSP;
        DEALLOCATE curSP;
    END
END;
GO

-- =====================================================
-- 5. NẠP DỮ LIỆU MẪU (SEED DATA ĐẦY ĐỦ)
-- =====================================================

-- 5.1. Nạp Tài khoản (Acounts) - Mật khẩu '123' đã băm SHA-256
INSERT INTO dbo.Acounts (Username, Password, Fullname, Permission, Email, Phone, Lock, Active) VALUES
 ('admin',   N'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', N'Quản trị viên', 1, 'admin@cinema.vn',   '0900000001', 0, 1),
 ('khach01', N'a665a45920422f9d417e4867efdc4fb8a04a1f3fff1fa07e998e86f7f7a27ae3', N'Nguyễn Văn An', 2, 'khach01@gmail.com', '0900000002', 0, 1);
GO

-- 5.2. Nạp Cây danh mục (Menus)
SET IDENTITY_INSERT dbo.Menus ON;
INSERT INTO dbo.Menus (ID_MN, Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide) VALUES
 (1, 0, 1, N'Trang chủ',      'Default.aspx',          1, 'admin', 'admin', 0),
 (2, 0, 1, N'Phim chiếu rạp', 'Default.aspx#phim',     2, 'admin', 'admin', 0),
 (3, 2, 2, N'Vũ trụ Marvel',  'Default.aspx?cat=marvel', 1, 'admin', 'admin', 0),
 (4, 2, 2, N'Vũ trụ DC',      'Default.aspx?cat=dc',     2, 'admin', 'admin', 0),
 (5, 0, 1, N'Bắp Nước',       'BapNuoc.aspx',          3, 'admin', 'admin', 0),
 (6, 0, 1, N'Khuyến mãi',     'KhuyenMai.aspx',        4, 'admin', 'admin', 0),
 (7, 0, 1, N'Lịch sử vé',     'LichSuDat.aspx',        5, 'admin', 'admin', 0);
SET IDENTITY_INSERT dbo.Menus OFF;
GO

-- 5.3. Nạp Phim vào PageItems & MovieProfiles (ID_P: 1 đến 10)
SET IDENTITY_INSERT dbo.PageItems ON;
INSERT INTO dbo.PageItems (ID_P, ID_MN, Title, Sumary, Contents, CreaDate, ModiDate, OrderKey, UserAdd, Hide, Image, ItemType) VALUES
 (1, 3, N'Iron Man',
      N'Tỷ phú thiên tài Tony Stark chế tạo bộ giáp sắt để thoát khỏi kẻ thù và trở thành người hùng bảo vệ thế giới.',
      N'Đạo diễn Jon Favreau. Phim mở đầu cho Vũ trụ Điện ảnh Marvel đỉnh cao.',
      GETDATE(), GETDATE(), 1, 'admin', 0, '~/Content/images/iron-man.png', 1),
 (2, 3, N'The Avengers',
      N'Nick Fury tập hợp các siêu anh hùng mạnh nhất Trái Đất để chặn đứng Loki cùng đạo quân ngoài hành tinh.',
      N'Đạo diễn Joss Whedon. Biệt đội siêu anh hùng lần đầu tiên sát cánh.',
      GETDATE(), GETDATE(), 2, 'admin', 0, '~/Content/images/the-avengers.png', 1),
 (3, 3, N'Guardians of the Galaxy',
      N'Peter Quill cùng nhóm tội phạm bất đắc dĩ liên minh để ngăn Ronan chiếm đoạt viên đá quyền năng.',
      N'Đạo diễn James Gunn. Hành trình phiêu lưu vũ trụ hài hước và giàu cảm xúc.',
      GETDATE(), GETDATE(), 3, 'admin', 0, '~/Content/images/Guardians-of-the-Galaxy-(2014).png', 1),
 (4, 3, N'Doctor Strange',
      N'Bác sĩ phẫu thuật Stephen Strange học phép thuật huyền bí để bảo vệ thế giới khỏi các thế lực hắc ám.',
      N'Đạo diễn Scott Derrickson. Phép thuật đa chiều không gian mãn nhãn.',
      GETDATE(), GETDATE(), 4, 'admin', 0, '~/Content/images/Doctor-Strange-(2016).png', 1),
 (5, 3, N'Black Panther',
      N'T''Challa trở về Wakanda lên ngôi vua và phải bảo vệ đất nước cùng nguồn kim loại vibranium quý giá.',
      N'Đạo diễn Ryan Coogler. Di sản Wakanda Forever.',
      GETDATE(), GETDATE(), 5, 'admin', 0, '~/Content/images/Black-Panther-(2018).png', 1),
 (6, 3, N'Avengers: Infinity War',
      N'Các siêu anh hùng hợp sức ngăn Thanos thu thập đủ sáu viên đá vô cực để hủy diệt một nửa vũ trụ.',
      N'Đạo diễn Anthony & Joe Russo. Cuộc chiến vô cực hoành tráng nhất lịch sử điện ảnh.',
      GETDATE(), GETDATE(), 6, 'admin', 0, '~/Content/images/Avengers-Infinity-War-(2018).png', 1),
 (7, 3, N'Avengers: Endgame',
      N'Sau cú búng tay của Thanos, những người hùng còn lại liều mình hành động để đảo ngược tất cả.',
      N'Đạo diễn Anthony & Joe Russo. Trận đại chiến định đoạt số phận vũ trụ.',
      GETDATE(), GETDATE(), 7, 'admin', 0, '~/Content/images/Avengers-Endgame-(2019).png', 1),
 (8, 3, N'Spider-Man: No Way Home',
      N'Peter Parker nhờ Doctor Strange xóa danh tính, nhưng phép thuật lại mở ra những kẻ thù từ đa vũ trụ.',
      N'Đạo diễn Jon Watts. Màn hội ngộ lịch sử của 3 thế hệ Người Nhện.',
      GETDATE(), GETDATE(), 8, 'admin', 0, '~/Content/images/Spider-Man-No-Way-Home-(2021).png', 1),
 (9, 3, N'Shang-Chi and the Legend of the Ten Rings',
      N'Shang-Chi buộc phải đối mặt với quá khứ khi bị cha mình, thủ lĩnh tổ chức Thập Nhẫn, truy đuổi.',
      N'Đạo diễn Destin Daniel Cretton. Võ thuật đỉnh cao và huyền thoại Thập Nhẫn.',
      GETDATE(), GETDATE(), 9, 'admin', 0, '~/Content/images/Shang-Chi-and-the-Legend-of-the-Ten-Rings-(2021).png', 1),
 (10, 3, N'Deadpool & Wolverine',
      N'Deadpool bắt tay cùng Wolverine trong một nhiệm vụ nguy hiểm làm rung chuyển cả đa vũ trụ.',
      N'Đạo diễn Shawn Levy. Bộ đôi siêu lầy lội và bạo lực càn quét phòng vé.',
      GETDATE(), GETDATE(), 10, 'admin', 0, '~/Content/images/Deadpool-&-Wolverine-(2024).png', 1),
 (19, 2, N'Avatar: Fire and Ash',
      N'Jake Sully và Neytiri đối mặt với bộ tộc Người Tro hung hãn trên hành tinh Pandora trong cuộc chiến sinh tồn mới.',
      N'Đạo diễn James Cameron. Chương tiếp theo đầy choáng ngợp của sử thi khoa học viễn tưởng Avatar.',
      GETDATE(), GETDATE(), 11, 'admin', 0, '~/Content/images/Avatar-Fire-and-Ash-(2025).png', 1),
 (20, 2, N'F1',
      N'Tay đua kỳ cựu Sonny Hayes trở lại đường đua Công thức 1 để dẫn dắt một tài năng trẻ chinh phục đỉnh cao tốc độ.',
      N'Đạo diễn Joseph Kosinski. Trải nghiệm tốc độ nghẹt thở với sự góp mặt của Brad Pitt trên đường đua F1 thực thụ.',
      GETDATE(), GETDATE(), 12, 'admin', 0, '~/Content/images/F1-(2025).png', 1);

-- 5.4. Nạp Bắp Nước vào PageItems (ID_P: 11 đến 18)
INSERT INTO dbo.PageItems (ID_P, ID_MN, Title, Sumary, Contents, CreaDate, ModiDate, OrderKey, UserAdd, Hide, Image, ItemType) VALUES
 (11, 5, N'Bắp rang bơ (lớn)',              N'Bắp rang bơ thơm ngon, size lớn.', N'Bắp hạt Mỹ nở đều phủ bơ béo ngậy.', GETDATE(), GETDATE(), 1, 'admin', 0, '~/Content/images/bap-rang-bo-lon-450x450.png', 2),
 (12, 5, N'Bắp rang phô mai (lớn)',         N'Bắp rang phủ bột phô mai.',        N'Phô mai thơm nồng vị đậm đà.',       GETDATE(), GETDATE(), 2, 'admin', 0, '~/Content/images/bap-rang-pho-mai-khong-lo-450x450.png', 2),
 (13, 5, N'Coca-Cola (lớn)',                N'Nước ngọt Coca-Cola ly lớn.',      N'Coca mát lạnh sảng khoái.',          GETDATE(), GETDATE(), 3, 'admin', 0, '~/Content/images/cocacola-lon-450x450.png', 2),
 (14, 5, N'Pepsi (lớn)',                    N'Nước ngọt Pepsi ly lớn.',          N'Pepsi có gas sảng khoái.',           GETDATE(), GETDATE(), 4, 'admin', 0, '~/Content/images/pepsi-lon-450x450.png', 2),
 (15, 5, N'Trà đào (lớn)',                  N'Trà đào cam sả mát lạnh.',         N'Trà đào thơm miếng đào giòn ngọt.',  GETDATE(), GETDATE(), 5, 'admin', 0, '~/Content/images/tra-dao-lon-450x450.png', 2),
 (16, 5, N'Combo 1 Bắp + 1 Nước',           N'1 bắp rang bơ lớn + 1 nước ngọt lớn, tiết kiệm hơn mua lẻ.', N'Combo tiết kiệm cho 1 người.', GETDATE(), GETDATE(), 6, 'admin', 0, '~/Content/images/combo-bap-nuoc.png', 2),
 (17, 5, N'Combo Couple Day (2 Nước + 1 Bắp)', N'2 nước ngọt lớn + 1 bắp rang, ưu đãi Couple Day giảm 20%.', N'Combo Couple Day ưu đãi 20%.', GETDATE(), GETDATE(), 7, 'admin', 0, '~/Content/images/combo-2-bap-2-nuoc-new.png', 2),
 (18, 5, N'Combo Gia Đình (2 Bắp + 4 Nước)',N'2 bắp rang lớn + 4 nước ngọt, phù hợp nhóm bạn/gia đình.',   N'Combo siêu tiết kiệm cho nhóm đông.', GETDATE(), GETDATE(), 8, 'admin', 0, '~/Content/images/combo-4-bap-4-nuoc-450x450.png', 2);
SET IDENTITY_INSERT dbo.PageItems OFF;
GO

-- 5.5. Nạp MovieProfiles cho 10 phim
INSERT INTO dbo.MovieProfiles (ID_P, ThuongHieu, NhanPhim, NamPhatHanh, LopPoster, ThoiLuong, DaoDien, DoTuoi, DuongDanTrailer, DangChieu) VALUES
 (1,  N'Marvel', 'CLASSIC', 2008, 'poster-3', 126, N'Jon Favreau',               'T13', NULL, 1),
 (2,  N'Marvel', 'CLASSIC', 2012, 'poster-1', 143, N'Joss Whedon',               'T13', NULL, 1),
 (3,  N'Marvel', NULL,      2014, 'poster-3', 121, N'James Gunn',                 'T13', NULL, 1),
 (4,  N'Marvel', '3D',      2016, 'poster-1', 115, N'Scott Derrickson',           'T13', NULL, 1),
 (5,  N'Marvel', '3D',      2018, 'poster-3', 134, N'Ryan Coogler',               'T13', NULL, 1),
 (6,  N'Marvel', 'HOT',     2018, 'poster-1', 149, N'Anthony Russo, Joe Russo',   'T13', NULL, 1),
 (7,  N'Marvel', 'HOT',     2019, 'poster-3', 181, N'Anthony Russo, Joe Russo',   'T13', NULL, 1),
 (8,  N'Marvel', 'HOT',     2021, 'poster-1', 148, N'Jon Watts',                  'T13', NULL, 1),
 (9,  N'Marvel', 'NEW',     2021, 'poster-3', 132, N'Destin Daniel Cretton',      'T13', NULL, 1),
 (10, N'Marvel', 'HOT',     2024, 'poster-1', 128, N'Shawn Levy',                 'T18', NULL, 1),
 (19, N'20th Century Studios', '3D',  2025, 'poster-2', 195, N'James Cameron',    'T13', NULL, 1),
 (20, N'Apple Original Films', 'HOT', 2025, 'poster-4', 155, N'Joseph Kosinski',  'T13', NULL, 1);
GO

-- 5.6. Nạp ProductConcessions cho 8 món bắp nước
INSERT INTO dbo.ProductConcessions (ID_P, Loai, Gia, GiaKM, DangBan) VALUES
 (11, 'Bap',   45000,  NULL,   1),
 (12, 'Bap',   50000,  NULL,   1),
 (13, 'Nuoc',  30000,  NULL,   1),
 (14, 'Nuoc',  30000,  NULL,   1),
 (15, 'Nuoc',  35000,  NULL,   1),
 (16, 'Combo', 75000,  59000,  1),
 (17, 'Combo', 110000, 88000,  1),
 (18, 'Combo', 230000, 179000, 1);
GO

-- 5.7. Nạp Phòng chiếu (PhongChieu)
SET IDENTITY_INSERT dbo.PhongChieu ON;
INSERT INTO dbo.PhongChieu (MaPhong, TenPhong, LoaiPhong, HoatDong) VALUES
 (1, N'Phòng 1', '2D',   1),
 (2, N'Phòng 2', '2D',   1),
 (3, N'Phòng 3', '3D',   1),
 (4, N'Phòng 4', 'IMAX', 1);
SET IDENTITY_INSERT dbo.PhongChieu OFF;
GO

-- 5.8. Nạp Ghế (8 hàng A-H x 10 ghế = 80 ghế / phòng x 4 phòng = 320 ghế)
INSERT INTO dbo.Ghe (MaPhong, Hang, SoGhe, LoaiGhe)
SELECT p.MaPhong,
       CHAR(64 + h.SoHang),
       g.SoGhe,
       CASE WHEN h.SoHang = 8 THEN 'Doi'
            WHEN h.SoHang IN (6, 7) THEN 'VIP'
            ELSE 'Thuong' END
FROM dbo.PhongChieu p
CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8)) AS h(SoHang)
CROSS JOIN (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10)) AS g(SoGhe);
GO

-- 5.9. Nạp Suất chiếu (SuatChieu) - Toàn bộ 10 phim cuối tháng 12/2026 (Giờ chiếu so le thực tế)
INSERT INTO dbo.SuatChieu (MaSuat, ID_P, MaPhong, GioBatDau, GiaVe, DinhDang) VALUES
 (1,  1,  1, '20261226 08:45',  90000, '2D'),
 (2,  2,  1, '20261226 13:15',  90000, '2D'),
 (3,  3,  1, '20261226 16:50',  90000, '2D'),
 (4,  4,  1, '20261226 21:20',  90000, '2D'),
 (5,  5,  2, '20261226 09:30',  90000, '2D'),
 (6,  6,  2, '20261226 13:40',  90000, '2D'),
 (7,  7,  2, '20261226 17:20',  90000, '2D'),
 (8,  8,  2, '20261226 20:55',  90000, '2D'),
 (9,  9,  3, '20261226 09:10', 110000, '3D'),
 (10, 10, 3, '20261226 12:45', 110000, '3D'),
 (11, 10, 1, '20261227 09:35',  90000, '2D'),
 (12, 9,  1, '20261227 13:30',  90000, '2D'),
 (13, 8,  1, '20261227 17:15',  90000, '2D'),
 (14, 7,  1, '20261227 21:30',  90000, '2D'),
 (15, 6,  2, '20261227 08:50',  90000, '2D'),
 (16, 5,  2, '20261227 12:50',  90000, '2D'),
 (17, 4,  2, '20261227 16:40',  90000, '2D'),
 (18, 3,  2, '20261227 20:45',  90000, '2D'),
 (19, 1,  4, '20261227 09:15', 130000, 'IMAX'),
 (20, 2,  4, '20261227 14:20', 130000, 'IMAX'),
 -- 25/12/2026 (Thứ Sáu - Giáng Sinh)
 (21,  1, 1, '20261225 18:15',  90000, '2D'),
 (22,  2, 4, '20261225 19:45', 130000, 'IMAX'),
 (23,  3, 2, '20261225 18:40',  90000, '2D'),
 (24,  4, 3, '20261225 19:15', 110000, '3D'),
 (25,  5, 1, '20261225 20:40',  90000, '2D'),
 (26,  6, 4, '20261225 22:00', 130000, 'IMAX'),
 (27,  7, 2, '20261225 21:15',  90000, '2D'),
 (28,  8, 3, '20261225 21:45', 110000, '3D'),
 (29,  9, 1, '20261225 15:45',  90000, '2D'),
 (30, 10, 4, '20261225 17:00', 130000, 'IMAX'),
 -- 28/12 & 29/12/2026
 (31,  1, 2, '20261228 10:20',  90000, '2D'),
 (32,  2, 1, '20261228 15:10',  90000, '2D'),
 (33,  3, 3, '20261228 18:15', 110000, '3D'),
 (34,  4, 4, '20261228 20:10', 130000, 'IMAX'),
 (35,  5, 2, '20261228 16:25',  90000, '2D'),
 (36,  6, 1, '20261229 09:45',  90000, '2D'),
 (37,  7, 4, '20261229 13:50', 130000, 'IMAX'),
 (38,  8, 2, '20261229 17:20',  90000, '2D'),
 (39,  9, 3, '20261229 19:25', 110000, '3D'),
 (40, 10, 1, '20261229 20:50',  90000, '2D'),
 -- 30/12 & 31/12/2026 (Đêm Giao Thừa Countdown)
 (41,  1, 4, '20261230 19:10', 130000, 'IMAX'),
 (42,  2, 3, '20261230 20:45', 110000, '3D'),
 (43,  3, 1, '20261230 14:45',  90000, '2D'),
 (44,  4, 2, '20261230 17:50',  90000, '2D'),
 (45,  5, 4, '20261230 21:40', 130000, 'IMAX'),
 (46,  6, 3, '20261231 15:40', 110000, '3D'),
 (47,  7, 4, '20261231 19:40', 130000, 'IMAX'),
 (48,  8, 1, '20261231 19:15',  90000, '2D'),
 (49,  9, 2, '20261231 18:20',  90000, '2D'),
 (50, 10, 4, '20261231 22:30', 130000, 'IMAX'),
 (51,  1, 3, '20261231 21:40', 110000, '3D'),
 (52,  2, 1, '20261231 22:15',  90000, '2D'),
 (53,  3, 2, '20261231 20:20',  90000, '2D'),
 (54,  4, 1, '20261231 16:45',  90000, '2D'),
 (55,  5, 3, '20261231 18:50', 110000, '3D'),
 (56,  6, 2, '20261231 21:10',  90000, '2D'),
 (57,  7, 1, '20261231 22:45',  90000, '2D'),
 (58,  8, 4, '20261231 20:50', 130000, 'IMAX'),
 (59,  9, 3, '20261231 21:55', 110000, '3D'),
 (60, 10, 2, '20261231 19:05',  90000, '2D'),
 -- Suất chiếu phim Avatar: Fire and Ash (ID_P = 19) và F1 (ID_P = 20)
 (61, 19, 4, '20261226 18:30', 130000, 'IMAX'),
 (62, 19, 3, '20261227 15:00', 110000, '3D'),
 (63, 19, 4, '20261228 16:15', 130000, 'IMAX'),
 (64, 20, 4, '20261226 14:00', 130000, 'IMAX'),
 (65, 20, 3, '20261227 19:30', 110000, '3D'),
 (66, 20, 4, '20261228 13:00', 130000, 'IMAX');
GO

-- 5.10. Nạp Đơn đặt vé và chi tiết mẫu
DECLARE @gA1 int = (SELECT TOP 1 MaGhe FROM dbo.Ghe WHERE MaPhong = 1 AND Hang = 'A' AND SoGhe = 1);
DECLARE @gA2 int = (SELECT TOP 1 MaGhe FROM dbo.Ghe WHERE MaPhong = 1 AND Hang = 'A' AND SoGhe = 2);
DECLARE @gVIP int = (SELECT TOP 1 MaGhe FROM dbo.Ghe WHERE MaPhong = 1 AND Hang = 'F' AND SoGhe = 5);

-- Đơn mẫu 1: Khách đã thanh toán (2 vé suất 1 + 1 combo 1 bắp 1 nước)
INSERT INTO dbo.DonDatVe (Username, MaSuat, ThoiGianDat, TongTien, TrangThai)
VALUES ('khach01', 1, DATEADD(HOUR, -2, GETDATE()), 90000 * 2 + 59000, 'DaThanhToan');
DECLARE @don1 int = SCOPE_IDENTITY();

INSERT INTO dbo.ChiTietDatVe (MaDon, MaSuat, MaGhe, GiaVe) VALUES
 (@don1, 1, @gA1, 90000),
 (@don1, 1, @gA2, 90000);

INSERT INTO dbo.ChiTietBapNuoc (MaDon, ID_P, SoLuong, DonGia) VALUES
 (@don1, 16, 1, 59000);

-- Đơn mẫu 2: Khách đang chờ thanh toán (1 vé VIP suất 2 + 1 Coca lớn)
INSERT INTO dbo.DonDatVe (Username, MaSuat, ThoiGianDat, TongTien, TrangThai)
VALUES ('khach01', 2, DATEADD(MINUTE, -20, GETDATE()), 108000 + 30000, 'ChoThanhToan');
DECLARE @don2 int = SCOPE_IDENTITY();

INSERT INTO dbo.ChiTietDatVe (MaDon, MaSuat, MaGhe, GiaVe) VALUES
 (@don2, 2, @gVIP, 108000);

INSERT INTO dbo.ChiTietBapNuoc (MaDon, ID_P, SoLuong, DonGia) VALUES
 (@don2, 13, 1, 30000);
GO

PRINT N'===========================================================';
PRINT N'ĐÃ TẠO XONG CƠ SỞ DỮ LIỆU CINEMA CHUẨN THẦY LƯƠNG THÁI NGỌC!';
PRINT N'===========================================================';
GO

-- =====================================================
-- 6. KIỂM TRA DỮ LIỆU TẤT CẢ CÁC BẢNG (SELECT)
-- =====================================================
PRINT N'--- 1. BẢNG LÕI: Acounts ---';
SELECT * FROM dbo.Acounts;

PRINT N'--- 2. BẢNG LÕI: Menus ---';
SELECT * FROM dbo.Menus;

PRINT N'--- 3. BẢNG LÕI: PageItems ---';
SELECT * FROM dbo.PageItems;

PRINT N'--- 4. BẢNG MỞ RỘNG: MovieProfiles ---';
SELECT * FROM dbo.MovieProfiles;

PRINT N'--- 5. BẢNG MỞ RỘNG: ProductConcessions ---';
SELECT * FROM dbo.ProductConcessions;

PRINT N'--- 6. BẢNG MỞ RỘNG: PhongChieu ---';
SELECT * FROM dbo.PhongChieu;

PRINT N'--- 7. BẢNG MỞ RỘNG: SuatChieu ---';
SELECT * FROM dbo.SuatChieu;

PRINT N'--- 8. BẢNG MỞ RỘNG: Ghe ---';
SELECT TOP 20 * FROM dbo.Ghe;

PRINT N'--- 9. BẢNG MỞ RỘNG: DonDatVe ---';
SELECT * FROM dbo.DonDatVe;

PRINT N'--- 10. BẢNG MỞ RỘNG: ChiTietDatVe ---';
SELECT * FROM dbo.ChiTietDatVe;

PRINT N'--- 11. BẢNG MỞ RỘNG: ChiTietBapNuoc ---';
SELECT * FROM dbo.ChiTietBapNuoc;

PRINT N'--- 12. KIỂM TRA VIEW TƯƠNG THÍCH: TaiKhoan ---';
SELECT * FROM dbo.TaiKhoan;

PRINT N'--- 13. KIỂM TRA VIEW TƯƠNG THÍCH: Phim ---';
SELECT * FROM dbo.Phim;

PRINT N'--- 14. KIỂM TRA VIEW TƯƠNG THÍCH: SanPham ---';
SELECT * FROM dbo.SanPham;

PRINT N'--- 15. TỔNG HỢP ĐƠN ĐẶT VÉ (JOIN TOÀN DIỆN) ---';
SELECT 
    d.MaDon,
    d.Username,
    a.Fullname AS HoTen,
    p.Title AS TenPhim,
    pc.TenPhong,
    s.GioBatDau,
    d.TongTien,
    d.TrangThai,
    d.ThoiGianDat
FROM dbo.DonDatVe d
JOIN dbo.Acounts a ON a.Username = d.Username
JOIN dbo.SuatChieu s ON s.MaSuat = d.MaSuat
JOIN dbo.PageItems p ON p.ID_P = s.ID_P
JOIN dbo.PhongChieu pc ON pc.MaPhong = s.MaPhong
ORDER BY d.MaDon DESC;
GO
