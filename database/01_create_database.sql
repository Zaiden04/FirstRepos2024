/* =====================================================================
   Pharmacy Management System - database creation script
   File   : 01_create_database.sql
   Target : Microsoft SQL Server (Express / LocalDB / Developer)

   What it does
     1. Creates the database PharmacyDB if it does not exist yet.
     2. Drops the 9 tables if they already exist (child tables first).
     3. Creates the 9 tables with primary keys, foreign keys,
        NOT NULL / UNIQUE / CHECK / DEFAULT constraints and indexes.

   The script can be run again at any time: it rebuilds an empty schema.
   Run 02_seed_data.sql afterwards to load the sample data.
   ===================================================================== */

IF DB_ID(N'PharmacyDB') IS NULL
    CREATE DATABASE PharmacyDB;
GO

USE PharmacyDB;
GO

-- Needed for the filtered unique indexes below (SSMS turns these on by
-- default, the sqlcmd command line tool does not).
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------------------------------------------------------------------
   Drop existing tables. A table that is referenced by a foreign key
   cannot be dropped first, so we go from the "children" to the "parents".
   --------------------------------------------------------------------- */
IF OBJECT_ID(N'dbo.SaleItems',     N'U') IS NOT NULL DROP TABLE dbo.SaleItems;
IF OBJECT_ID(N'dbo.Sales',         N'U') IS NOT NULL DROP TABLE dbo.Sales;
IF OBJECT_ID(N'dbo.Prescriptions', N'U') IS NOT NULL DROP TABLE dbo.Prescriptions;
IF OBJECT_ID(N'dbo.Medicines',     N'U') IS NOT NULL DROP TABLE dbo.Medicines;
IF OBJECT_ID(N'dbo.Suppliers',     N'U') IS NOT NULL DROP TABLE dbo.Suppliers;
IF OBJECT_ID(N'dbo.Categories',    N'U') IS NOT NULL DROP TABLE dbo.Categories;
IF OBJECT_ID(N'dbo.Customers',     N'U') IS NOT NULL DROP TABLE dbo.Customers;
IF OBJECT_ID(N'dbo.Users',         N'U') IS NOT NULL DROP TABLE dbo.Users;
IF OBJECT_ID(N'dbo.Employees',     N'U') IS NOT NULL DROP TABLE dbo.Employees;
GO

/* ---------------------------------------------------------------------
   1. Employees - the people who work in the pharmacy
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Employees
(
    EmployeeID INT IDENTITY(1,1) NOT NULL,
    FirstName  NVARCHAR(50)      NOT NULL,
    LastName   NVARCHAR(50)      NOT NULL,
    Gender     CHAR(1)           NOT NULL,          -- 'M' or 'F'
    Position   NVARCHAR(50)      NOT NULL,          -- Manager, Pharmacist, ...
    Phone      NVARCHAR(20)      NULL,
    Email      NVARCHAR(100)     NULL,
    HireDate   DATE              NOT NULL,
    Salary     DECIMAL(10,2)     NOT NULL,
    IsActive   BIT               NOT NULL CONSTRAINT DF_Employees_IsActive DEFAULT (1),

    CONSTRAINT PK_Employees        PRIMARY KEY (EmployeeID),
    CONSTRAINT CK_Employees_Gender CHECK (Gender IN ('M', 'F')),
    CONSTRAINT CK_Employees_Salary CHECK (Salary >= 0)
);
GO

-- E-mail is optional, but two employees may not share the same address.
-- A filtered unique index ignores the rows where Email is NULL.
CREATE UNIQUE INDEX UQ_Employees_Email
    ON dbo.Employees (Email)
    WHERE Email IS NOT NULL;
GO

/* ---------------------------------------------------------------------
   2. Users - login accounts (Admin or User). The password is never
      stored: only a salted PBKDF2 hash is kept in PasswordHash.
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Users
(
    UserID           INT IDENTITY(1,1) NOT NULL,
    Username         NVARCHAR(50)      NOT NULL,
    PasswordHash     NVARCHAR(200)     NOT NULL,
    Role             NVARCHAR(10)      NOT NULL,     -- 'Admin' or 'User'
    EmployeeID       INT               NULL,         -- optional link to an employee
    IsActive         BIT               NOT NULL CONSTRAINT DF_Users_IsActive         DEFAULT (1),
    FailedLoginCount INT               NOT NULL CONSTRAINT DF_Users_FailedLoginCount DEFAULT (0),
    LockedUntil      DATETIME2         NULL,         -- set after too many failed logins
    LastLoginAt      DATETIME2         NULL,
    CreatedAt        DATETIME2         NOT NULL CONSTRAINT DF_Users_CreatedAt        DEFAULT (SYSDATETIME()),

    CONSTRAINT PK_Users                  PRIMARY KEY (UserID),
    CONSTRAINT UQ_Users_Username         UNIQUE (Username),
    CONSTRAINT CK_Users_Role             CHECK (Role IN ('Admin', 'User')),
    CONSTRAINT CK_Users_FailedLoginCount CHECK (FailedLoginCount >= 0),
    CONSTRAINT FK_Users_Employees        FOREIGN KEY (EmployeeID)
        REFERENCES dbo.Employees (EmployeeID)
);
GO

-- One employee can have at most one login account.
CREATE UNIQUE INDEX UQ_Users_EmployeeID
    ON dbo.Users (EmployeeID)
    WHERE EmployeeID IS NOT NULL;
GO

/* ---------------------------------------------------------------------
   3. Customers
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Customers
(
    CustomerID  INT IDENTITY(1,1) NOT NULL,
    FirstName   NVARCHAR(50)      NOT NULL,
    LastName    NVARCHAR(50)      NOT NULL,
    Phone       NVARCHAR(20)      NOT NULL,
    Email       NVARCHAR(100)     NULL,
    Address     NVARCHAR(200)     NULL,
    DateOfBirth DATE              NULL,
    IsActive    BIT               NOT NULL CONSTRAINT DF_Customers_IsActive DEFAULT (1),

    CONSTRAINT PK_Customers PRIMARY KEY (CustomerID)
);
GO

CREATE INDEX IX_Customers_LastName ON dbo.Customers (LastName, FirstName);
GO

/* ---------------------------------------------------------------------
   4. Categories - groups of medicines (Antibiotics, Vitamins, ...)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Categories
(
    CategoryID   INT IDENTITY(1,1) NOT NULL,
    CategoryName NVARCHAR(50)      NOT NULL,
    Description  NVARCHAR(200)     NULL,

    CONSTRAINT PK_Categories              PRIMARY KEY (CategoryID),
    CONSTRAINT UQ_Categories_CategoryName UNIQUE (CategoryName)
);
GO

/* ---------------------------------------------------------------------
   5. Suppliers - companies the pharmacy buys medicines from
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Suppliers
(
    SupplierID   INT IDENTITY(1,1) NOT NULL,
    SupplierName NVARCHAR(100)     NOT NULL,
    ContactName  NVARCHAR(100)     NULL,
    Phone        NVARCHAR(20)      NOT NULL,
    Email        NVARCHAR(100)     NULL,
    Address      NVARCHAR(200)     NULL,
    IsActive     BIT               NOT NULL CONSTRAINT DF_Suppliers_IsActive DEFAULT (1),

    CONSTRAINT PK_Suppliers              PRIMARY KEY (SupplierID),
    CONSTRAINT UQ_Suppliers_SupplierName UNIQUE (SupplierName)
);
GO

/* ---------------------------------------------------------------------
   6. Medicines - the products. Each medicine belongs to one category
      and comes from one supplier.
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Medicines
(
    MedicineID           INT IDENTITY(1,1) NOT NULL,
    MedicineName         NVARCHAR(100)     NOT NULL,
    GenericName          NVARCHAR(100)     NULL,
    CategoryID           INT               NOT NULL,
    SupplierID           INT               NOT NULL,
    DosageForm           NVARCHAR(30)      NOT NULL,   -- Tablet, Capsule, Syrup, ...
    Strength             NVARCHAR(30)      NOT NULL,   -- 500 mg, 5 mg/ml, ...
    UnitPrice            DECIMAL(10,2)     NOT NULL,
    QuantityInStock      INT               NOT NULL CONSTRAINT DF_Medicines_QuantityInStock      DEFAULT (0),
    ReorderLevel         INT               NOT NULL CONSTRAINT DF_Medicines_ReorderLevel         DEFAULT (10),
    ExpiryDate           DATE              NOT NULL,
    RequiresPrescription BIT               NOT NULL CONSTRAINT DF_Medicines_RequiresPrescription DEFAULT (0),
    ImagePath            NVARCHAR(260)     NULL,       -- optional picture shown in the app
    IsActive             BIT               NOT NULL CONSTRAINT DF_Medicines_IsActive             DEFAULT (1),

    CONSTRAINT PK_Medicines                 PRIMARY KEY (MedicineID),
    CONSTRAINT UQ_Medicines_Name_Strength_Form UNIQUE (MedicineName, Strength, DosageForm),
    CONSTRAINT CK_Medicines_UnitPrice       CHECK (UnitPrice >= 0),
    CONSTRAINT CK_Medicines_QuantityInStock CHECK (QuantityInStock >= 0),
    CONSTRAINT CK_Medicines_ReorderLevel    CHECK (ReorderLevel >= 0),
    CONSTRAINT FK_Medicines_Categories      FOREIGN KEY (CategoryID)
        REFERENCES dbo.Categories (CategoryID),
    CONSTRAINT FK_Medicines_Suppliers       FOREIGN KEY (SupplierID)
        REFERENCES dbo.Suppliers (SupplierID)
);
GO

CREATE INDEX IX_Medicines_CategoryID ON dbo.Medicines (CategoryID);
CREATE INDEX IX_Medicines_SupplierID ON dbo.Medicines (SupplierID);
CREATE INDEX IX_Medicines_ExpiryDate ON dbo.Medicines (ExpiryDate);
GO

/* ---------------------------------------------------------------------
   7. Prescriptions - written by a doctor for a customer
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Prescriptions
(
    PrescriptionID   INT IDENTITY(1,1) NOT NULL,
    CustomerID       INT               NOT NULL,
    DoctorName       NVARCHAR(100)     NOT NULL,
    PrescriptionDate DATE              NOT NULL,
    Notes            NVARCHAR(500)     NULL,

    CONSTRAINT PK_Prescriptions           PRIMARY KEY (PrescriptionID),
    CONSTRAINT FK_Prescriptions_Customers FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customers (CustomerID)
);
GO

CREATE INDEX IX_Prescriptions_CustomerID ON dbo.Prescriptions (CustomerID);
GO

/* ---------------------------------------------------------------------
   8. Sales - one row per receipt (the "header" of a sale)
   --------------------------------------------------------------------- */
CREATE TABLE dbo.Sales
(
    SaleID         INT IDENTITY(1,1) NOT NULL,
    SaleDate       DATETIME2         NOT NULL CONSTRAINT DF_Sales_SaleDate    DEFAULT (SYSDATETIME()),
    CustomerID     INT               NULL,          -- NULL = walk-in customer
    EmployeeID     INT               NOT NULL,      -- who made the sale
    PrescriptionID INT               NULL,          -- only for prescription sales
    PaymentMethod  NVARCHAR(10)      NOT NULL,      -- Cash, Card or Insurance
    TotalAmount    DECIMAL(12,2)     NOT NULL CONSTRAINT DF_Sales_TotalAmount DEFAULT (0),

    CONSTRAINT PK_Sales               PRIMARY KEY (SaleID),
    CONSTRAINT CK_Sales_PaymentMethod CHECK (PaymentMethod IN ('Cash', 'Card', 'Insurance')),
    CONSTRAINT CK_Sales_TotalAmount   CHECK (TotalAmount >= 0),
    CONSTRAINT FK_Sales_Customers     FOREIGN KEY (CustomerID)
        REFERENCES dbo.Customers (CustomerID),
    CONSTRAINT FK_Sales_Employees     FOREIGN KEY (EmployeeID)
        REFERENCES dbo.Employees (EmployeeID),
    CONSTRAINT FK_Sales_Prescriptions FOREIGN KEY (PrescriptionID)
        REFERENCES dbo.Prescriptions (PrescriptionID)
);
GO

CREATE INDEX IX_Sales_CustomerID     ON dbo.Sales (CustomerID);
CREATE INDEX IX_Sales_EmployeeID     ON dbo.Sales (EmployeeID);
CREATE INDEX IX_Sales_PrescriptionID ON dbo.Sales (PrescriptionID);
CREATE INDEX IX_Sales_SaleDate       ON dbo.Sales (SaleDate);
GO

/* ---------------------------------------------------------------------
   9. SaleItems - the lines of a sale (which medicine, how many, price).
      This table resolves the many-to-many relation Sales <-> Medicines.
      Deleting a sale also deletes its lines (ON DELETE CASCADE).
   --------------------------------------------------------------------- */
CREATE TABLE dbo.SaleItems
(
    SaleItemID INT IDENTITY(1,1) NOT NULL,
    SaleID     INT               NOT NULL,
    MedicineID INT               NOT NULL,
    Quantity   INT               NOT NULL,
    UnitPrice  DECIMAL(10,2)     NOT NULL,          -- price at the moment of the sale

    CONSTRAINT PK_SaleItems               PRIMARY KEY (SaleItemID),
    CONSTRAINT UQ_SaleItems_Sale_Medicine UNIQUE (SaleID, MedicineID),
    CONSTRAINT CK_SaleItems_Quantity      CHECK (Quantity > 0),
    CONSTRAINT CK_SaleItems_UnitPrice     CHECK (UnitPrice >= 0),
    CONSTRAINT FK_SaleItems_Sales         FOREIGN KEY (SaleID)
        REFERENCES dbo.Sales (SaleID) ON DELETE CASCADE,
    CONSTRAINT FK_SaleItems_Medicines     FOREIGN KEY (MedicineID)
        REFERENCES dbo.Medicines (MedicineID)
);
GO

CREATE INDEX IX_SaleItems_MedicineID ON dbo.SaleItems (MedicineID);
GO

PRINT 'PharmacyDB schema created: 9 tables.';
GO
