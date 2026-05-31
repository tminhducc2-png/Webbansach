using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace QuanLyBanHang
{
    public static class DatabaseHelper
    {
        // Thay đổi connection string theo SQL Server của bạn
        public static string ConnectionString =
            @"Server=.\SQLEXPRESS;Database=QuanLyBanHang;Integrated Security=True;Connection Timeout=10;";

        private static readonly object _lockObject = new object();

        public static bool TestConnection()
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    conn.Open();
                    return true;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Connection Error: {ex.Message}");
                return false;
            }
        }

        public static async Task<bool> TestConnectionAsync()
        {
            try
            {
                using (var conn = new SqlConnection(ConnectionString))
                {
                    await conn.OpenAsync();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static DataTable ExecuteQuery(string sql, params SqlParameter[] prms)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.CommandTimeout = 30;
                        if (prms != null) cmd.Parameters.AddRange(prms);
                        new SqlDataAdapter(cmd).Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ExecuteQuery Error: {ex.Message}");
            }
            return dt;
        }

        public static async Task<DataTable> ExecuteQueryAsync(string sql, params SqlParameter[] prms)
        {
            var dt = new DataTable();
            try
            {
                using (var conn = GetConnection())
                {
                    await conn.OpenAsync();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.CommandTimeout = 30;
                        if (prms != null) cmd.Parameters.AddRange(prms);
                        var adapter = new SqlDataAdapter(cmd);
                        adapter.Fill(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ExecuteQueryAsync Error: {ex.Message}");
            }
            return dt;
        }

        public static int ExecuteNonQuery(string sql, params SqlParameter[] prms)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.CommandTimeout = 30;
                        if (prms != null) cmd.Parameters.AddRange(prms);
                        return cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ExecuteNonQuery Error: {ex.Message}");
                return 0;
            }
        }

        public static async Task<int> ExecuteNonQueryAsync(string sql, params SqlParameter[] prms)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    await conn.OpenAsync();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.CommandTimeout = 30;
                        if (prms != null) cmd.Parameters.AddRange(prms);
                        return await cmd.ExecuteNonQueryAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ExecuteNonQueryAsync Error: {ex.Message}");
                return 0;
            }
        }

        public static object ExecuteScalar(string sql, params SqlParameter[] prms)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.CommandTimeout = 30;
                        if (prms != null) cmd.Parameters.AddRange(prms);
                        return cmd.ExecuteScalar();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ExecuteScalar Error: {ex.Message}");
                return null;
            }
        }

        public static async Task<object> ExecuteScalarAsync(string sql, params SqlParameter[] prms)
        {
            try
            {
                using (var conn = GetConnection())
                {
                    await conn.OpenAsync();
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.CommandTimeout = 30;
                        if (prms != null) cmd.Parameters.AddRange(prms);
                        return await cmd.ExecuteScalarAsync();
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ExecuteScalarAsync Error: {ex.Message}");
                return null;
            }
        }

        // Helper methods
        public static decimal ToDecimal(object v) 
            => v == null || v == DBNull.Value ? 0 : Convert.ToDecimal(v);

        public static int ToInt(object v) 
            => v == null || v == DBNull.Value ? 0 : Convert.ToInt32(v);

        public static string Str(object v) 
            => v == null || v == DBNull.Value ? "" : v.ToString();

        public static DateTime ToDateTime(object v) 
            => v == null || v == DBNull.Value ? DateTime.Now : Convert.ToDateTime(v);

        public static bool ToBool(object v) 
            => v == null || v == DBNull.Value ? false : Convert.ToBoolean(v);

        // MD5 Hash (chỉ dùng cho demo)
        public static string MD5Hash(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            
            using (var md5 = System.Security.Cryptography.MD5.Create())
            {
                byte[] hash = md5.ComputeHash(System.Text.Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
