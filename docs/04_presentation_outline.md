# Presentation outline - Pharmacy Management System

**Deliverable 5.** Slide-by-slide outline that follows the 7 points the assignment asks for,
a suggested order for the live demonstration, and the "challenges and how we solved them"
section.

Suggested length: 15 - 20 minutes (about 12 slides + the live demo). Every group member must
present a part and be able to explain the database and the code. A possible split for four
members is given per slide (**A**, **B**, **C**, **D**) - change it to fit your group.

> Reminder: the screenshots in the slides have to be taken by you on Windows while running
> [`03_testing_checklist.md`](03_testing_checklist.md). The application was not run in the
> environment where the code was written, so rehearse the whole demo at least once.

---

## Part 1 - Slides

### Slide 1 - Title
- "Pharmacy Management System - SQL Server and C# Windows Forms"
- Course, group number, names of the members, date.

### Slide 2 - The assigned business (point 1) - **A**
- A community pharmacy: buys medicines from suppliers, keeps stock, sells at the counter.
- Some medicines need a prescription from a doctor.
- Problems without a system: stock not updated after a sale, expired products sold,
  duplicates, prescription medicines sold without a prescription, no overview of sales.
- Source: `docs/01_project_documentation.md`, section 1.

### Slide 3 - Objectives and requirements (point 1) - **A**
- One relational database with integrity rules.
- CRUD for every business entity through the GUI.
- Automatic stock, pharmacy rules (expiry, prescription), search / filters / reports.
- Login with two roles: Admin (everything) and User (no delete, no Employees, no User Accounts).
- Show the Admin / User table from the README (section 4).

### Slide 4 - Database design: the ERD (point 2) - **B**
- Picture of the ERD (render the Mermaid diagram of `docs/02_database_design.md`, or use the
  SSMS database diagram).
- 9 tables: Employees, Users, Customers, Categories, Suppliers, Medicines, Prescriptions,
  Sales, SaleItems.
- Say one sentence per table.

### Slide 5 - Keys, relationships, constraints (point 2) - **B**
- Every table has an `INT IDENTITY` primary key.
- 9 foreign keys; one-to-many everywhere, e.g. Categories 1 - N Medicines.
- Many-to-many Sales - Medicines is resolved by `SaleItems`.
- `NOT NULL`, `UNIQUE` (username, category name, supplier name, medicine name + strength +
  form), `CHECK` (price >= 0, quantity > 0, role, payment method, gender), `DEFAULT`.
- Only `SaleItems -> Sales` uses `ON DELETE CASCADE`; all others block the delete (error 547).

### Slide 6 - Normalization and SQL scripts (point 2) - **B**
- 1NF / 2NF / 3NF in one sentence each (section 4 of the design document).
- Why `SaleItems.UnitPrice` is stored: the price on an old receipt must not change.
- Scripts: `01_create_database.sql`, `02_seed_data.sql`, `03_sample_queries.sql`.
- Show one JOIN query from `03_sample_queries.sql` (B5 joins 5 tables) and its result in SSMS.

### Slide 7 - Structure of the C# application (point 3) - **C**
- The layer diagram: Forms -> Helpers / Security -> Data -> SQL Server, with Models.
- `Forms/` 12 forms (`XxxForm.cs` + `XxxForm.Designer.cs`), no SQL inside.
- `Data/` `Db.cs` + one repository per table: all SQL.
- `Models/` simple classes. `Security/` login, hashing, session. `Helpers/` messages, validation.
- Follow one click: `MedicinesForm.btnAdd_Click` -> `Validator` -> `Medicine` object ->
  `MedicineRepository.Insert` -> `Db.Scalar` -> grid reloaded.

### Slide 8 - Database connectivity with ADO.NET (point 4) - **C**
- Connection string in `appsettings.json`, read by `Db.ConnectionString`.
- Show the code of `Db.Query` (about 10 lines): `SqlConnection`, `SqlCommand`, parameters,
  `SqlDataAdapter.Fill` -> `DataTable` -> `DataGridView.DataSource`.
- Show `MedicineRepository.GetById`: `SqlDataReader` -> `Medicine` object.
- `Db.P("@Name", value)`: every value is a parameter - no SQL injection.
- Start-up check `Db.TestConnection` in `Program.cs`.

### Slide 9 - Required GUI components (point 3) - **C**
- Table of the 10 components and where they are used
  (`docs/01_project_documentation.md`, section 6).
- Screenshot of the Medicines form with arrows: TextBox, ComboBox, CheckBox, RadioButton,
  GroupBox, PictureBox, DataGridView, Buttons. ListBox: Categories form or dashboard.

### Slide 10 - Live demonstration (points 4, 5, 6) - **D** drives, others explain
- Only a title slide with the demo steps (see Part 2). Switch to the application.

### Slide 11 - Security: login, roles, passwords - **D**
- PBKDF2 hash with salt; show the `PasswordHash` column in SSMS.
- Lockout after 5 wrong passwords for 5 minutes.
- Roles enforced twice: hidden buttons + `Session.RequireAdmin()` in the code.

### Slide 12 - Testing - **A**
- Manual test script: `docs/03_testing_checklist.md` (your filled-in results and screenshots).
- Automated tests: 298 tests of the database, repositories and login rules
  (`tests/PharmacyManagement.Tests`), run with `dotnet test`. Show your own screenshot of the result.
- Be honest about what is tested how: the forms are tested by hand, the data layer automatically.

### Slide 13 - Challenges and solutions (point 7) - everyone, one challenge each
- See Part 3. Pick the 4 - 5 you understand best; one slide or one line each.

### Slide 14 - Conclusion
- What the system can do; what you learned (relational design, ADO.NET, event-driven GUI).
- Possible extensions: purchase orders to suppliers, printing a receipt, batch numbers with
  their own expiry dates, an audit log of who changed what.
- Questions.

---

## Part 2 - Suggested live-demo order

Preparation (before the presentation):

- Run `database/02_seed_data.sql` so the data and passwords are in the known state.
- Start SQL Server, open SSMS with a query window on `PharmacyDB`, start the application once.
- Have these queries ready in SSMS:
  `SELECT * FROM dbo.Customers ORDER BY CustomerID DESC;`
  `SELECT MedicineName, QuantityInStock FROM dbo.Medicines WHERE MedicineName = N'Panadol';`
  `SELECT TOP 1 * FROM dbo.Sales ORDER BY SaleID DESC;`
  `SELECT * FROM dbo.SaleItems WHERE SaleID = (SELECT MAX(SaleID) FROM dbo.Sales);`
  `SELECT Username, PasswordHash, Role, FailedLoginCount, LockedUntil FROM dbo.Users;`
- Increase the font size of SSMS and use a screen resolution the projector can show.

| Step | What to do | What to say | Assignment point |
|---|---|---|---|
| 1 | Show `appsettings.json` and `Db.cs` for 20 seconds, then start the program. | "The connection string is here; `Db.Open` creates the `SqlConnection`. At start-up the program tests the connection." | 4 Connectivity |
| 2 | Log in as `admin` / `Admin@123`. Show the dashboard counters and the low-stock ListBox. | "These numbers come from SELECT COUNT queries; the ListBox from a WHERE on stock <= reorder level." | 4, Read |
| 3 | **Customers**: add a new customer. Run the Customers query in SSMS. | "INSERT with parameters; the new row is in SQL Server." | 5 Create |
| 4 | **Medicines**: show the grid (category and supplier names, coloured rows). Click Panadol: fields, CheckBoxes and picture are filled. | "The grid is a JOIN of three tables. Selecting a row calls `GetById` with a `SqlDataReader`." | 5 Read |
| 5 | Change the price of a medicine, **Update**. Show it in SSMS. | "UPDATE ... WHERE MedicineID = @MedicineID." | 5 Update |
| 6 | **Sales**: new sale for a registered customer with 2 Panadol and one other medicine, **Complete sale**. In SSMS: the new `Sales` row, its `SaleItems`, and the lower stock of Panadol. | "One transaction: insert the sale, insert the lines, lower the stock. All or nothing." | 5 Create, relationships |
| 7 | **Sales**: select that sale, **Delete sale**: show the confirmation, confirm. In SSMS: sale and lines are gone, the stock is back. | "Confirmation before delete. The lines are removed by ON DELETE CASCADE and the stock is restored in the same transaction." | 5 Delete |
| 8 | **Categories**: try to delete `Pain Relief`. | "A foreign key blocks this (error 547). The program catches it and explains the reason instead of crashing." | 5 Delete, FK restriction |
| 9 | **Medicines**: search `pan`; filter by category; RadioButton *Low stock*; CheckBox *Expiring within 60 days*. | "All filters go into one parameterized query." | 6 Search and filter |
| 10 | **Customers**: **Add** with empty fields; then an invalid phone; then an invalid e-mail. | "Validation happens before the database is used; the cursor jumps to the wrong field." | 6 Validation |
| 11 | **Sales**: try to sell a prescription medicine (for example Amoxil) to a walk-in customer. | "A business rule that needs three tables, checked in the form and again inside the transaction." | 6 Validation |
| 12 | **Reports**: run *Sales per category* and *Low stock*; mention CSV export. | "GROUP BY and SUM over four tables." | Read, JOINs |
| 13 | **Logout**. Log in as `user` / `User@123`: no Administration box, no Delete buttons. | "The User role can add and update but not delete. The code also calls `Session.RequireAdmin()`." | Roles |
| 14 | If there is time: type a wrong password 5 times for a test account, show the lock message and `LockedUntil` in SSMS. Show the `PasswordHash` column. | "Passwords are stored as salted PBKDF2 hashes; brute force is slowed down by the lockout." | Security |

Tips:

- Use a **test account** for step 14, not `admin`, or you lock yourselves out for 5 minutes.
- If something fails during the demo, the message box that appears is itself a demonstration
  of the exception handling: read it out and continue.
- Keep a backup: screenshots of every step in the slides, in case the projector PC has no
  SQL Server.

---

## Part 3 - Challenges and how we solved them

These are the real technical difficulties in this code base. For each one: the problem, the
solution, and where to show it in the code.

### 1. A sale changes three tables - what if it fails half-way?

- **Problem.** Completing a sale inserts one row in `Sales`, several rows in `SaleItems` and
  lowers `QuantityInStock` in `Medicines`. If the program stopped after the second step, the
  receipt would exist but the stock would be wrong. Two cashiers selling the last box at the
  same moment could also both succeed.
- **Solution.** `SaleRepository.Create` runs everything in one `SqlTransaction`. Each
  medicine row is first read with `WITH (UPDLOCK, ROWLOCK)` so nobody else can sell the same
  stock until the transaction ends; the rows are always locked in the order of their id so
  two sales cannot block each other forever. The stock, the expiry date and the price are
  checked on the locked row. On any error the `catch` block rolls back and nothing is
  changed. Deleting a sale (`SaleRepository.Delete`) puts the stock back in the same way.
- **Detail worth mentioning.** The price is taken from the database inside the transaction,
  not from the screen, and is copied into `SaleItems.UnitPrice`.
- **Related problem.** Editing a medicine while a sale lowers its stock would overwrite the
  new stock with the old number. `MedicineRepository.Update(medicine, originalStock)` only
  updates when the stock is still the value that was loaded, otherwise it asks the user to
  reload.
- **Show.** `Data/SaleRepository.cs` (`Create`, `LockAndCheckMedicine`, `Delete`);
  test `Create_with_insufficient_stock_throws_and_rolls_back_everything`.

### 2. Deleting a record that other records depend on

- **Problem.** Deleting a category that still has medicines, or a customer who has sales,
  would leave rows that point to nothing. SQL Server refuses such a delete with error 547,
  and an unhandled `SqlException` would close the program.
- **Solution.** The foreign keys are `NO ACTION` on purpose (only `SaleItems -> Sales`
  cascades). Every Delete button asks for confirmation, then the form catches the
  `SqlException`, recognises number 547 with `Db.IsForeignKeyViolation` and shows a message
  that explains why and what to do instead (untick *Active*). That is why Employees, Users,
  Customers, Suppliers and Medicines have an `IsActive` column: records with history are
  switched off, not deleted.
- **Detail worth mentioning.** Error 547 is also used for CHECK constraints.
  `UiHelper.GetFriendlyMessage` tells the two apart by the constraint name in the message
  (`CK_...` or `FK_...`), which is why every constraint has an explicit name.
- **Show.** `Forms/CategoriesForm.cs` (`btnDelete_Click`), `Helpers/UiHelper.cs`
  (`GetFriendlyMessage`), `Data/Db.cs` (`IsForeignKeyViolation`).

### 3. Storing passwords safely and stopping password guessing

- **Problem.** Passwords in plain text can be read by anyone who opens the table. A simple
  hash can be attacked with pre-computed tables. A login form without a limit can be tried
  thousands of times.
- **Solution.** `PasswordHasher` uses PBKDF2 (SHA-256, 100 000 iterations) with a random
  16-byte salt per password and stores `PBKDF2$100000$<salt>$<hash>`. Verification compares
  in constant time (`CryptographicOperations.FixedTimeEquals`). `AuthService.Login` counts
  failures in `Users.FailedLoginCount`; the fifth failure sets `LockedUntil` to five minutes
  ahead, and a locked account is refused even with the correct password. The clock of the
  SQL Server (`SYSDATETIME()`) is used, so all computers agree on the time.
- **Details worth mentioning.** A wrong username and a wrong password give the same message
  ("Invalid username or password."), so the form does not reveal which usernames exist;
  unknown usernames are counted in memory and get the same "locked" answer. The same limit
  protects the "current password" box of *Change Password*. An administrator can unlock an
  account or reset a password, but can never read one.
- **Honest limit.** The counter for unknown usernames lives in memory and is empty again
  after a restart of the program (written in the comments of `AuthService.cs`).
- **Show.** `Security/PasswordHasher.cs`, `Security/AuthService.cs`,
  `UserRepository.RegisterFailedLogin`; the `Users` table in SSMS.

### 4. Enforcing the roles - a hidden button is not security

- **Problem.** A User must not delete records or open Employees / User Accounts. Only hiding
  the buttons is weak: if a button is shown by mistake after a change in the designer, the
  operation would simply run.
- **Solution.** Two layers. The forms hide the controls (`btnDelete.Visible = Session.IsAdmin`,
  `grpAdmin.Visible = Session.IsAdmin`), and every protected handler starts with
  `Session.RequireAdmin()`, which throws an `UnauthorizedAccessException` that
  `UiHelper.HandleException` shows as a message. `EmployeesForm` and `UsersForm` call it
  already in their `Load` event.
- **Related problem: locking everybody out.** If the last administrator were deleted,
  deactivated or changed to User, nobody could manage accounts any more.
  `UserRepository.Update` and `UserRepository.Delete` count the administrators who can still
  log in inside a transaction and undo the change when none is left;
  `EmployeeRepository.Update` does the same when an employee is made inactive. You also
  cannot delete the account you are logged in with.
- **Show.** `Security/Session.cs`, `Forms/CustomersForm.cs` (`btnDelete_Click`),
  `Forms/MainDashboardForm.cs` (`ApplyRolePermissions`), `Data/UserRepository.cs`.

### 5. Search with many optional filters - without building SQL from user input

- **Problem.** The Medicines search has a text, a category, a stock filter, an expiry filter
  and two CheckBoxes, all optional. The easy way is to glue pieces of SQL together with the
  typed text - exactly what makes SQL injection possible.
- **Solution.** The SQL text is a constant. Each condition has the form "filter switched off
  **or** row matches": `(@CategoryID IS NULL OR m.CategoryID = @CategoryID)`,
  `(@Text = '' OR m.MedicineName LIKE @Pattern ...)`. All values are `SqlParameter`s created
  with `Db.P`. Parameters that can be NULL get an explicit type (`SqlDbType.Int`).
- **Detail worth mentioning.** For `LIKE`, the characters `%`, `_` and `[` typed by the user
  are escaped by `Db.LikePattern`, so searching for "100%" finds the text "100%" and not
  everything.
- **Show.** `Data/MedicineRepository.cs` (`Search`), `Data/Db.cs` (`P`, `LikePattern`);
  tests `A_sql_injection_attempt_in_the_search_text_is_just_text` and
  `Sql_injection_text_is_treated_as_a_normal_username`.

### 6. Business rules that need more than one table

- **Problem.** "A prescription-only medicine may only be sold with a prescription of the same
  customer" cannot be written as a simple CHECK constraint: it involves `Medicines`,
  `Prescriptions`, `Customers` and `Sales`.
- **Solution.** The rule is checked in C# inside the sale's transaction
  (`CheckPrescription` in `SaleRepository`) and reported with a `BusinessRuleException`
  whose message is written for the end user. The form checks the same rule earlier
  (`ValidateNewSale`) only to give faster feedback; the repository check is the one that
  counts. The same exception type is used for "not enough stock", "medicine is expired" and
  "insurance needs a registered customer".
- **Show.** `Data/SaleRepository.cs`, `Data/BusinessRuleException.cs`,
  `Forms/SalesForm.cs` (`ValidateNewSale`).

### 7. Keeping the forms small and the code testable

- **Problem.** With all SQL in the event handlers, the forms become very long, the same
  query is copied to several places, and nothing can be tested without clicking.
- **Solution.** Layers: the forms only validate, call a repository and show the result. All
  SQL is in `Data/`, all login rules in `Security/`, and these folders do not use Windows
  Forms. Because of that, the test project can compile them directly and test them against
  a real database (298 automated tests).
- **Show.** The folder structure; `tests/PharmacyManagement.Tests/PharmacyManagement.Tests.csproj`.

### 8. Smaller practical problems

- **Numbers and regional settings.** "2,50" and "2.50" mean different things on different
  Windows installations. `Validator.TryParseDecimal` accepts only the decimal sign of the
  computer and refuses thousands separators, so a price cannot silently become 100 times
  too high.
- **Errors nobody caught.** `Program.cs` installs `Application.ThreadException` and
  `AppDomain.CurrentDomain.UnhandledException` handlers, and checks the database connection
  before the login form is shown, with a Retry button.
- **Pictures.** Only the file name is stored in `Medicines.ImagePath`; the file itself is
  checked (type, maximum 5 MB) and copied by `Helpers/MedicineImageStore.cs`. A missing or
  damaged file simply shows no picture.
- **Development environment.** The code was written and compiled in an environment without
  Windows, so the forms could not be started there. The data layer was verified with
  automated tests instead, and the complete GUI test script was run by the group on Windows
  afterwards. *(Say this only after you have really done it - and add here the problems you
  found and fixed while doing it; those are your own challenges.)*

### Questions the professor may ask - prepare an answer

1. Why is `SaleItems` needed? (Many-to-many between Sales and Medicines.)
2. What happens if I delete a customer who has sales? Where is that handled in the code?
3. What is a parameterized query and why does it prevent SQL injection? Show one.
4. What is the difference between `SqlDataReader` and `SqlDataAdapter`? Where do you use each?
5. What does `SCOPE_IDENTITY()` return and why do you need it? (The id of the row just inserted.)
6. What is a transaction? What would go wrong in a sale without it?
7. Why do you store a hash and a salt instead of the password?
8. How does the program know whether the logged-in user is an administrator? (`Session.IsAdmin`.)
9. Which constraint stops a negative price? (`CK_Medicines_UnitPrice`, plus the Validator.)
10. Why does `Medicines` store `CategoryID` and not the category name? (3NF, one place to change.)
