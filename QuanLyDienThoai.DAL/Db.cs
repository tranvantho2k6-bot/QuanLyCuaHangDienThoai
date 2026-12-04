using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace QuanLyDienThoai.DAL
{
    internal static class Db
    {
        public static SqlConnection GetConnection()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["QuanLyDienThoai"];
            if (setting == null || string.IsNullOrWhiteSpace(setting.ConnectionString))
                throw new Exception("Không tìm thấy chuỗi kết nối QuanLyDienThoai trong App.config.");
            return new SqlConnection(setting.ConnectionString);
        }


        public static object ExecuteScalar(string sql)
        {
            using (SqlConnection connection = GetConnection())
            using (SqlCommand command = new SqlCommand(sql, connection))
            {
                connection.Open();
                return command.ExecuteScalar();
            }
        }

        public static DataTable GetTable(string sql)
        {
            DataTable table = new DataTable();
            using (SqlConnection connection = GetConnection())
            using (SqlDataAdapter adapter = new SqlDataAdapter(sql, connection))
            {
                adapter.Fill(table);
            }
            return table;
        }
    }
}
