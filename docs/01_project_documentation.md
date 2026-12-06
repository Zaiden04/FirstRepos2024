# Project documentation - Pharmacy Management System

**Deliverable 1.** Business Database Management System using SQL Server and C# Windows Forms.
Assigned business: **a pharmacy**.

> Fill in before hand-in: course, group number, names of the group members, professor, date.

Contents

1. [Business description and project objectives](#1-business-description-and-project-objectives)
2. [Business requirements](#2-business-requirements)
3. [Description of the proposed system](#3-description-of-the-proposed-system)
4. [Database design and ERD](#4-database-design-and-erd)
5. [Functionality of the application, form by form](#5-functionality-of-the-application-form-by-form)
6. [Where each required GUI component is used](#6-where-each-required-gui-component-is-used)
7. [Where each connectivity requirement is demonstrated](#7-where-each-connectivity-requirement-is-demonstrated)
8. [Status of testing](#8-status-of-testing)

---

## 1. Business description and project objectives

### 1.1 The business

The business is a community pharmacy (called "City Pharmacy" in the sample data). It buys
medicines from several wholesale suppliers, keeps them in stock and sells them to customers
at the counter. Some medicines can be sold freely; others may only be sold when the customer
shows a prescription written by a doctor. The staff consists of a manager, pharmacists,
pharmacy technicians and cashiers.

Every day the pharmacy has to answer questions such as:

- Which medicines do we have, what do they cost and how many are left?
- Which medicines are almost out of stock and which supplier do we call to reorder them?
- Which medicines are expired or will expire soon? (They must not be sold.)
- Who is this customer, what did he or she buy before, and which prescriptions exist?
- What was sold today, by which employee, and how was it paid?

On paper or in separate spreadsheets these questions are slow to answer and mistakes are
easy: the stock is not lowered after a sale, a medicine is entered twice, an expired product
is sold, or a prescription medicine is sold without a prescription.

### 1.2 Objectives of the project

1. Store all pharmacy data in **one relational SQL Server database** with primary keys,
   foreign keys and integrity constraints, so the data stays consistent.
2. Give the staff a **Windows application** in which they can create, read, update and delete
   the records without writing SQL.
3. Keep the **stock correct automatically**: a sale lowers the stock, cancelling a sale puts
   it back.
4. **Enforce the business rules** of a pharmacy: no sale of expired or out-of-stock medicines,
   and no sale of a prescription-only medicine without a prescription of that customer.
5. **Protect the data** with a login, two roles (Admin and User), hashed passwords and an
   account lockout.
6. Provide **search, filters and reports** (low stock, expiring medicines, sales per day,
   per employee, per category, ...).

## 2. Business requirements

### 2.1 Functional requirements

| No. | Requirement | Where it is implemented |
|---|---|---|
| F1 | Staff must log in with a username and password. | `LoginForm`, `Security/AuthService.cs` |
| F2 | There are two roles. An **Admin** can do everything. A **User** can add, view, search and update day-to-day records but cannot delete, and cannot open Employees or User Accounts. | `Security/Session.cs`, all forms |
| F3 | Manage medicines: name, generic name, category, supplier, dosage form, strength, price, stock, reorder level, expiry date, prescription flag, picture. | `MedicinesForm`, `Data/MedicineRepository.cs` |
| F4 | Manage medicine categories and see which medicines are in a category. | `CategoriesForm`, `Data/CategoryRepository.cs` |
| F5 | Manage suppliers and see which medicines a supplier delivers. | `SuppliersForm`, `Data/SupplierRepository.cs` |
| F6 | Manage customers and see the purchase history of a customer. | `CustomersForm`, `Data/CustomerRepository.cs` |
| F7 | Record prescriptions (customer, doctor, date, notes). | `PrescriptionsForm`, `Data/PrescriptionRepository.cs` |
| F8 | Record a sale with one or more medicines for a registered or a walk-in customer, paid by cash, card or insurance. | `SalesForm`, `Data/SaleRepository.cs` |
| F9 | A sale lowers the stock; deleting a sale restores it. | `SaleRepository.Create`, `SaleRepository.Delete` |
| F10 | An expired, inactive or out-of-stock medicine cannot be sold. | `SaleRepository.Create` |
| F11 | A prescription-only medicine can only be sold with a prescription of the same customer. | `SaleRepository.Create`, `SaleRepository.UpdateHeader` |
| F12 | Payment by insurance needs a registered customer. | `SaleRepository` (`CheckPaymentMethod`) |
| F13 | Every list can be searched and filtered. | *Search* box of every management form |
| F14 | Lists show names instead of id numbers (category name, supplier name, customer name, employee name). | JOINs in the repositories |
| F15 | Reports: sales list, sales per day / employee / category, top selling medicines, customer purchases, prescription sales, low stock, expiring, expired, inventory value, search everything. Export to CSV. | `ReportsForm`, `Data/ReportRepository.cs`, `Data/CsvExporter.cs` |
| F16 | Admin manages employees. | `EmployeesForm`, `Data/EmployeeRepository.cs` |
| F17 | Admin manages login accounts: create, change role, deactivate, reset password, unlock. | `UsersForm`, `Data/UserRepository.cs` |
| F18 | Every user can change his or her own password. | `ChangePasswordForm`, `AuthService.ChangePassword` |
| F19 | The dashboard shows the number of medicines and customers, the sales of today and the medicines that are low on stock. | `MainDashboardForm`, `Data/DashboardRepository.cs` |

### 2.2 Data and integrity requirements

| No. | Requirement | How |
|---|---|---|
| D1 | No duplicate usernames, category names, supplier names, or medicines (name + strength + dosage form). | `UNIQUE` constraints |
| D2 | Prices, salaries, stock and reorder levels are never negative; a sale quantity is at least 1. | `CHECK` constraints + validation in the forms |
| D3 | Gender, role and payment method only accept the allowed values. | `CHECK` constraints + RadioButtons / ComboBoxes |
| D4 | A record that is still used elsewhere cannot be deleted (a category with medicines, a customer with sales, ...). | Foreign keys with `NO ACTION`; the application shows a friendly message |
| D5 | Records with history are switched off instead of deleted. | `IsActive` column on Employees, Users, Customers, Suppliers, Medicines |
| D6 | Old receipts do not change when a price changes. | `SaleItems.UnitPrice` stores the price at the moment of the sale |

### 2.3 Security requirements

| No. | Requirement | How |
|---|---|---|
| S1 | Passwords are never stored or shown. | PBKDF2 hash with a random salt (`Security/PasswordHasher.cs`) |
| S2 | A password has at least 8 characters with a letter and a digit. | `AuthService.IsPasswordValid` |
| S3 | 5 wrong passwords lock the account for 5 minutes. | `AuthService.Login`, `UserRepository.RegisterFailedLogin` |
| S4 | The login form does not reveal which usernames exist. | Same message "Invalid username or password." for both cases |
| S5 | User input can never change a SQL statement (SQL injection). | Every SQL statement uses parameters (`Db.P`) |
| S6 | There is always at least one administrator who can log in. | Checks in `UserRepository.Update`, `UserRepository.Delete`, `EmployeeRepository.Update` |

### 2.4 Usability and reliability requirements

- All forms have the same layout: details on the left, buttons Add / Update / Delete / Clear,
  a search box with filters, and a grid.
- Wrong or missing input is reported before anything is sent to the database, and the cursor
  is placed in the field that has to be corrected.
- Every action answers with a clear message (success, warning or error).
- An error never closes the program: every event handler has a `try/catch`, and
  `Program.cs` installs global handlers for anything that is missed.

## 3. Description of the proposed system

### 3.1 Overview

The system is a desktop application for Windows written in **C# (.NET 8, Windows Forms)**.
It stores its data in a **Microsoft SQL Server** database called `PharmacyDB` and talks to it
with **ADO.NET** (`Microsoft.Data.SqlClient`). No ORM or other framework is used: every SQL
statement is written out in the repository classes so it can be read and explained.

### 3.2 Architecture

```
Forms/      (what the user sees: 12 forms, event handlers)
   |  uses
Helpers/    (UiHelper: messages + error handling, Validator: input checks,
   |         MedicineImageStore: picture files, LogoPainter)
   |
Security/   (AuthService: login rules, PasswordHasher, Session: who is logged in + role)
   |
Data/       (Db: connection + helpers, one Repository class per table: ALL SQL)
   |
Models/     (plain classes: Medicine, Customer, Sale, SaleItem, ...)
   |
SQL Server  (PharmacyDB: 9 tables)
```

- A **form** never contains SQL. It validates the input, builds a model object and calls a
  repository.
- A **repository** (for example `MedicineRepository`) has the methods `GetAll`, `Search`,
  `GetById`, `Insert`, `Update`, `Delete`. Lists are returned as a `DataTable` (filled by a
  `SqlDataAdapter`) and bound to a `DataGridView`. A single record is read with a
  `SqlDataReader` and returned as a model object.
- **`Db.cs`** is the only place that opens connections. It reads the connection string from
  `appsettings.json` and offers `Query`, `Execute`, `Scalar`, `Open` and `P` (parameter).
- Errors travel upwards: repositories throw (`SqlException`, or `BusinessRuleException` for
  a broken business rule); the form catches and calls `UiHelper.HandleException`, which
  turns the error into a readable message.

### 3.3 Users of the system

| Role | Who | Rights |
|---|---|---|
| Admin | Manager | Everything, including delete, Employees and User Accounts. |
| User | Pharmacist, technician, cashier | Add, view, search and update medicines, categories, suppliers, customers, prescriptions and sales; reports. No delete, no Employees, no User Accounts. |

The rights are enforced twice: the buttons are hidden in the user interface **and** the code
calls `Session.RequireAdmin()` before the operation runs.

### 3.4 Start of the program (`Program.cs`)

1. The global error handlers are installed.
2. `Db.TestConnection` checks that the database can be reached. If not, a message explains
   what to check (with a Retry button) instead of a crash.
3. `LoginForm` is shown. After a successful login `MainDashboardForm` opens.
4. *Log out* returns to the login form; closing the dashboard ends the program.

## 4. Database design and ERD

The complete design - every table with its columns, data types and constraints, the primary
and foreign keys, the relationships with their cardinality, the normalization discussion and
the ERD - is in **[`02_database_design.md`](02_database_design.md)**.

Summary:

| Table | Purpose | Related to |
|---|---|---|
| `Employees` | Staff of the pharmacy | Users, Sales |
| `Users` | Login accounts (hash, role, lockout fields) | Employees |
| `Customers` | People who buy and receive prescriptions | Prescriptions, Sales |
| `Categories` | Groups of medicines | Medicines |
| `Suppliers` | Companies that deliver medicines | Medicines |
| `Medicines` | Products with price, stock, expiry date | Categories, Suppliers, SaleItems |
| `Prescriptions` | Prescription of a doctor for a customer | Customers, Sales |
| `Sales` | Header of a sale (receipt) | Customers, Employees, Prescriptions, SaleItems |
| `SaleItems` | Lines of a sale; resolves the many-to-many relationship Sales - Medicines | Sales, Medicines |

The scripts are in the `database` folder: `01_create_database.sql` (CREATE TABLE, keys,
constraints, indexes), `02_seed_data.sql` (INSERT sample data) and `03_sample_queries.sql`
(SELECT with WHERE, JOINs over up to 5 tables, GROUP BY / HAVING, INSERT, UPDATE, DELETE and
a foreign-key violation, all rolled back at the end).

## 5. Functionality of the application, form by form

All forms are in `src/PharmacyManagement/Forms/` as `XxxForm.cs` (code) and
`XxxForm.Designer.cs` (controls). Every form uses **Labels** for the field names and hints;
they are not repeated in each table below.

### 5.1 LoginForm - "Login - Pharmacy Management System"

Purpose: only known staff can use the system.

| Control | Name | Why |
|---|---|---|
| TextBox | `txtUsername`, `txtPassword` | Enter the credentials. The password box hides the characters. |
| CheckBox | `chkShowPassword` | Shows / hides the typed password. |
| Button | `btnLogin`, `btnExit` | Log in or leave the program. |
| PictureBox | `picLogo` | Shows the pharmacy cross logo (drawn by `Helpers/LogoPainter.cs`). |
| Label | `lblStatus` | Shows the result, e.g. "Invalid username or password." |

How it works: empty fields are refused before the database is used. `AuthService.Login`
looks up the user, checks the lock, verifies the password hash, counts a failure or registers
the successful login. On success `Session.Login` stores the user and the dashboard opens.

### 5.2 MainDashboardForm - "Pharmacy Management System"

Purpose: the navigation form and a quick overview of the business.

| Control | Name | Why |
|---|---|---|
| GroupBox | `grpNavigation` | Buttons to the day-to-day sections. |
| Button | `btnMedicines`, `btnCategories`, `btnSuppliers`, `btnCustomers`, `btnPrescriptions`, `btnSales`, `btnReports` | Open the section. |
| GroupBox | `grpAdmin` | Administration box, **visible for administrators only**. |
| Button | `btnEmployees`, `btnUsers` | Open Employees / User Accounts. The handlers also call `Session.RequireAdmin()`. |
| GroupBox | `grpSummary` | "Today at a glance": counters read from the database. |
| ListBox | `lstLowStock` | Lists every medicine at or below its reorder level, e.g. "Augmentin 1 g — 6 / 15" (stock / reorder level). |
| Button | `btnRefresh` | Reads the counters and the list again. |
| GroupBox | `grpAccount` | Shows who is logged in (username, role, employee). |
| Button | `btnChangePassword`, `btnLogout` | Change the own password; log out (asks for confirmation). |
| PictureBox | `picLogo` | Logo in the header. |

Data: `DashboardRepository.CountMedicines`, `CountCustomers`, `CountSalesToday`,
`TotalSalesToday`, `GetLowStockMedicines`.

### 5.3 MedicinesForm - "Medicines"

Purpose: full management of the products. This form uses the most kinds of controls.

| Control | Name | Why |
|---|---|---|
| GroupBox | `grpDetails`, `grpPicture`, `grpSearch` | Group the inputs, the picture and the search filters. |
| TextBox | `txtMedicineName`, `txtGenericName`, `txtStrength`, `txtUnitPrice` | Text and price input. |
| ComboBox | `cboCategory`, `cboSupplier` | Filled from the tables `Categories` and `Suppliers`; the user picks a **name**, the form saves the **id** (foreign key). |
| ComboBox | `cboDosageForm` | Fixed list (`Medicine.DosageForms`). |
| NumericUpDown | `nudQuantity`, `nudReorderLevel` | Stock and reorder level: only whole numbers that are zero or more can be entered. |
| DateTimePicker | `dtpExpiry` | Expiry date. |
| CheckBox | `chkRequiresPrescription`, `chkActive` | The two BIT columns `RequiresPrescription` and `IsActive`. |
| PictureBox | `picMedicine` | Shows the picture whose file name is stored in `Medicines.ImagePath`. |
| Button | `btnBrowse`, `btnRemoveImage` | Choose a picture file (checked and copied by `Helpers/MedicineImageStore.cs`) or remove it. |
| Button | `btnAdd`, `btnUpdate`, `btnDelete`, `btnClear` | CRUD. Delete is hidden for the User role. |
| TextBox | `txtSearch` | Search in medicine name and generic name. |
| ComboBox | `cboCategoryFilter` | Filter on one category. |
| RadioButton | `rbStockAll`, `rbLowStock`, `rbOutOfStock` | Mutually exclusive stock filter. |
| CheckBox | `chkExpiringSoon`, `chkPrescriptionOnly`, `chkActiveOnly` | Extra filters: expiring within 60 days, prescription-only, hide inactive. |
| Button | `btnSearch`, `btnReset` | Run / clear the search. |
| DataGridView | `dgvMedicines` | The result, with category **name** and supplier **name** (JOIN). Expired rows are light red, low-stock rows light yellow. |

How it works:

- **Read**: `MedicineRepository.Search` builds the list with all filters in one parameterized
  query. Selecting a row calls `MedicineRepository.GetById` and fills every input, the
  CheckBoxes and the PictureBox.
- **Create / Update**: the input is checked with `Validator` (required fields, maximum
  length, valid price with at most 2 decimals, ComboBoxes selected). A duplicate
  (same name + strength + dosage form) is reported as a friendly message.
- **Update and stock**: the update only succeeds when the stock in the database is still the
  value that was loaded (`MedicineRepository.Update(medicine, originalStock)`); otherwise a
  message asks to reload, so a sale made in the meantime is not overwritten.
- **Delete** (Admin): confirmation first. If the medicine appears in a sale, SQL Server
  refuses (error 547) and the form advises to untick *Active* instead.

### 5.4 CategoriesForm - "Medicine Categories"

| Control | Name | Why |
|---|---|---|
| ListBox | `lstCategories` | All categories, bound to `CategoryRepository.GetLookup()`. Clicking a name selects the category - the ListBox is a second way to pick a record. |
| TextBox | `txtCategoryName`, `txtDescription` | Details. |
| Button | `btnAdd`, `btnUpdate`, `btnDelete`, `btnClear` | CRUD. Delete is hidden for the User role. |
| TextBox + ComboBox | `txtSearch`, `cboUsageFilter` | Search by text; filter "All categories / With medicines / Without medicines". |
| DataGridView | `dgvCategories` | Categories with the number of medicines in each. |
| DataGridView | `dgvMedicines` | The medicines of the selected category (`MedicineRepository.GetByCategory`) - shows the relationship Categories - Medicines. |
| GroupBox | `grpCategories`, `grpDetails`, `grpSearch` | Layout. |

Deleting a category that still has medicines is refused with: "This category cannot be
deleted because medicines still belong to it."

### 5.5 SuppliersForm - "Suppliers"

| Control | Name | Why |
|---|---|---|
| TextBox | `txtSupplierName`, `txtContactName`, `txtPhone`, `txtEmail`, `txtAddress` | Details. Phone is required and checked; e-mail is optional but must be valid. |
| CheckBox | `chkActive` | Column `IsActive`. |
| ListBox | `lstMedicines` | The medicines this supplier delivers, e.g. "Panadol 500 mg  -  Pain Relief  -  180 in stock" (`SupplierRepository.GetMedicines`). |
| Button | `btnAdd`, `btnUpdate`, `btnDelete`, `btnClear` | CRUD. Delete is hidden for the User role. |
| TextBox + ComboBox + CheckBox | `txtSearch`, `cboFilter`, `chkActiveOnly` | Search; "All suppliers / With medicines / Without medicines"; hide inactive. |
| DataGridView | `dgvSuppliers` | The list. |
| GroupBox | `grpDetails`, `grpMedicines`, `grpSearch` | Layout. |

A duplicate supplier name is detected before saving (`SupplierRepository.NameExists`).

### 5.6 CustomersForm - "Customers"

| Control | Name | Why |
|---|---|---|
| TextBox | `txtFirstName`, `txtLastName`, `txtPhone`, `txtEmail`, `txtAddress` | Details. |
| DateTimePicker | `dtpDateOfBirth` | Optional date of birth. |
| CheckBox | `chkActive` | Column `IsActive`. |
| Button | `btnAdd`, `btnUpdate`, `btnDelete`, `btnClear` | CRUD. Delete is hidden for the User role; a label explains why. |
| TextBox + ComboBox + CheckBox | `txtSearch`, `cboFilter`, `chkActiveOnly` | Search; "All customers / With purchases / Without purchases"; hide inactive. |
| DataGridView | `dgvCustomers` | The list. |
| DataGridView | `dgvHistory` | Purchase history of the selected customer: date, medicine, quantity, unit price, line total (`CustomerRepository.GetPurchaseHistory`, a JOIN of Sales, SaleItems and Medicines). |
| GroupBox | `grpDetails`, `grpSearch`, `grpHistory` | Layout. |

### 5.7 PrescriptionsForm - "Prescriptions"

| Control | Name | Why |
|---|---|---|
| ComboBox | `cboCustomer` | The customer the prescription belongs to (foreign key `CustomerID`). |
| TextBox | `txtDoctorName`, `txtNotes` | Doctor and notes. |
| DateTimePicker | `dtpPrescriptionDate` | Date of the prescription. |
| Button | `btnAdd`, `btnUpdate`, `btnDelete`, `btnClear` | CRUD. Delete is hidden for the User role. |
| TextBox + ComboBox | `txtSearch`, `cboCustomerFilter` | Search by text; filter on one customer. |
| CheckBox + DateTimePicker | `chkDateRange`, `dtpFrom`, `dtpTo` | Ticking the box switches the date filter on. |
| DataGridView | `dgvPrescriptions` | The list with the customer **name** (JOIN). |
| GroupBox | `grpDetails`, `grpSearch` | Layout. |

Rule: the customer of a prescription that was already used in a sale cannot be changed
(`PrescriptionRepository.Update`).

### 5.8 SalesForm - "Sales"

Purpose: the transaction form. It has three parts.

**New sale (`grpNewSale`)**

| Control | Name | Why |
|---|---|---|
| ComboBox | `cboCustomer` | Registered customer or "Walk-in customer". |
| ComboBox | `cboPrescription` | The prescriptions of the chosen customer (`PrescriptionRepository.GetLookupForCustomer`) or "(none)". |
| ComboBox | `cboEmployee` | Who makes the sale. Preselected and locked when the logged-in account is linked to an employee. |
| RadioButton | `rbCash`, `rbCard`, `rbInsurance` | Payment method - exactly one. |
| ComboBox + NumericUpDown | `cboMedicine`, `nudQuantity` | Medicine to add (only sellable ones: `MedicineRepository.GetSellableLookup`) and the quantity. |
| Button | `btnAddItem`, `btnRemoveItem` | Put a line in the cart / take it out. |
| DataGridView | `dgvCart` | The cart (a `DataTable` in memory) with the running total. |
| Button | `btnCompleteSale`, `btnClearSale` | Save the sale / empty the cart. |

**Sales history (`grpHistory`)**

| Control | Name | Why |
|---|---|---|
| TextBox | `txtSearch` | Search in customer, employee, medicine name or sale number. |
| ComboBox | `cboPaymentFilter` | "All payments / Cash / Card / Insurance". |
| CheckBox | `chkDateRange` (+ `dtpFrom`, `dtpTo`), `chkMySales` | Date filter; only the sales of the logged-in employee. |
| Button | `btnSearch`, `btnReset` | Run / clear the search. |
| DataGridView | `dgvSales` | Sales with customer **name** and employee **name** (JOIN; LEFT JOIN for walk-in sales). |

**Selected sale (`grpEditSale`)**

| Control | Name | Why |
|---|---|---|
| DataGridView | `dgvSaleItems` | The lines of the selected sale (`SaleRepository.GetItems`). |
| ComboBox | `cboEditCustomer`, `cboEditPrescription`, `cboEditPayment` | Change the header of the sale. |
| Button | `btnUpdateSale` | Saves the header (`SaleRepository.UpdateHeader`). The lines of a completed sale are not edited. |
| Button | `btnDeleteSale` | Admin only: deletes the sale and puts the stock back (`SaleRepository.Delete`). |

How "Complete Sale" works: the form sends only the medicine ids and quantities.
`SaleRepository.Create` then does everything in **one transaction**: it locks and checks each
medicine (active, not expired, enough stock), takes the current price from the database,
checks the prescription rule, inserts the `Sales` row and the `SaleItems` rows and lowers
`Medicines.QuantityInStock`. If any step fails, everything is rolled back.

### 5.9 ReportsForm - "Reports and Search"

| Control | Name | Why |
|---|---|---|
| ListBox | `lstReports` | The 12 available reports. Selecting one shows its explanation and enables only the filters it uses; a double-click runs it. |
| ComboBox | `cboPeriod` | Quick period (Today, Last 7 days, Last 30 days, This month, ...) that fills the two dates. |
| DateTimePicker | `dtpFrom`, `dtpTo` | Period of the sales reports. |
| NumericUpDown | `nudTopN`, `nudWithinDays` | "Top N" for the best sellers; number of days for "Expiring medicines". |
| TextBox | `txtSearch` | Text for "Search everything". |
| Button | `btnRun`, `btnExport`, `btnClose` | Run the report; export the result to a CSV file (`Data/CsvExporter.cs`); close. |
| DataGridView | `dgvResults` | The result of the report. |
| GroupBox | `grpReports`, `grpFilters` | Layout. |

The reports (all in `Data/ReportRepository.cs`): Sales list, Sales summary per day, Sales per
employee, Sales per category, Top selling medicines, Customer purchases, Prescription sales,
Low stock, Expiring medicines, Expired medicines, Inventory value, Search everything.
"Search everything" returns employees only for an administrator.

### 5.10 EmployeesForm - "Employees" (Admin only)

| Control | Name | Why |
|---|---|---|
| TextBox | `txtFirstName`, `txtLastName`, `txtPhone`, `txtEmail`, `txtSalary` | Details. |
| RadioButton | `rbMale`, `rbFemale` | Column `Gender` (`'M'` / `'F'`). |
| ComboBox | `cboPosition` | Manager, Pharmacist, Pharmacy Technician, Cashier (`Employee.Positions`). |
| DateTimePicker | `dtpHireDate` | Hire date. |
| CheckBox | `chkActive` | Column `IsActive`. |
| Button | `btnAdd`, `btnUpdate`, `btnDelete`, `btnClear` | CRUD; every handler starts with `Session.RequireAdmin()`. |
| TextBox + ComboBox + CheckBox | `txtSearch`, `cboPositionFilter`, `chkActiveOnly` | Search and filters. |
| DataGridView | `dgvEmployees` | The list. |
| GroupBox | `grpDetails`, `grpSearch` | Layout. |

An employee with sales or a user account cannot be deleted (error 547 -> friendly message);
he or she is made inactive instead. Making an employee inactive also blocks the login of the
linked account, and is refused when it would leave no administrator who can log in.

### 5.11 UsersForm - "User Accounts" (Admin only)

| Control | Name | Why |
|---|---|---|
| TextBox | `txtUsername`, `txtPassword`, `txtConfirmPassword` | Username; password boxes for a new account or a password reset. |
| RadioButton | `rbAdmin`, `rbUser` | Column `Role`. |
| ComboBox | `cboEmployee` | Link to an employee who has no account yet (`UserRepository.GetEmployeesWithoutAccount`). |
| CheckBox | `chkActive` | Column `IsActive`. |
| Button | `btnAdd`, `btnUpdate`, `btnDelete`, `btnClear` | CRUD. |
| Button | `btnResetPassword`, `btnUnlock` | Give a new password (`AuthService.ResetPassword`); remove a lockout (`UserRepository.ClearLockout`). |
| TextBox + ComboBox + CheckBox | `txtSearch`, `cboRoleFilter`, `chkActiveOnly` | Search and filters. |
| DataGridView | `dgvUsers` | Accounts with employee name, last login and "Locked Until". The password hash is not shown. |
| GroupBox | `grpDetails`, `grpSearch` | Layout. |

Safety rules: you cannot delete, deactivate or change the role of the account you are logged
in with, and the last active administrator cannot be removed.

### 5.12 ChangePasswordForm - "Change Password"

| Control | Name | Why |
|---|---|---|
| TextBox | `txtCurrentPassword`, `txtNewPassword`, `txtConfirmPassword` | The three passwords. |
| CheckBox | `chkShowPasswords` | Show / hide the typed text. |
| Button | `btnSave`, `btnCancel` | Save or close. |

`AuthService.ChangePassword` verifies the current password (wrong attempts count towards the
lockout), checks the password policy and stores the new hash.

## 6. Where each required GUI component is used

| No. | Component | Form(s) | What it does there (interaction with the data) |
|---|---|---|---|
| 1 | **Label** | All forms | Field names and instructions. Also live information from the database: `lblStatus` (login result), `lblUser` / `lblEmployee` (who is logged in), `lblMedicinesCount`, `lblCustomersCount`, `lblSalesToday` (dashboard counters), `lblCount` (number of records found), `lblRoleHint` ("Only an administrator can delete ..."). |
| 2 | **TextBox** | All management forms, Login, Change Password | Input of names, phone, e-mail, address, notes, price; the search text of every form. Filled from the selected record, validated, and sent to the database as parameters. |
| 3 | **Button** | All forms | Add (INSERT), Update (UPDATE), Delete (DELETE), Clear, Search, Reset; Login; Complete Sale; Run / Export report; Reset Password; Unlock. Each has a Click event handler. |
| 4 | **ComboBox** | Medicines, Sales, Prescriptions, Employees, Users, Categories, Suppliers, Customers, Reports | Choosing a related record by **name** while the **id** is saved: `cboCategory` and `cboSupplier` (Medicines), `cboCustomer` (Prescriptions, Sales), `cboPrescription`, `cboEmployee`, `cboMedicine` (Sales), `cboEmployee` (Users). Also filters: `cboCategoryFilter`, `cboPositionFilter`, `cboRoleFilter`, `cboPaymentFilter`, `cboFilter`, `cboUsageFilter`, `cboPeriod`. |
| 5 | **DataGridView** | Every management form, Reports | Shows the records from a `DataTable`: `dgvMedicines`, `dgvCategories`, `dgvSuppliers`, `dgvCustomers`, `dgvPrescriptions`, `dgvSales`, `dgvEmployees`, `dgvUsers`, `dgvResults`. Selecting a row loads the record into the inputs. Detail grids show related records: `dgvHistory` (purchases of a customer), `dgvSaleItems` (lines of a sale), `dgvMedicines` in Categories, `dgvCart` (new sale). |
| 6 | **CheckBox** | Medicines, Customers, Suppliers, Employees, Users, Prescriptions, Sales, Login, Change Password | Stores BIT columns: `chkActive` (`IsActive`), `chkRequiresPrescription`. Filters: `chkActiveOnly`, `chkExpiringSoon`, `chkPrescriptionOnly`, `chkDateRange`, `chkMySales`. Option: `chkShowPassword`. |
| 7 | **RadioButton** | Sales, Employees, Users, Medicines | Mutually exclusive values that are saved: `rbCash` / `rbCard` / `rbInsurance` (`Sales.PaymentMethod`), `rbMale` / `rbFemale` (`Employees.Gender`), `rbAdmin` / `rbUser` (`Users.Role`). Mutually exclusive filter: `rbStockAll` / `rbLowStock` / `rbOutOfStock`. |
| 8 | **GroupBox** | All management forms, Dashboard, Reports | Organises related controls: `grpDetails`, `grpSearch`, `grpPicture`, `grpHistory`, `grpNewSale`, `grpEditSale`, `grpNavigation`, `grpAdmin`, `grpSummary`, `grpAccount`, `grpReports`, `grpFilters`. `grpAdmin` is only visible for administrators. It also groups the RadioButtons so only one can be chosen. |
| 9 | **ListBox** | Categories, Suppliers, Dashboard, Reports | `lstCategories`: data-bound list of categories, selecting one loads it. `lstMedicines`: medicines of the selected supplier. `lstLowStock`: medicines below their reorder level. `lstReports`: choose the report to run. |
| 10 | **PictureBox** | Medicines, Login, Dashboard | `picMedicine`: shows the picture of the selected medicine; the file name is read from and saved to `Medicines.ImagePath`. `picLogo`: the pharmacy logo. |

Additional controls that were useful: **DateTimePicker** (dates), **NumericUpDown**
(quantities) and **Panel** (header of Login and Dashboard).

## 7. Where each connectivity requirement is demonstrated

Paths are relative to `src/PharmacyManagement/`.

| No. | Requirement | File(s) | What to show |
|---|---|---|---|
| 1 | Establishing a connection with a connection string | `appsettings.json`, `Data/Db.cs` | `Db.ConnectionString` reads `ConnectionStrings` > `PharmacyDB` from the JSON file; `Db.Open()` creates and opens the `SqlConnection`; `Db.TestConnection` is called by `Program.cs` at start-up. |
| 2 | Executing SQL commands from C# | `Data/Db.cs` | `Db.Query` (SELECT), `Db.Execute` (INSERT / UPDATE / DELETE), `Db.Scalar` (one value, e.g. the new id from `SCOPE_IDENTITY()`). Used by every repository, e.g. `Data/CustomerRepository.cs`. |
| 3 | Using `SqlConnection` and `SqlCommand` | `Data/Db.cs`, `Data/SaleRepository.cs` | The three helpers in `Db.cs`; `SaleRepository.Create` uses them directly together with a `SqlTransaction`. |
| 4 | Using `SqlDataReader` or `SqlDataAdapter` | Both: `Data/Db.cs`, `Data/MedicineRepository.cs` | `SqlDataAdapter.Fill` in `Db.Query` (lists). `SqlDataReader` in every `GetById`, e.g. `MedicineRepository.GetById`, and in `UserRepository.GetByUsername`. |
| 5 | Using `DataTable` and `DataGridView` | `Data/MedicineRepository.cs`, `Forms/MedicinesForm.cs` | `MedicineRepository.Search` returns a `DataTable`; `MedicinesForm.LoadGrid` sets `dgvMedicines.DataSource`. Same pattern in every form. |
| 6 | Event handlers | Every `Forms/XxxForm.cs` | `btnAdd_Click`, `btnUpdate_Click`, `btnDelete_Click`, `btnSearch_Click`, `dgvMedicines_SelectionChanged`, `lstCategories_SelectedIndexChanged`, `cboMedicine_SelectedIndexChanged`, `chkDateRange_CheckedChanged`, `txtSearch_KeyDown`. They are connected in the `Designer.cs` file (`this.btnAdd.Click += ...`). |
| 7 | Parameterized queries | `Data/Db.cs` and every repository | `Db.P("@Name", value)` creates a `SqlParameter`; no user input is ever joined into the SQL text. Good example with optional filters: `MedicineRepository.Search`. `Db.LikePattern` prepares the text for `LIKE`. |
| 8 | Exception handling | `Helpers/UiHelper.cs`, every form, `Program.cs`, `Data/BusinessRuleException.cs` | `try/catch` in every handler -> `UiHelper.HandleException` / `GetFriendlyMessage` (error 547, 2601 / 2627, connection errors). Global handlers `Application_ThreadException` and `CurrentDomain_UnhandledException` in `Program.cs`. Rollback in `SaleRepository`. |
| 9 | Validating input | `Helpers/Validator.cs`, every form | `Validator.Required`, `MaxLength`, `Selected`, `OptionalEmail`, `Phone`, `NonNegativeDecimal`, `NonNegativeInt`; used e.g. in `MedicinesForm.cs` and `CustomersForm.cs` before the repository is called. Password rules in `AuthService.IsPasswordValid`. |
| 10 | Meaningful messages | `Helpers/UiHelper.cs` | `ShowInfo` ("Customer ... was added."), `ShowWarning` ("Phone is required."), `ShowError`, `Confirm` ("Delete customer ...? This cannot be undone."). |

**Code organisation** (not all logic in one form): 12 forms, 13 data classes (repositories, `Db`, `CsvExporter`, `BusinessRuleException`) in
`Data/`, 9 model classes in `Models/`, 3 security classes in `Security/` and 4 helper classes
in `Helpers/`.

## 8. Status of testing

- The **database and the data layer** (repositories, login rules, password hashing, reports,
  CSV export) are covered by automated tests in `tests/PharmacyManagement.Tests`. They were
  run against a real SQL Server 2022 database: 298 tests, all passed.
- The **Windows Forms user interface** was compiled without errors, but it could **not be
  run** in the environment where the code was written (it was not a Windows machine).
  No screenshots exist yet and no manual GUI test has been done.
- The group must therefore run the manual test script in
  [`03_testing_checklist.md`](03_testing_checklist.md) on Windows, take the screenshots
  listed there, and fix or report anything that does not behave as described.
