-- ============================================================================
-- SCRIPT BỔ SUNG PHIM: Avatar: Fire and Ash & F1 (kèm Suất chiếu)
-- An toàn khi chạy nhiều lần (không xóa dữ liệu hiện có trong CSDL CINEMA)
-- ============================================================================
USE CINEMA;
GO

SET NOCOUNT ON;

-- 1. Thêm phim Avatar: Fire and Ash
DECLARE @avatarId bigint = (SELECT TOP 1 ID_P FROM dbo.PageItems WHERE Title = N'Avatar: Fire and Ash' AND ItemType = 1);
IF @avatarId IS NULL
BEGIN
    INSERT INTO dbo.PageItems (ID_MN, Title, Sumary, Contents, CreaDate, ModiDate, OrderKey, UserAdd, Hide, Image, ItemType)
    VALUES (
        2,
        N'Avatar: Fire and Ash',
        N'Jake Sully và Neytiri đối mặt với bộ tộc Người Tro hung hãn trên hành tinh Pandora trong cuộc chiến sinh tồn mới.',
        N'Đạo diễn James Cameron. Chương tiếp theo đầy choáng ngợp của sử thi khoa học viễn tưởng Avatar.',
        GETDATE(), GETDATE(),
        ISNULL((SELECT MAX(OrderKey) + 1 FROM dbo.PageItems WHERE ItemType = 1), 11),
        'admin', 0, '~/Content/images/Avatar-Fire-and-Ash-(2025).png', 1
    );
    SET @avatarId = SCOPE_IDENTITY();

    INSERT INTO dbo.MovieProfiles (ID_P, ThuongHieu, NhanPhim, NamPhatHanh, LopPoster, ThoiLuong, DaoDien, DoTuoi, DuongDanTrailer, DangChieu)
    VALUES (@avatarId, N'20th Century Studios', '3D', 2025, 'poster-2', 195, N'James Cameron', 'T13', NULL, 1);
END
ELSE
BEGIN
    UPDATE dbo.PageItems
    SET Sumary = N'Jake Sully và Neytiri đối mặt với bộ tộc Người Tro hung hãn trên hành tinh Pandora trong cuộc chiến sinh tồn mới.',
        Contents = N'Đạo diễn James Cameron. Chương tiếp theo đầy choáng ngợp của sử thi khoa học viễn tưởng Avatar.',
        Image = '~/Content/images/Avatar-Fire-and-Ash-(2025).png',
        ModiDate = GETDATE()
    WHERE ID_P = @avatarId;
END

-- 2. Thêm phim F1
DECLARE @f1Id bigint = (SELECT TOP 1 ID_P FROM dbo.PageItems WHERE Title = N'F1' AND ItemType = 1);
IF @f1Id IS NULL
BEGIN
    INSERT INTO dbo.PageItems (ID_MN, Title, Sumary, Contents, CreaDate, ModiDate, OrderKey, UserAdd, Hide, Image, ItemType)
    VALUES (
        2,
        N'F1',
        N'Tay đua kỳ cựu Sonny Hayes trở lại đường đua Công thức 1 để dẫn dắt một tài năng trẻ chinh phục đỉnh cao tốc độ.',
        N'Đạo diễn Joseph Kosinski. Trải nghiệm tốc độ nghẹt thở với sự góp mặt của Brad Pitt trên đường đua F1 thực thụ.',
        GETDATE(), GETDATE(),
        ISNULL((SELECT MAX(OrderKey) + 1 FROM dbo.PageItems WHERE ItemType = 1), 12),
        'admin', 0, '~/Content/images/F1-(2025).png', 1
    );
    SET @f1Id = SCOPE_IDENTITY();

    INSERT INTO dbo.MovieProfiles (ID_P, ThuongHieu, NhanPhim, NamPhatHanh, LopPoster, ThoiLuong, DaoDien, DoTuoi, DuongDanTrailer, DangChieu)
    VALUES (@f1Id, N'Apple Original Films', 'HOT', 2025, 'poster-4', 155, N'Joseph Kosinski', 'T13', NULL, 1);
END
ELSE
BEGIN
    UPDATE dbo.PageItems
    SET Sumary = N'Tay đua kỳ cựu Sonny Hayes trở lại đường đua Công thức 1 để dẫn dắt một tài năng trẻ chinh phục đỉnh cao tốc độ.',
        Contents = N'Đạo diễn Joseph Kosinski. Trải nghiệm tốc độ nghẹt thở với sự góp mặt của Brad Pitt trên đường đua F1 thực thụ.',
        Image = '~/Content/images/F1-(2025).png',
        ModiDate = GETDATE()
    WHERE ID_P = @f1Id;
END

-- 3. Thêm suất chiếu cho Avatar: Fire and Ash (nếu chưa có)
DECLARE @nextSuat int = ISNULL((SELECT MAX(MaSuat) FROM dbo.SuatChieu), 0);

IF NOT EXISTS (SELECT 1 FROM dbo.SuatChieu WHERE ID_P = @avatarId)
BEGIN
    INSERT INTO dbo.SuatChieu (MaSuat, ID_P, MaPhong, GioBatDau, GiaVe, DinhDang) VALUES
        (@nextSuat + 1, @avatarId, 4, '20261226 18:30', 130000, 'IMAX'),
        (@nextSuat + 2, @avatarId, 3, '20261227 15:00', 110000, '3D'),
        (@nextSuat + 3, @avatarId, 4, '20261228 16:15', 130000, 'IMAX');
    SET @nextSuat = @nextSuat + 3;
END

-- 4. Thêm suất chiếu cho F1 (nếu chưa có)
IF NOT EXISTS (SELECT 1 FROM dbo.SuatChieu WHERE ID_P = @f1Id)
BEGIN
    INSERT INTO dbo.SuatChieu (MaSuat, ID_P, MaPhong, GioBatDau, GiaVe, DinhDang) VALUES
        (@nextSuat + 1, @f1Id, 4, '20261226 14:00', 130000, 'IMAX'),
        (@nextSuat + 2, @f1Id, 3, '20261227 19:30', 110000, '3D'),
        (@nextSuat + 3, @f1Id, 4, '20261228 13:00', 130000, 'IMAX');
END

SELECT MaPhim, TenPhim, ThuongHieu, NamPhatHanh, NhanPhim, ThoiLuong, DuongDanPoster
FROM dbo.Phim
WHERE MaPhim IN (@avatarId, @f1Id);
GO
