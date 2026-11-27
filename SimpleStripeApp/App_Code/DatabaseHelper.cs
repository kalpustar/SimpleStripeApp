using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SimpleStripeApp
{
    /// <summary>
    /// Thin ADO.NET data-access layer. Every call uses a parameterized
    /// SqlCommand running a stored procedure, which protects against SQL
    /// injection. Connections are opened and disposed per call.
    /// </summary>
    public static class DatabaseHelper
    {
        /// <summary>Reads the connection string from Web.config.</summary>
        public static string ConnectionString
        {
            get
            {
                ConnectionStringSettings cs =
                    ConfigurationManager.ConnectionStrings["SimpleStripeApp"];
                if (cs == null || string.IsNullOrEmpty(cs.ConnectionString))
                {
                    throw new ConfigurationErrorsException(
                        "Connection string 'SimpleStripeApp' is missing from Web.config.");
                }
                return cs.ConnectionString;
            }
        }

        /// <summary>Opens a new, open SqlConnection. Caller disposes it.</summary>
        public static SqlConnection CreateOpenConnection()
        {
            var connection = new SqlConnection(ConnectionString);
            connection.Open();
            return connection;
        }

        /// <summary>
        /// Executes a stored procedure and returns a single scalar value.
        /// </summary>
        public static object ExecuteScalar(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = CreateOpenConnection())
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (parameters != null) command.Parameters.AddRange(parameters);
                return command.ExecuteScalar();
            }
        }

        /// <summary>
        /// Executes a stored procedure and returns a filled DataTable.
        /// </summary>
        public static DataTable ExecuteDataTable(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = CreateOpenConnection())
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (parameters != null) command.Parameters.AddRange(parameters);

                var table = new DataTable();
                using (var adapter = new SqlDataAdapter(command))
                {
                    adapter.Fill(table);
                }
                return table;
            }
        }

        /// <summary>
        /// Executes a non-query stored procedure and returns rows affected.
        /// </summary>
        public static int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            using (SqlConnection connection = CreateOpenConnection())
            using (SqlCommand command = new SqlCommand(procedureName, connection))
            {
                command.CommandType = CommandType.StoredProcedure;
                if (parameters != null) command.Parameters.AddRange(parameters);
                return command.ExecuteNonQuery();
            }
        }
    }
}
