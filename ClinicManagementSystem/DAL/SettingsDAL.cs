using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.DAL
{
    public class SettingsDAL
    {
        public Dictionary<string, string> GetAll()
        {
            var dict = new Dictionary<string, string>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand("SELECT SettingKey, SettingValue FROM Settings", conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                dict[reader["SettingKey"].ToString()!] = reader["SettingValue"].ToString()!;
            return dict;
        }

        public string Get(string key, string defaultValue = "")
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT SettingValue FROM Settings WHERE SettingKey=@key", conn);
            cmd.Parameters.AddWithValue("@key", key);
            var result = cmd.ExecuteScalar();
            return result == null || result == DBNull.Value
                ? defaultValue
                : result.ToString()!;
        }

        public void Set(string key, string value)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"IF EXISTS (SELECT 1 FROM Settings WHERE SettingKey=@key)
                               UPDATE Settings SET SettingValue=@val, UpdatedAt=GETDATE()
                               WHERE SettingKey=@key
                           ELSE
                               INSERT INTO Settings (SettingKey, SettingValue)
                               VALUES (@key, @val)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@key", key);
            cmd.Parameters.AddWithValue("@val", value);
            cmd.ExecuteNonQuery();
        }

        public void SaveAll(Dictionary<string, string> settings)
        {
            foreach (var kv in settings)
                Set(kv.Key, kv.Value);
        }
    }
}