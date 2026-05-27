IF DB_ID(N'ZavaStorefrontLegacy') IS NULL
BEGIN
    CREATE DATABASE [ZavaStorefrontLegacy];
END
GO

USE [ZavaStorefrontLegacy];
GO

IF OBJECT_ID(N'[dbo].[Products]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Products]
    (
        [ProductId] int NOT NULL CONSTRAINT [PK_Products] PRIMARY KEY,
        [Name] nvarchar(200) NOT NULL,
        [Description] nvarchar(1000) NOT NULL,
        [Price] decimal(18,2) NOT NULL,
        [ImageUrl] nvarchar(500) NOT NULL
    );
END
GO

IF OBJECT_ID(N'[dbo].[Orders]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Orders]
    (
        [OrderId] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_Orders] PRIMARY KEY,
        [OrderedAtUtc] datetime NOT NULL,
        [ItemCount] int NOT NULL,
        [Total] decimal(18,2) NOT NULL
    );
END
GO

IF OBJECT_ID(N'[dbo].[OrderItems]', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[OrderItems]
    (
        [OrderItemId] int IDENTITY(1,1) NOT NULL CONSTRAINT [PK_OrderItems] PRIMARY KEY,
        [OrderId] int NOT NULL,
        [ProductId] int NOT NULL,
        [ProductName] nvarchar(200) NOT NULL,
        [UnitPrice] decimal(18,2) NOT NULL,
        [Quantity] int NOT NULL,
        [Subtotal] decimal(18,2) NOT NULL,
        CONSTRAINT [FK_OrderItems_Orders] FOREIGN KEY ([OrderId]) REFERENCES [dbo].[Orders]([OrderId])
    );
END
GO

MERGE [dbo].[Products] AS target
USING (VALUES
    (1, N'Wireless Noise-Canceling Headphones', N'Over-ear Bluetooth headphones with active noise cancellation and 30-hour battery life.', CAST(199.99 AS decimal(18,2)), N'https://picsum.photos/id/1010/200/200'),
    (2, N'Smart Fitness Watch', N'Tracks steps, heart rate, and sleep with a high-resolution AMOLED display.', CAST(149.95 AS decimal(18,2)), N'https://picsum.photos/id/1025/200/200'),
    (3, N'4K Action Camera', N'Waterproof sports camera with 4K video recording and wide-angle lens.', CAST(129.50 AS decimal(18,2)), N'https://picsum.photos/id/1003/200/200'),
    (4, N'Bluetooth Speaker', N'Portable waterproof Bluetooth speaker with deep bass and 12-hour playtime.', CAST(89.99 AS decimal(18,2)), N'https://picsum.photos/id/103/200/200'),
    (5, N'Laptop Stand', N'Adjustable aluminum stand compatible with all MacBook and Windows laptops.', CAST(39.95 AS decimal(18,2)), N'https://picsum.photos/id/1050/200/200'),
    (6, N'Mechanical Keyboard', N'RGB backlit mechanical keyboard with blue switches and detachable wrist rest.', CAST(99.00 AS decimal(18,2)), N'https://picsum.photos/id/1070/200/200'),
    (7, N'Ergonomic Office Chair', N'High-back mesh chair with adjustable lumbar support and headrest.', CAST(249.00 AS decimal(18,2)), N'https://picsum.photos/id/1080/200/200'),
    (8, N'USB-C Hub Docking Station', N'8-in-1 hub with HDMI, USB 3.0, SD card reader, and 100W PD charging.', CAST(59.99 AS decimal(18,2)), N'https://picsum.photos/id/109/200/200'),
    (9, N'Smart LED Light Bulb', N'Wi-Fi enabled color-changing LED bulb compatible with Alexa and Google Home.', CAST(24.99 AS decimal(18,2)), N'https://picsum.photos/id/110/200/200'),
    (10, N'Electric Standing Desk', N'Adjustable height desk with dual motors and memory presets.', CAST(499.00 AS decimal(18,2)), N'https://picsum.photos/id/111/200/200')
) AS source ([ProductId], [Name], [Description], [Price], [ImageUrl])
ON target.[ProductId] = source.[ProductId]
WHEN MATCHED THEN
    UPDATE SET
        [Name] = source.[Name],
        [Description] = source.[Description],
        [Price] = source.[Price],
        [ImageUrl] = source.[ImageUrl]
WHEN NOT MATCHED THEN
    INSERT ([ProductId], [Name], [Description], [Price], [ImageUrl])
    VALUES (source.[ProductId], source.[Name], source.[Description], source.[Price], source.[ImageUrl]);
GO
