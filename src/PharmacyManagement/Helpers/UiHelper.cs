using System.Data;
using Microsoft.Data.SqlClient;
using PharmacyManagement.Data;

namespace PharmacyManagement.Helpers
{
    /// <summary>
    /// Message boxes and error handling shared by all forms, so every form
    /// talks to the user in the same way.
    /// </summary>
    public static class UiHelper
    {
        private const string AppTitle = "Pharmacy Management System";

        public static void ShowInfo(string message)
        {
            MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void ShowWarning(string message)
        {
            MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void ShowError(string message)
        {
            MessageBox.Show(message, AppTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        /// <summary>Asks a Yes/No question. Returns true only when the user clicks Yes. "No" is the default button.</summary>
        public static bool Confirm(string message)
        {
            DialogResult answer = MessageBox.Show(message, AppTitle,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
            return answer == DialogResult.Yes;
        }

        /// <summary>
        /// Shows a friendly message for any exception, so the application never
        /// crashes. Call it from the catch block of every event handler.
        /// action describes what was being done, e.g. "saving the employee".
        /// </summary>
        public static void HandleException(Exception ex, string action)
        {
            ShowErrorOrWarning(ex, action);
        }

        /// <summary>
        /// Converts an exception into the text shown to the user.
        /// isWarning is true for problems the user can fix (rules, duplicates,
        /// records in use) and false for real errors.
        /// </summary>
        public static string GetFriendlyMessage(Exception ex, string action, out bool isWarning)
        {
            isWarning = true;

            // A rule of the system or a missing permission: the message is already user friendly.
            if (ex is BusinessRuleException || ex is UnauthorizedAccessException)
            {
                return ex.Message;
            }

            SqlException sqlEx = ex as SqlException;
            if (sqlEx != null)
            {
                if (Db.IsForeignKeyViolation(sqlEx))
                {
                    // 547 is used for foreign keys AND for CHECK constraints.
                    // SQL Server translates the error text to the language of the login,
                    // but never the constraint names, so the name tells them apart:
                    // every CHECK constraint of PharmacyDB is called CK_..., every foreign key FK_...
                    if (sqlEx.Message.Contains("CK_"))
                    {
                        return "The record was not saved because one of the values is not allowed "
                            + "(for example a negative price or quantity).";
                    }
                    // The forms call HandleException with an action such as "deleting the customer".
                    if (action != null && action.StartsWith("deleting", StringComparison.OrdinalIgnoreCase))
                    {
                        return "This record cannot be deleted because other records depend on it "
                            + "(for example sales, prescriptions, medicines or user accounts).\n\n"
                            + "Remove the related records first, or mark this record as inactive instead.";
                    }
                    return "This record cannot be saved because it refers to another record that "
                        + "does not exist (anymore). Refresh the list and try again.";
                }

                if (Db.IsUniqueViolation(sqlEx))
                {
                    return "A record with the same name or value already exists. Duplicates are not allowed.";
                }

                if (IsConnectionError(sqlEx))
                {
                    isWarning = false;
                    return "Could not connect to the database.\n\n"
                        + "Check that SQL Server is running and that the connection string in "
                        + "appsettings.json is correct.\n\nDetails: " + sqlEx.Message;
                }

                isWarning = false;
                return "A database error occurred while " + action + ".\n\nDetails: " + sqlEx.Message;
            }

            isWarning = false;
            return "An unexpected error occurred while " + action + ".\n\nDetails: " + ex.Message;
        }

        private static void ShowErrorOrWarning(Exception ex, string action)
        {
            bool isWarning;
            string message = GetFriendlyMessage(ex, action, out isWarning);
            if (isWarning)
            {
                ShowWarning(message);
            }
            else
            {
                ShowError(message);
            }
        }

        // Error numbers SQL Server / SqlClient use when the server cannot be reached or the login fails.
        private static bool IsConnectionError(SqlException ex)
        {
            switch (ex.Number)
            {
                case -2:        // timeout
                case -1:        // server not found
                case 2:         // server not found
                case 53:        // network path not found
                case 233:       // connection closed
                case 4060:      // cannot open database
                case 10054:     // connection reset
                case 10060:     // network timeout
                case 10061:     // connection refused
                case 18456:     // login failed
                    return true;
                default:
                    return false;
            }
        }

        /// <summary>
        /// Returns the id stored in the given column of the selected grid row,
        /// or 0 when no row is selected. Example: GetSelectedId(dgvEmployees, "EmployeeID").
        /// </summary>
        public static int GetSelectedId(DataGridView grid, string idColumnName)
        {
            if (grid.SelectedRows.Count == 0)
            {
                return 0;
            }

            DataRowView rowView = grid.SelectedRows[0].DataBoundItem as DataRowView;
            if (rowView == null || rowView[idColumnName] == DBNull.Value)
            {
                return 0;
            }
            return Convert.ToInt32(rowView[idColumnName]);
        }

        /// <summary>Hides a grid column (for example the id column) if it exists.</summary>
        public static void HideColumn(DataGridView grid, string columnName)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].Visible = false;
            }
        }

        /// <summary>Sets the display format of a grid column if it exists, e.g. "N2" or "yyyy-MM-dd".</summary>
        public static void FormatColumn(DataGridView grid, string columnName, string format)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].DefaultCellStyle.Format = format;
            }
        }
    }
}
