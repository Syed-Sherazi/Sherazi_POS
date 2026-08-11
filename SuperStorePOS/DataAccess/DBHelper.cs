using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SuperStorePOS.DataAccess
{
    /// <summary>
    /// Generic SQL Server helper. Reads connection string "POSConnection" from App.config.
    /// All DAL classes go through this so the underlying SQL can be swapped/edited freely.
    /// </summary>
    public static class DBHelper
    {
        private static string ConnString =>
            ConfigurationManager.ConnectionStrings["POSConnection"].ConnectionString;

        public static SqlConnection GetConnection() => new SqlConnection(ConnString);

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            var dt = new DataTable();
            using var adapter = new SqlDataAdapter(cmd);
            adapter.Fill(dt);
            return dt;
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteNonQuery();
        }

        public static object? ExecuteScalar(string sql, params SqlParameter[] parameters)
        {
            using var conn = GetConnection();
            using var cmd = new SqlCommand(sql, conn);
            if (parameters != null && parameters.Length > 0)
                cmd.Parameters.AddRange(parameters);

            conn.Open();
            return cmd.ExecuteScalar();
        }

        /// <summary>Tests connectivity - used on the login screen to give a friendly error.</summary>
        public static bool TestConnection(out string error)
        {
            try
            {
                using var conn = GetConnection();
                conn.Open();
                error = "";
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
