-- ============================================================
-- Super Store POS - Reference Database Schema
-- Ye ek starting point hai. Aap apni marzi se columns/queries
-- customize kar sakte hain, bas column names C# DAL classes se
-- match hone chahiye (ya phir DAL classes update kar lein).
-- ============================================================

CREATE DATABASE SuperStorePOS;
GO
USE SuperStorePOS;
GO

-- Users (Admin / Cashier accounts)
CREATE TABLE Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Username     NVARCHAR(50)  NOT NULL UNIQUE,
    Password     NVARCHAR(100) NOT NULL,   -- plain text for simplicity; hash it in production
    Role         NVARCHAR(20)  NOT NULL DEFAULT 'Cashier', -- 'Admin' or 'Cashier'
    IsActive     BIT NOT NULL DEFAULT 1
);
GO

-- Product Categories
CREATE TABLE Categories (
    CategoryId    INT IDENTITY(1,1) PRIMARY KEY,
    CategoryName  NVARCHAR(100) NOT NULL UNIQUE
);
GO

-- Products
CREATE TABLE Products (
    ProductId       INT IDENTITY(1,1) PRIMARY KEY,
    Barcode         NVARCHAR(50) NULL,
    ProductName     NVARCHAR(150) NOT NULL,
    ProductNameUrdu NVARCHAR(150) NULL,
    PackSize        NVARCHAR(50) NULL,
    CategoryId      INT NULL FOREIGN KEY REFERENCES Categories(CategoryId),
    PurchasePrice   DECIMAL(12,2) NOT NULL DEFAULT 0,
    SalePrice       DECIMAL(12,2) NOT NULL DEFAULT 0,
    QuantityInStock INT NOT NULL DEFAULT 0,
    ReorderLevel    INT NOT NULL DEFAULT 10,
    IsActive        BIT NOT NULL DEFAULT 1
);
GO
CREATE INDEX IX_Products_Barcode ON Products(Barcode);
GO

-- Customers
CREATE TABLE Customers (
    CustomerId   INT IDENTITY(1,1) PRIMARY KEY,
    CustomerName NVARCHAR(150) NOT NULL,
    ShopName     NVARCHAR(150) NULL,
    Address      NVARCHAR(250) NULL,
    Contact      NVARCHAR(50) NULL,
    Balance      DECIMAL(12,2) NOT NULL DEFAULT 0   -- positive = customer owes us
);
GO

-- Dealers / Suppliers
CREATE TABLE Dealers (
    DealerId   INT IDENTITY(1,1) PRIMARY KEY,
    DealerName NVARCHAR(150) NOT NULL,
    Address    NVARCHAR(250) NULL,
    Contact    NVARCHAR(50) NULL,
    Balance    DECIMAL(12,2) NOT NULL DEFAULT 0   -- positive = we owe the dealer
);
GO

-- Dealer running ledger (purchases = Debit, payments to dealer = Credit)
CREATE TABLE DealerLedger (
    LedgerId    INT IDENTITY(1,1) PRIMARY KEY,
    DealerId    INT NOT NULL FOREIGN KEY REFERENCES Dealers(DealerId),
    EntryDate   DATETIME NOT NULL DEFAULT GETDATE(),
    Description NVARCHAR(250) NULL,
    Debit       DECIMAL(12,2) NOT NULL DEFAULT 0,
    Credit      DECIMAL(12,2) NOT NULL DEFAULT 0
);
GO

-- Bank Accounts
CREATE TABLE BankAccounts (
    AccountId   INT IDENTITY(1,1) PRIMARY KEY,
    BankName    NVARCHAR(150) NOT NULL,
    AccountNo   NVARCHAR(50) NULL,
    AccountType NVARCHAR(30) NOT NULL DEFAULT 'Current',
    Balance     DECIMAL(14,2) NOT NULL DEFAULT 0
);
GO

CREATE TABLE BankTransactions (
    TransactionId   INT IDENTITY(1,1) PRIMARY KEY,
    AccountId       INT NOT NULL FOREIGN KEY REFERENCES BankAccounts(AccountId),
    TransactionDate DATETIME NOT NULL DEFAULT GETDATE(),
    TransactionType NVARCHAR(20) NOT NULL,  -- 'Deposit' or 'Withdraw'
    Amount          DECIMAL(14,2) NOT NULL,
    Description     NVARCHAR(250) NULL
);
GO

-- Expenses
CREATE TABLE Expenses (
    ExpenseId   INT IDENTITY(1,1) PRIMARY KEY,
    ExpenseDate DATETIME NOT NULL DEFAULT GETDATE(),
    Category    NVARCHAR(100) NOT NULL,
    Description NVARCHAR(250) NULL,
    Amount      DECIMAL(12,2) NOT NULL
);
GO

-- Sales (one row per completed transaction)
CREATE TABLE Sales (
    SaleId          INT IDENTITY(1,1) PRIMARY KEY,
    InvoiceNo       NVARCHAR(50) NOT NULL,
    SaleDate        DATETIME NOT NULL DEFAULT GETDATE(),
    CashierId       INT NOT NULL FOREIGN KEY REFERENCES Users(UserId),
    CustomerId      INT NULL FOREIGN KEY REFERENCES Customers(CustomerId),
    SubTotal        DECIMAL(12,2) NOT NULL,
    DiscountTotal   DECIMAL(12,2) NOT NULL DEFAULT 0,
    GrandTotal      DECIMAL(12,2) NOT NULL,
    AmountPaid      DECIMAL(12,2) NOT NULL,
    ChangeReturned  DECIMAL(12,2) NOT NULL DEFAULT 0,
    PaymentMethod   NVARCHAR(30) NOT NULL DEFAULT 'Cash'
);
GO

-- Sale line items
CREATE TABLE SaleItems (
    SaleItemId  INT IDENTITY(1,1) PRIMARY KEY,
    SaleId      INT NOT NULL FOREIGN KEY REFERENCES Sales(SaleId),
    ProductId   INT NOT NULL FOREIGN KEY REFERENCES Products(ProductId),
    UnitPrice   DECIMAL(12,2) NOT NULL,
    Quantity    INT NOT NULL,
    Discount    DECIMAL(12,2) NOT NULL DEFAULT 0
);
GO

-- ============================================================
-- Seed data - default Admin login: admin / admin123
-- ============================================================
INSERT INTO Users (FullName, Username, Password, Role, IsActive)
VALUES ('System Admin', 'admin', 'admin123', 'Admin', 1);

INSERT INTO Users (FullName, Username, Password, Role, IsActive)
VALUES ('Front Cashier', 'cashier1', 'cashier123', 'Cashier', 1);

INSERT INTO Categories (CategoryName) VALUES ('Groceries'), ('Beverages'), ('Household'), ('Snacks');

INSERT INTO Products (Barcode, ProductName, ProductNameUrdu, PackSize, CategoryId, PurchasePrice, SalePrice, QuantityInStock, ReorderLevel)
VALUES
('8964000000011', 'Rice 5kg', N'چاول ۵ کلو', '5kg', 1, 900, 1100, 50, 10),
('8964000000028', 'Cooking Oil 1L', N'کوکنگ آئل ۱ لیٹر', '1L', 1, 380, 450, 40, 10),
('8964000000035', 'Cola 1.5L', N'کولا ۱.۵ لیٹر', '1.5L', 2, 90, 130, 100, 20),
('8964000000042', 'Dish Wash Bar', N'برتن دھونے کا صابن', 'Piece', 3, 45, 70, 60, 15),
('8964000000059', 'Potato Chips', N'آلو کے چپس', 'Packet', 4, 40, 60, 80, 20);

INSERT INTO Customers (CustomerName, ShopName, Address, Contact, Balance)
VALUES ('Walk-in Customer', '', '', '', 0),
       ('Ahmed Traders', 'Ahmed General Store', 'Main Bazaar', '0300-1234567', 0);

INSERT INTO Dealers (DealerName, Address, Contact, Balance)
VALUES ('National Distributors', 'Industrial Area', '021-1234567', 0);

INSERT INTO BankAccounts (BankName, AccountNo, AccountType, Balance)
VALUES ('HBL', '1234-5678901-01', 'Current', 0);
GO
