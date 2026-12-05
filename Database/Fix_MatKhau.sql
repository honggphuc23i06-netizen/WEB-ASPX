-- Khắc phục lỗi chuỗi SHA-256 (64 ký tự) dài hơn cột MatKhau hiện tại.
-- Script chỉ nới rộng cột, không xóa hoặc thay đổi dữ liệu tài khoản hiện có.
USE CINEMA;
GO

IF OBJECT_ID(N'dbo.TaiKhoan', N'U') IS NULL
    THROW 50001, N'Không tìm thấy bảng dbo.TaiKhoan trong cơ sở dữ liệu CINEMA.', 1;
GO

DECLARE @typeName sysname;
DECLARE @maxLength smallint;

SELECT @typeName = t.name, @maxLength = c.max_length
FROM sys.columns AS c
JOIN sys.types AS t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID(N'dbo.TaiKhoan')
  AND c.name = N'MatKhau';

IF @typeName IS NULL
    THROW 50002, N'Không tìm thấy cột dbo.TaiKhoan.MatKhau.', 1;

-- nvarchar(64) cần max_length = 128 byte; VARCHAR cũ cũng được đổi sang NVARCHAR.
IF @typeName <> N'nvarchar' OR @maxLength < 128
BEGIN
    ALTER TABLE dbo.TaiKhoan ALTER COLUMN MatKhau nvarchar(64) NOT NULL;
    PRINT N'Đã cập nhật dbo.TaiKhoan.MatKhau thành nvarchar(64).';
END
ELSE
    PRINT N'Cột MatKhau đã đủ độ dài; không cần thay đổi.';
GO
