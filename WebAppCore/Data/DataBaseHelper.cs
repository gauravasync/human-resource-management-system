using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using System.Data;

namespace WebAppCore.Data
{
    public class DatabaseHelper
    {
        private readonly string _connectionString;

        #region Constructor
        public DatabaseHelper(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        #endregion

        #region Create and return a new SQL connection
        private SqlConnection GetConnection()
        {
            return new SqlConnection(_connectionString);
        }
        #endregion

        #region Execute INSERT / UPDATE / DELETE
        public int ExecuteNonQuery(string procedureName, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(procedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
        #endregion

        #region Execute SELECT and return DataTable
        public DataTable ExecuteReader(string procedureName, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();

            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(procedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);
                }
            }

            return dt;
        }
        #endregion

        #region Execute and return single value
        public object ExecuteScalar(string procedureName, params SqlParameter[] parameters)
        {
            using (var conn = GetConnection())
            using (var cmd = new SqlCommand(procedureName, conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteScalar();
            }
        }
        #endregion
    }
}
