using System;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using WinFormsApp1.Models;

namespace WinFormsApp1.Data
{
    public class UserRepository
    {
        private readonly string _connectionString;
        public UserRepository(string connectionString) => _connectionString = connectionString;

        public User Authenticate(string username, string password)
        {
            var hash = HashPassword(password);
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT * FROM Users WHERE Username=@u AND PasswordHash=@p", conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", hash);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new User
                {
                    Id = (int)reader["Id"],
                    Username = (string)reader["Username"],
                    PasswordHash = (string)reader["PasswordHash"],
                    Role = (string)reader["Role"]
                };
            }
            return null;
        }

        public bool Register(string username, string password)
        {
            var hash = HashPassword(password);
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("INSERT INTO Users (Username, PasswordHash, Role) VALUES (@u, @p, @r)", conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", hash);
            cmd.Parameters.AddWithValue("@r", "User");
            try
            {
                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool AdminExists()
        {
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Role='Admin'", conn);
            return (int)cmd.ExecuteScalar() > 0;
        }

        public void EnsureAdmin()
        {
            if (!AdminExists())
            {
                RegisterAdmin("admin", "admin123");
            }
        }

        public void RegisterAdmin(string username, string password)
        {
            var hash = HashPassword(password);
            using var conn = new SqlConnection(_connectionString);
            conn.Open();
            var cmd = new SqlCommand("INSERT INTO Users (Username, PasswordHash, Role) VALUES (@u, @p, @r)", conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", hash);
            cmd.Parameters.AddWithValue("@r", "Admin");
            try { cmd.ExecuteNonQuery(); } catch { }
        }

        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
