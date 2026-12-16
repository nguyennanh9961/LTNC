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

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE TABLE [Categories] (
        [CategoryId] int NOT NULL IDENTITY,
        [CategoryName] nvarchar(100) NOT NULL,
        [Description] nvarchar(500) NULL,
        CONSTRAINT [PK_Categories] PRIMARY KEY ([CategoryId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE TABLE [Customers] (
        [CustomerId] int NOT NULL IDENTITY,
        [FullName] nvarchar(120) NOT NULL,
        [Phone] nvarchar(20) NOT NULL,
        [IdentityCard] nvarchar(20) NOT NULL,
        [Address] nvarchar(250) NULL,
        [CreatedAt] datetime2 NOT NULL,
        CONSTRAINT [PK_Customers] PRIMARY KEY ([CustomerId])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE TABLE [Equipments] (
        [EquipmentId] int NOT NULL IDENTITY,
        [CategoryId] int NOT NULL,
        [Code] nvarchar(50) NOT NULL,
        [Name] nvarchar(150) NOT NULL,
        [DailyRate] decimal(18,2) NOT NULL,
        [DepositAmount] decimal(18,2) NOT NULL,
        [TotalQty] int NOT NULL,
        [AvailableQty] int NOT NULL,
        [Status] nvarchar(30) NOT NULL DEFAULT N'Sẵn sàng',
        CONSTRAINT [PK_Equipments] PRIMARY KEY ([EquipmentId]),
        CONSTRAINT [CK_Equipments_AvailableQty] CHECK ([AvailableQty] >= 0 AND [AvailableQty] <= [TotalQty]),
        CONSTRAINT [CK_Equipments_TotalQty] CHECK ([TotalQty] >= 0),
        CONSTRAINT [FK_Equipments_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE TABLE [RentalOrders] (
        [RentalOrderId] int NOT NULL IDENTITY,
        [CustomerId] int NOT NULL,
        [OrderCode] nvarchar(30) NOT NULL,
        [RentDate] datetime2 NOT NULL,
        [ExpectedReturnDate] datetime2 NOT NULL,
        [ActualReturnDate] datetime2 NULL,
        [TotalDeposit] decimal(18,2) NOT NULL,
        [TotalAmount] decimal(18,2) NOT NULL,
        [Status] nvarchar(30) NOT NULL DEFAULT N'Đang thuê',
        CONSTRAINT [PK_RentalOrders] PRIMARY KEY ([RentalOrderId]),
        CONSTRAINT [FK_RentalOrders_Customers_CustomerId] FOREIGN KEY ([CustomerId]) REFERENCES [Customers] ([CustomerId]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE TABLE [Payments] (
        [PaymentId] int NOT NULL IDENTITY,
        [RentalOrderId] int NOT NULL,
        [PaymentDate] datetime2 NOT NULL,
        [Amount] decimal(18,2) NOT NULL,
        [PaymentType] nvarchar(30) NOT NULL,
        [PaymentMethod] nvarchar(30) NOT NULL,
        [Note] nvarchar(300) NULL,
        CONSTRAINT [PK_Payments] PRIMARY KEY ([PaymentId]),
        CONSTRAINT [FK_Payments_RentalOrders_RentalOrderId] FOREIGN KEY ([RentalOrderId]) REFERENCES [RentalOrders] ([RentalOrderId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE TABLE [RentalOrderDetails] (
        [DetailId] int NOT NULL IDENTITY,
        [RentalOrderId] int NOT NULL,
        [EquipmentId] int NOT NULL,
        [Quantity] int NOT NULL,
        [UnitDailyRate] decimal(18,2) NOT NULL,
        [UnitDeposit] decimal(18,2) NOT NULL,
        [DamageFee] decimal(18,2) NOT NULL DEFAULT 0.0,
        [Note] nvarchar(300) NULL,
        CONSTRAINT [PK_RentalOrderDetails] PRIMARY KEY ([DetailId]),
        CONSTRAINT [CK_RentalOrderDetails_Quantity] CHECK ([Quantity] > 0),
        CONSTRAINT [FK_RentalOrderDetails_Equipments_EquipmentId] FOREIGN KEY ([EquipmentId]) REFERENCES [Equipments] ([EquipmentId]) ON DELETE NO ACTION,
        CONSTRAINT [FK_RentalOrderDetails_RentalOrders_RentalOrderId] FOREIGN KEY ([RentalOrderId]) REFERENCES [RentalOrders] ([RentalOrderId]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] ON;
    EXEC(N'INSERT INTO [Categories] ([CategoryId], [CategoryName], [Description])
    VALUES (1, N''Máy ảnh & Quay phim'', N''Máy quay cinema, mirrorless 4K/8K và ống kính chuyên dụng''),
    (2, N''Ánh sáng & Studio'', N''Đèn LED công suất cao, softbox, chân đèn và phụ kiện studio''),
    (3, N''Âm thanh & Micro'', N''Micro không dây, mixer, loa sự kiện và máy ghi âm''),
    (4, N''Trình chiếu & Sự kiện'', N''Máy chiếu độ sáng cao, màn hình LED và gimbal chống rung'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CategoryId', N'CategoryName', N'Description') AND [object_id] = OBJECT_ID(N'[Categories]'))
        SET IDENTITY_INSERT [Categories] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CreatedAt', N'FullName', N'IdentityCard', N'Phone') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] ON;
    EXEC(N'INSERT INTO [Customers] ([CustomerId], [Address], [CreatedAt], [FullName], [IdentityCard], [Phone])
    VALUES (1, N''124 Nguyễn Huệ, Quận 1, TP.HCM'', ''2026-11-10T09:00:00.0000000'', N''Nguyễn Minh Hoàng'', N''079095001234'', N''0901234567''),
    (2, N''45 Võ Văn Tần, Quận 3, TP.HCM'', ''2026-11-15T14:30:00.0000000'', N''Trần Thảo Vy'', N''079198004567'', N''0912345678''),
    (3, N''88 Hoàng Văn Thụ, Phú Nhuận, TP.HCM'', ''2026-11-22T10:15:00.0000000'', N''Lê Quốc Bảo'', N''001092008910'', N''0987654321''),
    (4, N''19 Điện Biên Phủ, Bình Thạnh, TP.HCM'', ''2026-12-01T08:45:00.0000000'', N''Phạm Ngọc Hân'', N''048199003211'', N''0934567890''),
    (5, N''210 Cách Mạng Tháng 8, Quận 10, TP.HCM'', ''2026-12-05T16:00:00.0000000'', N''Đặng Gia Huy'', N''075094007788'', N''0978112233'')');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'CustomerId', N'Address', N'CreatedAt', N'FullName', N'IdentityCard', N'Phone') AND [object_id] = OBJECT_ID(N'[Customers]'))
        SET IDENTITY_INSERT [Customers] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EquipmentId', N'AvailableQty', N'CategoryId', N'Code', N'DailyRate', N'DepositAmount', N'Name', N'Status', N'TotalQty') AND [object_id] = OBJECT_ID(N'[Equipments]'))
        SET IDENTITY_INSERT [Equipments] ON;
    EXEC(N'INSERT INTO [Equipments] ([EquipmentId], [AvailableQty], [CategoryId], [Code], [DailyRate], [DepositAmount], [Name], [Status], [TotalQty])
    VALUES (1, 3, 1, N''CAM-FX3'', 650000.0, 5000000.0, N''Sony FX3 Cinema Line'', N''Sẵn sàng'', 3),
    (2, 3, 1, N''CAM-R5'', 550000.0, 4000000.0, N''Canon EOS R5 Mirrorless'', N''Sẵn sàng'', 4),
    (3, 5, 1, N''LENS-2470GM'', 300000.0, 2500000.0, N''Sony FE 24-70mm f/2.8 GM II'', N''Sẵn sàng'', 5),
    (4, 5, 4, N''GIM-RS4P'', 250000.0, 1500000.0, N''DJI RS 4 Pro Gimbal'', N''Sẵn sàng'', 6),
    (5, 4, 4, N''DRN-MAVIC3'', 750000.0, 6000000.0, N''DJI Mavic 3 Pro Cine'', N''Sẵn sàng'', 4),
    (6, 2, 2, N''LGT-600D'', 400000.0, 2500000.0, N''Aputure LS 600d Pro LED'', N''Sẵn sàng'', 3),
    (7, 5, 2, N''LGT-300X'', 220000.0, 1200000.0, N''Amaran 300c RGBWW'', N''Sẵn sàng'', 5),
    (8, 6, 3, N''MIC-RODEPRO'', 180000.0, 1000000.0, N''Rode Wireless PRO Dual'', N''Sẵn sàng'', 8),
    (9, 3, 4, N''PRJ-FH52'', 450000.0, 3000000.0, N''Epson EB-FH52 FullHD 4000Lm'', N''Sẵn sàng'', 4),
    (10, 2, 3, N''MIX-ZOOML8'', 280000.0, 1800000.0, N''Zoom LiveTrak L-8 Mixer'', N''Bảo trì'', 2)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'EquipmentId', N'AvailableQty', N'CategoryId', N'Code', N'DailyRate', N'DepositAmount', N'Name', N'Status', N'TotalQty') AND [object_id] = OBJECT_ID(N'[Equipments]'))
        SET IDENTITY_INSERT [Equipments] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RentalOrderId', N'ActualReturnDate', N'CustomerId', N'ExpectedReturnDate', N'OrderCode', N'RentDate', N'Status', N'TotalAmount', N'TotalDeposit') AND [object_id] = OBJECT_ID(N'[RentalOrders]'))
        SET IDENTITY_INSERT [RentalOrders] ON;
    EXEC(N'INSERT INTO [RentalOrders] ([RentalOrderId], [ActualReturnDate], [CustomerId], [ExpectedReturnDate], [OrderCode], [RentDate], [Status], [TotalAmount], [TotalDeposit])
    VALUES (1, ''2026-12-04T17:30:00.0000000'', 1, ''2026-12-04T18:00:00.0000000'', N''PT-20261201-001'', ''2026-12-01T09:00:00.0000000'', N''Đã trả'', 1950000.0, 5000000.0),
    (2, NULL, 2, ''2026-12-20T18:00:00.0000000'', N''PT-20261214-001'', ''2026-12-14T08:30:00.0000000'', N''Đang thuê'', 0.0, 5500000.0),
    (3, NULL, 3, ''2026-12-13T18:00:00.0000000'', N''PT-20261210-001'', ''2026-12-10T10:00:00.0000000'', N''Quá hạn'', 0.0, 4500000.0),
    (4, NULL, 4, ''2026-12-18T18:00:00.0000000'', N''PT-20261215-001'', ''2026-12-15T09:15:00.0000000'', N''Đang thuê'', 0.0, 3000000.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'RentalOrderId', N'ActualReturnDate', N'CustomerId', N'ExpectedReturnDate', N'OrderCode', N'RentDate', N'Status', N'TotalAmount', N'TotalDeposit') AND [object_id] = OBJECT_ID(N'[RentalOrders]'))
        SET IDENTITY_INSERT [RentalOrders] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PaymentId', N'Amount', N'Note', N'PaymentDate', N'PaymentMethod', N'PaymentType', N'RentalOrderId') AND [object_id] = OBJECT_ID(N'[Payments]'))
        SET IDENTITY_INSERT [Payments] ON;
    EXEC(N'INSERT INTO [Payments] ([PaymentId], [Amount], [Note], [PaymentDate], [PaymentMethod], [PaymentType], [RentalOrderId])
    VALUES (1, 5000000.0, N''Thu cọc đơn PT-20261201-001'', ''2026-12-01T09:00:00.0000000'', N''Chuyển khoản'', N''Đặt cọc'', 1),
    (2, 3050000.0, N''Hoàn cọc sau khi trừ 3 ngày thuê'', ''2026-12-04T17:30:00.0000000'', N''Chuyển khoản'', N''Hoàn cọc'', 1),
    (3, 5500000.0, N''Thu cọc đơn PT-20261214-001'', ''2026-12-14T08:30:00.0000000'', N''Tiền mặt'', N''Đặt cọc'', 2),
    (4, 4500000.0, N''Thu cọc đơn PT-20261210-001'', ''2026-12-10T10:00:00.0000000'', N''Chuyển khoản'', N''Đặt cọc'', 3),
    (5, 3000000.0, N''Thu cọc đơn PT-20261215-001'', ''2026-12-15T09:15:00.0000000'', N''Tiền mặt'', N''Đặt cọc'', 4)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'PaymentId', N'Amount', N'Note', N'PaymentDate', N'PaymentMethod', N'PaymentType', N'RentalOrderId') AND [object_id] = OBJECT_ID(N'[Payments]'))
        SET IDENTITY_INSERT [Payments] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DetailId', N'EquipmentId', N'Note', N'Quantity', N'RentalOrderId', N'UnitDailyRate', N'UnitDeposit') AND [object_id] = OBJECT_ID(N'[RentalOrderDetails]'))
        SET IDENTITY_INSERT [RentalOrderDetails] ON;
    EXEC(N'INSERT INTO [RentalOrderDetails] ([DetailId], [EquipmentId], [Note], [Quantity], [RentalOrderId], [UnitDailyRate], [UnitDeposit])
    VALUES (1, 1, N''Thuê quay TVC'', 1, 1, 650000.0, 5000000.0),
    (2, 2, N''Chụp lookbook'', 1, 2, 550000.0, 4000000.0),
    (3, 4, N''Kèm pin mở rộng'', 1, 2, 250000.0, 1500000.0),
    (4, 6, N''Đèn key studio'', 1, 3, 400000.0, 2500000.0),
    (5, 8, N''2 bộ micro phỏng vấn'', 2, 3, 180000.0, 1000000.0),
    (6, 9, N''Hội thảo cuối năm'', 1, 4, 450000.0, 3000000.0)');
    IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'DetailId', N'EquipmentId', N'Note', N'Quantity', N'RentalOrderId', N'UnitDailyRate', N'UnitDeposit') AND [object_id] = OBJECT_ID(N'[RentalOrderDetails]'))
        SET IDENTITY_INSERT [RentalOrderDetails] OFF;
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Categories_CategoryName] ON [Categories] ([CategoryName]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customers_IdentityCard] ON [Customers] ([IdentityCard]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Customers_Phone] ON [Customers] ([Phone]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Equipments_CategoryId] ON [Equipments] ([CategoryId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_Equipments_Code] ON [Equipments] ([Code]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_Payments_RentalOrderId] ON [Payments] ([RentalOrderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RentalOrderDetails_EquipmentId] ON [RentalOrderDetails] ([EquipmentId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RentalOrderDetails_RentalOrderId] ON [RentalOrderDetails] ([RentalOrderId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE INDEX [IX_RentalOrders_CustomerId] ON [RentalOrders] ([CustomerId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    CREATE UNIQUE INDEX [IX_RentalOrders_OrderCode] ON [RentalOrders] ([OrderCode]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20261216140231_InitialCreate'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261216140231_InitialCreate', N'8.0.11');
END;
GO

COMMIT;
GO

