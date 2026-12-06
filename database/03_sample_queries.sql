/* =====================================================================
   Pharmacy Management System - sample queries
   File : 03_sample_queries.sql   (run 01 and 02 first)

   Examples of every kind of SQL statement used in the project:
     A. SELECT with WHERE filtering
     B. JOINs over several tables
     C. Aggregates with GROUP BY / HAVING
     D. INSERT, UPDATE, DELETE
     E. What happens when a foreign key is violated

   Part D and E run inside a transaction that is rolled back at the end,
   so executing this file does NOT change the data.
   ===================================================================== */

USE PharmacyDB;
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* =====================================================================
   A. SELECT with WHERE
   ===================================================================== */

-- A1. All active medicines that need a prescription, cheapest first
SELECT MedicineID, MedicineName, Strength, DosageForm, UnitPrice
FROM dbo.Medicines
WHERE RequiresPrescription = 1
  AND IsActive = 1
ORDER BY UnitPrice;

-- A2. Search by part of a name (the application does this with LIKE and a parameter)
SELECT MedicineID, MedicineName, GenericName, Strength
FROM dbo.Medicines
WHERE MedicineName LIKE N'%pan%'
   OR GenericName  LIKE N'%pan%';

-- A3. Medicines in a price range
SELECT MedicineName, Strength, UnitPrice
FROM dbo.Medicines
WHERE UnitPrice BETWEEN 5 AND 10
ORDER BY MedicineName;

-- A4. Customers without an e-mail address (IS NULL)
SELECT CustomerID, FirstName, LastName, Phone
FROM dbo.Customers
WHERE Email IS NULL;

-- A5. Employees with one of several positions (IN), hired after 2020
SELECT FirstName, LastName, Position, HireDate
FROM dbo.Employees
WHERE Position IN (N'Pharmacist', N'Pharmacy Technician')
  AND HireDate >= '2020-01-01'
ORDER BY HireDate;
GO

/* =====================================================================
   B. JOINs
   ===================================================================== */

-- B1. Medicines with the NAME of their category and supplier (2 joins)
SELECT m.MedicineID,
       m.MedicineName,
       m.Strength,
       c.CategoryName,
       s.SupplierName,
       m.UnitPrice,
       m.QuantityInStock
FROM dbo.Medicines m
INNER JOIN dbo.Categories c ON c.CategoryID = m.CategoryID
INNER JOIN dbo.Suppliers  s ON s.SupplierID = m.SupplierID
ORDER BY c.CategoryName, m.MedicineName;

-- B2. Low stock: medicines at or below their reorder level, with the supplier to call
SELECT m.MedicineName,
       m.Strength,
       m.QuantityInStock,
       m.ReorderLevel,
       s.SupplierName,
       s.Phone AS SupplierPhone
FROM dbo.Medicines m
INNER JOIN dbo.Suppliers s ON s.SupplierID = m.SupplierID
WHERE m.IsActive = 1
  AND m.QuantityInStock <= m.ReorderLevel
ORDER BY m.QuantityInStock;

-- B3. Medicines that are expired or expire within the next 60 days
SELECT m.MedicineName,
       m.Strength,
       c.CategoryName,
       m.ExpiryDate,
       DATEDIFF(DAY, CAST(GETDATE() AS DATE), m.ExpiryDate) AS DaysLeft,
       CASE WHEN m.ExpiryDate < CAST(GETDATE() AS DATE) THEN 'EXPIRED'
            ELSE 'Expiring soon' END AS Status
FROM dbo.Medicines m
INNER JOIN dbo.Categories c ON c.CategoryID = m.CategoryID
WHERE m.ExpiryDate <= DATEADD(DAY, 60, CAST(GETDATE() AS DATE))
ORDER BY m.ExpiryDate;

-- B4. Sales list with customer and employee names.
--     LEFT JOIN for the customer: a walk-in sale has no customer (NULL)
--     and must still appear in the list.
SELECT s.SaleID,
       s.SaleDate,
       ISNULL(c.FirstName + ' ' + c.LastName, 'Walk-in customer') AS Customer,
       e.FirstName + ' ' + e.LastName AS SoldBy,
       s.PaymentMethod,
       s.TotalAmount
FROM dbo.Sales s
LEFT  JOIN dbo.Customers c ON c.CustomerID = s.CustomerID
INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID
ORDER BY s.SaleDate DESC;

-- B5. Full detail of every sale line: 5 tables joined
--     Sales -> SaleItems -> Medicines, plus Customers and Employees
SELECT s.SaleID,
       CAST(s.SaleDate AS DATE) AS SaleDay,
       ISNULL(c.FirstName + ' ' + c.LastName, 'Walk-in customer') AS Customer,
       e.FirstName + ' ' + e.LastName AS SoldBy,
       m.MedicineName,
       m.Strength,
       i.Quantity,
       i.UnitPrice,
       i.Quantity * i.UnitPrice AS LineTotal
FROM dbo.Sales s
INNER JOIN dbo.SaleItems i ON i.SaleID     = s.SaleID
INNER JOIN dbo.Medicines m ON m.MedicineID = i.MedicineID
INNER JOIN dbo.Employees e ON e.EmployeeID = s.EmployeeID
LEFT  JOIN dbo.Customers c ON c.CustomerID = s.CustomerID
ORDER BY s.SaleID, m.MedicineName;

-- B6. Prescriptions with the customer and the sale in which they were used (if any)
SELECT p.PrescriptionID,
       p.PrescriptionDate,
       p.DoctorName,
       c.FirstName + ' ' + c.LastName AS Customer,
       s.SaleID,
       s.TotalAmount
FROM dbo.Prescriptions p
INNER JOIN dbo.Customers c ON c.CustomerID     = p.CustomerID
LEFT  JOIN dbo.Sales     s ON s.PrescriptionID = p.PrescriptionID
ORDER BY p.PrescriptionDate DESC;

-- B7. Login accounts with the employee they belong to
SELECT u.Username, u.Role, u.IsActive, e.FirstName + ' ' + e.LastName AS Employee, e.Position
FROM dbo.Users u
LEFT JOIN dbo.Employees e ON e.EmployeeID = u.EmployeeID;
GO

/* =====================================================================
   C. Aggregates: COUNT, SUM, AVG with GROUP BY and HAVING
   ===================================================================== */

-- C1. Number of sales and money taken per employee
SELECT e.FirstName + ' ' + e.LastName AS Employee,
       e.Position,
       COUNT(s.SaleID)               AS NumberOfSales,
       ISNULL(SUM(s.TotalAmount), 0) AS TotalSold
FROM dbo.Employees e
LEFT JOIN dbo.Sales s ON s.EmployeeID = e.EmployeeID
GROUP BY e.EmployeeID, e.FirstName, e.LastName, e.Position
ORDER BY TotalSold DESC;

-- C2. Units sold and revenue per category (4 tables)
SELECT c.CategoryName,
       SUM(i.Quantity)               AS UnitsSold,
       SUM(i.Quantity * i.UnitPrice) AS Revenue
FROM dbo.Categories c
INNER JOIN dbo.Medicines m ON m.CategoryID = c.CategoryID
INNER JOIN dbo.SaleItems i ON i.MedicineID = m.MedicineID
GROUP BY c.CategoryName
ORDER BY Revenue DESC;

-- C3. The five best selling medicines
SELECT TOP (5)
       m.MedicineName,
       m.Strength,
       SUM(i.Quantity)               AS UnitsSold,
       SUM(i.Quantity * i.UnitPrice) AS Revenue
FROM dbo.SaleItems i
INNER JOIN dbo.Medicines m ON m.MedicineID = i.MedicineID
GROUP BY m.MedicineID, m.MedicineName, m.Strength
ORDER BY UnitsSold DESC, Revenue DESC;

-- C4. Sales per payment method
SELECT PaymentMethod,
       COUNT(*)         AS NumberOfSales,
       SUM(TotalAmount) AS Total,
       AVG(TotalAmount) AS AverageSale
FROM dbo.Sales
GROUP BY PaymentMethod;

-- C5. Customers who bought more than once (HAVING filters the groups)
SELECT c.FirstName + ' ' + c.LastName AS Customer,
       COUNT(*)           AS NumberOfSales,
       SUM(s.TotalAmount) AS TotalSpent
FROM dbo.Sales s
INNER JOIN dbo.Customers c ON c.CustomerID = s.CustomerID
GROUP BY c.CustomerID, c.FirstName, c.LastName
HAVING COUNT(*) > 1;

-- C6. Value of the stock per supplier
SELECT s.SupplierName,
       COUNT(m.MedicineID)                   AS NumberOfMedicines,
       SUM(m.QuantityInStock * m.UnitPrice)  AS StockValue
FROM dbo.Suppliers s
INNER JOIN dbo.Medicines m ON m.SupplierID = s.SupplierID
GROUP BY s.SupplierName
ORDER BY StockValue DESC;

-- C7. Check: every Sales.TotalAmount equals the sum of its lines (returns no rows when all is correct)
SELECT s.SaleID, s.TotalAmount, SUM(i.Quantity * i.UnitPrice) AS SumOfLines
FROM dbo.Sales s
INNER JOIN dbo.SaleItems i ON i.SaleID = s.SaleID
GROUP BY s.SaleID, s.TotalAmount
HAVING s.TotalAmount <> SUM(i.Quantity * i.UnitPrice);
GO

/* =====================================================================
   D. INSERT, UPDATE, DELETE          E. Foreign key violation
   Everything below happens inside ONE transaction that is rolled back,
   so the sample data stays exactly as it was.
   ===================================================================== */
BEGIN TRANSACTION;

    -- D1. INSERT a new category and a new medicine in that category
    INSERT INTO dbo.Categories (CategoryName, Description)
    VALUES (N'Eye Care', N'Eye drops and lens solutions');

    DECLARE @NewCategoryID INT = SCOPE_IDENTITY();   -- id that SQL Server just generated

    INSERT INTO dbo.Medicines
        (MedicineName, GenericName, CategoryID, SupplierID, DosageForm, Strength,
         UnitPrice, QuantityInStock, ReorderLevel, ExpiryDate, RequiresPrescription)
    VALUES
        (N'Systane', N'Lubricant eye drops', @NewCategoryID, 3, N'Eye Drops', N'10 ml',
         11.90, 25, 8, DATEADD(YEAR, 1, CAST(GETDATE() AS DATE)), 0);

    DECLARE @NewMedicineID INT = SCOPE_IDENTITY();

    SELECT m.MedicineID, m.MedicineName, c.CategoryName, m.UnitPrice, m.QuantityInStock
    FROM dbo.Medicines m
    INNER JOIN dbo.Categories c ON c.CategoryID = m.CategoryID
    WHERE m.MedicineID = @NewMedicineID;

    -- D2. INSERT a complete sale: header, two lines, stock update, total
    INSERT INTO dbo.Sales (CustomerID, EmployeeID, PrescriptionID, PaymentMethod)
    VALUES (2, 5, NULL, N'Cash');                    -- SaleDate and TotalAmount use their DEFAULT

    DECLARE @NewSaleID INT = SCOPE_IDENTITY();

    INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice)
    SELECT @NewSaleID, MedicineID, 2, UnitPrice FROM dbo.Medicines WHERE MedicineID = @NewMedicineID;

    INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice)
    SELECT @NewSaleID, MedicineID, 1, UnitPrice FROM dbo.Medicines WHERE MedicineID = 1;

    -- D3. UPDATE with a join: take the sold quantities out of the stock
    UPDATE m
    SET m.QuantityInStock = m.QuantityInStock - i.Quantity
    FROM dbo.Medicines m
    INNER JOIN dbo.SaleItems i ON i.MedicineID = m.MedicineID
    WHERE i.SaleID = @NewSaleID;

    -- D4. UPDATE the total of the sale from its lines
    UPDATE dbo.Sales
    SET TotalAmount = (SELECT SUM(Quantity * UnitPrice) FROM dbo.SaleItems WHERE SaleID = @NewSaleID)
    WHERE SaleID = @NewSaleID;

    SELECT SaleID, SaleDate, PaymentMethod, TotalAmount FROM dbo.Sales WHERE SaleID = @NewSaleID;

    -- D5. Simple UPDATEs with WHERE
    UPDATE dbo.Medicines
    SET UnitPrice = UnitPrice * 1.10                 -- +10 %
    WHERE CategoryID = 3;                            -- only Vitamins & Supplements

    UPDATE dbo.Customers
    SET Phone = N'+961 3 000 111', Address = N'New address 1, Beirut'
    WHERE CustomerID = 1;

    -- D6. A CHECK constraint refuses wrong data (negative stock)
    BEGIN TRY
        UPDATE dbo.Medicines SET QuantityInStock = -5 WHERE MedicineID = 1;
    END TRY
    BEGIN CATCH
        SELECT 'CHECK constraint stopped the update' AS Result,
               ERROR_NUMBER()  AS ErrorNumber,       -- 547
               ERROR_MESSAGE() AS ErrorMessage;
    END CATCH;

    -- D7. A UNIQUE constraint refuses a duplicate category name
    BEGIN TRY
        INSERT INTO dbo.Categories (CategoryName) VALUES (N'Antibiotics');
    END TRY
    BEGIN CATCH
        SELECT 'UNIQUE constraint stopped the insert' AS Result,
               ERROR_NUMBER()  AS ErrorNumber,       -- 2627
               ERROR_MESSAGE() AS ErrorMessage;
    END CATCH;

    -- E1. FOREIGN KEY violation: a category that still has medicines cannot be deleted.
    --     The application catches this error (number 547) and shows a friendly message.
    BEGIN TRY
        DELETE FROM dbo.Categories WHERE CategoryID = 1;
    END TRY
    BEGIN CATCH
        SELECT 'FOREIGN KEY stopped the delete' AS Result,
               ERROR_NUMBER()  AS ErrorNumber,       -- 547
               ERROR_MESSAGE() AS ErrorMessage;
    END CATCH;

    -- E2. FOREIGN KEY violation on insert: medicine 9999 does not exist
    BEGIN TRY
        INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice)
        VALUES (@NewSaleID, 9999, 1, 1.00);
    END TRY
    BEGIN CATCH
        SELECT 'FOREIGN KEY stopped the insert' AS Result,
               ERROR_NUMBER()  AS ErrorNumber,       -- 547
               ERROR_MESSAGE() AS ErrorMessage;
    END CATCH;

    -- D8. DELETE a sale: its lines disappear automatically (ON DELETE CASCADE)
    SELECT COUNT(*) AS LinesBeforeDelete FROM dbo.SaleItems WHERE SaleID = @NewSaleID;

    DELETE FROM dbo.Sales WHERE SaleID = @NewSaleID;

    SELECT COUNT(*) AS LinesAfterDelete FROM dbo.SaleItems WHERE SaleID = @NewSaleID;

    -- D9. DELETE in the right order: first the medicine (child), then its category (parent)
    DELETE FROM dbo.Medicines  WHERE MedicineID = @NewMedicineID;
    DELETE FROM dbo.Categories WHERE CategoryID = @NewCategoryID;

-- Undo everything from part D and E.
ROLLBACK TRANSACTION;
GO

-- Proof that nothing was changed: the test category is gone and customer 1 has the old phone number
SELECT COUNT(*) AS EyeCareCategories FROM dbo.Categories WHERE CategoryName = N'Eye Care';
SELECT CustomerID, FirstName, LastName, Phone FROM dbo.Customers WHERE CustomerID = 1;
GO
