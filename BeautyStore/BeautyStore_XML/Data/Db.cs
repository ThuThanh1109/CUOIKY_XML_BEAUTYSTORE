using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BeautyStore_XML
{
    static class Db
    {
        public static SqlConnection Open()
        {
            var connection = new SqlConnection(ConfigurationManager.ConnectionStrings["BeautyStore"].ConnectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        public static SqlParameter P(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static SqlCommand Command(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params SqlParameter[] parameters)
        {
            var command = new SqlCommand(sql, connection, transaction);
            command.Parameters.AddRange(parameters);
            return command;
        }

        public static DataTable Table(string sql, params SqlParameter[] parameters)
        {
            using (var connection = Open())
            using (var command = Command(connection, null, sql, parameters))
            using (var adapter = new SqlDataAdapter(command))
            {
                var table = new DataTable();
                adapter.Fill(table);
                return table;
            }
        }

        public static int Exec(string sql, params SqlParameter[] parameters)
        {
            using (var connection = Open())
            using (var command = Command(connection, null, sql, parameters))
                return command.ExecuteNonQuery();
        }

        public static int Exec(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params SqlParameter[] parameters)
        {
            using (var command = Command(connection, transaction, sql, parameters))
                return command.ExecuteNonQuery();
        }

        public static object Scalar(
            SqlConnection connection,
            SqlTransaction transaction,
            string sql,
            params SqlParameter[] parameters)
        {
            using (var command = Command(connection, transaction, sql, parameters))
                return command.ExecuteScalar();
        }
    }
}
