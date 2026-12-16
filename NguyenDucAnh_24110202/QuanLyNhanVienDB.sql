IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

CREATE TABLE [PhongBans] (
    [MaPB] nvarchar(10) NOT NULL,
    [TenPB] nvarchar(100) NOT NULL,
    CONSTRAINT [PK_PhongBans] PRIMARY KEY ([MaPB])
);
GO

CREATE TABLE [NhanViens] (
    [MaNV] nvarchar(20) NOT NULL,
    [HoTen] nvarchar(100) NOT NULL,
    [GioiTinh] bit NOT NULL,
    [NgaySinh] datetime2 NOT NULL,
    [DiaChi] nvarchar(200) NULL,
    [Luong] decimal(18,2) NOT NULL,
    [MaPB] nvarchar(10) NOT NULL,
    CONSTRAINT [PK_NhanViens] PRIMARY KEY ([MaNV]),
    CONSTRAINT [FK_NhanViens_PhongBans_MaPB] FOREIGN KEY ([MaPB]) REFERENCES [PhongBans] ([MaPB]) ON DELETE NO ACTION
);
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MaPB', N'TenPB') AND [object_id] = OBJECT_ID(N'[PhongBans]'))
    SET IDENTITY_INSERT [PhongBans] ON;
INSERT INTO [PhongBans] ([MaPB], [TenPB])
VALUES (N'PB01', N'Phòng Kế Toán'),
(N'PB02', N'Phòng Hành Chính'),
(N'PB03', N'Phòng Kỹ Thuật'),
(N'PB04', N'Phòng Kinh Doanh');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MaPB', N'TenPB') AND [object_id] = OBJECT_ID(N'[PhongBans]'))
    SET IDENTITY_INSERT [PhongBans] OFF;
GO

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MaNV', N'DiaChi', N'GioiTinh', N'HoTen', N'Luong', N'MaPB', N'NgaySinh') AND [object_id] = OBJECT_ID(N'[NhanViens]'))
    SET IDENTITY_INSERT [NhanViens] ON;
INSERT INTO [NhanViens] ([MaNV], [DiaChi], [GioiTinh], [HoTen], [Luong], [MaPB], [NgaySinh])
VALUES (N'NV001', N'123 Lý Thường Kiệt, Hà Nội', CAST(1 AS bit), N'Nguyễn Văn An', 8500000.0, N'PB01', '1990-05-15T00:00:00.0000000'),
(N'NV002', N'45 Nguyễn Trãi, Hà Nội', CAST(0 AS bit), N'Trần Thị Bình', 7200000.0, N'PB02', '1992-08-22T00:00:00.0000000'),
(N'NV003', N'75 Trần Phú, Hà Nội', CAST(1 AS bit), N'Lê Văn Cường', 9000000.0, N'PB03', '1988-03-03T00:00:00.0000000'),
(N'NV004', N'56 Cầu Giấy, Hà Nội', CAST(0 AS bit), N'Phạm Thị Dung', 7800000.0, N'PB04', '1995-11-10T00:00:00.0000000'),
(N'NV005', N'90 Bạch Mai, Hà Nội', CAST(1 AS bit), N'Hoàng Văn Em', 8200000.0, N'PB03', '1991-12-26T00:00:00.0000000');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'MaNV', N'DiaChi', N'GioiTinh', N'HoTen', N'Luong', N'MaPB', N'NgaySinh') AND [object_id] = OBJECT_ID(N'[NhanViens]'))
    SET IDENTITY_INSERT [NhanViens] OFF;
GO

CREATE INDEX [IX_NhanViens_MaPB] ON [NhanViens] ([MaPB]);
GO

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261107033503_InitialCreate', N'8.0.11');
GO

COMMIT;
GO

