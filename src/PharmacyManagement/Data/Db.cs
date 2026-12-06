using System.Data;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace PharmacyManagement.Data
{
    /// <summary>
    /// Central place for talking to SQL Server with ADO.NET.
    /// Every repository uses these helpers, so the connection handling
    /// and the parameter handling are written only once.
    /// All SQL in this application uses parameters (@name) - user input is
    /// never glued into the SQL text, which prevents SQL injection.
    /// </summary>
    public static class Db
    {
        private const string SettingsFileName = "appsettings.json";
        private const string ConnectionName = "PharmacyDB";

        private static string connectionString;

        /// <summary>Full path of the settings file (it sits next to the .exe).</summary>
        public static string SettingsFilePath
        {
            get { return Path.Combine(AppContext.BaseDirectory, SettingsFileName); }
        }

        /// <summary>
        /// The connection string. It is read from appsettings.json the first
        /// time it is needed. It can also be set from code (the tests do that).
        /// </summary>
        public static string ConnectionString
        {
            get
            {
                if (connectionString == null)
                {
                    connectionString = LoadConnectionString();
                }
                return connectionString;
            }
            set { connectionString = value; }
        }

        // Reads ConnectionStrings -> PharmacyDB from appsettings.json.
        private static string LoadConnectionString()
        {
            string path = SettingsFilePath;
            if (!File.Exists(path))
            {
                throw new InvalidOperationException("The settings file was not found: " + path);
            }

            using (JsonDocument document = JsonDocument.Parse(File.ReadAllText(path)))
            {
                JsonElement section;
                JsonElement value;
                if (document.RootElement.TryGetProperty("ConnectionStrings", out section)
                    && section.TryGetProperty(ConnectionName, out value)
                    && !string.IsNullOrWhiteSpace(value.GetString()))
                {
                    return value.GetString();
                }
            }

            throw new InvalidOperationException(
                "The connection string \"" + ConnectionName + "\" is missing in " + path);
        }

        /// <summary>Creates a parameter. A C# null is sent to SQL Server as NULL.</summary>
        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>
        /// Builds the pattern for a "contains" search with LIKE, e.g. "pan" -> "%pan%".
        /// The special LIKE characters (% _ [) typed by the user are escaped so
        /// they are searched as normal characters.
        /// </summary>
        public static string LikePattern(string text)
        {
            string cleaned = (text ?? "").Trim()
                .Replace("[", "[[]")
                .Replace("%", "[%]")
                .Replace("_", "[_]");
            return "%" + cleaned + "%";
        }

        /// <summary>Returns a new connection that is already open. Use it inside a using block.</summary>
        public static SqlConnection Open()
        {
            SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        /// <summary>Runs a SELECT and returns all rows in a DataTable (SqlDataAdapter).</summary>
        public static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = new SqlConnection(ConnectionString))
            using (SqlCommand command = new SqlCommand(sql, connection))
            using (SqlDataAdapter adapter = new SqlDataAdapter(command))
            {
                AddParameters(command, parameters);
                DataTable table = new DataTable();
                adapter.Fill(table);    // Fill opens and closes the connection itself
                return table;
            }
        }

        /// <summary>Runs INSERT / UPDATE / DELETE and returns the number of affected rows.</summary>
        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Open())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                return command.ExecuteNonQuery();
            }
        }

        /// <summary>
        /// Runs a query that returns one value (first column of the first row).
        /// Returns null when there is no row or the value is NULL.
        /// </summary>
        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = Open())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                AddParameters(command, parameters);
                object result = command.ExecuteScalar();
                return result == DBNull.Value ? null : result;
            }
        }

        /// <summary>Checks that the database can be reached.</summary>
        public static bool TestConnection(out string error)
        {
            try
            {
                using (SqlConnection connection = Open())
                using (SqlCommand command = new SqlCommand("SELECT 1", connection))
                {
                    command.ExecuteScalar();
                }
                error = null;
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        /// <summary>
        /// Error 547 = a constraint conflict. In practice: the row cannot be
        /// deleted because other rows still reference it (foreign key), or a
        /// value breaks a CHECK constraint.
        /// </summary>
        public static bool IsForeignKeyViolation(SqlException ex)
        {
            return ex != null && ex.Number == 547;
        }

        /// <summary>Errors 2601 and 2627 = duplicate value in a UNIQUE index / constraint.</summary>
        public static bool IsUniqueViolation(SqlException ex)
        {
            return ex != null && (ex.Number == 2601 || ex.Number == 2627);
        }

        private static void AddParameters(SqlCommand command, SqlParameter[] parameters)
        {
            if (parameters != null && parameters.Length > 0)
            {
                command.Parameters.AddRange(parameters);
            }
        }
    }
}
