using System.Data;
using System.Globalization;
using System.Text;

namespace PharmacyManagement.Data
{
    /// <summary>
    /// Turns a DataTable (the result of a report) into CSV text, the format
    /// Excel and other programs can open.
    /// </summary>
    public static class CsvExporter
    {
        /// <summary>
        /// Builds the CSV text: one header line, then one line per row.
        /// Numbers and dates are written in a fixed format (1234.50 and
        /// 2025-03-31) so the file looks the same on every computer.
        /// </summary>
        public static string ToCsv(DataTable table)
        {
            StringBuilder csv = new StringBuilder();

            // Header line with the column names.
            for (int i = 0; i < table.Columns.Count; i++)
            {
                if (i > 0) csv.Append(',');
                csv.Append(Quote(table.Columns[i].ColumnName));
            }
            csv.Append("\r\n");

            foreach (DataRow row in table.Rows)
            {
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    if (i > 0) csv.Append(',');
                    csv.Append(Quote(FormatValue(row[i])));
                }
                csv.Append("\r\n");
            }

            return csv.ToString();
        }

        /// <summary>
        /// Writes the table to a file as UTF-8. The file starts with the UTF-8
        /// mark (BOM) so Excel shows accented and Arabic characters correctly.
        /// </summary>
        public static void Save(DataTable table, string filePath)
        {
            File.WriteAllText(filePath, ToCsv(table), new UTF8Encoding(true));
        }

        /// <summary>
        /// CSV quoting rule: a value that contains a comma, a double quote or a
        /// line break is put between double quotes, and every double quote
        /// inside it is doubled.  He said "hi", ok  ->  "He said ""hi"", ok"
        /// </summary>
        public static string Quote(string value)
        {
            if (value == null)
            {
                return "";
            }

            bool needsQuotes = value.Contains(',') || value.Contains('"')
                || value.Contains('\n') || value.Contains('\r')
                || value.StartsWith(" ") || value.EndsWith(" ");

            if (!needsQuotes)
            {
                return value;
            }
            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // Converts one cell to text.
        private static string FormatValue(object value)
        {
            if (value == null || value == DBNull.Value)
            {
                return "";
            }
            if (value is DateTime)
            {
                DateTime date = (DateTime)value;
                // A date without a time part is written without "00:00:00".
                return date.TimeOfDay == TimeSpan.Zero
                    ? date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)
                    : date.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
            }
            if (value is decimal)
            {
                return ((decimal)value).ToString("0.00", CultureInfo.InvariantCulture);
            }
            if (value is bool)
            {
                return (bool)value ? "Yes" : "No";
            }
            if (value is string)
            {
                return MakeSafeForSpreadsheet((string)value);
            }
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        }

        /// <summary>
        /// Protection against "CSV injection". Excel treats a cell that starts
        /// with = + - or @ as a FORMULA, so a customer name such as
        /// =HYPERLINK("http://bad.site","click") would be executed when the
        /// exported file is opened. A single quote in front tells Excel
        /// "this is plain text". Only text cells are changed, so a negative
        /// number such as -5.00 stays a number.
        /// </summary>
        public static string MakeSafeForSpreadsheet(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            // Spaces in front do not stop Excel, so look at the first real character.
            string trimmed = text.TrimStart(' ');
            char first = trimmed.Length > 0 ? trimmed[0] : text[0];
            if (first == '=' || first == '+' || first == '-' || first == '@'
                || first == '\t' || first == '\r' || first == '\n')
            {
                return "'" + text;
            }
            return text;
        }
    }
}
