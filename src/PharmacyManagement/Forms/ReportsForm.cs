using System.Data;
using PharmacyManagement.Data;
using PharmacyManagement.Helpers;
using PharmacyManagement.Security;

namespace PharmacyManagement.Forms
{
    /// <summary>
    /// Reports and search (read-only). The user picks a report in the list,
    /// fills the filters that report uses and clicks "Run report".
    /// The form only handles the screen; all SQL is in ReportRepository.
    /// Admins and regular users see the same reports: none of them shows salaries.
    /// </summary>
    public partial class ReportsForm : Form
    {
        // The result that is currently shown in the grid (null = nothing yet).
        // "Export to CSV" writes this table to a file.
        private DataTable currentTable = null;

        // Title of the report that produced currentTable (used for the file name).
        private string currentTitle = "";

        // True while the code itself changes the date pickers, so that
        // dtpDate_ValueChanged does not switch the period back to "Custom".
        private bool settingDates = false;

        // Entries of the Period drop-down, in the order they are added.
        private const int PeriodCustom = 0;
        private const int PeriodToday = 1;
        private const int PeriodLast7Days = 2;
        private const int PeriodLast30Days = 3;
        private const int PeriodThisMonth = 4;
        private const int PeriodThisYear = 5;

        public ReportsForm()
        {
            InitializeComponent();
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            try
            {
                cboPeriod.Items.Add("Custom dates");
                cboPeriod.Items.Add("Today");
                cboPeriod.Items.Add("Last 7 days");
                cboPeriod.Items.Add("Last 30 days");
                cboPeriod.Items.Add("This month");
                cboPeriod.Items.Add("This year");
                cboPeriod.SelectedIndex = PeriodLast30Days;     // also fills the two date pickers

                FillReportList();
                lstReports.SelectedIndex = 0;                   // also enables the right filters
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "opening the reports form");
            }
        }

        // ------------------------------------------------------------------
        // The list of reports
        // ------------------------------------------------------------------

        // Every report is described by one ReportItem: its title, a short
        // explanation and which filters it uses.
        private void FillReportList()
        {
            lstReports.Items.Clear();

            lstReports.Items.Add(new ReportItem(ReportKind.SalesByDateRange, "Sales list",
                "Every sale in the period with customer, employee, payment method and total.",
                ReportFilter.Dates));
            lstReports.Items.Add(new ReportItem(ReportKind.SalesSummaryByDay, "Sales summary per day",
                "Number of sales, revenue and average sale for each day of the period.",
                ReportFilter.Dates));
            lstReports.Items.Add(new ReportItem(ReportKind.SalesByEmployee, "Sales per employee",
                "Number of sales and revenue for each employee in the period.",
                ReportFilter.Dates));
            lstReports.Items.Add(new ReportItem(ReportKind.SalesByCategory, "Sales per category",
                "Units sold and revenue for each medicine category in the period.",
                ReportFilter.Dates));
            lstReports.Items.Add(new ReportItem(ReportKind.TopSellingMedicines, "Top selling medicines",
                "The medicines with the most units sold in the period. Top N sets how many are shown.",
                ReportFilter.DatesAndTopN));
            lstReports.Items.Add(new ReportItem(ReportKind.CustomerPurchases, "Customer purchases",
                "For each registered customer: number of sales, total spent and last purchase in the period.",
                ReportFilter.Dates));
            lstReports.Items.Add(new ReportItem(ReportKind.PrescriptionSales, "Prescription sales",
                "Sales made on a prescription, with the patient and the doctor.",
                ReportFilter.Dates));
            lstReports.Items.Add(new ReportItem(ReportKind.LowStock, "Low stock",
                "Medicines at or below their reorder level, with the supplier to call.",
                ReportFilter.None));
            lstReports.Items.Add(new ReportItem(ReportKind.ExpiringMedicines, "Expiring medicines",
                "Medicines that expire within the given number of days.",
                ReportFilter.WithinDays));
            lstReports.Items.Add(new ReportItem(ReportKind.Expired, "Expired medicines",
                "Medicines whose expiry date has passed. They must not be sold.",
                ReportFilter.None));
            lstReports.Items.Add(new ReportItem(ReportKind.InventoryValuation, "Inventory value",
                "Number of medicines, units in stock and stock value for each category.",
                ReportFilter.None));
            lstReports.Items.Add(new ReportItem(ReportKind.GlobalSearch, "Search everything",
                "Looks for the search text in medicines, customers, suppliers and employees.",
                ReportFilter.SearchText));
        }

        // Another report was selected: show its explanation and enable only
        // the filter controls this report uses.
        private void lstReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ReportItem report = lstReports.SelectedItem as ReportItem;
                if (report == null)
                {
                    return;
                }

                lblDescription.Text = report.Description;

                bool usesDates = report.UsesDates;
                lblPeriod.Enabled = usesDates;
                cboPeriod.Enabled = usesDates;
                lblFrom.Enabled = usesDates;
                dtpFrom.Enabled = usesDates;
                lblTo.Enabled = usesDates;
                dtpTo.Enabled = usesDates;

                bool usesDays = report.Filter == ReportFilter.WithinDays;
                lblWithinDays.Enabled = usesDays;
                nudWithinDays.Enabled = usesDays;

                bool usesTopN = report.Filter == ReportFilter.DatesAndTopN;
                lblTopN.Enabled = usesTopN;
                nudTopN.Enabled = usesTopN;

                bool usesSearch = report.Filter == ReportFilter.SearchText;
                lblSearchText.Enabled = usesSearch;
                txtSearch.Enabled = usesSearch;
                if (usesSearch)
                {
                    txtSearch.Focus();
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "selecting the report");
            }
        }

        // Double-click on a report = select it and run it.
        private void lstReports_DoubleClick(object sender, EventArgs e)
        {
            btnRun_Click(sender, e);
        }

        // ------------------------------------------------------------------
        // Filters
        // ------------------------------------------------------------------

        // A period was chosen: put the matching dates in the two date pickers.
        private void cboPeriod_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                DateTime today = DateTime.Today;
                DateTime from;

                switch (cboPeriod.SelectedIndex)
                {
                    case PeriodToday:
                        from = today;
                        break;
                    case PeriodLast7Days:
                        from = today.AddDays(-6);       // today + the 6 days before it
                        break;
                    case PeriodLast30Days:
                        from = today.AddDays(-29);
                        break;
                    case PeriodThisMonth:
                        from = new DateTime(today.Year, today.Month, 1);
                        break;
                    case PeriodThisYear:
                        from = new DateTime(today.Year, 1, 1);
                        break;
                    default:
                        return;                         // "Custom dates": leave the pickers alone
                }

                settingDates = true;
                try
                {
                    dtpFrom.Value = from;
                    dtpTo.Value = today;
                }
                finally
                {
                    settingDates = false;
                }
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "setting the period");
            }
        }

        // The user changed a date by hand: the period is now "Custom dates".
        private void dtpDate_ValueChanged(object sender, EventArgs e)
        {
            if (!settingDates && cboPeriod.Items.Count > 0)
            {
                cboPeriod.SelectedIndex = PeriodCustom;
            }
        }

        // Checks the filters the report uses. Shows a warning and returns
        // false when something is wrong, so the database is not queried.
        private bool ValidateFilters(ReportItem report)
        {
            if (report.UsesDates)
            {
                if (dtpFrom.Value.Date > dtpTo.Value.Date)
                {
                    return Validator.Fail(dtpFrom, "The \"From\" date cannot be after the \"To\" date.");
                }
                if (dtpFrom.Value.Date > DateTime.Today)
                {
                    return Validator.Fail(dtpFrom, "The \"From\" date cannot be in the future.");
                }
            }

            if (report.Filter == ReportFilter.WithinDays
                && (nudWithinDays.Value < nudWithinDays.Minimum || nudWithinDays.Value > nudWithinDays.Maximum))
            {
                return Validator.Fail(nudWithinDays, "The number of days must be between "
                    + nudWithinDays.Minimum + " and " + nudWithinDays.Maximum + ".");
            }

            if (report.Filter == ReportFilter.DatesAndTopN
                && (nudTopN.Value < nudTopN.Minimum || nudTopN.Value > nudTopN.Maximum))
            {
                return Validator.Fail(nudTopN, "Top N must be between "
                    + nudTopN.Minimum + " and " + nudTopN.Maximum + ".");
            }

            if (report.Filter == ReportFilter.SearchText)
            {
                if (!Validator.Required(txtSearch, "Search text")) return false;
                if (txtSearch.Text.Trim().Length < 2)
                {
                    return Validator.Fail(txtSearch, "Please type at least 2 characters to search for.");
                }
            }

            return true;
        }

        // ------------------------------------------------------------------
        // Running a report
        // ------------------------------------------------------------------

        // Calls the repository method that belongs to the selected report.
        private DataTable LoadReport(ReportItem report)
        {
            DateTime from = dtpFrom.Value.Date;
            DateTime to = dtpTo.Value.Date;

            switch (report.Kind)
            {
                case ReportKind.SalesByDateRange:
                    return ReportRepository.SalesByDateRange(from, to);
                case ReportKind.SalesSummaryByDay:
                    return ReportRepository.SalesSummaryByDay(from, to);
                case ReportKind.SalesByEmployee:
                    return ReportRepository.SalesByEmployee(from, to);
                case ReportKind.SalesByCategory:
                    return ReportRepository.SalesByCategory(from, to);
                case ReportKind.TopSellingMedicines:
                    return ReportRepository.TopSellingMedicines(from, to, (int)nudTopN.Value);
                case ReportKind.CustomerPurchases:
                    return ReportRepository.CustomerPurchases(from, to);
                case ReportKind.PrescriptionSales:
                    return ReportRepository.PrescriptionSales(from, to);
                case ReportKind.LowStock:
                    return ReportRepository.LowStock();
                case ReportKind.ExpiringMedicines:
                    return ReportRepository.ExpiringMedicines((int)nudWithinDays.Value);
                case ReportKind.Expired:
                    return ReportRepository.Expired();
                case ReportKind.InventoryValuation:
                    return ReportRepository.InventoryValuation();
                case ReportKind.GlobalSearch:
                    // Employee records are for administrators only, so a regular
                    // user does not get them in the search result.
                    return ReportRepository.GlobalSearch(txtSearch.Text, Session.IsAdmin);
                default:
                    throw new InvalidOperationException("Unknown report.");
            }
        }

        private void btnRun_Click(object sender, EventArgs e)
        {
            try
            {
                ReportItem report = lstReports.SelectedItem as ReportItem;
                if (report == null)
                {
                    UiHelper.ShowWarning("Please select a report in the list first.");
                    lstReports.Focus();
                    return;
                }

                if (!ValidateFilters(report))
                {
                    return;
                }

                Cursor = Cursors.WaitCursor;
                DataTable table;
                string status;
                try
                {
                    table = LoadReport(report);
                    status = BuildStatus(report, table);
                }
                finally
                {
                    Cursor = Cursors.Default;
                }

                currentTable = table;
                currentTitle = report.Title;

                dgvResults.DataSource = table;
                FormatGrid(table);
                dgvResults.ClearSelection();

                lblStatus.Text = status;
                btnExport.Enabled = true;
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "running the report");
            }
        }

        // Text under the title: the row count and, for the sales reports,
        // the number of sales and the revenue of the whole period.
        private string BuildStatus(ReportItem report, DataTable table)
        {
            string status = report.Title + ": " + table.Rows.Count + " row(s)";

            if (report.UsesDates)
            {
                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date;

                int sales = ReportRepository.SalesCount(from, to);
                decimal revenue = ReportRepository.TotalRevenue(from, to);

                status += "   |   " + from.ToString("yyyy-MM-dd") + " to " + to.ToString("yyyy-MM-dd")
                    + ": " + sales + " sale(s), total revenue " + revenue.ToString("N2");
            }

            return status;
        }

        // Makes the grid easy to read: money with two decimals, numbers
        // right-aligned, dates in one fixed format. The format is chosen from
        // the data type of each column, so it works for every report.
        private void FormatGrid(DataTable table)
        {
            foreach (DataColumn column in table.Columns)
            {
                DataGridViewColumn gridColumn = dgvResults.Columns[column.ColumnName];
                if (gridColumn == null)
                {
                    continue;
                }

                if (column.DataType == typeof(decimal))
                {
                    gridColumn.DefaultCellStyle.Format = "N2";
                    gridColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    gridColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (column.DataType == typeof(int) || column.DataType == typeof(long))
                {
                    gridColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    gridColumn.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                }
                else if (column.DataType == typeof(DateTime))
                {
                    // Sale dates also have a time; expiry dates and days do not.
                    bool hasTime = column.ColumnName == "Sale Date" || column.ColumnName == "Last Purchase";
                    gridColumn.DefaultCellStyle.Format = hasTime ? "yyyy-MM-dd HH:mm" : "yyyy-MM-dd";
                }
            }
        }

        // ------------------------------------------------------------------
        // Export
        // ------------------------------------------------------------------

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentTable == null)
                {
                    UiHelper.ShowWarning("Please run a report first.");
                    return;
                }
                if (currentTable.Rows.Count == 0)
                {
                    UiHelper.ShowWarning("The report has no rows, so there is nothing to export.");
                    return;
                }

                using (SaveFileDialog dialog = new SaveFileDialog())
                {
                    dialog.Title = "Export to CSV";
                    dialog.Filter = "CSV file (*.csv)|*.csv|All files (*.*)|*.*";
                    dialog.DefaultExt = "csv";
                    dialog.AddExtension = true;
                    dialog.OverwritePrompt = true;
                    dialog.FileName = MakeFileName(currentTitle);

                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;     // the user cancelled
                    }

                    CsvExporter.Save(currentTable, dialog.FileName);
                    UiHelper.ShowInfo(currentTable.Rows.Count + " row(s) were exported to\n" + dialog.FileName);
                }
            }
            catch (IOException ex)
            {
                // For example the file is still open in Excel.
                UiHelper.ShowWarning("The file could not be written. Close it if it is open in another "
                    + "program and try again.\n\nDetails: " + ex.Message);
            }
            catch (Exception ex)
            {
                UiHelper.HandleException(ex, "exporting the report");
            }
        }

        // "Sales per employee" -> "Sales per employee 2025-03-31.csv",
        // without characters Windows does not allow in file names.
        private static string MakeFileName(string reportTitle)
        {
            string name = reportTitle;
            foreach (char invalid in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(invalid, '_');
            }
            return name + " " + DateTime.Today.ToString("yyyy-MM-dd") + ".csv";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        // ------------------------------------------------------------------
        // Small types that describe a report
        // ------------------------------------------------------------------

        // One value per report in the list.
        private enum ReportKind
        {
            SalesByDateRange,
            SalesSummaryByDay,
            SalesByEmployee,
            SalesByCategory,
            TopSellingMedicines,
            CustomerPurchases,
            PrescriptionSales,
            LowStock,
            ExpiringMedicines,
            Expired,
            InventoryValuation,
            GlobalSearch
        }

        // Which filter controls a report uses.
        private enum ReportFilter
        {
            None,
            Dates,
            DatesAndTopN,
            WithinDays,
            SearchText
        }

        // One entry of the reports ListBox. The ListBox shows ToString().
        private class ReportItem
        {
            public ReportKind Kind { get; private set; }
            public string Title { get; private set; }
            public string Description { get; private set; }
            public ReportFilter Filter { get; private set; }

            public ReportItem(ReportKind kind, string title, string description, ReportFilter filter)
            {
                Kind = kind;
                Title = title;
                Description = description;
                Filter = filter;
            }

            // True for the sales reports: they use the From / To dates.
            public bool UsesDates
            {
                get { return Filter == ReportFilter.Dates || Filter == ReportFilter.DatesAndTopN; }
            }

            public override string ToString()
            {
                return Title;
            }
        }
    }
}
