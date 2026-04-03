using MySql.Data.MySqlClient;
using System;
using System.Data;
using System.Linq;

namespace middb26_2025ga32
{
    public class DatabaseHelper
    {
        private string serverName    = "127.0.0.1";
        private string port          = "3306";
        private string databaseName  = "middb26_2025ga32";
        private string databaseUser  = "root";
        private string databasePassword = "123456";

        private DatabaseHelper() { }
        private static DatabaseHelper _instance;
        public static DatabaseHelper Instance
        {
            get { if (_instance == null) _instance = new DatabaseHelper(); return _instance; }
        }

        public MySqlConnection getConnection()
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server   = serverName,
                Port     = Convert.ToUInt32(port),
                UserID   = databaseUser,
                Password = databasePassword,
                Database = databaseName,
                SslMode  = MySqlSslMode.Required
            };
            var conn = new MySqlConnection(builder.ConnectionString);
            conn.Open();
            return conn;
        }

        public MySqlDataReader getData(string query, params MySqlParameter[] parameters)
        {
            var connection = getConnection();
            var command    = new MySqlCommand(query, connection);
            if (parameters?.Length > 0) command.Parameters.AddRange(parameters);
            try
            {
                return command.ExecuteReader(CommandBehavior.CloseConnection);
            }
            catch (MySqlException mex)
            {
                connection.Dispose();
                // Build a message that shows BOTH the MySQL error AND the query so the user
                // can immediately see what went wrong without needing a debugger.
                throw new InvalidOperationException(BuildMessage(mex, command.CommandText, parameters), mex);
            }
        }

        public int Update(string query, params MySqlParameter[] parameters)
        {
            using (var connection = getConnection())
            using (var command    = new MySqlCommand(query, connection))
            {
                if (parameters?.Length > 0) command.Parameters.AddRange(parameters);
                try
                {
                    return command.ExecuteNonQuery();
                }
                catch (MySqlException mex)
                {
                    throw new InvalidOperationException(BuildMessage(mex, command.CommandText, parameters), mex);
                }
            }
        }

        // Produces a human-readable error that includes the MySQL message, the failing query,
        // and the parameter values — shown directly in the MessageBox so no debugger is needed.
        private static string BuildMessage(MySqlException mex, string sql, MySqlParameter[] parameters)
        {
            var paramStr = (parameters == null || parameters.Length == 0)
                ? "none"
                : string.Join(", ", parameters.Select(p => $"{p.ParameterName}={Fmt(p.Value)}"));

            // Friendly top-line based on MySQL error number
            string friendly;
            switch (mex.Number)
            {
                case 1045: friendly = "Access denied — check DB username/password."; break;
                case 1049: friendly = "Unknown database — check database name."; break;
                case 1054: friendly = "Unknown column — check column names match the schema."; break;
                case 1062: friendly = "Duplicate entry — a record with this ID already exists."; break;
                case 1064: friendly = "SQL syntax error — check the query."; break;
                case 1146: friendly = "Table does not exist — run the DB setup script first."; break;
                case 1215: friendly = "Foreign key constraint failed — referenced record does not exist."; break;
                case 1451: friendly = "Cannot delete — other records depend on this row."; break;
                case 1452: friendly = "Foreign key violation — the referenced ID does not exist in the parent table."; break;
                default:   friendly = $"MySQL error #{mex.Number}."; break;
            }

            return $"{friendly}\n\nDetail: {mex.Message}\n\nQuery: {sql}\nParams: {paramStr}";
        }

        private static string Fmt(object v)
        {
            if (v == null || v == DBNull.Value) return "NULL";
            if (v is string s) return $"\"{s}\"";
            if (v is DateTime dt) return dt.ToString("yyyy-MM-dd HH:mm:ss");
            return v.ToString();
        }
    }
}
