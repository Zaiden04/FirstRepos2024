using System.Data;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Models;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// Sales (transactions). The form has two areas:
    ///   - "New sale": build a cart of medicines and complete the sale;
    ///   - "Sales history": search old sales, see their items, change the
    ///     header of a sale, or delete a sale (Admin only, stock is restored).
    /// The form only handles the screen. All SQL, the transaction and the
    /// business rules (stock, prescription, price) are in SaleRepository.
    /// </summary>
    public partial class SalesForm : Form
    {
        // Text of the extra first rows in the ComboBoxes.
        private const string WalkInText = "Walk-in customer";
        private const string NoPrescriptionText = "(none)";

        // The cart: one row per medicine. It is shown in dgvCart.
        private readonly DataTable cart = new DataTable();

        // The medicines that can be sold (with price and stock), shown in cboMedicine.
        private DataTable medicines;

        // Id of the sale shown in the "Selected sale" box. 0 = no sale selected.
        private int selectedSaleId = 0;

        // True while grids / ComboBoxes are being filled from code, so their
        // "changed" events do nothing.
        private bool loading = false;

        public SalesForm()
        {
            InitializeComponent();
        }

        private void SalesForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Regular users can sell and correct a sale, but only an administrator can delete one.
                btnDeleteSale.Visible = Session.IsAdmin;
                lblRoleHint.Text = Session.IsAdmin ? "" : "Only an administrator can delete sales.";

                CreateCartTable();

                LoadCustomerList(cboCustomer, 0);
                LoadPrescriptionList(cboPrescription, null);
                LoadEmployeeList();
                LoadMedicineList();

                cboPaymentFilter.SelectedIndex = 0;     // "All payments"
                dtpFrom.Value = DateTime.Today.AddMonths(-1);
                dtpTo.Value = DateTime.Today;

                // "My sales only" needs an account that is linked to an employee.
                chkMySales.Enabled = Session.CurrentUser != null && Session.CurrentUser.EmployeeID.HasValue;

                LoadSalesGrid();
                ClearSelectedSale();
                ClearNewSale();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the sales form");
                Close();
            }
        }

        // ------------------------------------------------------------------
        // ComboBoxes
        // ------------------------------------------------------------------

        // Fills a customer ComboBox: "Walk-in customer" (id 0) followed by the active
        // customers. includeCustomerId adds one more customer even when inactive
        // (needed to show an old sale).
        private void LoadCustomerList(ComboBox comboBox, int includeCustomerId)
        {
            DataTable customers = CustomerRepository.GetLookup(includeCustomerId);

            DataRow walkIn = customers.NewRow();
            walkIn["CustomerID"] = 0;               // 0 = no customer
            walkIn["FullName"] = WalkInText;
            walkIn["DisplayText"] = WalkInText;
            customers.Rows.InsertAt(walkIn, 0);

            loading = true;
            try
            {
                comboBox.DisplayMember = "DisplayText";
                comboBox.ValueMember = "CustomerID";
                comboBox.DataSource = customers;
                comboBox.SelectedIndex = 0;
            }
            finally
            {
                loading = false;
            }
        }

        // Fills a prescription ComboBox: "(none)" (id 0) followed by the prescriptions
        // of the given customer. Without a customer the list is disabled.
        private void LoadPrescriptionList(ComboBox comboBox, int? customerId)
        {
            DataTable prescriptions;
            if (customerId.HasValue)
            {
                prescriptions = PrescriptionRepository.GetLookupForCustomer(customerId.Value);
            }
            else
            {
                // Walk-in customer: an empty list with the same two columns.
                prescriptions = new DataTable();
                prescriptions.Columns.Add("PrescriptionID", typeof(int));
                prescriptions.Columns.Add("DisplayText", typeof(string));
            }

            DataRow none = prescriptions.NewRow();
            none["PrescriptionID"] = 0;             // 0 = no prescription
            none["DisplayText"] = NoPrescriptionText;
            prescriptions.Rows.InsertAt(none, 0);

            comboBox.DisplayMember = "DisplayText";
            comboBox.ValueMember = "PrescriptionID";
            comboBox.DataSource = prescriptions;
            comboBox.SelectedIndex = 0;
            comboBox.Enabled = customerId.HasValue;
        }

        // The employee who makes the sale. When the logged-in account is linked to an
        // employee, that employee is selected and cannot be changed.
        private void LoadEmployeeList()
        {
            cboEmployee.DisplayMember = "FullName";
            cboEmployee.ValueMember = "EmployeeID";
            cboEmployee.DataSource = EmployeeRepository.GetLookup();
            cboEmployee.SelectedIndex = -1;
            cboEmployee.Enabled = true;

            User user = Session.CurrentUser;
            if (user != null && user.EmployeeID.HasValue)
            {
                cboEmployee.SelectedValue = user.EmployeeID.Value;

                // Locked only when the employee was really found in the list.
                cboEmployee.Enabled = cboEmployee.SelectedIndex < 0;
            }
        }

        // (Re)loads the sellable medicines with their current price and stock.
        // The medicine that was selected stays selected when it is still in the list.
        private void LoadMedicineList()
        {
            int previousId = SelectedId(cboMedicine) ?? 0;

            medicines = MedicineRepository.GetSellableLookup();

            loading = true;
            try
            {
                cboMedicine.DisplayMember = "DisplayName";
                cboMedicine.ValueMember = "MedicineID";
                cboMedicine.DataSource = medicines;
                cboMedicine.SelectedIndex = -1;
                if (previousId != 0)
                {
                    cboMedicine.SelectedValue = previousId;
                }
            }
            finally
            {
                loading = false;
            }

            ShowMedicineInfo();
        }

        // Returns the id selected in a ComboBox, or null when nothing (or the
        // extra first row with id 0) is selected.
        private static int? SelectedId(ComboBox comboBox)
        {
            if (comboBox.SelectedIndex < 0 || comboBox.SelectedValue == null)
            {
                return null;
            }

            int id = Convert.ToInt32(comboBox.SelectedValue);
            return id == 0 ? (int?)null : id;
        }

        // The row of the medicine selected in cboMedicine (null when none).
        private DataRow SelectedMedicineRow()
        {
            DataRowView view = cboMedicine.SelectedItem as DataRowView;
            return view == null ? null : view.Row;
        }

        // ------------------------------------------------------------------
        // New sale: the cart
        // ------------------------------------------------------------------

        private void CreateCartTable()
        {
            cart.Columns.Add("MedicineID", typeof(int));
            cart.Columns.Add("Medicine", typeof(string));
            cart.Columns.Add("Quantity", typeof(int));
            cart.Columns.Add("Unit Price", typeof(decimal));
            cart.Columns.Add("Line Total", typeof(decimal));
            cart.Columns.Add("RequiresPrescription", typeof(bool));

            dgvCart.DataSource = cart;
            UiHelper.HideColumn(dgvCart, "MedicineID");
            UiHelper.HideColumn(dgvCart, "RequiresPrescription");
            UiHelper.FormatColumn(dgvCart, "Unit Price", "N2");
            UiHelper.FormatColumn(dgvCart, "Line Total", "N2");
        }

        // The cart row of a medicine, or null when it is not in the cart yet.
        private DataRow FindCartRow(int medicineId)
        {
            foreach (DataRow row in cart.Rows)
            {
                if ((int)row["MedicineID"] == medicineId)
                {
                    return row;
                }
            }
            return null;
        }

        private bool CartNeedsPrescription()
        {
            foreach (DataRow row in cart.Rows)
            {
                if ((bool)row["RequiresPrescription"])
                {
                    return true;
                }
            }
            return false;
        }

        // Shows the sum of all line totals.
        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataRow row in cart.Rows)
            {
                total += (decimal)row["Line Total"];
            }
            lblTotal.Text = total.ToString("N2");
        }

        // Shows price and stock of the selected medicine.
        private void ShowMedicineInfo()
        {
            DataRow medicine = SelectedMedicineRow();
            if (medicine == null)
            {
                lblPrice.Text = "Price: -";
                lblStock.Text = "In stock: -";
                lblRxHint.Text = "";
                return;
            }

            int inStock = (int)medicine["QuantityInStock"];
            DataRow cartRow = FindCartRow((int)medicine["MedicineID"]);
            int inCart = cartRow == null ? 0 : (int)cartRow["Quantity"];

            lblPrice.Text = "Price: " + ((decimal)medicine["UnitPrice"]).ToString("N2");
            lblStock.Text = "In stock: " + inStock + (inCart > 0 ? " (" + inCart + " in cart)" : "");
            lblRxHint.Text = (bool)medicine["RequiresPrescription"]
                ? "Prescription-only: choose the customer and the prescription."
                : "";
        }

        private void cboMedicine_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }

            try
            {
                ShowMedicineInfo();
                nudQuantity.Value = 1;
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "showing the selected medicine");
            }
        }

        // Another customer was chosen: show the prescriptions of that customer.
        private void cboCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }

            try
            {
                LoadPrescriptionList(cboPrescription, SelectedId(cboCustomer));
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the prescriptions of the customer");
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Validator.Selected(cboMedicine, "Medicine")) return;

                DataRow medicine = SelectedMedicineRow();
                int medicineId = (int)medicine["MedicineID"];
                int inStock = (int)medicine["QuantityInStock"];
                decimal unitPrice = (decimal)medicine["UnitPrice"];
                int quantity = (int)nudQuantity.Value;

                // Adding a medicine that is already in the cart raises its quantity.
                DataRow cartRow = FindCartRow(medicineId);
                int alreadyInCart = cartRow == null ? 0 : (int)cartRow["Quantity"];
                int newQuantity = alreadyInCart + quantity;

                if (newQuantity > inStock)
                {
                    string message = "Not enough stock for " + cboMedicine.Text + ".\n\n"
                        + "In stock: " + inStock;
                    if (alreadyInCart > 0)
                    {
                        message += ", already in the cart: " + alreadyInCart;
                    }
                    Validator.Fail(nudQuantity, message + ".");
                    return;
                }

                if (cartRow == null)
                {
                    cartRow = cart.NewRow();
                    cartRow["MedicineID"] = medicineId;
                    cartRow["Medicine"] = cboMedicine.Text;
                    cartRow["RequiresPrescription"] = (bool)medicine["RequiresPrescription"];
                    cart.Rows.Add(cartRow);
                }
                cartRow["Quantity"] = newQuantity;
                cartRow["Unit Price"] = unitPrice;
                cartRow["Line Total"] = newQuantity * unitPrice;

                UpdateTotal();
                ShowMedicineInfo();
                nudQuantity.Value = 1;
                cboMedicine.Focus();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "adding the item");
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            try
            {
                int medicineId = UiHelper.GetSelectedId(dgvCart, "MedicineID");
                if (medicineId == 0)
                {
                    UiHelper.ShowWarning("Please select the item to remove in the cart first.");
                    return;
                }

                DataRow cartRow = FindCartRow(medicineId);
                if (cartRow != null)
                {
                    cart.Rows.Remove(cartRow);
                }

                UpdateTotal();
                ShowMedicineInfo();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "removing the item");
            }
        }

        // ------------------------------------------------------------------
        // New sale: complete / clear
        // ------------------------------------------------------------------

        private string SelectedPaymentMethod()
        {
            if (rbCard.Checked) return Sale.PaymentCard;
            if (rbInsurance.Checked) return Sale.PaymentInsurance;
            return Sale.PaymentCash;
        }

        // Checks the new sale before it goes to the database. The same rules are
        // checked again inside SaleRepository.Create (in the transaction).
        private bool ValidateNewSale()
        {
            if (cart.Rows.Count == 0)
            {
                return Validator.Fail(cboMedicine, "The cart is empty. Add at least one medicine.");
            }
            if (!Validator.Selected(cboEmployee, "Employee")) return false;

            int? customerId = SelectedId(cboCustomer);
            if (rbInsurance.Checked && !customerId.HasValue)
            {
                return Validator.Fail(cboCustomer,
                    "Payment by insurance needs a registered customer.\n\nChoose a customer or another payment method.");
            }

            if (CartNeedsPrescription())
            {
                if (!customerId.HasValue)
                {
                    return Validator.Fail(cboCustomer,
                        "The cart contains a prescription-only medicine.\n\nChoose the customer and the prescription.");
                }
                if (!SelectedId(cboPrescription).HasValue)
                {
                    return Validator.Fail(cboPrescription,
                        "The cart contains a prescription-only medicine.\n\nChoose the prescription of this customer "
                        + "(new prescriptions are entered in the Prescriptions form).");
                }
            }

            return true;
        }

        private void btnCompleteSale_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateNewSale())
                {
                    return;
                }

                Sale sale = new Sale();
                sale.CustomerID = SelectedId(cboCustomer);
                sale.EmployeeID = (int)cboEmployee.SelectedValue;
                sale.PrescriptionID = SelectedId(cboPrescription);
                sale.PaymentMethod = SelectedPaymentMethod();

                // Only the medicine and the quantity are sent. The price is read
                // again from the database inside the transaction.
                List<SaleItem> items = new List<SaleItem>();
                foreach (DataRow row in cart.Rows)
                {
                    SaleItem item = new SaleItem();
                    item.MedicineID = (int)row["MedicineID"];
                    item.Quantity = (int)row["Quantity"];
                    items.Add(item);
                }

                int saleId = SaleRepository.Create(sale, items);

                ClearNewSale();
                LoadMedicineList();         // the stock changed
                LoadSalesGrid();
                ClearSelectedSale();
                UiHelper.ShowInfo("Sale #" + saleId + " was completed.\n\n"
                    + "Items: " + items.Count + "\nTotal: " + sale.TotalAmount.ToString("N2")
                    + "\nPayment: " + sale.PaymentMethod);
            }
            catch (BusinessRuleException ex)
            {
                // A rule was broken in the database check (for example somebody else
                // sold the last pieces). Nothing was saved. Show the fresh stock.
                UiHelper.ShowWarning(ex.Message + "\n\nThe sale was not saved.");
                TryReloadMedicines();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "completing the sale");
            }
        }

        private void TryReloadMedicines()
        {
            try
            {
                LoadMedicineList();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "reloading the medicines");
            }
        }

        private void btnClearSale_Click(object sender, EventArgs e)
        {
            try
            {
                if (cart.Rows.Count > 0 && !UiHelper.Confirm("Clear the cart and start a new sale?"))
                {
                    return;
                }
                ClearNewSale();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "clearing the sale");
            }
        }

        // Empties the "New sale" box.
        private void ClearNewSale()
        {
            cart.Rows.Clear();
            UpdateTotal();

            cboCustomer.SelectedIndex = 0;                      // walk-in
            LoadPrescriptionList(cboPrescription, null);
            rbCash.Checked = true;
            cboMedicine.SelectedIndex = -1;
            nudQuantity.Value = 1;
            ShowMedicineInfo();
            cboMedicine.Focus();
        }

        // ------------------------------------------------------------------
        // Sales history: grid and filters
        // ------------------------------------------------------------------

        // Fills the sales grid using the current filters.
        private void LoadSalesGrid()
        {
            loading = true;
            try
            {
                // Date filter: only used when the CheckBox is ticked.
                DateTime? from = null;
                DateTime? to = null;
                if (chkDateRange.Checked)
                {
                    from = dtpFrom.Value.Date;
                    to = dtpTo.Value.Date;
                }

                // Payment filter: the first item ("All payments") means no filter.
                string payment = cboPaymentFilter.SelectedIndex > 0 ? cboPaymentFilter.Text : null;

                // "My sales only": the sales made by the logged-in employee.
                int? employeeId = null;
                if (chkMySales.Checked && Session.CurrentUser != null)
                {
                    employeeId = Session.CurrentUser.EmployeeID;
                }

                DataTable sales = SaleRepository.Search(from, to, null, employeeId, payment, txtSearch.Text);
                dgvSales.DataSource = sales;

                UiHelper.HideColumn(dgvSales, "SaleID");
                UiHelper.FormatColumn(dgvSales, "Date", "yyyy-MM-dd HH:mm");
                UiHelper.FormatColumn(dgvSales, "Total", "N2");

                dgvSales.ClearSelection();
                lblCount.Text = sales.Rows.Count + " sale(s)";
            }
            finally
            {
                loading = false;
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                if (chkDateRange.Checked && dtpFrom.Value.Date > dtpTo.Value.Date)
                {
                    Validator.Fail(dtpFrom, "The first date of the range cannot be after the second date.");
                    return;
                }

                LoadSalesGrid();
                ClearSelectedSale();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "searching sales");
            }
        }

        // Pressing Enter in the search box does the same as clicking Search.
        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;   // no "ding" sound
                btnSearch.PerformClick();
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                txtSearch.Clear();
                cboPaymentFilter.SelectedIndex = 0;
                chkMySales.Checked = false;
                chkDateRange.Checked = false;
                dtpFrom.Value = DateTime.Today.AddMonths(-1);
                dtpTo.Value = DateTime.Today;

                LoadSalesGrid();
                ClearSelectedSale();
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "resetting the search");
            }
        }

        // The two date pickers are only usable when the CheckBox is ticked.
        private void chkDateRange_CheckedChanged(object sender, EventArgs e)
        {
            dtpFrom.Enabled = chkDateRange.Checked;
            dtpTo.Enabled = chkDateRange.Checked;
        }

        // ------------------------------------------------------------------
        // Sales history: the selected sale
        // ------------------------------------------------------------------

        // A sale was selected: read it from the database, show its items and
        // put its header in the editable controls.
        private void dgvSales_SelectionChanged(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }

            try
            {
                int id = UiHelper.GetSelectedId(dgvSales, "SaleID");
                if (id == 0)
                {
                    return;
                }

                Sale sale = SaleRepository.GetById(id);
                if (sale == null)
                {
                    UiHelper.ShowWarning("This sale no longer exists. The list will be refreshed.");
                    LoadSalesGrid();
                    ClearSelectedSale();
                    return;
                }

                ShowSale(sale);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the selected sale");
            }
        }

        private void ShowSale(Sale sale)
        {
            selectedSaleId = sale.SaleID;

            lblSelectedSale.Text = "Sale #" + sale.SaleID
                + "  |  " + sale.SaleDate.ToString("yyyy-MM-dd HH:mm")
                + "  |  sold by " + sale.EmployeeName
                + "  |  total " + sale.TotalAmount.ToString("N2");

            // Items (JOIN SaleItems + Medicines).
            dgvSaleItems.DataSource = SaleRepository.GetItems(sale.SaleID);
            UiHelper.HideColumn(dgvSaleItems, "SaleItemID");
            UiHelper.HideColumn(dgvSaleItems, "MedicineID");
            UiHelper.FormatColumn(dgvSaleItems, "Unit Price", "N2");
            UiHelper.FormatColumn(dgvSaleItems, "Line Total", "N2");
            dgvSaleItems.ClearSelection();

            // Header. The customer of an old sale may be inactive now, so that
            // customer is added to the list.
            LoadCustomerList(cboEditCustomer, sale.CustomerID ?? 0);
            loading = true;
            try
            {
                cboEditCustomer.SelectedValue = sale.CustomerID ?? 0;
            }
            finally
            {
                loading = false;
            }

            LoadPrescriptionList(cboEditPrescription, sale.CustomerID);
            cboEditPrescription.SelectedValue = sale.PrescriptionID ?? 0;
            cboEditPayment.SelectedItem = sale.PaymentMethod;

            cboEditCustomer.Enabled = true;
            cboEditPayment.Enabled = true;
            btnUpdateSale.Enabled = true;
            btnDeleteSale.Enabled = true;
        }

        // Empties the "Selected sale" box and the items grid.
        private void ClearSelectedSale()
        {
            selectedSaleId = 0;
            lblSelectedSale.Text = "No sale selected. Click a sale in the list to see its items.";
            dgvSaleItems.DataSource = null;

            LoadCustomerList(cboEditCustomer, 0);
            LoadPrescriptionList(cboEditPrescription, null);
            cboEditPayment.SelectedIndex = -1;

            // Update and Delete need a selected sale.
            cboEditCustomer.Enabled = false;
            cboEditPayment.Enabled = false;
            btnUpdateSale.Enabled = false;
            btnDeleteSale.Enabled = false;

            dgvSales.ClearSelection();
        }

        // Another customer was chosen for the selected sale: show that customer's prescriptions.
        private void cboEditCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (loading)
            {
                return;
            }

            try
            {
                LoadPrescriptionList(cboEditPrescription, SelectedId(cboEditCustomer));
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "loading the prescriptions of the customer");
            }
        }

        private void btnUpdateSale_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedSaleId == 0)
                {
                    UiHelper.ShowWarning("Please select a sale in the list first.");
                    return;
                }
                if (!Validator.Selected(cboEditPayment, "Payment")) return;

                int id = selectedSaleId;
                int? customerId = SelectedId(cboEditCustomer);
                int? prescriptionId = SelectedId(cboEditPrescription);
                string payment = cboEditPayment.Text;

                if (payment == Sale.PaymentInsurance && !customerId.HasValue)
                {
                    Validator.Fail(cboEditCustomer,
                        "Payment by insurance needs a registered customer.\n\nChoose a customer or another payment method.");
                    return;
                }

                // The repository checks the prescription rule again and throws a
                // BusinessRuleException (shown as a warning) when it is broken.
                SaleRepository.UpdateHeader(id, customerId, prescriptionId, payment);

                LoadSalesGrid();
                ClearSelectedSale();
                UiHelper.ShowInfo("Sale #" + id + " was updated.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "updating the sale");
            }
        }

        private void btnDeleteSale_Click(object sender, EventArgs e)
        {
            try
            {
                // The button is hidden for regular users, but the rule is checked here as well.
                Session.RequireAdmin();

                if (selectedSaleId == 0)
                {
                    UiHelper.ShowWarning("Please select a sale in the list first.");
                    return;
                }

                int id = selectedSaleId;
                if (!UiHelper.Confirm("Delete sale #" + id + "?\n\n"
                    + "The sale and its " + dgvSaleItems.Rows.Count + " item(s) are removed and the sold "
                    + "quantities are put back into the stock.\n\nThis cannot be undone."))
                {
                    return;
                }

                SaleRepository.Delete(id);

                LoadSalesGrid();
                ClearSelectedSale();
                LoadMedicineList();         // the stock changed
                UiHelper.ShowInfo("Sale #" + id + " was deleted and the stock was restored.");
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "deleting the sale");
            }
        }
    }
}
