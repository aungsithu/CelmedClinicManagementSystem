using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.DAL
{
    public class BillingDAL
    {
        public List<Billing> GetAllBilling(string search = "")
        {
            var list = new List<Billing>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT b.*, p.FullName AS PatientName
                           FROM Billing b
                           JOIN Patients p ON b.PatientID = p.PatientID
                           WHERE p.FullName LIKE @search
                           ORDER BY b.BillingDate DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search", $"%{search}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Billing
                {
                    BillingID = (int)reader["BillingID"],
                    AppointmentID = (int)reader["AppointmentID"],
                    PatientID = (int)reader["PatientID"],
                    PatientName = reader["PatientName"].ToString()!,
                    Amount = (decimal)reader["Amount"],
                    PaidAmount = (decimal)reader["PaidAmount"],
                    Status = reader["Status"].ToString()!,
                    BillingDate = (DateTime)reader["BillingDate"],
                    TotalAmount = (decimal)reader["Amount"],   // ← ADD
                    PaymentStatus = reader["PaymentStatus"] == DBNull.Value  // ← ADD
                    ? "Pending"
                    : reader["PaymentStatus"].ToString()!
                });
            }
            return list;
        }

        public void AddBilling(Billing b)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Billing 
                    (AppointmentID, PatientID, Amount, PaidAmount, 
                     Status, PaymentStatus, BillingDate, Notes, ItemType)
                   VALUES 
                    (@aid, @pid, @amount, @paid, 
                     @status, @pstatus, @date, @notes, @itype)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@aid", b.AppointmentID);
            cmd.Parameters.AddWithValue("@pid", b.PatientID);
            cmd.Parameters.AddWithValue("@amount", b.Amount);
            cmd.Parameters.AddWithValue("@paid", b.PaidAmount);
            cmd.Parameters.AddWithValue("@status", b.Status);
            cmd.Parameters.AddWithValue("@pstatus", b.PaymentStatus);
            cmd.Parameters.AddWithValue("@date", b.BillingDate == default ? DateTime.Now : b.BillingDate);
            cmd.Parameters.AddWithValue("@notes", b.Notes ?? "");
            cmd.Parameters.AddWithValue("@itype", b.ItemType ?? "");
            cmd.ExecuteNonQuery();
        }
        public List<Billing> GetTodayByPatient(int patientID)
        {
            var list = new List<Billing>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        SELECT b.*, p.FullName AS PatientName
        FROM Billing b
        LEFT JOIN Patients p ON b.PatientID = p.PatientID
        WHERE b.PatientID = @pid
          AND CAST(b.BillingDate AS DATE) = CAST(GETDATE() AS DATE)
        ORDER BY b.BillingDate DESC", conn);
            cmd.Parameters.AddWithValue("@pid", patientID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new Billing
                {
                    BillingID = (int)r["BillingID"],
                    PatientID = (int)r["PatientID"],
                    AppointmentID = (int)r["AppointmentID"],
                    Amount = (decimal)r["Amount"],
                    PaidAmount = (decimal)r["PaidAmount"],
                    PaymentStatus = r["PaymentStatus"].ToString()!,
                    TotalAmount = r["Amount"] != DBNull.Value ? (decimal)r["Amount"] : 0,
                    Status = r["Status"].ToString()!,
                    BillingDate = (DateTime)r["BillingDate"],
                    PatientName = r["PatientName"]?.ToString() ?? "",
                    Notes = r["Notes"] != DBNull.Value ? r["Notes"].ToString()! : "",
                    ItemType = r["ItemType"] != DBNull.Value ? r["ItemType"].ToString()! : ""
                });
            return list;
        }

        public List<Billing> GetByPatient(int patientID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        SELECT b.*, p.FullName AS PatientName
        FROM Billing b
        LEFT JOIN Patients p ON b.PatientID = p.PatientID
        WHERE b.PatientID = @pid
        ORDER BY b.BillingDate DESC", conn);
            cmd.Parameters.AddWithValue("@pid", patientID);
            using var r = cmd.ExecuteReader();
            var list = new List<Billing>();
            while (r.Read())
                list.Add(new Billing
                {
                    BillingID = (int)r["BillingID"],
                    PatientID = (int)r["PatientID"],
                    PatientName = r["PatientName"].ToString()!,
                    Amount = (decimal)r["Amount"],
                    PaidAmount = (decimal)r["PaidAmount"],
                    TotalAmount = (decimal)r["Amount"],
                    Status = r["Status"].ToString()!,
                    BillingDate = (DateTime)r["BillingDate"],
                    PaymentStatus = r["PaymentStatus"] == DBNull.Value
                                   ? "Pending" : r["PaymentStatus"].ToString()!
                });
            return list;
        }

        public void UpdateBilling(int id, decimal paidAmount, string status)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE Billing SET PaidAmount=@paid, Status=@status WHERE BillingID=@id", conn);
            cmd.Parameters.AddWithValue("@paid", paidAmount);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }
        public void DeleteBilling(int billingID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "DELETE FROM Billing WHERE BillingID = @id", conn);
            cmd.Parameters.AddWithValue("@id", billingID);
            cmd.ExecuteNonQuery();
        }
        public void UpdatePaymentStatus(int billingID, string status)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        UPDATE Billing 
        SET PaymentStatus = @status 
        WHERE BillingID = @id", conn);
            cmd.Parameters.AddWithValue("@status", status);
            cmd.Parameters.AddWithValue("@id", billingID);
            cmd.ExecuteNonQuery();
        }
        public Billing? GetBillingById(int id)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT b.*, p.FullName AS PatientName
                   FROM Billing b
                   JOIN Patients p ON b.PatientID = p.PatientID
                   WHERE b.BillingID = @id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", id);
            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Billing
                {
                    BillingID = (int)reader["BillingID"],
                    AppointmentID = (int)reader["AppointmentID"],
                    PatientID = (int)reader["PatientID"],
                    PatientName = reader["PatientName"].ToString()!,
                    Amount = (decimal)reader["Amount"],
                    PaidAmount = (decimal)reader["PaidAmount"],
                    Status = reader["Status"].ToString()!,
                    BillingDate = (DateTime)reader["BillingDate"],
                };
            }
            return null;
        }
       
        public decimal GetTotalRevenue()
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT ISNULL(SUM(PaidAmount), 0) FROM Billing", conn);
            return (decimal)cmd.ExecuteScalar()!;
        }

        public Dictionary<string, decimal> GetMonthlyRevenue(int year)
        {
            var result = new Dictionary<string, decimal>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT MONTH(BillingDate) AS Month, 
                   ISNULL(SUM(PaidAmount), 0) AS Total
                   FROM Billing
                   WHERE YEAR(BillingDate) = @year
                   GROUP BY MONTH(BillingDate)
                   ORDER BY MONTH(BillingDate)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@year", year);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int month = (int)reader["Month"];
                decimal total = (decimal)reader["Total"];
                result[new DateTime(year, month, 1).ToString("MMM")] = total;
            }
            return result;
        }

        public Dictionary<string, int> GetBillingStatusCount()
        {
            var result = new Dictionary<string, int>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT Status, COUNT(*) AS Count 
                   FROM Billing GROUP BY Status";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result[reader["Status"].ToString()!] = (int)reader["Count"];
            }
            return result;
        }
        public List<Billing> GetBillingPaged(int pageNumber, int pageSize, string search = "")
        {
            var list = new List<Billing>();
            string where = string.IsNullOrWhiteSpace(search)
                ? ""
                : "WHERE p.FullName LIKE @s";

            string sql = $@"
            SELECT * FROM (
                SELECT b.*, p.FullName AS PatientName,
                       ROW_NUMBER() OVER (ORDER BY b.BillingDate DESC) AS RowNum
                FROM Billing b
                JOIN Patients p ON b.PatientID = p.PatientID
                {where}
            ) AS Paged
            WHERE RowNum BETWEEN @start AND @end";

            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");
            cmd.Parameters.AddWithValue("@start", (pageNumber - 1) * pageSize + 1);
            cmd.Parameters.AddWithValue("@end", pageNumber * pageSize);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Billing
                {
                    BillingID = (int)reader["BillingID"],
                    AppointmentID = (int)reader["AppointmentID"],
                    PatientID = (int)reader["PatientID"],
                    PatientName = reader["PatientName"].ToString()!,
                    Amount = (decimal)reader["Amount"],
                    PaidAmount = (decimal)reader["PaidAmount"],
                    TotalAmount = (decimal)reader["Amount"],
                    Status = reader["Status"].ToString()!,
                    BillingDate = (DateTime)reader["BillingDate"],
                    PaymentStatus = reader["PaymentStatus"] == DBNull.Value
                        ? "Pending" : reader["PaymentStatus"].ToString()!
                });
            }
            return list;
        }

        public int GetBillingCount(string search = "")
        {
            string where = string.IsNullOrWhiteSpace(search)
                ? ""
                : "WHERE p.FullName LIKE @s";

            string sql = $@"
            SELECT COUNT(*) FROM Billing b
            JOIN Patients p ON b.PatientID = p.PatientID
            {where}";

            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrWhiteSpace(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");
            return (int)cmd.ExecuteScalar()!;
        }
    }

}