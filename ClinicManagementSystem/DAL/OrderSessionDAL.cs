using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.DAL
{
    public class OrderSessionDAL
    {
        public int CreateSession(int patientID, int doctorID, string createdBy)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                INSERT INTO OrderSessions (PatientID, DoctorID, CreatedBy)
                VALUES (@pid, @did, @by);
                SELECT SCOPE_IDENTITY();", conn);
            cmd.Parameters.AddWithValue("@pid", patientID);
            cmd.Parameters.AddWithValue("@did", doctorID);
            cmd.Parameters.AddWithValue("@by", createdBy);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public OrderSession? GetOpenSession(int patientID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                SELECT TOP 1 * FROM OrderSessions
                WHERE PatientID = @pid AND Status = 'Open'
                ORDER BY SessionDate DESC", conn);
            cmd.Parameters.AddWithValue("@pid", patientID);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new OrderSession
            {
                SessionID = (int)r["SessionID"],
                PatientID = (int)r["PatientID"],
                SessionDate = (DateTime)r["SessionDate"],
                Status = r["Status"].ToString()!
            };
        }

        public List<OrderItem> GetItems(int sessionID)
        {
            var list = new List<OrderItem>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                SELECT * FROM OrderItems WHERE SessionID = @sid
                ORDER BY ItemID", conn);
            cmd.Parameters.AddWithValue("@sid", sessionID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new OrderItem
                {
                    ItemID = (int)r["ItemID"],
                    SessionID = (int)r["SessionID"],
                    ItemType = r["ItemType"].ToString()!,
                    ItemName = r["ItemName"].ToString()!,
                    ItemCode = r["ItemCode"]?.ToString() ?? "",
                    Qty = (int)r["Qty"],
                    UnitPrice = (decimal)r["UnitPrice"],
                    Discount = (decimal)r["Discount"],
                    Total = (decimal)r["Total"],
                    DrugID = (int)r["DrugID"],
                    Notes = r["Notes"]?.ToString() ?? ""
                });
            return list;
        }

        public void AddItem(OrderItem item)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                INSERT INTO OrderItems
                    (SessionID, ItemType, ItemName, ItemCode,
                     Qty, UnitPrice, Discount, Total, DrugID, Notes)
                VALUES
                    (@sid, @type, @name, @code,
                     @qty, @price, @disc, @total, @did, @notes)", conn);
            cmd.Parameters.AddWithValue("@sid", item.SessionID);
            cmd.Parameters.AddWithValue("@type", item.ItemType);
            cmd.Parameters.AddWithValue("@name", item.ItemName);
            cmd.Parameters.AddWithValue("@code", item.ItemCode ?? "");
            cmd.Parameters.AddWithValue("@qty", item.Qty);
            cmd.Parameters.AddWithValue("@price", item.UnitPrice);
            cmd.Parameters.AddWithValue("@disc", item.Discount);
            cmd.Parameters.AddWithValue("@total", item.Total);
            cmd.Parameters.AddWithValue("@did", item.DrugID);
            cmd.Parameters.AddWithValue("@notes", item.Notes ?? "");
            cmd.ExecuteNonQuery();
        }

        public void RemoveItem(int itemID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "DELETE FROM OrderItems WHERE ItemID = @id", conn);
            cmd.Parameters.AddWithValue("@id", itemID);
            cmd.ExecuteNonQuery();
        }

        public void UpdateDiscount(int itemID, decimal discount)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                UPDATE OrderItems
                SET Discount = @disc,
                    Total    = (UnitPrice * Qty) - @disc
                WHERE ItemID = @id", conn);
            cmd.Parameters.AddWithValue("@disc", discount);
            cmd.Parameters.AddWithValue("@id", itemID);
            cmd.ExecuteNonQuery();
        }

        public void CloseSession(int sessionID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                UPDATE OrderSessions SET Status = 'Billed'
                WHERE SessionID = @id", conn);
            cmd.Parameters.AddWithValue("@id", sessionID);
            cmd.ExecuteNonQuery();
        }

        public List<OrderSession> GetHistory(int patientID)
        {
            var list = new List<OrderSession>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                SELECT s.*, 
                       ISNULL(SUM(i.Total),0) AS GrandTotal,
                       COUNT(i.ItemID) AS ItemCount
                FROM OrderSessions s
                LEFT JOIN OrderItems i ON s.SessionID = i.SessionID
                WHERE s.PatientID = @pid
                GROUP BY s.SessionID, s.PatientID, s.DoctorID,
                         s.SessionDate, s.Status, s.Notes, s.CreatedBy
                ORDER BY s.SessionDate DESC", conn);
            cmd.Parameters.AddWithValue("@pid", patientID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new OrderSession
                {
                    SessionID = (int)r["SessionID"],
                    PatientID = (int)r["PatientID"],
                    SessionDate = (DateTime)r["SessionDate"],
                    Status = r["Status"].ToString()!,
                    GrandTotal = (decimal)r["GrandTotal"],
                    ItemCount = (int)r["ItemCount"]
                });
            return list;
        }
    }
}