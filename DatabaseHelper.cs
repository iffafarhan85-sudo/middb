using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace middb26_2025ga32
{
    public class DatabaseHelper
    {
        private String serverName = "127.0.0.1";
        private String port = "3306";
        private String databaseName = "middb26_2025ga32";
        private String databaseUser = "root";
        private String databasePassword = "123456";
        private DatabaseHelper() { }
        private static DatabaseHelper _instance;
        public static DatabaseHelper Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new DatabaseHelper();
                return _instance;
            }
        }
        public MySqlConnection getConnection()
        {
            // Build incrementally so any exception in setters is caught and reported
            var builder = new MySqlConnectionStringBuilder();
            try
            {
                builder.Server = serverName;
                builder.Port = Convert.ToUInt32(port);
                builder.UserID = databaseUser;
                builder.Password = databasePassword;
                builder.Database = databaseName;
                builder.SslMode = MySqlSslMode.Required;
            }
            catch (Exception ex)
            {
                // Wrap to provide clearer context when connection-string construction fails
                throw new InvalidOperationException("Failed building MySQL connection string.", ex);
            }

            var connection = new MySqlConnection(builder.ConnectionString);
            connection.Open();
            return connection;
        }

        public MySqlDataReader getData(string query, params MySqlParameter[] parameters)
        {
            // Caller is responsible for disposing the reader. Closing the reader will close the connection.
            var connection = getConnection();
            var command = new MySqlCommand(query, connection);

            if (parameters != null && parameters.Length > 0)
                command.Parameters.AddRange(parameters);

            try
            {
                return command.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (MySqlException mex)
            {
                var paramDetails = (parameters == null || parameters.Length == 0)
                    ? "none"
                    : string.Join(", ", parameters.Select(p => $"{p.ParameterName}={FormatParamValue(p.Value)}"));

                var detailed = $"MySQL error: {mex.Message}\nQuery: {command.CommandText}\nParameters: {paramDetails}";
                connection.Dispose();
                throw new InvalidOperationException(detailed, mex);
            }
        }

        public int Update(string query, params MySqlParameter[] parameters)
        {
            using (var connection = getConnection())
            using (var command = new MySqlCommand(query, connection))
            {
                if (parameters != null && parameters.Length > 0)
                    command.Parameters.AddRange(parameters);

                try
                {
                    return command.ExecuteNonQuery();
                }
                catch (MySqlException mex)
                {
                    // Build a concise parameters string for diagnostics
                    var paramDetails = (parameters == null || parameters.Length == 0)
                        ? "none"
                        : string.Join(", ", parameters.Select(p => $"{p.ParameterName}={FormatParamValue(p.Value)}"));

                    var detailed = $"MySQL error: {mex.Message}\nQuery: {command.CommandText}\nParameters: {paramDetails}";
                    throw new InvalidOperationException(detailed, mex);
                }
            }
        }

        // Local helper to keep param formatting tidy
        private static string FormatParamValue(object v)
        {
            if (v == null || v == DBNull.Value)
                return "NULL";

            if (v is string s)
                return $"\"{s}\"";

            if (v is DateTime dt)
                return dt.ToString("o"); // ISO 8601

            return v.ToString();
        }
    }
}
