-- ============================================================================
-- NÂNG CẤP PHÂN QUYỀN TÀI KHOẢN ĐẾN TỪNG MENU (ZANEPN CINEMA)
-- Kết hợp trực tiếp 2 bảng lõi Acounts & Menus của đề cương học phần
-- ============================================================================
USE CINEMA;
GO

-- 1. Tạo bảng liên kết phân quyền Tài khoản <-> Menu
IF OBJECT_ID(N'dbo.PhanQuyenMenu', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.PhanQuyenMenu (
        Username    varchar(50) NOT NULL FOREIGN KEY REFERENCES dbo.Acounts(Username) ON DELETE CASCADE,
        ID_MN       bigint      NOT NULL FOREIGN KEY REFERENCES dbo.Menus(ID_MN) ON DELETE CASCADE,
        ChoPhep     bit         NOT NULL DEFAULT 1,
        NgayCapNhat datetime    NOT NULL DEFAULT GETDATE(),
        CONSTRAINT PK_PhanQuyenMenu PRIMARY KEY (Username, ID_MN)
    );
END
GO

-- 2. Nạp 8 Menu Quản trị (Pos = 4) vào bảng Menus nếu chưa có
IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Pos = 4 AND UrlLink = 'Admin/ThongKe.aspx')
    INSERT INTO dbo.Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide)
    VALUES (0, 4, N'📊 Thống kê', 'Admin/ThongKe.aspx', 1, 'admin', 'admin', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Pos = 4 AND UrlLink = 'Admin/SoatVe.aspx')
    INSERT INTO dbo.Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide)
    VALUES (0, 4, N'📷 Soát vé QR', 'Admin/SoatVe.aspx', 2, 'admin', 'admin', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Pos = 4 AND UrlLink = 'Admin/Phim.aspx')
    INSERT INTO dbo.Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide)
    VALUES (0, 4, N'🎬 Quản lý Phim', 'Admin/Phim.aspx', 3, 'admin', 'admin', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Pos = 4 AND UrlLink = 'Admin/SuatChieu.aspx')
    INSERT INTO dbo.Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide)
    VALUES (0, 4, N'🕒 Suất chiếu', 'Admin/SuatChieu.aspx', 4, 'admin', 'admin', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Pos = 4 AND UrlLink = 'Admin/Menus.aspx')
    INSERT INTO dbo.Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide)
    VALUES (0, 4, N'📂 Danh mục Menu', 'Admin/Menus.aspx', 5, 'admin', 'admin', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Pos = 4 AND UrlLink = 'Admin/Don.aspx')
    INSERT INTO dbo.Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide)
    VALUES (0, 4, N'🎫 Đơn đặt vé', 'Admin/Don.aspx', 6, 'admin', 'admin', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Pos = 4 AND UrlLink = 'Admin/BapNuoc.aspx')
    INSERT INTO dbo.Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide)
    VALUES (0, 4, N'🍿 Bắp nước', 'Admin/BapNuoc.aspx', 7, 'admin', 'admin', 0);

IF NOT EXISTS (SELECT 1 FROM dbo.Menus WHERE Pos = 4 AND UrlLink = 'Admin/TaiKhoan.aspx')
    INSERT INTO dbo.Menus (Parent, Pos, Lable, UrlLink, OrderKey, UserAdd, UserTest, Hide)
    VALUES (0, 4, N'👥 Tài khoản', 'Admin/TaiKhoan.aspx', 8, 'admin', 'admin', 0);
GO

PRINT N'Đã khởi tạo bảng dbo.PhanQuyenMenu và 8 Menu Quản trị (Pos = 4) thành công.';
GO
