using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.DAL
{
    public class LabOrderDAL
    {
        private string _conn => DBHelper.ConnectionString;

        // ── Lab Tests ────────────────────────────────
        public List<LabTest> GetAllLabTests(string category = "")
        {
            var list = new List<LabTest>();
            using var con = new SqlConnection(_conn);
            var sql = "SELECT * FROM LabTests WHERE IsActive=1"
                    + (string.IsNullOrEmpty(category) ? "" : " AND Category=@Cat")
                    + " ORDER BY Category, TestName";
            using var cmd = new SqlCommand(sql, con);
            if (!string.IsNullOrEmpty(category)) cmd.Parameters.AddWithValue("@Cat", category);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new LabTest
                {
                    LabTestID = (int)r["LabTestID"],
                    TestCode = r["TestCode"].ToString()!,
                    TestName = r["TestName"].ToString()!,
                    TestNameTh = r["TestNameTh"].ToString()!,
                    Category = r["Category"].ToString()!,
                    Price = (decimal)r["Price"],
                    TurnaroundH = (int)r["TurnaroundH"],
                    IsActive = (bool)r["IsActive"]
                });
            return list;
        }

        public List<LabTest> GetAllTests()
        {
            var list = new List<LabTest>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT * FROM LabTests ORDER BY TestName", conn);
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new LabTest
                {
                    LabTestID = (int)r["LabTestID"],
                    TestName = r["TestName"].ToString()!,
                    TestCode = r["TestCode"]?.ToString() ?? "",
                    Price = r["Price"] != DBNull.Value ? (decimal)r["Price"] : 0
                });
            return list;
        }

        public List<LabOrder> GetByPatient(int patientID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        SELECT o.*, p.FullName AS PatientName, d.FullName AS DoctorName
        FROM LabOrders o
        LEFT JOIN Patients p ON o.PatientID = p.PatientID
        LEFT JOIN Doctors  d ON o.DoctorID  = d.DoctorID
        WHERE o.PatientID = @pid
        ORDER BY o.OrderDate DESC", conn);
            cmd.Parameters.AddWithValue("@pid", patientID);
            using var r = cmd.ExecuteReader();
            var list = new List<LabOrder>();
            while (r.Read())
            {
                list.Add(new LabOrder
                {
                    LabOrderID = (int)r["LabOrderID"],
                    PatientID = (int)r["PatientID"],
                    DoctorID = (int)r["DoctorID"],
                    PatientName = r["PatientName"].ToString()!,
                    DoctorName = r["DoctorName"].ToString()!,
                    OrderNo = r["OrderNo"].ToString()!,
                    OrderDate = (DateTime)r["OrderDate"],
                    Status = r["Status"]?.ToString() ?? ""
                });
            }
            return list;
        }

        public List<string> GetCategories()
        {
            var list = new List<string> { "All" };
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(
                "SELECT DISTINCT Category FROM LabTests WHERE IsActive=1 ORDER BY Category", con);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read()) list.Add(r[0].ToString()!);
            return list;
        }

        // ── Lab Orders ───────────────────────────────
        public List<LabOrder> GetAllOrders(string search = "", string status = "All")
        {
            var list = new List<LabOrder>();
            using var con = new SqlConnection(_conn);
            var sql = @"
            SELECT o.*, p.FullName AS PatientName,
                   ISNULL(d.FullName, 'N/A') AS DoctorName,
                   COUNT(i.ItemID) AS TestCount,
                   ISNULL(SUM(i.Price),0) AS TotalPrice
            FROM LabOrders o
            LEFT JOIN Patients p ON o.PatientID = p.PatientID
            LEFT JOIN Doctors  d ON o.DoctorID  = d.DoctorID
            LEFT JOIN LabOrderItems i ON o.LabOrderID = i.LabOrderID
            WHERE (ISNULL(p.FullName,'') LIKE @S OR o.OrderNo LIKE @S)
            " + (status != "All" ? "AND o.Status=@Status " : "") + @"
            GROUP BY o.LabOrderID,o.OrderNo,o.PatientID,o.DoctorID,
                     o.OrderDate,o.Status,o.Notes,o.CreatedBy,o.CreatedAt,
                     p.FullName,d.FullName
            ORDER BY o.OrderDate DESC";
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@S", $"%{search}%");
            if (status != "All") cmd.Parameters.AddWithValue("@Status", status);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new LabOrder
                {
                    LabOrderID = (int)r["LabOrderID"],
                    OrderNo = r["OrderNo"].ToString()!,
                    PatientID = (int)r["PatientID"],
                    PatientName = r["PatientName"].ToString()!,
                    DoctorID = (int)r["DoctorID"],
                    DoctorName = r["DoctorName"].ToString()!,
                    OrderDate = (DateTime)r["OrderDate"],
                    Status = r["Status"].ToString()!,
                    Notes = r["Notes"]?.ToString() ?? "",
                    TestCount = (int)r["TestCount"],
                    TotalPrice = (decimal)r["TotalPrice"]
                });
            return list;
        }
        public List<LabTest> GetAllLabTestsAdmin()
        {
            var list = new List<LabTest>();
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(
                "SELECT * FROM LabTests ORDER BY Category, TestName", con);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new LabTest
                {
                    LabTestID = (int)r["LabTestID"],
                    TestCode = r["TestCode"].ToString()!,
                    TestName = r["TestName"].ToString()!,
                    TestNameTh = r["TestNameTh"].ToString()!,
                    Category = r["Category"].ToString()!,
                    Price = (decimal)r["Price"],
                    TurnaroundH = (int)r["TurnaroundH"],
                    IsActive = (bool)r["IsActive"]
                });
            return list;
        }

        public void AddLabTest(LabTest t)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(@"
        INSERT INTO LabTests (TestCode, TestName, TestNameTh, Category, Price, TurnaroundH, IsActive)
        VALUES (@code, @name, @nameTh, @cat, @price, @turnaround, 1)", con);
            cmd.Parameters.AddWithValue("@code", t.TestCode);
            cmd.Parameters.AddWithValue("@name", t.TestName);
            cmd.Parameters.AddWithValue("@nameTh", t.TestNameTh);
            cmd.Parameters.AddWithValue("@cat", t.Category);
            cmd.Parameters.AddWithValue("@price", t.Price);
            cmd.Parameters.AddWithValue("@turnaround", t.TurnaroundH);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void UpdateLabTest(LabTest t)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(@"
        UPDATE LabTests SET
            TestCode    = @code,
            TestName    = @name,
            TestNameTh  = @nameTh,
            Category    = @cat,
            Price       = @price,
            TurnaroundH = @turnaround
        WHERE LabTestID = @id", con);
            cmd.Parameters.AddWithValue("@code", t.TestCode);
            cmd.Parameters.AddWithValue("@name", t.TestName);
            cmd.Parameters.AddWithValue("@nameTh", t.TestNameTh);
            cmd.Parameters.AddWithValue("@cat", t.Category);
            cmd.Parameters.AddWithValue("@price", t.Price);
            cmd.Parameters.AddWithValue("@turnaround", t.TurnaroundH);
            cmd.Parameters.AddWithValue("@id", t.LabTestID);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void DeleteLabTest(int id)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(
                "UPDATE LabTests SET IsActive=0 WHERE LabTestID=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public List<LabOrderItem> GetOrderItems(int labOrderID)
        {
            var list = new List<LabOrderItem>();
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(@"
                SELECT i.*, t.TestCode, t.TestName, t.TestNameTh, t.Category
                FROM LabOrderItems i
                JOIN LabTests t ON i.LabTestID = t.LabTestID
                WHERE i.LabOrderID = @ID
                ORDER BY t.Category, t.TestName", con);
            cmd.Parameters.AddWithValue("@ID", labOrderID);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(new LabOrderItem
                {
                    ItemID = (int)r["ItemID"],
                    LabOrderID = (int)r["LabOrderID"],
                    LabTestID = (int)r["LabTestID"],
                    TestCode = r["TestCode"].ToString()!,
                    TestName = r["TestName"].ToString()!,
                    TestNameTh = r["TestNameTh"].ToString()!,
                    Category = r["Category"].ToString()!,
                    Price = (decimal)r["Price"],
                    Result = r["Result"]?.ToString() ?? "",
                    ResultDate = r["ResultDate"] as DateTime?,
                    Flag = r["Flag"]?.ToString() ?? ""
                });
            return list;
        }

        public string GenerateOrderNo()
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(
                "SELECT COUNT(*)+1 FROM LabOrders WHERE CAST(OrderDate AS DATE)=CAST(GETDATE() AS DATE)", con);
            con.Open();
            int seq = (int)cmd.ExecuteScalar();
            return $"LAB{DateTime.Now:yyyyMMdd}{seq:D3}";
        }

        public int CreateOrder(LabOrder order, List<LabTest> tests, int createdBy)
        {
            using var con = new SqlConnection(_conn);
            con.Open();
            using var tran = con.BeginTransaction();
            try
            {
                // Insert order
                using var cmd = new SqlCommand(@"
                    INSERT INTO LabOrders
                        (OrderNo,PatientID,DoctorID,OrderDate,Status,Notes,CreatedBy)
                    VALUES
                        (@No,@PID,@DID,GETDATE(),@St,@Notes,@By);
                    SELECT SCOPE_IDENTITY();", con, tran);
                cmd.Parameters.AddWithValue("@No", order.OrderNo);
                cmd.Parameters.AddWithValue("@PID", order.PatientID);
                cmd.Parameters.AddWithValue("@DID", order.DoctorID);
                cmd.Parameters.AddWithValue("@St", "Pending");
                cmd.Parameters.AddWithValue("@Notes", order.Notes);
                cmd.Parameters.AddWithValue("@By", createdBy);
                int newID = Convert.ToInt32(cmd.ExecuteScalar());

                // Insert items
                foreach (var t in tests)
                {
                    using var cmd2 = new SqlCommand(@"
                        INSERT INTO LabOrderItems (LabOrderID,LabTestID,Price)
                        VALUES (@OID,@TID,@Price)", con, tran);
                    cmd2.Parameters.AddWithValue("@OID", newID);
                    cmd2.Parameters.AddWithValue("@TID", t.LabTestID);
                    cmd2.Parameters.AddWithValue("@Price", t.Price);
                    cmd2.ExecuteNonQuery();
                }

                tran.Commit();
                return newID;
            }
            catch { tran.Rollback(); throw; }
        }

        public void UpdateStatus(int labOrderID, string status)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(
                "UPDATE LabOrders SET Status=@S WHERE LabOrderID=@ID", con);
            cmd.Parameters.AddWithValue("@S", status);
            cmd.Parameters.AddWithValue("@ID", labOrderID);
            con.Open(); cmd.ExecuteNonQuery();
        }

        public void SaveResult(int itemID, string result, string flag)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(@"
                UPDATE LabOrderItems
                SET Result=@R, Flag=@F, ResultDate=GETDATE()
                WHERE ItemID=@ID", con);
            cmd.Parameters.AddWithValue("@R", result);
            cmd.Parameters.AddWithValue("@F", flag);
            cmd.Parameters.AddWithValue("@ID", itemID);
            con.Open(); cmd.ExecuteNonQuery();
        }

        public void DeleteOrder(int labOrderID)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(@"
                DELETE FROM LabOrderItems WHERE LabOrderID=@ID;
                DELETE FROM LabOrders WHERE LabOrderID=@ID", con);
            cmd.Parameters.AddWithValue("@ID", labOrderID);
            con.Open(); cmd.ExecuteNonQuery();
        }
    }
}