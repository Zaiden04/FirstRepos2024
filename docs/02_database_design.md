# Database design - PharmacyDB

The database `PharmacyDB` (SQL Server, schema `dbo`) stores the data of a pharmacy: the staff
and their login accounts, the customers, the medicines with their categories and suppliers,
the prescriptions written by doctors, and the sales.

It is created by `database/01_create_database.sql` and filled with sample data by
`database/02_seed_data.sql`. Example queries are in `database/03_sample_queries.sql`.

Contents: [1. Tables](#1-the-tables) - [2. Keys](#2-primary-keys-and-foreign-keys) -
[3. Relationships](#3-relationships-and-cardinality) - [4. Normalization](#4-normalization) -
[5. Other constraints](#5-other-constraints-and-indexes) -
[6. Rules checked by the application](#6-rules-checked-by-the-application) - [7. ERD](#7-entity-relationship-diagram-erd)

## 1. The tables

There are 9 tables. Every table has an `INT IDENTITY(1,1)` primary key (SQL Server gives the
next number automatically). In the tables below **NN** means `NOT NULL`.

### 1.1 Employees
The people who work in the pharmacy (manager, pharmacists, technicians, cashiers).
`IsActive` is set to 0 when somebody leaves, because an employee who has recorded sales
cannot be deleted.

| Column | Type | Null | Constraints / meaning |
|---|---|---|---|
| `EmployeeID` | `INT IDENTITY(1,1)` | NN | **Primary key** `PK_Employees` |
| `FirstName` | `NVARCHAR(50)` | NN | |
| `LastName` | `NVARCHAR(50)` | NN | |
| `Gender` | `CHAR(1)` | NN | `CK_Employees_Gender`: `'M'` or `'F'` |
| `Position` | `NVARCHAR(50)` | NN | Manager, Pharmacist, Pharmacy Technician, Cashier |
| `Phone` | `NVARCHAR(20)` | NULL | |
| `Email` | `NVARCHAR(100)` | NULL | Unique when filled in: filtered unique index `UQ_Employees_Email` |
| `HireDate` | `DATE` | NN | |
| `Salary` | `DECIMAL(10,2)` | NN | `CK_Employees_Salary`: `>= 0` |
| `IsActive` | `BIT` | NN | Default 1 (`DF_Employees_IsActive`) |

### 1.2 Users
The login accounts of the application. Only the **hash** of the password is stored
(PBKDF2, never the password itself).

| Column | Type | Null | Constraints / meaning |
|---|---|---|---|
| `UserID` | `INT IDENTITY(1,1)` | NN | **Primary key** `PK_Users` |
| `Username` | `NVARCHAR(50)` | NN | `UQ_Users_Username`: unique |
| `PasswordHash` | `NVARCHAR(200)` | NN | Format `PBKDF2$100000$<salt>$<hash>` |
| `Role` | `NVARCHAR(10)` | NN | `CK_Users_Role`: `'Admin'` or `'User'` |
| `EmployeeID` | `INT` | NULL | **Foreign key** `FK_Users_Employees` -> `Employees`. Unique when filled in: filtered unique index `UQ_Users_EmployeeID` |
| `IsActive` | `BIT` | NN | Default 1 (`DF_Users_IsActive`) |
| `FailedLoginCount` | `INT` | NN | Default 0; `CK_Users_FailedLoginCount`: `>= 0` |
| `LockedUntil` | `DATETIME2` | NULL | Set after 5 failed logins |
| `LastLoginAt` | `DATETIME2` | NULL | |
| `CreatedAt` | `DATETIME2` | NN | Default `SYSDATETIME()` (`DF_Users_CreatedAt`) |

### 1.3 Customers
The people who buy in the pharmacy and who receive prescriptions. `IsActive` = 0 hides a
customer from the lists without losing the history.

| Column | Type | Null | Constraints / meaning |
|---|---|---|---|
| `CustomerID` | `INT IDENTITY(1,1)` | NN | **Primary key** `PK_Customers` |
| `FirstName` | `NVARCHAR(50)` | NN | |
| `LastName` | `NVARCHAR(50)` | NN | |
| `Phone` | `NVARCHAR(20)` | NN | |
| `Email` | `NVARCHAR(100)` | NULL | |
| `Address` | `NVARCHAR(200)` | NULL | |
| `DateOfBirth` | `DATE` | NULL | |
| `IsActive` | `BIT` | NN | Default 1 (`DF_Customers_IsActive`) |

### 1.4 Categories
The groups of medicines, for example *Pain Relief* or *Antibiotics*.

| Column | Type | Null | Constraints / meaning |
|---|---|---|---|
| `CategoryID` | `INT IDENTITY(1,1)` | NN | **Primary key** `PK_Categories` |
| `CategoryName` | `NVARCHAR(50)` | NN | `UQ_Categories_CategoryName`: unique |
| `Description` | `NVARCHAR(200)` | NULL | |

### 1.5 Suppliers
The companies that deliver the medicines.

| Column | Type | Null | Constraints / meaning |
|---|---|---|---|
| `SupplierID` | `INT IDENTITY(1,1)` | NN | **Primary key** `PK_Suppliers` |
| `SupplierName` | `NVARCHAR(100)` | NN | `UQ_Suppliers_SupplierName`: unique |
| `ContactName` | `NVARCHAR(100)` | NULL | |
| `Phone` | `NVARCHAR(20)` | NN | |
| `Email` | `NVARCHAR(100)` | NULL | |
| `Address` | `NVARCHAR(200)` | NULL | |
| `IsActive` | `BIT` | NN | Default 1 (`DF_Suppliers_IsActive`) |

### 1.6 Medicines
The products. Every medicine belongs to exactly one category and one supplier.
The combination name + strength + dosage form is unique (Amoxil 500 mg Capsule exists only once).

| Column | Type | Null | Constraints / meaning |
|---|---|---|---|
| `MedicineID` | `INT IDENTITY(1,1)` | NN | **Primary key** `PK_Medicines` |
| `MedicineName` | `NVARCHAR(100)` | NN | Part of `UQ_Medicines_Name_Strength_Form` |
| `GenericName` | `NVARCHAR(100)` | NULL | |
| `CategoryID` | `INT` | NN | **Foreign key** `FK_Medicines_Categories` -> `Categories` |
| `SupplierID` | `INT` | NN | **Foreign key** `FK_Medicines_Suppliers` -> `Suppliers` |
| `DosageForm` | `NVARCHAR(30)` | NN | Tablet, Capsule, Syrup, ... Part of `UQ_Medicines_Name_Strength_Form` |
| `Strength` | `NVARCHAR(30)` | NN | 500 mg, 5 mg/ml, ... Part of `UQ_Medicines_Name_Strength_Form` |
| `UnitPrice` | `DECIMAL(10,2)` | NN | `CK_Medicines_UnitPrice`: `>= 0` |
| `QuantityInStock` | `INT` | NN | Default 0; `CK_Medicines_QuantityInStock`: `>= 0` |
| `ReorderLevel` | `INT` | NN | Default 10; `CK_Medicines_ReorderLevel`: `>= 0`. Stock at or below this number = "low stock" |
| `ExpiryDate` | `DATE` | NN | |
| `RequiresPrescription` | `BIT` | NN | Default 0 |
| `ImagePath` | `NVARCHAR(260)` | NULL | File name of an optional picture |
| `IsActive` | `BIT` | NN | Default 1 (`DF_Medicines_IsActive`) |

### 1.7 Prescriptions
A prescription written by a doctor for one customer.

| Column | Type | Null | Constraints / meaning |
|---|---|---|---|
| `PrescriptionID` | `INT IDENTITY(1,1)` | NN | **Primary key** `PK_Prescriptions` |
| `CustomerID` | `INT` | NN | **Foreign key** `FK_Prescriptions_Customers` -> `Customers` |
| `DoctorName` | `NVARCHAR(100)` | NN | |
| `PrescriptionDate` | `DATE` | NN | |
| `Notes` | `NVARCHAR(500)` | NULL | |

### 1.8 Sales
The header of a sale (one receipt).

| Column | Type | Null | Constraints / meaning |
|---|---|---|---|
| `SaleID` | `INT IDENTITY(1,1)` | NN | **Primary key** `PK_Sales` |
| `SaleDate` | `DATETIME2` | NN | Default `SYSDATETIME()` (`DF_Sales_SaleDate`) |
| `CustomerID` | `INT` | NULL | **Foreign key** `FK_Sales_Customers` -> `Customers`. NULL = walk-in customer |
| `EmployeeID` | `INT` | NN | **Foreign key** `FK_Sales_Employees` -> `Employees`: who recorded the sale |
| `PrescriptionID` | `INT` | NULL | **Foreign key** `FK_Sales_Prescriptions` -> `Prescriptions`. Only for prescription sales |
| `PaymentMethod` | `NVARCHAR(10)` | NN | `CK_Sales_PaymentMethod`: `'Cash'`, `'Card'` or `'Insurance'` |
| `TotalAmount` | `DECIMAL(12,2)` | NN | Default 0; `CK_Sales_TotalAmount`: `>= 0` |

### 1.9 SaleItems
The lines of a sale: which medicine, how many, and the unit price **at the moment of the
sale**. A medicine can appear only once per sale.

| Column | Type | Null | Constraints / meaning |
|---|---|---|---|
| `SaleItemID` | `INT IDENTITY(1,1)` | NN | **Primary key** `PK_SaleItems` |
| `SaleID` | `INT` | NN | **Foreign key** `FK_SaleItems_Sales` -> `Sales`, `ON DELETE CASCADE`. Part of `UQ_SaleItems_Sale_Medicine` |
| `MedicineID` | `INT` | NN | **Foreign key** `FK_SaleItems_Medicines` -> `Medicines`. Part of `UQ_SaleItems_Sale_Medicine` |
| `Quantity` | `INT` | NN | `CK_SaleItems_Quantity`: `> 0` |
| `UnitPrice` | `DECIMAL(10,2)` | NN | `CK_SaleItems_UnitPrice`: `>= 0`. Copy of the medicine price when the sale was made |

## 2. Primary keys and foreign keys

| Table | Primary key | Foreign key column | References | NULL allowed | On delete |
|---|---|---|---|---|---|
| Employees | `EmployeeID` | - | - | - | - |
| Users | `UserID` | `EmployeeID` | `Employees(EmployeeID)` | yes | NO ACTION |
| Customers | `CustomerID` | - | - | - | - |
| Categories | `CategoryID` | - | - | - | - |
| Suppliers | `SupplierID` | - | - | - | - |
| Medicines | `MedicineID` | `CategoryID` | `Categories(CategoryID)` | no | NO ACTION |
| | | `SupplierID` | `Suppliers(SupplierID)` | no | NO ACTION |
| Prescriptions | `PrescriptionID` | `CustomerID` | `Customers(CustomerID)` | no | NO ACTION |
| Sales | `SaleID` | `CustomerID` | `Customers(CustomerID)` | yes (walk-in) | NO ACTION |
| | | `EmployeeID` | `Employees(EmployeeID)` | no | NO ACTION |
| | | `PrescriptionID` | `Prescriptions(PrescriptionID)` | yes | NO ACTION |
| SaleItems | `SaleItemID` | `SaleID` | `Sales(SaleID)` | no | **CASCADE** |
| | | `MedicineID` | `Medicines(MedicineID)` | no | NO ACTION |

Constraint names follow one pattern: `PK_Table`, `FK_Child_Parent`, `UQ_Table_Column`,
`CK_Table_Column`, `DF_Table_Column`.

**NO ACTION** means: a row that is still used by another table cannot be deleted. SQL Server
answers with error 547 and the application shows a friendly message instead
(for example "This category cannot be deleted because medicines still belong to it.").
**CASCADE** is used in one place only: deleting a sale also deletes its sale items, because
the lines have no meaning without their sale.

## 3. Relationships and cardinality

How to read the cardinality column: `1` = exactly one, `0..1` = zero or one, `0..N` = zero or more.
"Parent 1 - 0..N Child" means: every child row has exactly one parent, a parent can have any number of children.

| Relationship (foreign key) | Cardinality | Type | Explanation |
|---|---|---|---|
| Employees - Users (`Users.EmployeeID`, nullable, unique when filled) | Employees 0..1 - 0..1 Users | one to one (optional on both sides) | An employee has at most one login account (filtered unique index `UQ_Users_EmployeeID`). An account may also exist without an employee, and an employee without an account. |
| Employees - Sales (`Sales.EmployeeID`, NOT NULL) | Employees 1 - 0..N Sales | one to many | Every sale is recorded by exactly one employee; an employee records many sales. |
| Customers - Prescriptions (`Prescriptions.CustomerID`, NOT NULL) | Customers 1 - 0..N Prescriptions | one to many | A prescription belongs to exactly one customer; a customer can have many prescriptions. |
| Customers - Sales (`Sales.CustomerID`, nullable) | Customers 0..1 - 0..N Sales | one to many (optional) | A sale has one customer or none (walk-in); a customer can have many sales. |
| Prescriptions - Sales (`Sales.PrescriptionID`, nullable) | Prescriptions 0..1 - 0..N Sales | one to many (optional) | A sale can use one prescription. The application requires it when the sale contains a prescription-only medicine, and it must be a prescription of the customer of that sale. |
| Categories - Medicines (`Medicines.CategoryID`, NOT NULL) | Categories 1 - 0..N Medicines | one to many | Every medicine is in exactly one category. |
| Suppliers - Medicines (`Medicines.SupplierID`, NOT NULL) | Suppliers 1 - 0..N Medicines | one to many | Every medicine comes from exactly one supplier. |
| Sales - SaleItems (`SaleItems.SaleID`, NOT NULL, CASCADE) | Sales 1 - 0..N SaleItems | one to many | A line belongs to exactly one sale. The database allows a sale without lines; the application never creates one (`SaleRepository.Create` refuses an empty sale). |
| Medicines - SaleItems (`SaleItems.MedicineID`, NOT NULL) | Medicines 1 - 0..N SaleItems | one to many | A medicine can be on many sale lines. |
| **Sales - Medicines** (through `SaleItems`) | Sales 0..N - 0..N Medicines | **many to many** | A sale contains many medicines and a medicine is sold in many sales. A many-to-many relationship cannot be stored directly, so the table **SaleItems** sits in between and turns it into two one-to-many relationships. `UNIQUE (SaleID, MedicineID)` makes sure a medicine is on a sale only once. |

## 4. Normalization

The design is in third normal form (3NF):

- **1NF** - every column holds one value. A sale with several medicines is not stored as a
  list inside the sale; every medicine is its own row in `SaleItems`.
- **2NF** - every table has a single-column primary key and all other columns describe that
  key. For example the quantity belongs to the sale *line*, so it is in `SaleItems`, not in `Sales`.
- **3NF** - facts are stored once, in the table they belong to. A medicine row stores
  `CategoryID` and `SupplierID`, not the category name or the supplier phone; the names are
  read with a JOIN. Changing a supplier's phone number is therefore one UPDATE of one row.

Two columns repeat information on purpose (controlled redundancy):

- **`SaleItems.UnitPrice`** is a copy of `Medicines.UnitPrice` at the moment of the sale.
  It looks like a 3NF violation (the price is already in `Medicines`), but it is a different
  fact: `Medicines.UnitPrice` is the price **today**, `SaleItems.UnitPrice` is the price
  **that was charged**. Without this column, raising the price of Panadol next month would
  silently change the total of every old receipt and every sales report. The copy is taken
  from the database by `SaleRepository.Create` inside the sale's transaction, never from
  what the screen shows.
- **`Sales.TotalAmount`** is the sum of `Quantity * UnitPrice` of its lines. It is calculated
  by the application inside the same transaction that saves the lines, and makes lists and
  reports faster. Query C7 in `database/03_sample_queries.sql` checks that every total still
  equals the sum of its lines.

## 5. Other constraints and indexes

| Kind | Where |
|---|---|
| NOT NULL | All required columns (names, phone of customers and suppliers, prices, dates, ...). |
| UNIQUE | `Users.Username`, `Categories.CategoryName`, `Suppliers.SupplierName`, `Medicines (MedicineName, Strength, DosageForm)`, `SaleItems (SaleID, MedicineID)`, and - only when filled in - `Employees.Email` and `Users.EmployeeID` (filtered unique indexes). |
| CHECK | `Employees.Gender IN ('M','F')`, `Employees.Salary >= 0`, `Users.Role IN ('Admin','User')`, `Users.FailedLoginCount >= 0`, `Medicines.UnitPrice / QuantityInStock / ReorderLevel >= 0`, `Sales.PaymentMethod IN ('Cash','Card','Insurance')`, `Sales.TotalAmount >= 0`, `SaleItems.Quantity > 0`, `SaleItems.UnitPrice >= 0`. |
| DEFAULT | `IsActive = 1`, `QuantityInStock = 0`, `ReorderLevel = 10`, `RequiresPrescription = 0`, `FailedLoginCount = 0`, `SaleDate` and `CreatedAt` = current date and time, `TotalAmount = 0`. |
| Indexes | On the foreign key columns and on the columns used for searching (`Customers.LastName`, `Medicines.ExpiryDate`, `Sales.SaleDate`), so JOINs and searches stay fast. |

## 6. Rules checked by the application

Some rules need more than one table, so they are checked in the C# data layer
(inside a transaction where needed):

- A sale lowers the stock of its medicines; deleting a sale puts the stock back.
- An expired, inactive or out-of-stock medicine cannot be sold.
- A prescription-only medicine can only be sold with a prescription of the same customer.
- A prescription that was used in a sale cannot be moved to another customer.
- There is always at least one administrator who can log in.

## 7. Entity-relationship diagram (ERD)

The diagram below is written in Mermaid. GitHub and Visual Studio Code (Markdown preview)
draw it automatically. `PK` = primary key, `FK` = foreign key, `UK` = unique.

Reading the lines: `||` = exactly one, `|o` / `o|` = zero or one, `o{` = zero or more.
The types are shown without their length (the lengths are in section 1). `Employees.Email` is
marked `UK` because of its filtered unique index; `Users.EmployeeID` is a foreign key that is
also unique when filled in, and the two multi-column unique constraints
(`Medicines`: name + strength + dosage form, `SaleItems`: sale + medicine) cannot be drawn
on a single column, so they are only listed in section 1.

```mermaid
erDiagram
    EMPLOYEES     |o--o| USERS         : "has login account (optional)"
    EMPLOYEES     ||--o{ SALES         : "records"
    CUSTOMERS     ||--o{ PRESCRIPTIONS : "receives"
    CUSTOMERS     |o--o{ SALES         : "buys (optional: walk-in)"
    PRESCRIPTIONS |o--o{ SALES         : "is used in (optional)"
    CATEGORIES    ||--o{ MEDICINES     : "groups"
    SUPPLIERS     ||--o{ MEDICINES     : "delivers"
    SALES         ||--o{ SALEITEMS     : "contains"
    MEDICINES     ||--o{ SALEITEMS     : "is sold in"

    EMPLOYEES {
        int EmployeeID PK
        nvarchar FirstName
        nvarchar LastName
        char Gender
        nvarchar Position
        nvarchar Phone
        nvarchar Email UK
        date HireDate
        decimal Salary
        bit IsActive
    }
    USERS {
        int UserID PK
        nvarchar Username UK
        nvarchar PasswordHash
        nvarchar Role
        int EmployeeID FK
        bit IsActive
        int FailedLoginCount
        datetime2 LockedUntil
        datetime2 LastLoginAt
        datetime2 CreatedAt
    }
    CUSTOMERS {
        int CustomerID PK
        nvarchar FirstName
        nvarchar LastName
        nvarchar Phone
        nvarchar Email
        nvarchar Address
        date DateOfBirth
        bit IsActive
    }
    CATEGORIES {
        int CategoryID PK
        nvarchar CategoryName UK
        nvarchar Description
    }
    SUPPLIERS {
        int SupplierID PK
        nvarchar SupplierName UK
        nvarchar ContactName
        nvarchar Phone
        nvarchar Email
        nvarchar Address
        bit IsActive
    }
    MEDICINES {
        int MedicineID PK
        nvarchar MedicineName
        nvarchar GenericName
        int CategoryID FK
        int SupplierID FK
        nvarchar DosageForm
        nvarchar Strength
        decimal UnitPrice
        int QuantityInStock
        int ReorderLevel
        date ExpiryDate
        bit RequiresPrescription
        nvarchar ImagePath
        bit IsActive
    }
    PRESCRIPTIONS {
        int PrescriptionID PK
        int CustomerID FK
        nvarchar DoctorName
        date PrescriptionDate
        nvarchar Notes
    }
    SALES {
        int SaleID PK
        datetime2 SaleDate
        int CustomerID FK
        int EmployeeID FK
        int PrescriptionID FK
        nvarchar PaymentMethod
        decimal TotalAmount
    }
    SALEITEMS {
        int SaleItemID PK
        int SaleID FK
        int MedicineID FK
        int Quantity
        decimal UnitPrice
    }
```

To get a picture for the report or the slides, you can also let SQL Server Management Studio
draw it: *PharmacyDB > Database Diagrams > New Database Diagram*, add all 9 tables and export
the diagram as an image.

