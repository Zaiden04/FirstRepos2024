/* =====================================================================
   Pharmacy Management System - sample data
   File : 02_seed_data.sql   (run 01_create_database.sql first)

   The script can be run again: it first empties the tables and then
   inserts the same sample rows with fixed ids.

   Dates are calculated from today's date (DATEADD), so there are always
   some medicines that are expired / expiring soon and some sales "today",
   no matter when the script is executed.

   Login accounts created here (change the passwords after the first login):
       admin / Admin@123   (role Admin)
       user  / User@123    (role User)
   Only the PBKDF2 hashes of these passwords are stored.
   ===================================================================== */

USE PharmacyDB;
GO

SET NOCOUNT ON;
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------------------------------------------------------------------
   Empty the tables (children first, because of the foreign keys)
   --------------------------------------------------------------------- */
DELETE FROM dbo.SaleItems;
DELETE FROM dbo.Sales;
DELETE FROM dbo.Prescriptions;
DELETE FROM dbo.Medicines;
DELETE FROM dbo.Suppliers;
DELETE FROM dbo.Categories;
DELETE FROM dbo.Customers;
DELETE FROM dbo.Users;
DELETE FROM dbo.Employees;
GO

/* ---------------------------------------------------------------------
   Employees
   IDENTITY_INSERT lets us choose the ids ourselves, so that the rows
   below can refer to each other with known numbers.
   --------------------------------------------------------------------- */
SET IDENTITY_INSERT dbo.Employees ON;

INSERT INTO dbo.Employees (EmployeeID, FirstName, LastName, Gender, Position, Phone, Email, HireDate, Salary, IsActive)
VALUES
    (1, N'Karim',   N'Mansour', 'M', N'Manager',             N'+961 3 410 220', N'karim.mansour@citypharmacy.example',  '2018-03-01', 3200.00, 1),
    (2, N'Sara',    N'Haddad',  'F', N'Pharmacist',          N'+961 3 522 871', N'sara.haddad@citypharmacy.example',    '2019-09-15', 2400.00, 1),
    (3, N'Omar',    N'Khalil',  'M', N'Pharmacist',          N'+961 70 118 345', N'omar.khalil@citypharmacy.example',   '2021-01-10', 2250.00, 1),
    (4, N'Lina',    N'Farah',   'F', N'Pharmacy Technician', N'+961 71 904 612', N'lina.farah@citypharmacy.example',    '2022-06-01', 1500.00, 1),
    (5, N'Nadia',   N'Saleh',   'F', N'Cashier',             N'+961 76 330 158', N'nadia.saleh@citypharmacy.example',   '2022-11-20', 1100.00, 1),
    (6, N'Youssef', N'Aziz',    'M', N'Cashier',             N'+961 78 245 990', NULL,                                  '2023-08-07', 1050.00, 1),
    (7, N'Rami',    N'Nassar',  'M', N'Pharmacy Technician', NULL,               N'rami.nassar@citypharmacy.example',   '2020-02-17', 1450.00, 0);

SET IDENTITY_INSERT dbo.Employees OFF;
GO

/* ---------------------------------------------------------------------
   Users (login accounts)
   PasswordHash format: PBKDF2$iterations$salt$hash  (see PasswordHasher.cs)
   --------------------------------------------------------------------- */
SET IDENTITY_INSERT dbo.Users ON;

INSERT INTO dbo.Users (UserID, Username, PasswordHash, Role, EmployeeID, IsActive)
VALUES
    (1, N'admin', N'PBKDF2$100000$teNZBdRTtYcy1CaH4YMzmA==$nDjaEGSch7sCjd3Zl1vQLfUGRcVrdIZes2jlDQMQ+YE=', N'Admin', 1, 1),  -- password: Admin@123
    (2, N'user',  N'PBKDF2$100000$wUceve1Djdnbq+AV4qlrzA==$AEg3wwhN+Qg7+FP7Tm9PR8fXJmuadqwKwM8LT+P1RTY=', N'User',  2, 1);  -- password: User@123

SET IDENTITY_INSERT dbo.Users OFF;
GO

/* ---------------------------------------------------------------------
   Customers
   --------------------------------------------------------------------- */
SET IDENTITY_INSERT dbo.Customers ON;

INSERT INTO dbo.Customers (CustomerID, FirstName, LastName, Phone, Email, Address, DateOfBirth, IsActive)
VALUES
    (1,  N'Ahmad',   N'Sabbagh',  N'+961 3 601 114',  N'ahmad.sabbagh@mail.example',  N'12 Cedar Street, Beirut',      '1978-04-12', 1),
    (2,  N'Maya',    N'Khoury',   N'+961 70 455 902', N'maya.khoury@mail.example',    N'5 Rose Avenue, Jounieh',       '1990-11-03', 1),
    (3,  N'Hassan',  N'Jaber',    N'+961 71 238 760', NULL,                           N'88 Harbor Road, Saida',        '1956-07-25', 1),
    (4,  N'Rana',    N'Daher',    N'+961 76 812 337', N'rana.daher@mail.example',     N'3 Olive Lane, Zahle',          '1985-02-18', 1),
    (5,  N'Fadi',    N'Rahme',    N'+961 3 977 045',  N'fadi.rahme@mail.example',     N'41 Hill View, Byblos',         '1962-09-30', 1),
    (6,  N'Layla',   N'Hamdan',   N'+961 78 664 219', NULL,                           N'17 Garden Street, Beirut',     '1995-06-08', 1),
    (7,  N'Georges', N'Abi Nader',N'+961 70 301 588', N'georges.abinader@mail.example', N'9 Station Road, Tripoli',    '1971-12-14', 1),
    (8,  N'Zeina',   N'Moussa',   N'+961 71 590 426', N'zeina.moussa@mail.example',   NULL,                            '2001-03-22', 1),
    (9,  N'Tarek',   N'Fakhoury', N'+961 3 248 671',  NULL,                           N'60 Market Street, Tyre',       '1968-01-05', 1),
    (10, N'Nour',    N'Saade',    N'+961 76 119 853', N'nour.saade@mail.example',     N'22 Pine Court, Beirut',        '1998-08-17', 1),
    (11, N'Ibrahim', N'Yazbek',   N'+961 78 730 164', N'ibrahim.yazbek@mail.example', N'7 Mountain Road, Aley',        '1949-05-09', 1),
    (12, N'Dana',    N'Karam',    N'+961 70 846 275', NULL,                           N'30 Sea Side, Batroun',         NULL,         1),
    (13, N'Walid',   N'Tohme',    N'+961 71 402 918', N'walid.tohme@mail.example',    N'14 College Street, Beirut',    '1982-10-27', 1),
    (14, N'Hiba',    N'Zein',     N'+961 3 515 632',  N'hiba.zein@mail.example',      N'2 Bridge Street, Nabatieh',    '1993-12-01', 1),
    (15, N'Joseph',  N'Bitar',    N'+961 76 207 340', NULL,                           N'51 Old Souk, Tripoli',         '1960-03-11', 0);

SET IDENTITY_INSERT dbo.Customers OFF;
GO

/* ---------------------------------------------------------------------
   Categories
   --------------------------------------------------------------------- */
SET IDENTITY_INSERT dbo.Categories ON;

INSERT INTO dbo.Categories (CategoryID, CategoryName, Description)
VALUES
    (1, N'Pain Relief',            N'Painkillers and anti-inflammatory medicines'),
    (2, N'Antibiotics',            N'Medicines against bacterial infections (prescription)'),
    (3, N'Vitamins & Supplements', N'Vitamins, minerals and food supplements'),
    (4, N'Cold & Flu',             N'Cough, cold, sore throat and allergy products'),
    (5, N'Digestive Health',       N'Stomach, heartburn and digestion products'),
    (6, N'Cardiovascular',         N'Heart, blood pressure and cholesterol medicines'),
    (7, N'Diabetes Care',          N'Insulin and blood sugar medicines'),
    (8, N'Skin Care',              N'Creams and ointments for the skin');

SET IDENTITY_INSERT dbo.Categories OFF;
GO

/* ---------------------------------------------------------------------
   Suppliers
   --------------------------------------------------------------------- */
SET IDENTITY_INSERT dbo.Suppliers ON;

INSERT INTO dbo.Suppliers (SupplierID, SupplierName, ContactName, Phone, Email, Address, IsActive)
VALUES
    (1, N'MedPharm Distribution',   N'Elie Gemayel',  N'+961 1 440 120', N'orders@medpharm.example',     N'Industrial Zone, Block B, Beirut', 1),
    (2, N'HealthLine Supplies',     N'Rima Awad',     N'+961 1 782 300', N'sales@healthline.example',    N'Dora Highway 210, Beirut',         1),
    (3, N'Novacare Pharma',         N'Bassam Hayek',  N'+961 4 915 077', N'contact@novacare.example',    N'Main Road 18, Mansourieh',         1),
    (4, N'Global Medica Trading',   N'Carla Nehme',   N'+961 1 367 842', N'info@globalmedica.example',   N'Port Area, Warehouse 6, Beirut',   1),
    (5, N'VitaSource Nutrition',    N'Jad Barakat',   N'+961 9 220 518', N'hello@vitasource.example',    N'Sea Road 44, Jounieh',             1),
    (6, N'CarePlus Wholesale',      N'Mona Chahine',  N'+961 6 431 906', NULL,                           N'Mina Street 3, Tripoli',           1),
    (7, N'Sunrise Medical Imports', NULL,             N'+961 7 720 665', N'office@sunrisemed.example',   NULL,                                0);

SET IDENTITY_INSERT dbo.Suppliers OFF;
GO

/* ---------------------------------------------------------------------
   Medicines
   Expiry dates are relative to today:  positive = days in the future,
   negative = already expired. Some rows are below their reorder level.
   --------------------------------------------------------------------- */
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

SET IDENTITY_INSERT dbo.Medicines ON;

INSERT INTO dbo.Medicines
    (MedicineID, MedicineName, GenericName, CategoryID, SupplierID, DosageForm, Strength,
     UnitPrice, QuantityInStock, ReorderLevel, ExpiryDate, RequiresPrescription, IsActive)
VALUES
    -- Pain Relief
    (1,  N'Panadol',         N'Paracetamol',                       1, 1, N'Tablet',       N'500 mg',       2.50, 180, 40, DATEADD(DAY, 540, @Today), 0, 1),
    (2,  N'Panadol Extra',   N'Paracetamol + Caffeine',            1, 1, N'Tablet',       N'500 mg/65 mg', 3.75,  95, 30, DATEADD(DAY, 400, @Today), 0, 1),
    (3,  N'Brufen',          N'Ibuprofen',                         1, 2, N'Tablet',       N'400 mg',       4.20, 120, 30, DATEADD(DAY, 365, @Today), 0, 1),
    (4,  N'Voltaren',        N'Diclofenac',                        1, 3, N'Gel',          N'1%',           8.90,   8, 15, DATEADD(DAY, 300, @Today), 0, 1),  -- low stock
    (5,  N'Aspirin',         N'Acetylsalicylic acid',              1, 2, N'Tablet',       N'100 mg',       3.10, 150, 30, DATEADD(DAY,  45, @Today), 0, 1),  -- expires soon
    (6,  N'Tramal',          N'Tramadol',                          1, 4, N'Capsule',      N'50 mg',       12.50,  40, 10, DATEADD(DAY, 420, @Today), 1, 1),
    -- Antibiotics
    (7,  N'Amoxil',          N'Amoxicillin',                       2, 1, N'Capsule',      N'500 mg',       9.80,  75, 20, DATEADD(DAY, 330, @Today), 1, 1),
    (8,  N'Augmentin',       N'Amoxicillin + Clavulanic acid',     2, 1, N'Tablet',       N'1 g',         18.40,   6, 15, DATEADD(DAY, 280, @Today), 1, 1),  -- low stock
    (9,  N'Zithromax',       N'Azithromycin',                      2, 4, N'Tablet',       N'250 mg',      15.60,  35, 10, DATEADD(DAY, 500, @Today), 1, 1),
    (10, N'Cipro',           N'Ciprofloxacin',                     2, 3, N'Tablet',       N'500 mg',      13.25,  50, 15, DATEADD(DAY,  20, @Today), 1, 1),  -- expires soon
    (11, N'Amoxil',          N'Amoxicillin',                       2, 1, N'Syrup',        N'250 mg/5 ml',  7.60,  22, 10, DATEADD(DAY, -15, @Today), 1, 1),  -- expired
    -- Vitamins & Supplements
    (12, N'Vitamin C',       N'Ascorbic acid',                     3, 5, N'Effervescent', N'1000 mg',      6.50, 140, 30, DATEADD(DAY, 600, @Today), 0, 1),
    (13, N'Vitamin D3',      N'Cholecalciferol',                   3, 5, N'Capsule',      N'1000 IU',      9.20,  85, 20, DATEADD(DAY, 700, @Today), 0, 1),
    (14, N'Centrum',         N'Multivitamin',                      3, 5, N'Tablet',       N'Adult',       16.90,   4, 10, DATEADD(DAY, 450, @Today), 0, 1),  -- low stock
    (15, N'Omega 3',         N'Fish oil',                          3, 5, N'Capsule',      N'1000 mg',     14.30,  60, 15, DATEADD(DAY, 380, @Today), 0, 1),
    (16, N'Ferrous Sulfate', N'Iron',                              3, 2, N'Tablet',       N'200 mg',       5.40,  70, 20, DATEADD(DAY,  55, @Today), 0, 1),  -- expires soon
    -- Cold & Flu
    (17, N'Actifed',         N'Triprolidine + Pseudoephedrine',    4, 2, N'Syrup',        N'100 ml',       6.80,  45, 15, DATEADD(DAY, 260, @Today), 0, 1),
    (18, N'Strepsils',       N'Amylmetacresol',                    4, 6, N'Lozenge',      N'24 pcs',       4.50, 110, 25, DATEADD(DAY, 310, @Today), 0, 1),
    (19, N'Otrivin',         N'Xylometazoline',                    4, 3, N'Nasal Spray',  N'0.1%',         5.90,   9, 12, DATEADD(DAY, 340, @Today), 0, 1),  -- low stock
    (20, N'Clarityne',       N'Loratadine',                        4, 6, N'Tablet',       N'10 mg',        7.30,  65, 20, DATEADD(DAY, 480, @Today), 0, 1),
    -- Digestive Health
    (21, N'Nexium',          N'Esomeprazole',                      5, 4, N'Tablet',       N'40 mg',       19.50,  55, 15, DATEADD(DAY, 410, @Today), 1, 1),
    (22, N'Gaviscon',        N'Sodium alginate',                   5, 6, N'Suspension',   N'200 ml',       8.20,  30, 10, DATEADD(DAY, 290, @Today), 0, 1),
    (23, N'Imodium',         N'Loperamide',                        5, 3, N'Capsule',      N'2 mg',         5.60,   0, 10, DATEADD(DAY, 350, @Today), 0, 1),  -- out of stock
    -- Cardiovascular
    (24, N'Concor',          N'Bisoprolol',                        6, 4, N'Tablet',       N'5 mg',        11.40,  80, 20, DATEADD(DAY, 520, @Today), 1, 1),
    (25, N'Lipitor',         N'Atorvastatin',                      6, 4, N'Tablet',       N'20 mg',       22.75,  48, 15, DATEADD(DAY, 460, @Today), 1, 1),
    -- Diabetes Care
    (26, N'Glucophage',      N'Metformin',                         7, 2, N'Tablet',       N'850 mg',       6.90, 130, 30, DATEADD(DAY, 390, @Today), 1, 1),
    (27, N'Lantus',          N'Insulin glargine',                  7, 4, N'Injection',    N'100 IU/ml',   38.00,   5,  8, DATEADD(DAY, 120, @Today), 1, 1),  -- low stock
    -- Skin Care
    (28, N'Bepanthen',       N'Dexpanthenol',                      8, 6, N'Cream',        N'5%',           7.80,  42, 12, DATEADD(DAY, -40, @Today), 0, 1),  -- expired
    (29, N'Fucidin',         N'Fusidic acid',                      8, 3, N'Cream',        N'2%',          10.60,  26, 10, DATEADD(DAY, 270, @Today), 1, 1),
    (30, N'Daktarin',        N'Miconazole',                        8, 6, N'Cream',        N'2%',           6.40,   0,  5, DATEADD(DAY, 200, @Today), 0, 0);  -- no longer sold

SET IDENTITY_INSERT dbo.Medicines OFF;

-- Sample pictures for a few medicines. Only the FILE NAME is stored; the files
-- are in src/PharmacyManagement/Images and are copied next to the .exe when
-- the project is built. The other medicines have no picture yet (NULL).
UPDATE dbo.Medicines SET ImagePath = N'sample_panadol.png'   WHERE MedicineID = 1;
UPDATE dbo.Medicines SET ImagePath = N'sample_brufen.png'    WHERE MedicineID = 3;
UPDATE dbo.Medicines SET ImagePath = N'sample_voltaren.png'  WHERE MedicineID = 4;
UPDATE dbo.Medicines SET ImagePath = N'sample_amoxil.png'    WHERE MedicineID = 7;
UPDATE dbo.Medicines SET ImagePath = N'sample_vitamin_c.png' WHERE MedicineID = 12;
UPDATE dbo.Medicines SET ImagePath = N'sample_strepsils.png' WHERE MedicineID = 18;
GO

/* ---------------------------------------------------------------------
   Prescriptions (dates = a number of days before today)
   --------------------------------------------------------------------- */
DECLARE @Today DATE = CAST(GETDATE() AS DATE);

SET IDENTITY_INSERT dbo.Prescriptions ON;

INSERT INTO dbo.Prescriptions (PrescriptionID, CustomerID, DoctorName, PrescriptionDate, Notes)
VALUES
    (1,  1,  N'Dr. Hani Abboud',   DATEADD(DAY, -28, @Today), N'Amoxicillin 500 mg, three times a day for 7 days'),
    (2,  3,  N'Dr. Maya Sfeir',    DATEADD(DAY, -24, @Today), N'Monthly blood pressure and cholesterol treatment'),
    (3,  5,  N'Dr. Hani Abboud',   DATEADD(DAY, -19, @Today), N'Metformin twice a day, insulin at night'),
    (4,  2,  N'Dr. Samir Tannous', DATEADD(DAY, -15, @Today), N'Azithromycin for 3 days, stomach protection'),
    (5,  7,  N'Dr. Maya Sfeir',    DATEADD(DAY, -11, @Today), NULL),
    (6,  9,  N'Dr. Rita Chami',    DATEADD(DAY,  -8, @Today), N'Pain treatment after surgery, maximum 5 days'),
    (7,  4,  N'Dr. Samir Tannous', DATEADD(DAY,  -5, @Today), N'Ciprofloxacin twice a day, apply cream morning and evening'),
    (8,  11, N'Dr. Rita Chami',    DATEADD(DAY,  -2, @Today), N'Repeat prescription for heart medication'),
    (9,  6,  N'Dr. Hani Abboud',   DATEADD(DAY,  -1, @Today), NULL),
    (10, 12, N'Dr. Maya Sfeir',    @Today,                    N'Not collected yet');

SET IDENTITY_INSERT dbo.Prescriptions OFF;
GO

/* ---------------------------------------------------------------------
   Sales (headers). CustomerID NULL = walk-in customer.
   TotalAmount is filled in at the end of this script from the items.
   --------------------------------------------------------------------- */
DECLARE @Midnight DATETIME2 = CAST(CAST(GETDATE() AS DATE) AS DATETIME2);   -- today 00:00

SET IDENTITY_INSERT dbo.Sales ON;

INSERT INTO dbo.Sales (SaleID, SaleDate, CustomerID, EmployeeID, PrescriptionID, PaymentMethod, TotalAmount)
VALUES
    (1,  DATEADD(MINUTE,  9 * 60 + 15, DATEADD(DAY, -28, @Midnight)), 1,    2, 1,    N'Insurance', 0),
    (2,  DATEADD(MINUTE, 11 * 60 + 40, DATEADD(DAY, -27, @Midnight)), NULL, 5, NULL, N'Cash',      0),
    (3,  DATEADD(MINUTE, 10 * 60 +  5, DATEADD(DAY, -24, @Midnight)), 3,    3, 2,    N'Card',      0),
    (4,  DATEADD(MINUTE, 16 * 60 + 30, DATEADD(DAY, -22, @Midnight)), 8,    5, NULL, N'Cash',      0),
    (5,  DATEADD(MINUTE, 12 * 60 + 10, DATEADD(DAY, -19, @Midnight)), 5,    2, 3,    N'Insurance', 0),
    (6,  DATEADD(MINUTE, 17 * 60 + 45, DATEADD(DAY, -17, @Midnight)), NULL, 6, NULL, N'Cash',      0),
    (7,  DATEADD(MINUTE,  9 * 60 + 50, DATEADD(DAY, -15, @Midnight)), 2,    3, 4,    N'Card',      0),
    (8,  DATEADD(MINUTE, 14 * 60 + 20, DATEADD(DAY, -13, @Midnight)), 10,   6, NULL, N'Card',      0),
    (9,  DATEADD(MINUTE, 13 * 60 +  0, DATEADD(DAY, -11, @Midnight)), 7,    2, 5,    N'Cash',      0),
    (10, DATEADD(MINUTE, 18 * 60 + 10, DATEADD(DAY,  -9, @Midnight)), NULL, 5, NULL, N'Cash',      0),
    (11, DATEADD(MINUTE, 10 * 60 + 35, DATEADD(DAY,  -8, @Midnight)), 9,    3, 6,    N'Insurance', 0),
    (12, DATEADD(MINUTE, 15 * 60 + 25, DATEADD(DAY,  -6, @Midnight)), 13,   5, NULL, N'Card',      0),
    (13, DATEADD(MINUTE, 11 * 60 + 55, DATEADD(DAY,  -5, @Midnight)), 4,    2, 7,    N'Card',      0),
    (14, DATEADD(MINUTE, 16 * 60 +  5, DATEADD(DAY,  -3, @Midnight)), 14,   6, NULL, N'Cash',      0),
    (15, DATEADD(MINUTE,  9 * 60 + 30, DATEADD(DAY,  -2, @Midnight)), 11,   3, 8,    N'Insurance', 0),
    (16, DATEADD(MINUTE, 12 * 60 + 45, DATEADD(DAY,  -1, @Midnight)), 6,    2, 9,    N'Card',      0),
    (17, DATEADD(MINUTE, 17 * 60 + 15, DATEADD(DAY,  -1, @Midnight)), NULL, 5, NULL, N'Cash',      0),
    (18, SYSDATETIME(),                                               1,    6, NULL, N'Cash',      0),   -- today
    (19, SYSDATETIME(),                                               NULL, 5, NULL, N'Card',      0);   -- today

SET IDENTITY_INSERT dbo.Sales OFF;
GO

/* ---------------------------------------------------------------------
   SaleItems (the lines of each sale).
   The price of each line is copied from the Medicines table, exactly as
   the application does when a sale is made.
   --------------------------------------------------------------------- */
INSERT INTO dbo.SaleItems (SaleID, MedicineID, Quantity, UnitPrice)
SELECT v.SaleID, v.MedicineID, v.Quantity, m.UnitPrice
FROM (VALUES
        (1, 7, 2),   (1, 1, 1),
        (2, 1, 2),   (2, 18, 1),
        (3, 24, 1),  (3, 25, 1),
        (4, 12, 2),  (4, 13, 1),  (4, 3, 1),
        (5, 26, 2),  (5, 27, 1),
        (6, 17, 1),  (6, 20, 1),
        (7, 9, 1),   (7, 21, 1),  (7, 2, 1),
        (8, 15, 1),  (8, 14, 1),
        (9, 8, 1),   (9, 22, 1),
        (10, 18, 2), (10, 19, 1), (10, 1, 1),
        (11, 6, 1),  (11, 3, 2),
        (12, 13, 2), (12, 16, 1), (12, 12, 1),
        (13, 10, 1), (13, 29, 1),
        (14, 4, 1),  (14, 2, 2),
        (15, 25, 2), (15, 24, 1), (15, 5, 1),
        (16, 7, 1),  (16, 21, 1),
        (17, 20, 1), (17, 22, 1), (17, 18, 1),
        (18, 1, 2),  (18, 12, 1),
        (19, 3, 1),  (19, 17, 1), (19, 15, 1)
     ) AS v (SaleID, MedicineID, Quantity)
JOIN dbo.Medicines m ON m.MedicineID = v.MedicineID;
GO

/* ---------------------------------------------------------------------
   Sales.TotalAmount = sum of (Quantity * UnitPrice) of its lines
   --------------------------------------------------------------------- */
UPDATE s
SET s.TotalAmount = t.Total
FROM dbo.Sales s
JOIN (SELECT SaleID, SUM(Quantity * UnitPrice) AS Total
      FROM dbo.SaleItems
      GROUP BY SaleID) AS t ON t.SaleID = s.SaleID;
GO

/* ---------------------------------------------------------------------
   Summary of what was inserted
   --------------------------------------------------------------------- */
SELECT 'Employees' AS TableName, COUNT(*) AS NumberOfRows FROM dbo.Employees
UNION ALL SELECT 'Users',         COUNT(*) FROM dbo.Users
UNION ALL SELECT 'Customers',     COUNT(*) FROM dbo.Customers
UNION ALL SELECT 'Categories',    COUNT(*) FROM dbo.Categories
UNION ALL SELECT 'Suppliers',     COUNT(*) FROM dbo.Suppliers
UNION ALL SELECT 'Medicines',     COUNT(*) FROM dbo.Medicines
UNION ALL SELECT 'Prescriptions', COUNT(*) FROM dbo.Prescriptions
UNION ALL SELECT 'Sales',         COUNT(*) FROM dbo.Sales
UNION ALL SELECT 'SaleItems',     COUNT(*) FROM dbo.SaleItems;
GO
