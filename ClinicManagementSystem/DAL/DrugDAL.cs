using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.DAL
{
    public class DrugDAL
    {
        // ── DRUGS ─────────────────────────────────────────
        public List<Drug> GetAllDrugs(string search = "", string filter = "All")
        {
            var list = new List<Drug>();
            using var conn = DBHelper.GetConnection();
            conn.Open();

            string sql = @"SELECT * FROM Drugs WHERE IsActive=1";
            if (!string.IsNullOrEmpty(search))
                sql += " AND (DrugName LIKE @s OR DrugNameTh LIKE @s OR DrugCode LIKE @s)";
            if (filter == "LowStock")
                sql += " AND CurrentStock <= MinStock AND CurrentStock > 0";
            else if (filter == "OutOfStock")
                sql += " AND CurrentStock <= 0";
            sql += " ORDER BY DrugName";

            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrEmpty(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapDrug(reader));
            return list;
        }

        public (int success, int skipped, List<string> errors) ImportDrugs(List<Drug> drugs)
        {
            int success = 0, skipped = 0;
            var errors = new List<string>();

            using var conn = DBHelper.GetConnection();
            conn.Open();

            foreach (var d in drugs)
            {
                try
                {
                    // Check if DrugCode already exists
                    using var cmdCheck = new SqlCommand(
                        "SELECT COUNT(*) FROM Drugs WHERE DrugCode = @code", conn);
                    cmdCheck.Parameters.AddWithValue("@code", d.DrugCode);
                    int exists = (int)cmdCheck.ExecuteScalar();

                    if (exists > 0)
                    {
                        skipped++;
                        continue;
                    }

                    using var cmd = new SqlCommand(@"
                INSERT INTO Drugs 
                    (DrugCode, DrugName, GenericName, Category, Unit, 
                     UnitPrice, SellPrice, MinStock, CurrentStock, Description, IsActive)
                VALUES 
                    (@code, @name, @generic, @cat, @unit,
                     @price, @sell, @min, @stock, @desc, 1)", conn);

                    cmd.Parameters.AddWithValue("@code", d.DrugCode);
                    cmd.Parameters.AddWithValue("@name", d.DrugName);
                    cmd.Parameters.AddWithValue("@generic", (object?)d.GenericName ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@cat", (object?)d.Category ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@unit", d.Unit ?? "เม็ด");
                    cmd.Parameters.AddWithValue("@price", d.UnitPrice);
                    cmd.Parameters.AddWithValue("@sell", d.SellPrice > 0 ? d.SellPrice : d.UnitPrice);
                    cmd.Parameters.AddWithValue("@min", d.MinStock > 0 ? d.MinStock : 10);
                    cmd.Parameters.AddWithValue("@stock", d.CurrentStock);
                    cmd.Parameters.AddWithValue("@desc", (object?)d.Description ?? DBNull.Value);
                    cmd.ExecuteNonQuery();
                    success++;
                }
                catch (Exception ex)
                {
                    errors.Add($"Row {d.DrugCode}: {ex.Message}");
                }
            }
            return (success, skipped, errors);
        }

        public List<Drug> GetLowStockDrugs()
        {
            var list = new List<Drug>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT * FROM Drugs 
                           WHERE IsActive=1 AND CurrentStock <= MinStock
                           ORDER BY CurrentStock ASC";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapDrug(reader));
            return list;
        }

        public void AddDrug(Drug d)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Drugs 
                (DrugCode, DrugName, DrugNameTh, Category, Unit,
                 UnitPrice, SellPrice, MinStock, CurrentStock, Description)
                VALUES 
                (@code, @name, @nameTh, @cat, @unit,
                 @cost, @sell, @min, @stock, @desc)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code", d.DrugCode);
            cmd.Parameters.AddWithValue("@name", d.DrugName);
            cmd.Parameters.AddWithValue("@nameTh", d.DrugNameTh);
            cmd.Parameters.AddWithValue("@cat", d.Category);
            cmd.Parameters.AddWithValue("@unit", d.Unit);
            cmd.Parameters.AddWithValue("@cost", d.UnitPrice);
            cmd.Parameters.AddWithValue("@sell", d.SellPrice);
            cmd.Parameters.AddWithValue("@min", d.MinStock);
            cmd.Parameters.AddWithValue("@stock", d.CurrentStock);
            cmd.Parameters.AddWithValue("@desc", d.Description);
            cmd.ExecuteNonQuery();
        }

        public void UpdateDrug(Drug d)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Drugs SET
                DrugCode=@code, DrugName=@name, DrugNameTh=@nameTh,
                Category=@cat, Unit=@unit, UnitPrice=@cost,
                SellPrice=@sell, MinStock=@min, Description=@desc
                WHERE DrugID=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code", d.DrugCode);
            cmd.Parameters.AddWithValue("@name", d.DrugName);
            cmd.Parameters.AddWithValue("@nameTh", d.DrugNameTh);
            cmd.Parameters.AddWithValue("@cat", d.Category);
            cmd.Parameters.AddWithValue("@unit", d.Unit);
            cmd.Parameters.AddWithValue("@cost", d.UnitPrice);
            cmd.Parameters.AddWithValue("@sell", d.SellPrice);
            cmd.Parameters.AddWithValue("@min", d.MinStock);
            cmd.Parameters.AddWithValue("@desc", d.Description);
            cmd.Parameters.AddWithValue("@id", d.DrugID);
            cmd.ExecuteNonQuery();
        }

        public void DeleteDrug(int id)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE Drugs SET IsActive=0 WHERE DrugID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ── STOCK MOVEMENT ────────────────────────────────
        public void StockIn(int drugId, int qty, string batchNo,
            decimal costPrice, DateTime expiryDate, string supplier, string remark)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                // Get current stock
                var getStock = new SqlCommand(
                    "SELECT CurrentStock FROM Drugs WHERE DrugID=@id",
                    conn, trans);
                getStock.Parameters.AddWithValue("@id", drugId);
                int before = (int)getStock.ExecuteScalar()!;
                int after = before + qty;

                // Update stock
                var updateStock = new SqlCommand(
                    "UPDATE Drugs SET CurrentStock=@stock WHERE DrugID=@id",
                    conn, trans);
                updateStock.Parameters.AddWithValue("@stock", after);
                updateStock.Parameters.AddWithValue("@id", drugId);
                updateStock.ExecuteNonQuery();

                // Add batch
                var addBatch = new SqlCommand(@"
                    INSERT INTO DrugBatches 
                    (DrugID, BatchNumber, Quantity, RemainingQty, 
                     CostPrice, ExpiryDate, Supplier)
                    VALUES (@did, @batch, @qty, @qty, @cost, @exp, @sup)",
                    conn, trans);
                addBatch.Parameters.AddWithValue("@did", drugId);
                addBatch.Parameters.AddWithValue("@batch", batchNo);
                addBatch.Parameters.AddWithValue("@qty", qty);
                addBatch.Parameters.AddWithValue("@cost", costPrice);
                addBatch.Parameters.AddWithValue("@exp", expiryDate);
                addBatch.Parameters.AddWithValue("@sup", supplier);
                addBatch.ExecuteNonQuery();

                // Log movement
                LogMovement(conn, trans, drugId, "IN", qty,
                    before, after, batchNo, remark);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public void StockOut(int drugId, int qty, string reference, string remark)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                var getStock = new SqlCommand(
                    "SELECT CurrentStock FROM Drugs WHERE DrugID=@id",
                    conn, trans);
                getStock.Parameters.AddWithValue("@id", drugId);
                int before = (int)getStock.ExecuteScalar()!;
                int after = Math.Max(0, before - qty);

                var updateStock = new SqlCommand(
                    "UPDATE Drugs SET CurrentStock=@stock WHERE DrugID=@id",
                    conn, trans);
                updateStock.Parameters.AddWithValue("@stock", after);
                updateStock.Parameters.AddWithValue("@id", drugId);
                updateStock.ExecuteNonQuery();

                LogMovement(conn, trans, drugId, "OUT", qty,
                    before, after, reference, remark);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public void AdjustStock(int drugId, int newQty, string remark)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                var getStock = new SqlCommand(
                    "SELECT CurrentStock FROM Drugs WHERE DrugID=@id",
                    conn, trans);
                getStock.Parameters.AddWithValue("@id", drugId);
                int before = (int)getStock.ExecuteScalar()!;

                var updateStock = new SqlCommand(
                    "UPDATE Drugs SET CurrentStock=@stock WHERE DrugID=@id",
                    conn, trans);
                updateStock.Parameters.AddWithValue("@stock", newQty);
                updateStock.Parameters.AddWithValue("@id", drugId);
                updateStock.ExecuteNonQuery();

                LogMovement(conn, trans, drugId, "ADJUST",
                    newQty - before, before, newQty, "ADJUST", remark);

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        private void LogMovement(SqlConnection conn, SqlTransaction trans,
            int drugId, string type, int qty, int before, int after,
            string reference, string remark)
        {
            var cmd = new SqlCommand(@"
                INSERT INTO DrugStockMovements
                (DrugID, MovementType, Quantity, BeforeStock, 
                 AfterStock, Reference, Remark, CreatedBy)
                VALUES (@did, @type, @qty, @before, 
                        @after, @ref, @remark, @by)",
                conn, trans);
            cmd.Parameters.AddWithValue("@did", drugId);
            cmd.Parameters.AddWithValue("@type", type);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@before", before);
            cmd.Parameters.AddWithValue("@after", after);
            cmd.Parameters.AddWithValue("@ref", reference);
            cmd.Parameters.AddWithValue("@remark", remark);
            cmd.Parameters.AddWithValue("@by",
                Program.CurrentUser?.FullName ?? "System");
            cmd.ExecuteNonQuery();
        }

        // ── BATCHES ───────────────────────────────────────
        public List<DrugBatch> GetBatches(int drugId = 0)
        {
            var list = new List<DrugBatch>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT b.*, d.DrugName FROM DrugBatches b
                           JOIN Drugs d ON b.DrugID = d.DrugID
                           WHERE b.IsActive=1";
            if (drugId > 0) sql += " AND b.DrugID=@did";
            sql += " ORDER BY b.ExpiryDate ASC";

            using var cmd = new SqlCommand(sql, conn);
            if (drugId > 0)
                cmd.Parameters.AddWithValue("@did", drugId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DrugBatch
                {
                    BatchID = (int)reader["BatchID"],
                    DrugID = (int)reader["DrugID"],
                    DrugName = reader["DrugName"].ToString()!,
                    BatchNumber = reader["BatchNumber"].ToString()!,
                    Quantity = (int)reader["Quantity"],
                    RemainingQty = (int)reader["RemainingQty"],
                    CostPrice = (decimal)reader["CostPrice"],
                    ExpiryDate = (DateTime)reader["ExpiryDate"],
                    ReceivedDate = (DateTime)reader["ReceivedDate"],
                    Supplier = reader["Supplier"].ToString()!,
                    IsActive = (bool)reader["IsActive"]
                });
            }
            return list;
        }

        public List<DrugBatch> GetExpiringBatches(int days = 90)
        {
            var list = new List<DrugBatch>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT b.*, d.DrugName FROM DrugBatches b
                           JOIN Drugs d ON b.DrugID = d.DrugID
                           WHERE b.IsActive=1 AND b.RemainingQty > 0
                           AND b.ExpiryDate <= DATEADD(DAY, @days, GETDATE())
                           ORDER BY b.ExpiryDate ASC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@days", days);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DrugBatch
                {
                    BatchID = (int)reader["BatchID"],
                    DrugID = (int)reader["DrugID"],
                    DrugName = reader["DrugName"].ToString()!,
                    BatchNumber = reader["BatchNumber"].ToString()!,
                    Quantity = (int)reader["Quantity"],
                    RemainingQty = (int)reader["RemainingQty"],
                    CostPrice = (decimal)reader["CostPrice"],
                    ExpiryDate = (DateTime)reader["ExpiryDate"],
                    ReceivedDate = (DateTime)reader["ReceivedDate"],
                    Supplier = reader["Supplier"].ToString()!,
                });
            }
            return list;
        }

        public List<DrugStockMovement> GetMovements(int drugId = 0)
        {
            var list = new List<DrugStockMovement>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT m.*, d.DrugName FROM DrugStockMovements m
                           JOIN Drugs d ON m.DrugID = d.DrugID WHERE 1=1";
            if (drugId > 0) sql += " AND m.DrugID=@did";
            sql += " ORDER BY m.CreatedAt DESC";

            using var cmd = new SqlCommand(sql, conn);
            if (drugId > 0)
                cmd.Parameters.AddWithValue("@did", drugId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new DrugStockMovement
                {
                    MovementID = (int)reader["MovementID"],
                    DrugID = (int)reader["DrugID"],
                    DrugName = reader["DrugName"].ToString()!,
                    MovementType = reader["MovementType"].ToString()!,
                    Quantity = (int)reader["Quantity"],
                    BeforeStock = (int)reader["BeforeStock"],
                    AfterStock = (int)reader["AfterStock"],
                    Reference = reader["Reference"].ToString()!,
                    Remark = reader["Remark"].ToString()!,
                    CreatedBy = reader["CreatedBy"].ToString()!,
                    CreatedAt = (DateTime)reader["CreatedAt"]
                });
            }
            return list;
        }
        public bool DeductStock(int drugID, int qty, string prescriptionRef)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var tran = conn.BeginTransaction();
            try
            {
                // Get current stock
                using var cmdGet = new SqlCommand(
                    "SELECT CurrentStock FROM Drugs WHERE DrugID = @id", conn, tran);
                cmdGet.Parameters.AddWithValue("@id", drugID);
                int current = Convert.ToInt32(cmdGet.ExecuteScalar());

                if (current < qty)
                {
                    tran.Rollback();
                    return false; // Not enough stock
                }

                int after = current - qty;

                // Deduct from Drugs table
                using var cmdUpdate = new SqlCommand(
                    "UPDATE Drugs SET CurrentStock = @after WHERE DrugID = @id",
                    conn, tran);
                cmdUpdate.Parameters.AddWithValue("@after", after);
                cmdUpdate.Parameters.AddWithValue("@id", drugID);
                cmdUpdate.ExecuteNonQuery();

                // Log movement OUT
                using var cmdLog = new SqlCommand(@"
            INSERT INTO DrugStockMovements
                (DrugID, MovementType, Quantity, BeforeStock, AfterStock, Reference, MovementDate)
            VALUES
                (@did, 'OUT', @qty, @before, @after, @ref, GETDATE())",
                    conn, tran);
                cmdLog.Parameters.AddWithValue("@did", drugID);
                cmdLog.Parameters.AddWithValue("@qty", qty);
                cmdLog.Parameters.AddWithValue("@before", current);
                cmdLog.Parameters.AddWithValue("@after", after);
                cmdLog.Parameters.AddWithValue("@ref", prescriptionRef);
                cmdLog.ExecuteNonQuery();

                tran.Commit();
                return true;
            }
            catch
            {
                tran.Rollback();
                return false;
            }
        }

        public Drug? GetDrugByID(int drugID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT * FROM Drugs WHERE DrugID = @id", conn);
            cmd.Parameters.AddWithValue("@id", drugID);
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Drug
            {
                DrugID = (int)r["DrugID"],
                DrugName = r["DrugName"].ToString()!,
                CurrentStock = (int)r["CurrentStock"],
                Unit = r["Unit"]?.ToString() ?? ""
            };
        }

        public int GetLowStockCount() =>
            GetLowStockDrugs().Count;

        public int GetExpiringCount() =>
            GetExpiringBatches(90).Count;

        private static Drug MapDrug(SqlDataReader r)
        {
            string desc = r["Description"]?.ToString() ?? "";
            string displayCode = r["DrugCode"].ToString()!;

            // Extract old Celmed code from Description (e.g. "Old ID: W-00000" → "W-00000")
            if (desc.Contains("Old ID:"))
                displayCode = desc.Replace("Old ID:", "").Trim();

            return new Drug
            {
                DrugID = (int)r["DrugID"],
                DrugCode = r["DrugCode"].ToString()!,
                DisplayCode = displayCode,
                DrugName = r["DrugName"].ToString()!,
                DrugNameTh = r["DrugNameTh"].ToString()!,
                Category = r["Category"].ToString()!,
                Unit = r["Unit"].ToString()!,
                UnitPrice = (decimal)r["UnitPrice"],
                SellPrice = (decimal)r["SellPrice"],
                MinStock = (int)r["MinStock"],
                CurrentStock = (int)r["CurrentStock"],
                IsActive = (bool)r["IsActive"],
                Description = desc,
            };
        }
        public List<Drug> GetDrugsPaged(int pageNumber, int pageSize, string search = "", string filter = "All")
        {
            string where = "WHERE IsActive=1";
            if (!string.IsNullOrEmpty(search))
                where += " AND (DrugName LIKE @s OR DrugNameTh LIKE @s OR DrugCode LIKE @s)";
            if (filter == "LowStock")
                where += " AND CurrentStock <= MinStock AND CurrentStock > 0";
            else if (filter == "OutOfStock")
                where += " AND CurrentStock <= 0";

            string sql = $@"
                SELECT * FROM (
                    SELECT *, ROW_NUMBER() OVER (ORDER BY DrugName) AS RowNum
                    FROM Drugs
                    {where}
                ) AS Paged
                WHERE RowNum BETWEEN @start AND @end";

            var list = new List<Drug>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrEmpty(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");
            cmd.Parameters.AddWithValue("@start", (pageNumber - 1) * pageSize + 1);
            cmd.Parameters.AddWithValue("@end", pageNumber * pageSize);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapDrug(reader));
            return list;
        }

        public int GetDrugCount(string search = "", string filter = "All")
        {
            string where = "WHERE IsActive=1";
            if (!string.IsNullOrEmpty(search))
                where += " AND (DrugName LIKE @s OR DrugNameTh LIKE @s OR DrugCode LIKE @s)";
            if (filter == "LowStock")
                where += " AND CurrentStock <= MinStock AND CurrentStock > 0";
            else if (filter == "OutOfStock")
                where += " AND CurrentStock <= 0";

            string sql = $"SELECT COUNT(*) FROM Drugs {where}";
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrEmpty(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");
            return (int)cmd.ExecuteScalar()!;
        }
    }
}