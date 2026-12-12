-- IbnSina Pharma, backend batch 1, step B1.1 (database only).
-- SAFE TO RUN MORE THAN ONCE: every change is skipped if it already exists. No data is deleted.
-- Run this BEFORE starting the updated API.

USE IbnSinaPharma;
GO

-- 1) Product image: a relative path such as /images/products/panadol-500.jpg, or a full http(s) address
IF COL_LENGTH(N'dbo.Products', N'ImageUrl') IS NULL
    ALTER TABLE dbo.Products ADD ImageUrl NVARCHAR(500) NULL;
GO

-- 2) Customer contact details (both optional)
IF COL_LENGTH(N'dbo.Users', N'Phone') IS NULL
    ALTER TABLE dbo.Users ADD Phone NVARCHAR(30) NULL;
GO
IF COL_LENGTH(N'dbo.Users', N'Address') IS NULL
    ALTER TABLE dbo.Users ADD Address NVARCHAR(300) NULL;
GO

-- 3) Safety nets: the database itself refuses impossible numbers
--    (if one of these fails, a row already breaks the rule: fix that row, then run the script again)
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_Products_Stock')
    ALTER TABLE dbo.Products ADD CONSTRAINT CK_Products_Stock CHECK (Stock >= 0);
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_CartItems_Quantity')
    ALTER TABLE dbo.CartItems ADD CONSTRAINT CK_CartItems_Quantity CHECK (Quantity > 0);
GO
IF NOT EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = N'CK_OrderItems_Quantity')
    ALTER TABLE dbo.OrderItems ADD CONSTRAINT CK_OrderItems_Quantity CHECK (Quantity > 0);
GO

-- Check: you should see ImageUrl, Phone, Address and three CK_ constraints
SELECT TABLE_NAME, COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS
WHERE (TABLE_NAME = N'Products' AND COLUMN_NAME = N'ImageUrl')
   OR (TABLE_NAME = N'Users' AND COLUMN_NAME IN (N'Phone', N'Address'));
SELECT name FROM sys.check_constraints WHERE name LIKE N'CK[_]%';
GO