using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using System.Security.Cryptography;
using System.Text;

namespace ClinicManagementSystem.DAL
{
    public class UserDAL
    {
        // ── Hash helper
        private static string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToHexString(bytes).ToLower();
        }

        public AppUser? Login(string username, string password)
        {
            string hashed = HashPassword(password);
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = "SELECT * FROM Users WHERE Username=@u AND Password=@p AND IsActive=1";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@u", username);
            cmd.Parameters.AddWithValue("@p", hashed);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new AppUser
                {
                    UserID = (int)reader["UserID"],
                    FullName = reader["FullName"].ToString()!,
                    Username = reader["Username"].ToString()!,
                    Role = reader["Role"].ToString()!,
                    IsActive = (bool)reader["IsActive"],
                };
            }
            return null;
        }

        public List<AppUser> GetAllUsers()
        {
            var list = new List<AppUser>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT * FROM Users ORDER BY Role, FullName", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new AppUser
                {
                    UserID = (int)reader["UserID"],
                    FullName = reader["FullName"].ToString()!,
                    Username = reader["Username"].ToString()!,
                    Password = "••••••••", // never expose hash in UI
                    Role = reader["Role"].ToString()!,
                    IsActive = (bool)reader["IsActive"],
                });
            }
            return list;
        }

        public void AddUser(AppUser u)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Users (FullName, Username, Password, Role, IsActive)
                           VALUES (@name, @user, @pass, @role, 1)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", u.FullName);
            cmd.Parameters.AddWithValue("@user", u.Username);
            cmd.Parameters.AddWithValue("@pass", HashPassword(u.Password));
            cmd.Parameters.AddWithValue("@role", u.Role);
            cmd.ExecuteNonQuery();
        }

        public void UpdateUser(AppUser u)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Users SET FullName=@name, Username=@user,
                           Password=@pass, Role=@role WHERE UserID=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@name", u.FullName);
            cmd.Parameters.AddWithValue("@user", u.Username);
            cmd.Parameters.AddWithValue("@pass", HashPassword(u.Password));
            cmd.Parameters.AddWithValue("@role", u.Role);
            cmd.Parameters.AddWithValue("@id", u.UserID);
            cmd.ExecuteNonQuery();
        }

        public void DeleteUser(int id)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE Users SET IsActive=0 WHERE UserID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
    }
}