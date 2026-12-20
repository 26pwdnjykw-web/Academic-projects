USE PluggedInDB;
GO

-- =============================================
-- DROP ALL TABLES (in correct order)
-- =============================================
IF OBJECT_ID('SaleItems', 'U') IS NOT NULL DROP TABLE SaleItems;
IF OBJECT_ID('Sales', 'U') IS NOT NULL DROP TABLE Sales;
IF OBJECT_ID('StockReceipts', 'U') IS NOT NULL DROP TABLE StockReceipts;
IF OBJECT_ID('Products', 'U') IS NOT NULL DROP TABLE Products;
IF OBJECT_ID('Categories', 'U') IS NOT NULL DROP TABLE Categories;
IF OBJECT_ID('Users', 'U') IS NOT NULL DROP TABLE Users;
GO

-- =============================================
-- CREATE TABLES
-- =============================================

CREATE TABLE Users (
    UserID          INT IDENTITY(1,1) PRIMARY KEY,
    Username        NVARCHAR(50)  NOT NULL UNIQUE,
    PasswordHash    NVARCHAR(255) NOT NULL,
    FullName        NVARCHAR(100) NOT NULL,
    Role            NVARCHAR(30)  NOT NULL CHECK (Role IN ('Admin', 'Cashier', 'Inventory Manager')),
    IsActive        BIT           NOT NULL DEFAULT 1,
    CreatedDate     DATETIME      NOT NULL DEFAULT GETDATE()
);

CREATE TABLE Categories (
    CategoryID      INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName    NVARCHAR(50)  NOT NULL UNIQUE,
    Description     NVARCHAR(200) NULL
);

CREATE TABLE Products (
    ProductID           INT IDENTITY(1,1) PRIMARY KEY,
    ProductName         NVARCHAR(100) NOT NULL,
    Brand               NVARCHAR(50)  NOT NULL,
    Model               NVARCHAR(50)  NOT NULL,
    CategoryID          INT           NOT NULL,
    UnitPrice           DECIMAL(10,2) NOT NULL CHECK (UnitPrice > 0),
    StockQuantity       INT           NOT NULL DEFAULT 0 CHECK (StockQuantity >= 0),
    LowStockThreshold   INT           NOT NULL DEFAULT 5,
    IsActive            BIT           NOT NULL DEFAULT 1,
    DateAdded           DATETIME      NOT NULL DEFAULT GETDATE(),
    LastUpdated         DATETIME      NULL,

    CONSTRAINT FK_Products_Categories FOREIGN KEY (CategoryID) REFERENCES Categories(CategoryID)
);

CREATE TABLE StockReceipts (
    ReceiptID           INT IDENTITY(1,1) PRIMARY KEY,
    ProductID           INT           NOT NULL,
    QuantityReceived    INT           NOT NULL CHECK (QuantityReceived > 0),
    ReceivedDate        DATETIME      NOT NULL DEFAULT GETDATE(),
    ReceivedByUserID    INT           NOT NULL,
    Notes               NVARCHAR(255) NULL,
    UnitCost            DECIMAL(10,2) NULL,

    CONSTRAINT FK_StockReceipts_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID),
    CONSTRAINT FK_StockReceipts_Users FOREIGN KEY (ReceivedByUserID) REFERENCES Users(UserID)
);

CREATE TABLE Sales (
    SaleID              INT IDENTITY(1,1) PRIMARY KEY,
    SaleDate            DATETIME      NOT NULL DEFAULT GETDATE(),
    CashierUserID       INT           NOT NULL,
    SubTotal            DECIMAL(10,2) NOT NULL,
    TaxAmount           DECIMAL(10,2) NOT NULL,
    DiscountAmount      DECIMAL(10,2) NOT NULL DEFAULT 0,
    TotalAmount         DECIMAL(10,2) NOT NULL,
    PaymentMethod       NVARCHAR(20)  NOT NULL DEFAULT 'Cash',
    Status              NVARCHAR(20)  NOT NULL DEFAULT 'Completed',

    CONSTRAINT FK_Sales_Users FOREIGN KEY (CashierUserID) REFERENCES Users(UserID)
);

CREATE TABLE SaleItems (
    SaleItemID          INT IDENTITY(1,1) PRIMARY KEY,
    SaleID              INT           NOT NULL,
    ProductID           INT           NOT NULL,
    Quantity            INT           NOT NULL CHECK (Quantity > 0),
    UnitPrice           DECIMAL(10,2) NOT NULL,
    LineTotal           DECIMAL(10,2) NOT NULL,

    CONSTRAINT FK_SaleItems_Sales FOREIGN KEY (SaleID) REFERENCES Sales(SaleID),
    CONSTRAINT FK_SaleItems_Products FOREIGN KEY (ProductID) REFERENCES Products(ProductID)
);
GO

-- =============================================
-- SAMPLE DATA
-- =============================================

INSERT INTO Users (Username, PasswordHash, FullName, Role) VALUES
('admin', 'admin123', 'Admin User', 'Admin'),
('cashier', 'cash123', 'Cashier User', 'Cashier'),
('inventory', 'stock123', 'Inventory Manager', 'Inventory Manager');

INSERT INTO Categories (CategoryName, Description) VALUES
('Smartphones', 'Mobile phones'),
('Audio', 'Speakers and Headphones');

INSERT INTO Products (ProductName, Brand, Model, CategoryID, UnitPrice, StockQuantity, LowStockThreshold, IsActive) VALUES
('Samsung Galaxy S26', 'Samsung', 'Galaxy S26', 1, 19999.99, 10, 5, 1),
('Apple iPhone 17', 'Apple', 'iPhone 17', 1, 24999.99, 8, 5, 1),
('JBL Flip 7', 'JBL', 'Flip 7', 2, 2499.99, 15, 5, 1),
('Sony WH-1000XM6', 'Sony', 'WH-1000XM6', 2, 8999.99, 6, 5, 1);
GO