-- ============================================================================
-- SCRIPT NÂNG CẤP CSDL CHO BÁO CÁO LỚN - ZANEPN CINEMA
-- Bổ sung: Mã giảm giá (Voucher), Đánh giá phim (1-5 sao), Nhật ký Admin (Audit Log)
-- An toàn khi chạy nhiều lần (idempotent)
-- ============================================================================
USE CINEMA;
GO

SET NOCOUNT ON;

-- 1. Bảng MaGiamGia (Voucher khuyến mãi áp dụng khi thanh toán)
IF OBJECT_ID(N'dbo.MaGiamGia', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.MaGiamGia (
        MaCode      varchar(30)   NOT NULL PRIMARY KEY,
        MoTa        nvarchar(200) NOT NULL,
        LoaiGiam    varchar(15)   NOT NULL DEFAULT 'PhanTram', -- PhanTram | TienMat
        GiaTri      int           NOT NULL,                    -- % (1-50) hoặc số tiền (đ)
        DonToiThieu int           NOT NULL DEFAULT 0,
        SoLuotToiDa int           NOT NULL DEFAULT 100,
        DaDung      int           NOT NULL DEFAULT 0,
        HanSuDung   datetime      NOT NULL,
        HoatDong    bit           NOT NULL DEFAULT 1
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.MaGiamGia WHERE MaCode = 'ZANEPN10')
    INSERT INTO dbo.MaGiamGia (MaCode, MoTa, LoaiGiam, GiaTri, DonToiThieu, SoLuotToiDa, DaDung, HanSuDung, HoatDong)
    VALUES ('ZANEPN10', N'Giảm 10% tổng đơn vé cho thành viên Zanepn Cinema', 'PhanTram', 10, 80000, 500, 0, '2027-12-31 23:59:59', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.MaGiamGia WHERE MaCode = 'SINHVIEN20')
    INSERT INTO dbo.MaGiamGia (MaCode, MoTa, LoaiGiam, GiaTri, DonToiThieu, SoLuotToiDa, DaDung, HanSuDung, HoatDong)
    VALUES ('SINHVIEN20', N'Ưu đãi Học sinh - Sinh viên giảm 20% đơn vé', 'PhanTram', 20, 90000, 300, 0, '2027-12-31 23:59:59', 1);

IF NOT EXISTS (SELECT 1 FROM dbo.MaGiamGia WHERE MaCode = 'GIAM30K')
    INSERT INTO dbo.MaGiamGia (MaCode, MoTa, LoaiGiam, GiaTri, DonToiThieu, SoLuotToiDa, DaDung, HanSuDung, HoatDong)
    VALUES ('GIAM30K', N'Giảm trực tiếp 30.000đ cho đơn từ 150.000đ', 'TienMat', 30000, 150000, 200, 0, '2027-12-31 23:59:59', 1);
GO

-- Bổ sung cột MaCode, TienGiam, DaCheckIn và ThoiGianCheckIn vào DonDatVe
IF COL_LENGTH('dbo.DonDatVe', 'MaCode') IS NULL
    ALTER TABLE dbo.DonDatVe ADD MaCode varchar(30) NULL;
IF COL_LENGTH('dbo.DonDatVe', 'TienGiam') IS NULL
    ALTER TABLE dbo.DonDatVe ADD TienGiam int NOT NULL CONSTRAINT DF_DonDatVe_TienGiam DEFAULT 0;
IF COL_LENGTH('dbo.DonDatVe', 'DaCheckIn') IS NULL
    ALTER TABLE dbo.DonDatVe ADD DaCheckIn bit NOT NULL CONSTRAINT DF_DonDatVe_DaCheckIn DEFAULT 0;
IF COL_LENGTH('dbo.DonDatVe', 'ThoiGianCheckIn') IS NULL
    ALTER TABLE dbo.DonDatVe ADD ThoiGianCheckIn datetime NULL;
GO

-- 2. Bảng DanhGiaPhim (Đánh giá 1-5 sao & bình luận của khách hàng)
IF OBJECT_ID(N'dbo.DanhGiaPhim', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.DanhGiaPhim (
        MaDG      int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        ID_P      bigint            NOT NULL FOREIGN KEY REFERENCES dbo.PageItems(ID_P) ON DELETE CASCADE,
        Username  varchar(50)       NOT NULL FOREIGN KEY REFERENCES dbo.Acounts(Username),
        SoSao     tinyint           NOT NULL CHECK (SoSao BETWEEN 1 AND 5),
        NoiDung   nvarchar(500)     NULL,
        NgayTao   datetime          NOT NULL DEFAULT (GETDATE()),
        CONSTRAINT UQ_DanhGiaPhim_User UNIQUE (ID_P, Username)
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM dbo.DanhGiaPhim WHERE ID_P = 19 AND Username = 'khach01')
    INSERT INTO dbo.DanhGiaPhim (ID_P, Username, SoSao, NoiDung)
    VALUES (19, 'khach01', 5, N'Kỹ xảo IMAX 3D cực kỳ choáng ngợp, âm thanh sống động rất đáng xem tại rạp!');

IF NOT EXISTS (SELECT 1 FROM dbo.DanhGiaPhim WHERE ID_P = 20 AND Username = 'khach01')
    INSERT INTO dbo.DanhGiaPhim (ID_P, Username, SoSao, NoiDung)
    VALUES (20, 'khach01', 5, N'Cảnh đua xe chân thực và kịch tính từ đầu đến cuối, góc quay quá đỉnh!');
GO

-- 3. Bảng NhatKyAdmin (Audit Log theo dõi thao tác quản trị)
IF OBJECT_ID(N'dbo.NhatKyAdmin', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.NhatKyAdmin (
        MaLog     int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        Username  varchar(50)       NOT NULL,
        HanhDong  nvarchar(100)     NOT NULL,
        ChiTiet   nvarchar(500)     NULL,
        ThoiGian  datetime          NOT NULL DEFAULT (GETDATE())
    );
END
GO

SELECT MaCode, MoTa, LoaiGiam, GiaTri, DonToiThieu FROM dbo.MaGiamGia;
GO
