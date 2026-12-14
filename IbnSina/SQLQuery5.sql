-- Ibn Sina pharma app: Orders, OrderItems, and a RowVersion column on Products.
-- RUN THIS BEFORE you run the updated API (the API now expects the RowVersion column).
-- SAFE TO RUN MORE THAN ONCE: it only adds what is missing and never deletes data.
--
-- To RESET everything later (this erases data), drop in this order, then re-run the scripts:
--     DROP TABLE IF EXISTS dbo.OrderItems;
--     DROP TABLE IF EXISTS dbo.Orders;
--     DROP TABLE IF EXISTS dbo.CartItems;
--   then run IbnSinaDatabase.sql, IbnSinaUsersAndCart.sql (if Users was dropped) and this script.

USE IbnSinaPharma;
GO

-- 1) Stock safety: SQL Server fills this column automatically and changes it on every update.
--    EF Core uses it to detect "somebody else changed this product while I was checking out".
IF COL_LENGTH(N'dbo.Products', N'RowVersion') IS NULL
    ALTER TABLE dbo.Products ADD RowVersion ROWVERSION;
GO

-- 2) Orders
IF OBJECT_ID(N'dbo.Orders', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Orders
    (
        Id              INT IDENTITY(1,1) PRIMARY KEY,
        OrderNumber     NVARCHAR(30)  NOT NULL UNIQUE,            -- e.g. ORD-20261130-A1B2C3
        UserId          INT           NOT NULL REFERENCES dbo.Users(Id),
        OrderDate       DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME(),
        Status          NVARCHAR(30)  NOT NULL DEFAULT N'Pending',
        TotalAmount     DECIMAL(10,2) NOT NULL,
        ShippingAddress NVARCHAR(300) NOT NULL
    );
END
GO

-- 3) OrderItems: a SNAPSHOT of the product name and price at the moment of purchase
IF OBJECT_ID(N'dbo.OrderItems', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.OrderItems
    (
        Id          INT IDENTITY(1,1) PRIMARY KEY,
        OrderId     INT           NOT NULL REFERENCES dbo.Orders(Id),
        ProductId   INT           NOT NULL REFERENCES dbo.Products(Id),
        ProductName NVARCHAR(150) NOT NULL,                       -- copied from the product
        UnitPrice   DECIMAL(10,2) NOT NULL,                       -- copied from the product
        Quantity    INT           NOT NULL,
        Subtotal    DECIMAL(10,2) NOT NULL
    );
END
GO

-- Check: RowVersion should be listed, and both new tables should exist
SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = N'Products' AND COLUMN_NAME = N'RowVersion';
SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME IN (N'Orders', N'OrderItems');
GO

-- Handy checks after you place orders:
-- SELECT * FROM dbo.Orders;
-- SELECT * FROM dbo.OrderItems;
-- SELECT Id, Name, Stock FROM dbo.Products;
