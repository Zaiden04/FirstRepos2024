# Pharmacy Management System

Business Database Management System for a **pharmacy**, built with
**SQL Server** and **C# Windows Forms** (ADO.NET, .NET 8).

The application lets the pharmacy staff log in, manage medicines, categories, suppliers,
customers, prescriptions and sales, and run reports. An administrator also manages the
employees and the login accounts. All data is stored in the SQL Server database `PharmacyDB`.

> **Status of testing.** The data layer (database, repositories, login rules) is covered by
> automated tests that were run against a real SQL Server. The Windows Forms screens were
> compiled but **could not be run** in the environment where the code was written (no Windows).
> Before the hand-in, run through [`docs/03_testing_checklist.md`](docs/03_testing_checklist.md)
> on Windows and take the screenshots yourselves.

## Contents

1. [Prerequisites](#1-prerequisites)
2. [Setup step by step](#2-setup-step-by-step)
3. [Login accounts](#3-login-accounts)
4. [What Admin and User can do](#4-what-admin-and-user-can-do)
5. [Project structure](#5-project-structure)
6. [Running the automated tests](#6-running-the-automated-tests)
7. [Troubleshooting](#7-troubleshooting)
8. [Documentation for the deliverables](#8-documentation-for-the-deliverables)

## 1. Prerequisites

| Software | Notes |
|---|---|
| Windows 10 or 11 | Windows Forms only runs on Windows. |
| Visual Studio 2022 | Install the workload **".NET desktop development"** (Visual Studio Installer > Modify). |
| .NET 8 SDK | Comes with an up-to-date Visual Studio 2022. Check with `dotnet --version` (must start with `8.`). |
| SQL Server | Any edition: **Express**, **LocalDB** (installed with Visual Studio) or **Developer**. |
| SQL Server Management Studio (SSMS) | To run the SQL scripts and to look at the tables. |

The NuGet package `Microsoft.Data.SqlClient` is downloaded automatically the first time the
solution is built (an internet connection is needed once).

## 2. Setup step by step

### Step 1 - Create the database

1. Start SSMS and connect to your SQL Server. Note the **server name** you typed in the
   connection window (for example `localhost\SQLEXPRESS`); you need it in step 2.
2. *File > Open > File...* and open `database/01_create_database.sql`. Press **F5** (Execute).
   It creates the database `PharmacyDB` and its 9 tables.
3. Open `database/02_seed_data.sql` and press **F5**. It loads the sample data
   (7 employees, 2 login accounts, 15 customers, 8 categories, 7 suppliers, 30 medicines,
   10 prescriptions, 19 sales with 45 sale lines).

Both scripts can be run again at any time. **Warning:** `01` drops and re-creates the tables
and `02` empties them first, so running them again deletes everything you entered.

`database/03_sample_queries.sql` is optional: it contains example SELECT / JOIN / GROUP BY /
INSERT / UPDATE / DELETE statements for the report. Its changes are rolled back at the end.

### Step 2 - Set the connection string

Open `src/PharmacyManagement/appsettings.json`. It contains one setting:

```json
{
  "ConnectionStrings": {
    "PharmacyDB": "Server=localhost\\SQLEXPRESS;Database=PharmacyDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace the value of `"PharmacyDB"` with the line that matches your installation.
Inside JSON a backslash is written **twice** (`\\`).

| Installation | Value to paste |
|---|---|
| SQL Server Express (default of this project) | `"Server=localhost\\SQLEXPRESS;Database=PharmacyDB;Trusted_Connection=True;TrustServerCertificate=True;"` |
| LocalDB (comes with Visual Studio) | `"Server=(localdb)\\MSSQLLocalDB;Database=PharmacyDB;Trusted_Connection=True;TrustServerCertificate=True;"` |
| Default instance (Developer / Standard edition) | `"Server=localhost;Database=PharmacyDB;Trusted_Connection=True;TrustServerCertificate=True;"` |
| SQL Server authentication (user name + password) | `"Server=localhost\\SQLEXPRESS;Database=PharmacyDB;User Id=YOUR_LOGIN;Password=YOUR_PASSWORD;TrustServerCertificate=True;"` |

`Trusted_Connection=True` means "log in to SQL Server with my Windows account".
If you use SQL Server authentication, do not commit your real password to git.

The file is copied next to the `.exe` on every build, so always edit the one in
`src/PharmacyManagement/`, not the copy in `bin/`.

### Step 3 - Run the application

1. Open `PharmacyManagement.sln` in Visual Studio 2022.
2. In Solution Explorer right-click the project **PharmacyManagement** > *Set as Startup Project*.
3. Press **F5**.
4. The login window appears. Log in with one of the accounts below.

If the database cannot be reached, the program shows a message with the reason and a
**Retry** button instead of the login window: fix `appsettings.json` and rebuild, or start
SQL Server, then click Retry (see [Troubleshooting](#7-troubleshooting)).

### Medicine pictures

Six seeded medicines (Panadol, Brufen, Voltaren, Amoxil, Vitamin C, Strepsils) come with a
sample picture, so the picture box in the Medicines form shows something right away.
A picture you add with **Browse...** is copied into the `Images` folder next to the `.exe`
(`bin/Debug/...`), which is **not** in git: it stays on your own computer.
To share a picture with the team, put the file in `src/PharmacyManagement/Images/` and commit it.

## 3. Login accounts

| Username | Password | Role | Linked employee |
|---|---|---|---|
| `admin` | `Admin@123` | Admin | Karim Mansour (Manager) |
| `user` | `User@123` | User | Sara Haddad (Pharmacist) |

> **Change both passwords after the first login** (Dashboard > *Change Password*).
> These default passwords are written in this public README, so they protect nothing.

- Passwords are never stored. The `Users` table only contains a salted PBKDF2 hash
  (`PBKDF2$100000$<salt>$<hash>`, see `Security/PasswordHasher.cs`).
- A password needs at least 8 characters with at least one letter and one digit.
- After **5 wrong passwords in a row** the account is locked for **5 minutes**. An
  administrator can unlock it earlier in *User Accounts* (button **Unlock Account**).
  The same limit applies to the "current password" box of *Change Password*.
- An account cannot log in when it is switched off (*Active* unticked in *User Accounts*) or
  when its linked employee is made inactive in *Employees*.

## 4. What Admin and User can do

| Feature | Admin | User |
|---|---|---|
| Log in, change own password, log out | Yes | Yes |
| Dashboard (counters, low-stock list) | Yes | Yes |
| Medicines, Categories, Suppliers: view, search, add, update | Yes | Yes |
| Customers, Prescriptions: view, search, add, update | Yes | Yes |
| Sales: create a sale, view and search sales, update the header of a sale | Yes | Yes |
| Reports and CSV export | Yes | Yes |
| "Search everything" report includes employees | Yes | No |
| **Delete** a medicine, category, supplier, customer, prescription or sale | Yes | **No** |
| **Employees** form (add, update, delete) | Yes | **No** |
| **User Accounts** form (add, update, delete, reset password, unlock) | Yes | **No** |

The roles are enforced in two places:

1. **In the user interface** - for a User the Delete buttons and the *Administration* box of
   the dashboard (Employees, User Accounts) are hidden.
2. **In the code** - every delete handler and every handler of the two admin forms starts
   with `Session.RequireAdmin()`, which throws an `UnauthorizedAccessException` for a
   non-admin. A hidden button is therefore not the only protection.

Extra safety rules for administrators (checked in `Data/UserRepository.cs` and
`Data/EmployeeRepository.cs`): you cannot delete the account you are logged in with, and the
last active administrator can never be deleted, deactivated or turned into a User.

## 5. Project structure

```
PharmacyManagement.sln
README.md
database/
    01_create_database.sql      creates PharmacyDB: 9 tables, keys, constraints, indexes
    02_seed_data.sql            sample data (can be run again)
    03_sample_queries.sql       example SELECT / JOIN / GROUP BY / INSERT / UPDATE / DELETE
docs/
    01_project_documentation.md business description, requirements, forms, controls
    02_database_design.md       tables, keys, relationships, normalization, ERD
    03_testing_checklist.md     manual test script + list of automated tests
    04_presentation_outline.md  slides, live demo order, challenges
src/PharmacyManagement/
    Program.cs                  start: connection check, login, dashboard, global error handlers
    appsettings.json            the connection string
    Data/                       Db.cs (ADO.NET helper) + one repository per table: ALL SQL is here
    Models/                     one simple class per table (Medicine, Customer, Sale, ...)
    Security/                   PasswordHasher.cs, AuthService.cs (login rules), Session.cs (roles)
    Helpers/                    UiHelper.cs (messages, error handling), Validator.cs (input checks),
                                MedicineImageStore.cs (pictures), LogoPainter.cs (logo drawing)
    Forms/                      every window: XxxForm.cs (code) + XxxForm.Designer.cs (controls)
    Images/                     sample medicine pictures
tests/PharmacyManagement.Tests/ automated tests (xunit) for the database, repositories and login
```

How a click travels through the layers, using "Add medicine" as the example:

`MedicinesForm.btnAdd_Click` (Forms) -> checks the input with `Validator` (Helpers) ->
builds a `Medicine` object (Models) -> `MedicineRepository.Insert` (Data) -> `Db.Scalar`
runs the parameterized `INSERT` with `SqlConnection` + `SqlCommand` -> the form reloads the
`DataGridView` from `MedicineRepository.Search`. Any error is caught in the form and shown
by `UiHelper.HandleException`.

The forms never contain SQL, and the `Data/`, `Models/` and `Security/` folders never use
Windows Forms. That is what makes it possible to test them without the user interface.

## 6. Running the automated tests

The tests are optional for running the application, but useful for the "Testing and
Validation" deliverable.

> **Warning: the tests write to the database they are pointed at.** They insert, update and
> delete rows (test employees, medicines, sales, accounts...). Never point them at the
> database you use for your demo. Use a **separate test database**.

1. Create a test database. Easiest way: open `01_create_database.sql` in SSMS, use
   *Edit > Find and Replace > Quick Replace* to replace `PharmacyDB` with `PharmacyDB_Test`
   everywhere, execute it, and do the same with `02_seed_data.sql`. **Do not save** the
   changed scripts.
2. Open a terminal in the repository folder and set the environment variable
   `PHARMACY_TEST_CONN` to the connection string of that test database, then run the tests.
   On a command line the backslash is written once.

   PowerShell:

   ```powershell
   $env:PHARMACY_TEST_CONN = "Server=localhost\SQLEXPRESS;Database=PharmacyDB_Test;Trusted_Connection=True;TrustServerCertificate=True;"
   dotnet test tests/PharmacyManagement.Tests
   ```

   Command Prompt (cmd):

   ```bat
   set PHARMACY_TEST_CONN=Server=localhost\SQLEXPRESS;Database=PharmacyDB_Test;Trusted_Connection=True;TrustServerCertificate=True;
   dotnet test tests/PharmacyManagement.Tests
   ```

If `PHARMACY_TEST_CONN` is not set, the database tests fail immediately with the message
*"The database tests need the environment variable PHARMACY_TEST_CONN..."*.
In Visual Studio's Test Explorer the variable must be set **before** Visual Studio is started.

What the tests cover is listed at the end of `docs/03_testing_checklist.md`.

## 7. Troubleshooting

| Problem | What to do |
|---|---|
| **"Could not connect to the PharmacyDB database"** at start-up | 1. Is SQL Server running? Open *Services* (`services.msc`) and start *SQL Server (SQLEXPRESS)* (or your instance name). For LocalDB run `sqllocaldb start MSSQLLocalDB`. 2. Is the server name in `appsettings.json` exactly the one you use in SSMS? 3. Did you write the backslash twice (`\\`) in the JSON file? The message shows the full path of the settings file that was read and the technical details. |
| **"Cannot open database "PharmacyDB" requested by the login"** | The database does not exist on that server. Run `01_create_database.sql` and `02_seed_data.sql` on the **same** server that the connection string names. |
| **"Login failed for user ..."** (from SQL Server, in the connection message) | With `Trusted_Connection=True` your Windows account needs access to the server: use the same Windows user that can connect in SSMS. With `User Id=...;Password=...` check the name and password, and that *SQL Server and Windows Authentication mode* is enabled (SSMS > server > Properties > Security). |
| **"The certificate chain was issued by an authority that is not trusted"** | Add `TrustServerCertificate=True;` to the connection string (all examples above have it). The SQL client encrypts the connection by default and a local SQL Server only has a self-signed certificate. |
| **"The settings file was not found"** or **"The connection string "PharmacyDB" is missing"** | `appsettings.json` must sit next to the `.exe` and contain `ConnectionStrings` > `PharmacyDB`. Rebuild the project; check that the JSON is valid (quotes, commas, braces). |
| **"Invalid username or password."** | Usernames: `admin`, `user`. Passwords are case sensitive (`Admin@123`, `User@123`). If you changed and forgot a password, log in with an administrator account and use *User Accounts > Reset Password*. |
| **"This account is locked. Try again in N minutes."** | 5 wrong passwords were typed. Wait 5 minutes, or let an administrator select the account in *User Accounts* and click **Unlock Account**. If the only administrator is locked and you cannot wait, run in SSMS: `UPDATE dbo.Users SET FailedLoginCount = 0, LockedUntil = NULL WHERE Username = N'admin';` |
| **"This account is deactivated."** | The account, or the employee it is linked to, is inactive. An administrator ticks *Active* again in *User Accounts* or *Employees*. |
| I want the original sample data back | Run `02_seed_data.sql` again (this also restores the two default accounts and passwords). |
| The form designer does not open a form | Build the solution first (*Build > Rebuild Solution*), then open the form again. |
| Build error about `net8.0-windows` or missing workload | Install the *.NET desktop development* workload and the .NET 8 SDK (see [Prerequisites](#1-prerequisites)). |

## 8. Documentation for the deliverables

| File | Use it for |
|---|---|
| [`docs/01_project_documentation.md`](docs/01_project_documentation.md) | Deliverable 1: business description, requirements, proposed system, functionality form by form, where each required GUI component and connectivity requirement is implemented. |
| [`docs/02_database_design.md`](docs/02_database_design.md) | Database design: tables, columns, constraints, keys, relationships, normalization, ERD. |
| [`database/`](database/) | Database implementation: the three SQL scripts. |
| [`docs/03_testing_checklist.md`](docs/03_testing_checklist.md) | Deliverable 4: the manual test script to follow on Windows, with the screenshots to take. |
| [`docs/04_presentation_outline.md`](docs/04_presentation_outline.md) | Deliverable 5: slides, live-demo order, challenges and solutions. |
