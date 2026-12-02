using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.DAL
{
    public class ActivityLogDAL
    {
        public void Log(string action, string module, string description)
        {
            try
            {
                var user = Program.CurrentUser;
                if (user == null) return;

                using var conn = DBHelper.GetConnection();
                conn.Open();
                string sql = @"INSERT INTO ActivityLogs 
                               (UserID, Username, FullName, Action, Module, Description, IPAddress)
                               VALUES (@uid, @user, @name, @action, @module, @desc, @ip)";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@uid", user.UserID);
                cmd.Parameters.AddWithValue("@user", user.Username);
                cmd.Parameters.AddWithValue("@name", user.FullName);
                cmd.Parameters.AddWithValue("@action", action);
                cmd.Parameters.AddWithValue("@module", module);
                cmd.Parameters.AddWithValue("@desc", description);
                cmd.Parameters.AddWithValue("@ip", GetLocalIP());
                cmd.ExecuteNonQuery();
            }
            catch { /* Never crash the app for logging */ }
        }

        public List<ActivityLog> GetLogs(string search = "",
            string module = "All", string action = "All",
            DateTime? from = null, DateTime? to = null)
        {
            var list = new List<ActivityLog>();
            using var conn = DBHelper.GetConnection();
            conn.Open();

            string sql = @"SELECT * FROM ActivityLogs WHERE 1=1";
            if (!string.IsNullOrEmpty(search))
                sql += " AND (Username LIKE @search OR FullName LIKE @search OR Description LIKE @search)";
            if (module != "All")
                sql += " AND Module = @module";
            if (action != "All")
                sql += " AND Action = @action";
            if (from.HasValue)
                sql += " AND CreatedAt >= @from";
            if (to.HasValue)
                sql += " AND CreatedAt <= @to";
            sql += " ORDER BY CreatedAt DESC";

            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrEmpty(search))
                cmd.Parameters.AddWithValue("@search", $"%{search}%");
            if (module != "All")
                cmd.Parameters.AddWithValue("@module", module);
            if (action != "All")
                cmd.Parameters.AddWithValue("@action", action);
            if (from.HasValue)
                cmd.Parameters.AddWithValue("@from", from.Value);
            if (to.HasValue)
                cmd.Parameters.AddWithValue("@to", to.Value.AddDays(1));

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new ActivityLog
                {
                    LogID = (int)reader["LogID"],
                    UserID = (int)reader["UserID"],
                    Username = reader["Username"].ToString()!,
                    FullName = reader["FullName"].ToString()!,
                    Action = reader["Action"].ToString()!,
                    Module = reader["Module"].ToString()!,
                    Description = reader["Description"].ToString()!,
                    IPAddress = reader["IPAddress"].ToString()!,
                    CreatedAt = (DateTime)reader["CreatedAt"],
                });
            }
            return list;
        }

        public void ClearOldLogs(int daysToKeep = 90)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "DELETE FROM ActivityLogs WHERE CreatedAt < DATEADD(DAY, -@days, GETDATE())", conn);
            cmd.Parameters.AddWithValue("@days", daysToKeep);
            cmd.ExecuteNonQuery();
        }

        private static string GetLocalIP()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                        return ip.ToString();
            }
            catch { }
            return "127.0.0.1";
        }
    }
}