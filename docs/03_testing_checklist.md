# Testing checklist - Pharmacy Management System

**Deliverable 4 helper.** A manual test script to run on Windows, with the screenshots to
take for the "Testing Evidence".

> **Important - nothing in this file has been executed in the GUI yet.**
> The application was compiled, and the database and data layer were tested automatically
> (see [part C](#part-c---what-the-automated-tests-already-cover)), but the Windows Forms
> screens could not be started in the environment where the code was written.
> The "Expected result" column describes what the code is written to do. **You** must run
> every test on Windows, tick it off, and take the screenshots. If a result differs from the
> expected one, write down what happened - that is a real finding for the "challenges" part
> of the presentation, and something to fix.

## How to use this checklist

1. Start from fresh data: run `database/01_create_database.sql` and then
   `database/02_seed_data.sql` in SSMS. The tests below use names from the sample data.
2. Start the application from Visual Studio (F5).
3. Keep SSMS open next to the application. Many tests end with a **SELECT to run in SSMS**:
   this is the evidence that the change made through the GUI really is in SQL Server.
4. Run the tests **in the given order** (later tests use records created by earlier ones).
5. Screenshots: use `Win + Shift + S`. Save them as `T01_login_admin.png`, `T05_ssms.png`, ...
   so they can be matched to the test numbers in the report. A good CRUD screenshot shows the
   message box **and** the grid behind it.

Result column: write **Pass** or **Fail** plus a remark.

Coverage of the assignment's testing requirements:

| Testing requirement of the assignment | Tests |
|---|---|
| Adding new records | T05, T06, T07, T08, T09, T10, T11, T12 |
| Retrieving existing records | T13, T14 |
| Updating existing records | T15, T16, T17, T18 |
| Deleting records | T19, T20, T21 |
| Searching and filtering records | T22 - T28 |
| Verifying relationships between tables | T29 - T33 |
| Testing invalid and missing input | T34 - T42 |
| Testing foreign key restrictions | T43 - T47 |
| Changes made through the GUI are reflected in SQL Server | every test with a "Verify in SSMS" query, summary in T48 |
| Handling errors without terminating | T49 - T53 |
| Login, roles and lockout (our own extra requirement) | T01 - T04, T54 - T63 |

---

## Part A - Manual test script

### A1. Start-up and login

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T01 | Login as administrator | Start the program. Username `admin`, password `Admin@123`, click **Login**. | The dashboard opens. The *My account* box shows "Logged in as admin (Admin)" and "Employee: Karim Mansour". The box *Administration (Admin only)* with **Employees** and **User Accounts** is visible. | Login form filled in (password hidden); the dashboard for admin. | |
| T02 | Dashboard reads from the database | Look at *Today at a glance*. Click **Refresh**. | Counters for medicines, customers and sales of today are shown. The low-stock ListBox lists medicines at or below their reorder level, for example Voltaren, Augmentin, Centrum, Otrivin, Imodium, Lantus. | Dashboard with counters and low-stock list. | |
| T03 | Show password CheckBox | Log out (**Logout**, confirm). On the login form type a password and tick **Show password**. | The typed text becomes readable; unticking hides it again. | Optional. | |
| T04 | Login with empty fields | Leave both boxes empty, click **Login**. Then fill only the username. | "Please enter your username." and then "Please enter your password." appear on the form. No crash. | Login form with the message. | |

Log in as `admin` again for the next tests.

### A2. Adding new records (Create)

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T05 | Add a customer | Dashboard > **Customers**. Click **Clear**. First name `Test`, last name `Customer`, phone `+961 3 111 222`, e-mail `test.customer@example.com`, address `Test Street 1`. Click **Add**. | Message "Customer Test Customer was added." The customer appears in the grid. **Verify in SSMS:** `SELECT * FROM dbo.Customers WHERE LastName = N'Customer';` returns 1 row. | Message box with the grid; the SSMS result. | |
| T06 | Add a category | **Categories**. Name `Test Category`, description `Created by the test script`. **Add**. | Success message; the category is in the ListBox and in the grid with 0 medicines. **Verify:** `SELECT * FROM dbo.Categories WHERE CategoryName = N'Test Category';` | Form after adding; SSMS result. | |
| T07 | Add a supplier | **Suppliers**. Name `Test Supplier`, contact `Test Contact`, phone `+961 1 222 333`. **Add**. | Success message; supplier in the grid. **Verify:** `SELECT * FROM dbo.Suppliers WHERE SupplierName = N'Test Supplier';` | Form after adding; SSMS result. | |
| T08 | Add a medicine (ComboBoxes, CheckBox, NumericUpDown, PictureBox) | **Medicines**. **Clear**. Name `Testamol`, generic name `Paracetamol`, category `Test Category`, supplier `Test Supplier`, dosage form `Tablet`, strength `500 mg`, unit price `2.50` (use the decimal sign of your Windows), quantity `50`, reorder level `10`, expiry date one year from today, *Requires prescription* not ticked, *Active* ticked. Click **Browse...** and choose any small picture. **Add**. | "Medicine Testamol ... was added." The row shows the category **name** and supplier **name**. The picture is shown in the PictureBox when the row is selected. **Verify:** `SELECT MedicineID, MedicineName, CategoryID, SupplierID, UnitPrice, QuantityInStock, ImagePath FROM dbo.Medicines WHERE MedicineName = N'Testamol';` | Filled-in form with the picture; the success message; SSMS result. | |
| T09 | Add a prescription | **Prescriptions**. Customer `Test Customer`, doctor `Dr. Test`, date today, notes `Test prescription`. **Add**. | Success message; the row shows the customer name. **Verify:** `SELECT p.*, c.FirstName, c.LastName FROM dbo.Prescriptions p JOIN dbo.Customers c ON c.CustomerID = p.CustomerID WHERE p.DoctorName = N'Dr. Test';` | Form after adding; SSMS result. | |
| T10 | Add an employee (RadioButtons) | Dashboard > **Employees**. First name `Test`, last name `Employee`, gender **Female**, position `Cashier`, phone `+961 3 333 444`, e-mail `test.employee@example.com`, hire date today, salary `1000`. **Add**. | "Employee Test Employee was added." **Verify:** `SELECT * FROM dbo.Employees WHERE LastName = N'Employee';` shows `Gender = F`. | Form with the RadioButton selected; SSMS result. | |
| T11 | Add a user account | Dashboard > **User Accounts**. Username `testuser`, password and confirmation `Test@1234`, role **User**, employee `Test Employee`, *Active* ticked. **Add**. | "Account "testuser" was created." **Verify:** `SELECT Username, PasswordHash, Role, EmployeeID FROM dbo.Users WHERE Username = N'testuser';` - the `PasswordHash` starts with `PBKDF2$100000$` and does **not** contain `Test@1234`. | Form after adding; SSMS result showing the hash (evidence that no password is stored). | |
| T12 | Record a sale (transaction, stock) | First note the stock: `SELECT MedicineName, QuantityInStock FROM dbo.Medicines WHERE MedicineName IN (N'Testamol', N'Brufen');` Then Dashboard > **Sales**. In *New sale*: customer `Test Customer`, payment **Card**. Medicine `Testamol 500 mg (Tablet)`, quantity `3`, **Add item**. Medicine `Brufen 400 mg (Tablet)`, quantity `2`, **Add item**. Click **Complete sale**. | The cart shows 2 lines and the total. Message "Sale #N was completed. Items: 2, Total: ..., Payment: Card". The sale appears on top of *Sales history*. **Verify (use the sale number N from the message):** `SELECT * FROM dbo.Sales WHERE SaleID = N;` `SELECT * FROM dbo.SaleItems WHERE SaleID = N;` and run the stock query again: Testamol is 3 lower (47), Brufen is 2 lower. | Cart before completing; the success message; the three SSMS results (sale, items, stock before/after). | |

### A3. Retrieving existing records (Read)

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T13 | Records are shown in a DataGridView | Open **Medicines**. | All medicines are listed with category and supplier names (the *Active only* CheckBox is not ticked at the start, so inactive ones are included). Expired medicines (for example Bepanthen) are light red, low-stock medicines (for example Voltaren) light yellow. A label shows the number of records ("N record(s)"). Compare with `SELECT COUNT(*) FROM dbo.Medicines;` | Medicines form with the full grid. | |
| T14 | Selecting a row fills the input fields | In **Medicines** click the row `Panadol 500 mg`. Then do the same in **Customers** with `Ahmad Sabbagh`. | All TextBoxes, ComboBoxes, the DateTimePicker, NumericUpDowns and CheckBoxes show the values of the row. For Panadol the PictureBox shows its sample picture. For Ahmad Sabbagh the *Purchase history* grid shows his purchases. | Medicines form with Panadol selected (with picture); Customers form with history. | |

### A4. Updating existing records (Update)

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T15 | Update a customer | **Customers**: select `Test Customer`, change the phone to `+961 3 999 888`, **Update**. | "Customer Test Customer was updated." The grid shows the new phone. **Verify:** `SELECT Phone FROM dbo.Customers WHERE LastName = N'Customer';` | Before (row selected, old value), after (message + grid), SSMS result. | |
| T16 | Update a medicine (price and CheckBox) | **Medicines**: select `Testamol`, change the price to `3.00`, tick *Requires prescription*, **Update**. | Success message. **Verify:** `SELECT UnitPrice, RequiresPrescription FROM dbo.Medicines WHERE MedicineName = N'Testamol';` shows `3.00` and `1`. | After the update; SSMS result. | |
| T17 | Old sale keeps the old price | After T16 run: `SELECT si.UnitPrice AS PriceOnReceipt, m.UnitPrice AS PriceNow FROM dbo.SaleItems si JOIN dbo.Medicines m ON m.MedicineID = si.MedicineID WHERE m.MedicineName = N'Testamol';` | `PriceOnReceipt` is still `2.50`, `PriceNow` is `3.00`. This proves why `SaleItems.UnitPrice` is stored. | SSMS result. | |
| T18 | Update the header of a sale | **Sales**: select the sale of T12 in *Sales history*. In *Selected sale* change the payment to `Cash`, click **Update sale**. | "Sale #N was updated." The grid shows Cash. **Verify:** `SELECT PaymentMethod FROM dbo.Sales WHERE SaleID = N;` | After the update; SSMS result. | |

Untick *Requires prescription* for Testamol again and click **Update** before you continue.

### A5. Deleting records (Delete)

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T19 | Confirmation, answer No | **Customers**: make sure *Active only* is not ticked (so inactive customers are shown), select `Joseph Bitar` (a seeded customer without sales), click **Delete**, answer **No**. | The question "Delete customer Joseph Bitar? This cannot be undone." appears. After No the customer is still in the grid. | The confirmation message box. | |
| T20 | Delete a record without dependencies | Same customer, **Delete**, answer **Yes**. | "Customer Joseph Bitar was deleted." The row is gone. **Verify:** `SELECT * FROM dbo.Customers WHERE LastName = N'Bitar';` returns no rows. | Success message; empty SSMS result. | |
| T21 | Delete a sale puts the stock back | **Sales**: select the sale of T12, click **Delete sale**, confirm. | "Sale #N was deleted and the stock was restored." **Verify:** `SELECT * FROM dbo.Sales WHERE SaleID = N;` and `SELECT * FROM dbo.SaleItems WHERE SaleID = N;` return no rows (cascade), and `SELECT MedicineName, QuantityInStock FROM dbo.Medicines WHERE MedicineName IN (N'Testamol', N'Brufen');` shows the stock of before T12 (Testamol 50). | Confirmation; success message; SSMS results. | |

### A6. Searching and filtering

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T22 | Search by text | **Medicines**: type `pan` in the search box, click **Search** (or press Enter). | Only medicines whose name or generic name contains "pan" (Panadol, Panadol Extra, ...). Compare: `SELECT MedicineName, GenericName FROM dbo.Medicines WHERE MedicineName LIKE N'%pan%' OR GenericName LIKE N'%pan%';` | Grid with the search result. | |
| T23 | Filter with a ComboBox | **Medicines**: **Reset**, choose category `Antibiotics`, **Search**. | Only antibiotics are shown. | Grid with the filter. | |
| T24 | Filter with RadioButtons | **Medicines**: **Reset**, choose **Low stock**, **Search**. Then **Out of stock**. | Low stock: only medicines with stock <= reorder level. Out of stock: only medicines with stock 0 (Imodium). | One of the two results. | |
| T25 | Filter with CheckBoxes | **Medicines**: **Reset**, tick **Expiring within 60 days**, **Search**. Then **Reset**, tick **Prescription only**. Then **Reset** and tick **Active only**. | Expiring: medicines that expire in the next 60 days (Aspirin, Cipro, Ferrous Sulfate). Prescription only: only prescription medicines. With *Active only* the inactive Daktarin disappears from the list. | One of the results. | |
| T26 | Combined filters | **Medicines**: search text `a`, category `Pain Relief`, **Low stock**. **Search**. | Only rows that match all three conditions. | Grid with the result. | |
| T27 | Sales history filters | **Sales**: payment filter `Insurance`, **Search**. Then **Reset**, tick the date CheckBox and choose the last 7 days. Then tick **My sales only**. | Each time only the matching sales are listed. | One of the results. | |
| T28 | Reset | In any form after a search click **Reset**. | Search box empty, filters back to default, all records shown again. | Optional. | |

### A7. Relationships between tables

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T29 | Category -> medicines | **Categories**: click `Pain Relief` in the ListBox. | Details are filled and the lower grid lists the medicines of that category. Compare: `SELECT m.MedicineName FROM dbo.Medicines m JOIN dbo.Categories c ON c.CategoryID = m.CategoryID WHERE c.CategoryName = N'Pain Relief';` | Form with ListBox selection and medicines grid; SSMS result. | |
| T30 | Supplier -> medicines | **Suppliers**: select `MedPharm Distribution`. | The ListBox *Medicines supplied by the selected supplier* shows 5 medicines with category and stock. | Form with the ListBox filled. | |
| T31 | Customer -> sales -> medicines | **Customers**: select `Ahmad Sabbagh`. | *Purchase history* lists every medicine he bought with date, quantity and price (JOIN over Sales, SaleItems, Medicines). | Form with the history grid. | |
| T32 | Sale -> lines, names instead of ids | **Sales**: select any sale in *Sales history*. | The history grid shows customer and employee **names** ("Walk-in customer" when there is none). *Selected sale* shows the lines of that sale. | Form with a sale selected. | |
| T33 | Prescription rule links Customers, Prescriptions and Sales | **Sales** > *New sale*: customer `Dana Karam`. Add `Amoxil 500 mg (Capsule)`, quantity 1 (a prescription medicine). Leave prescription on `(none)` and click **Complete sale**. Then choose her prescription in the prescription ComboBox and click **Complete sale** again. | First attempt: warning "The cart contains a prescription-only medicine. Choose the prescription of this customer ...". Nothing is saved. Second attempt: the sale is completed. **Verify:** `SELECT TOP 1 s.SaleID, s.CustomerID, s.PrescriptionID, p.DoctorName FROM dbo.Sales s JOIN dbo.Prescriptions p ON p.PrescriptionID = s.PrescriptionID ORDER BY s.SaleID DESC;` | The warning; the success message; SSMS result. | |

Also take **screenshots of the database itself** for Deliverable 4:

- The 9 tables in the SSMS Object Explorer (*PharmacyDB > Tables*).
- A database diagram: *PharmacyDB > Database Diagrams > New Database Diagram*, add all 9
  tables. It shows the relationships (keys and lines).
- The keys of one table: expand *dbo.Medicines > Keys* and *Constraints*.
- All foreign keys in one result:
  `SELECT fk.name AS ForeignKey, OBJECT_NAME(fk.parent_object_id) AS ChildTable, OBJECT_NAME(fk.referenced_object_id) AS ParentTable, fk.delete_referential_action_desc AS OnDelete FROM sys.foreign_keys fk ORDER BY ChildTable;` (expected: 9 rows, only `FK_SaleItems_Sales` is CASCADE).

### A8. Invalid and missing input

For every test: the warning appears, the cursor goes to the wrong field, and **nothing is
saved**. Check the last point once with a SELECT (for example after T34:
`SELECT COUNT(*) FROM dbo.Customers WHERE FirstName = N'';` returns 0).

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T34 | Required field empty | **Customers**: **Clear**, leave everything empty, **Add**. | "First name is required." | The warning. | |
| T35 | Invalid phone | **Customers**: first name `A`, last name `B`, phone `abc`. **Add**. | "Phone is not a valid phone number. Use digits, spaces, + or - (6 to 15 digits)." | The warning. | |
| T36 | Invalid e-mail | Same, phone `+961 3 123 456`, e-mail `not-an-email`. **Add**. | "E-mail is not a valid e-mail address (example: name@example.com)." | The warning. | |
| T37 | Not a number / negative number | **Medicines**: **Clear**, name `X`, choose category, supplier and dosage form, strength `1 mg`, unit price `abc`. **Add**. Then try `-5`. | "Unit price must be a number that is zero or more, written without thousands separators (example: ...)." | The warning. | |
| T38 | ComboBox not selected | **Medicines**: **Clear**, name `X`, no category. **Add**. | "Please choose a value for Category." | The warning. | |
| T39 | Duplicate value (UNIQUE) | **Categories**: name `Antibiotics` (already exists). **Add**. Also **Medicines**: add `Panadol`, strength `500 mg`, form `Tablet` again. | Warning "A record with the same name or value already exists. Duplicates are not allowed." (or a more specific text of the form). No crash, no second row. **Verify:** `SELECT COUNT(*) FROM dbo.Categories WHERE CategoryName = N'Antibiotics';` returns 1. | The warning; SSMS result. | |
| T40 | Sale: empty cart and too much stock | **Sales**: click **Complete sale** with an empty cart. Then choose `Lantus` (5 in stock), quantity `99`, **Add item**. | "The cart is empty. Add at least one medicine." and "Not enough stock for Lantus ... In stock: 5." | Both warnings. | |
| T41 | Sale: insurance for a walk-in customer | **Sales**: customer `Walk-in customer`, add any non-prescription medicine, payment **Insurance**, **Complete sale**. | "Payment by insurance needs a registered customer. Choose a customer or another payment method." | The warning. | |
| T42 | Weak password / passwords differ | **User Accounts**: username `weak`, password `abc`, same confirmation, **Add**. Then password `Test@1234` with confirmation `Test@9999`. | "The password must have at least 8 characters."; then "The password and the confirmation are not the same." (Also try `abcdefgh`: "The password must contain at least one letter and one digit.") No account is created: `SELECT COUNT(*) FROM dbo.Users WHERE Username = N'weak';` returns 0. | The warnings. | |

### A9. Foreign key restrictions

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T43 | Category with medicines | **Categories**: select `Pain Relief`, **Delete**, confirm. | "This category cannot be deleted because medicines still belong to it. ..." The category is still there. **Verify:** `SELECT * FROM dbo.Categories WHERE CategoryName = N'Pain Relief';` returns 1 row. | The message; SSMS result. | |
| T44 | Supplier with medicines | **Suppliers**: select `MedPharm Distribution`, **Delete**, confirm. | "This supplier cannot be deleted because medicines are linked to it ..." with the advice to untick *Active*. | The message. | |
| T45 | Customer with sales | **Customers**: select `Ahmad Sabbagh`, **Delete**, confirm. | "This customer cannot be deleted because sales or prescriptions are recorded for him or her. ..." | The message. | |
| T46 | Medicine that was sold | **Medicines**: select `Panadol 500 mg`, **Delete**, confirm. | "This medicine cannot be deleted because it appears in sales. ..." | The message. | |
| T47 | Employee with sales / account | **Employees**: select `Sara Haddad`, **Delete**, confirm. | "This employee cannot be deleted because sales or a user account are linked to him or her. ..." | The message. | |

For the report, show the same restriction directly in SQL Server (it must fail with error 547):
`DELETE FROM dbo.Categories WHERE CategoryName = N'Pain Relief';`
Take a screenshot of the red error message in SSMS ("The DELETE statement conflicted with the
REFERENCE constraint "FK_Medicines_Categories" ...").

### A10. Changes are reflected in SQL Server

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T48 | Summary proof | After the tests above run: `SELECT 'Customers' AS TableName, COUNT(*) AS Rows FROM dbo.Customers UNION ALL SELECT 'Categories', COUNT(*) FROM dbo.Categories UNION ALL SELECT 'Suppliers', COUNT(*) FROM dbo.Suppliers UNION ALL SELECT 'Medicines', COUNT(*) FROM dbo.Medicines UNION ALL SELECT 'Prescriptions', COUNT(*) FROM dbo.Prescriptions UNION ALL SELECT 'Employees', COUNT(*) FROM dbo.Employees UNION ALL SELECT 'Users', COUNT(*) FROM dbo.Users UNION ALL SELECT 'Sales', COUNT(*) FROM dbo.Sales;` | Compared with the seed data (15 customers, 8 categories, 7 suppliers, 30 medicines, 10 prescriptions, 7 employees, 2 users, 19 sales): Customers 15 (+1 T05, -1 T20), Categories 9, Suppliers 8, Medicines 31, Prescriptions 11, Employees 8, Users 3, Sales 20 (+1 T12, -1 T21, +1 T33). | SSMS result next to the application. | |

Also check the totals of all sales (query C7 of `database/03_sample_queries.sql`): it must
return no rows, which means every `Sales.TotalAmount` equals the sum of its lines.

### A11. Errors are handled without terminating

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T49 | Database stops while the program runs | Log in and open **Customers**. Stop SQL Server (*Services* > *SQL Server (SQLEXPRESS)* > Stop; for LocalDB: `sqllocaldb stop MSSQLLocalDB`). Click **Search**. | An error message "Could not connect to the database. Check that SQL Server is running ..." (or a database error message with details). The program stays open. Start SQL Server again, click **Search**: it works again. | The error message with the form still open. | |
| T50 | Wrong connection string at start-up | Close the program. In `bin\Debug\net8.0-windows\appsettings.json` change the server name to `localhost\\WRONG`. Start the `.exe` (or F5 after editing the source file). | A message "Could not connect to the PharmacyDB database." with the checklist, the path of the settings file and **Retry / Cancel**. Cancel closes the program normally. Restore the file afterwards. | The message. | |
| T51 | Record deleted by somebody else | In **Categories** add a category `Temp Category` and select it. In SSMS run `DELETE FROM dbo.Categories WHERE CategoryName = N'Temp Category';`. Back in the application (do not search or reset) change the description and click **Update**. | Warning "The category was not found. It may have been deleted by someone else." No crash. | The message. | |
| T52 | SQL injection attempt | **Customers**: search for `' OR 1=1 --`. Login form: username `admin' --`, any password. | The search simply finds nothing (the text is treated as text, not as SQL). The login answers "Invalid username or password." All tables still exist. | Search result; login message. | |
| T53 | Picture that is not a picture | **Medicines**: select a medicine, **Browse...**, in the file dialog type `*.*` and choose a text or other non-image file. | Warning "Please choose a JPG, PNG, BMP or GIF picture." (for a file that has a picture extension but is not a picture: "The file could not be opened as a picture."). No crash. | The warning. | |

### A12. Roles: Admin compared with User

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T54 | Login as User | Log out. Log in with `user` / `User@123`. | Dashboard shows "Logged in as user (User)", employee Sara Haddad. The box *Administration (Admin only)* with Employees and User Accounts is **not visible**. | Dashboard for the User role (put it next to the T01 screenshot). | |
| T55 | User can add and update | As `user`: **Customers** > add `User Made`, phone `+961 3 555 666`. Select it, change the address, **Update**. | Both work with a success message. **Verify:** `SELECT * FROM dbo.Customers WHERE LastName = N'Made';` | Success messages. | |
| T56 | User cannot delete | As `user` open Customers, Medicines, Categories, Suppliers, Prescriptions and Sales. | No **Delete** button is visible (in Sales: no **Delete sale**). Customers, Suppliers, Prescriptions and Sales show the hint "Only an administrator can delete ...". | One form as User and the same form as Admin, side by side. | |
| T57 | User does not see employees in the global search | As `user`: **Reports** > *Search everything* > text `Sara` > **Run report**. Repeat as `admin`. | As User no employee rows are returned; as Admin the employee Sara Haddad is found. | Both results. | |
| T58 | Sale is recorded under the logged-in employee | As `user`: **Sales** > *New sale*. | The employee ComboBox shows Sara Haddad and cannot be changed. | The New sale box. | |
| T59 | Change own password | As `user`: **Change Password**. Wrong current password first; then correct current password `User@123`, new password `Newpass1` twice. Log out and log in with the new password. | Wrong current password: "The current password is not correct." Correct: "Your password has been changed." The old password no longer works, the new one does. **Verify:** `SELECT Username, PasswordHash FROM dbo.Users WHERE Username = N'user';` - the hash changed and is not readable. | The two messages; SSMS result. | |
| T60 | Admin-only management | As `admin`: **User Accounts**: select `testuser`, switch role to **Admin**, **Update**; then back to **User**. Try to delete the account `admin` while logged in as admin. | Role changes are saved (`SELECT Username, Role FROM dbo.Users;`). Deleting your own account is refused: "You cannot delete the account you are logged in with." | The refusal message. | |

Code-level guard: the User role never reaches a delete handler through the interface because
the button is hidden. That `Session.RequireAdmin()` really blocks a non-admin is proven by the
automated test `RequireAdmin_throws_unless_an_admin_is_logged_in` and can be shown in the
code (`Forms/CustomersForm.cs`, method `btnDelete_Click`).

### A13. Lockout

| No. | Test | Steps | Expected result | Screenshot to take | Result |
|---|---|---|---|---|---|
| T61 | Five wrong passwords lock the account | Log out. Username `testuser`, type a wrong password and click **Login** five times. | Attempts 1-4: "Invalid username or password." Attempt 5: "Too many failed attempts. This account is locked. Try again in 5 minutes." **Verify:** `SELECT Username, FailedLoginCount, LockedUntil FROM dbo.Users WHERE Username = N'testuser';` shows 5 and a time about 5 minutes ahead. | The lock message; SSMS result. | |
| T62 | Correct password while locked | Immediately log in as `testuser` with the correct password `Test@1234`. | Still refused: "This account is locked. Try again in N minutes." | The message. | |
| T63 | Administrator unlocks | Log in as `admin` > **User Accounts**. The row of `testuser` shows a value in *Locked Until*. Select it, click **Unlock Account**. Log out and log in as `testuser` with `Test@1234`. | "The account "testuser" is unlocked." The login works. **Verify:** `SELECT FailedLoginCount, LockedUntil, LastLoginAt FROM dbo.Users WHERE Username = N'testuser';` shows 0, NULL and the time of the login. (Alternative without admin: wait 5 minutes.) | Grid with *Locked Until*; unlock message; SSMS result. | |

Other cases worth one screenshot each if time allows: an account with *Active* unticked
cannot log in ("This account is deactivated. Please contact an administrator."), and the
last active administrator cannot be deactivated or changed to the User role.

### A14. Clean up after testing

Run `database/02_seed_data.sql` again to return to the original sample data and the default
passwords before the presentation.

---

## Part B - Screenshot list for Deliverable 4

| Required evidence | Screenshots |
|---|---|
| Main forms of the application | Login (T01), Dashboard as Admin (T01/T02) and as User (T54), Medicines (T13), Categories (T29), Suppliers (T30), Customers (T14), Prescriptions (T09), Sales (T12), Reports (T57 or any report), Employees (T10), User Accounts (T11), Change Password (T59). |
| CRUD operations | Create: T05, T08, T12. Read: T13, T14. Update: T15, T16. Delete: T19, T20, T21. |
| Database tables and relationships | SSMS Object Explorer, database diagram, foreign-key query (section A7), `SELECT` results of T05 - T12. |
| Evidence of successful testing | The filled-in *Result* columns of this file, the SSMS results, the validation and foreign-key messages (T34 - T47), the error handling (T49 - T53), and the output of the automated tests (Part C). |

For the automated tests take a screenshot of the terminal (or of Visual Studio's Test
Explorer) after running `dotnet test tests/PharmacyManagement.Tests` as described in the
README. It ends with a line such as `Passed!  - Failed: 0, Passed: 298, ...`.

---

## Part C - What the automated tests already cover

The project `tests/PharmacyManagement.Tests` (xunit) tests the **database, the repositories
and the security classes** against a real SQL Server database. It does **not** start any
form: buttons, grids, message boxes and the hiding of controls are only covered by the manual
tests above.

Last run in the development environment (SQL Server 2022): **298 tests, 298 passed, 0 failed**.
Run them yourselves on Windows as well (README, section 6) - use a separate test database,
because the tests insert and delete rows.

| Test file | Behaviour covered | Related manual tests |
|---|---|---|
| `SchemaTests.cs` | All 9 tables exist with a primary key; all 9 foreign keys exist; only SaleItems -> Sales cascades; CHECK and UNIQUE constraints reject bad rows (role, payment method, negative price / stock, quantity 0, duplicate category, same medicine twice in a sale); the seed data has enough rows and consistent totals; `Db.P`, `Db.LikePattern`, `Db.TestConnection`. | T39, T43, section A7 |
| `PasswordHasherTests.cs` | Hash format `PBKDF2$100000$salt$hash`; the hash never contains the password; two hashes of the same password differ; wrong password, tampered or malformed hash are rejected without an exception. | T11, T59 |
| `AuthServiceTests.cs` | Seeded `admin` / `user` can log in with the documented passwords; same generic message for wrong password and unknown user; empty input refused; SQL-injection text is an ordinary username; inactive account and account of an inactive employee refused; lock after 5 failures, refusal while locked, login after the lock expired, counter reset after success; unlock; change password (correct, wrong, weak, same, lockout); password policy; create user stores only a hash; reset password; `Session.RequireAdmin` throws for a non-admin. | T01, T04, T42, T52, T54, T59, T61 - T63 |
| `UserRepositoryTests.cs` | Insert / read / update / delete of accounts; update does not change the password; duplicate username refused (by the code and by the database); one employee cannot have two accounts; the last active admin cannot be deleted, deactivated or demoted (also when two admins try at the same moment); you cannot delete your own account; search by text, role, active; "Locked Until" only while the lock is active. | T11, T60 |
| `EmployeeRepositoryTests.cs` | CRUD; delete blocked by foreign key for an employee with an account or with sales; duplicate e-mail, invalid gender and negative salary rejected; search by text, position, active; lookup lists only active employees. | T10, T47 |
| `CustomerRepositoryTests.cs` | CRUD; optional fields stored as NULL; delete blocked when the customer has a sale or a prescription; search by name, phone, e-mail, active, with / without purchases; special characters in the search are plain text; purchase history. | T05, T15, T20, T31, T45, T52 |
| `CategoryRepositoryTests.cs` | CRUD; duplicate name rejected; delete blocked while the category has medicines; medicine count per category; search; injection attempt in the search is plain text. | T06, T29, T39, T43 |
| `SupplierRepositoryTests.cs` | CRUD; duplicate name rejected; `NameExists`; delete blocked when the supplier has a medicine; search with / without medicines; medicines of a supplier. | T07, T30, T44 |
| `MedicineRepositoryTests.cs` | CRUD; duplicate name + strength + form rejected; negative price / stock / reorder level rejected; unknown category or supplier rejected; delete blocked when the medicine was sold; grid shows category and supplier names; every search filter alone and combined; update refused when a sale changed the stock in the meantime; only sellable medicines in the sales lookup. | T08, T16, T22 - T26, T46 |
| `PrescriptionRepositoryTests.cs` | CRUD; unknown customer rejected; a used prescription cannot be moved to another customer; delete blocked when a sale uses the prescription; search by text, customer, date range; prescriptions of a customer. | T09, T33 |
| `SaleRepositoryTests.cs` | A sale saves header and lines and lowers the stock; the price comes from the database; walk-in sale; insufficient stock or a failing statement rolls back everything; expired / inactive medicine, duplicate medicine, empty cart, quantity <= 0, unknown payment method, insurance without customer, inactive employee or customer are refused; all prescription rules; delete restores the stock and removes the lines; header update keeps the rules; search filters; lines of a sale. | T12, T18, T21, T27, T32, T33, T40, T41 |
| `ReportRepositoryTests.cs` | Every report runs and returns its columns; correct sums per day, employee, category, customer; top N; low stock, expiring, expired, inventory value; date limits include both days; "search everything" with and without employees, with SQL text and wildcards; no report exposes salaries; CSV export (quoting, formula protection, UTF-8). | T57 |

Not covered by the automated tests, and therefore only proven by your manual run:
every form and control, the validation messages of `Helpers/Validator.cs`, the error
messages of `Helpers/UiHelper.cs`, the hiding of buttons for the User role, the picture
handling, and the start-up connection check in `Program.cs`.
