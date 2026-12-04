using System;
using System.Configuration;
using System.Data.SqlClient;

namespace Yatrikapp
{
    public static class DbHelper
    {
        private static readonly string ConnectionString =
            ConfigurationManager.ConnectionStrings["YatrikDB"].ConnectionString;

        /// <summary>
        /// Creates and returns an opened SqlConnection.
        /// Caller must wrap the connection in a using block.
        /// </summary>
        public static SqlConnection GetOpenConnection()
        {
            var con = new SqlConnection(ConnectionString);
            con.Open();
            return con;
        }

        /// <summary>
        /// Safely reads a nullable database column as a string.
        /// </summary>
        public static string SafeString(object value, string defaultValue = "")
        {
            return (value == null || value == DBNull.Value) ? defaultValue : value.ToString();
        }

        /// <summary>
        /// Verifies that the configured YatrikDB connection can be opened.
        /// </summary>
        public static bool TestConnection()
        {
            try
            {
                using (var con = GetOpenConnection())
                {
                    return con.State == System.Data.ConnectionState.Open;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
