using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.DAL
{
    public class PackageDAL
    {
        // ── TREATMENTS ────────────────────────────────────
        public List<Treatment> GetAllTreatments(string search = "")
        {
            var list = new List<Treatment>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT * FROM Treatments WHERE IsActive=1";
            if (!string.IsNullOrEmpty(search))
                sql += " AND (TreatmentName LIKE @s OR TreatmentNameTh LIKE @s)";
            sql += " ORDER BY TreatmentName";
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrEmpty(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapTreatment(reader));
            return list;
        }

        public void AddTreatment(Treatment t)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Treatments
                (TreatmentCode, TreatmentName, TreatmentNameTh,
                 Category, Price, Duration, Description)
                VALUES (@code, @name, @nameTh, @cat, @price, @dur, @desc)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code", t.TreatmentCode);
            cmd.Parameters.AddWithValue("@name", t.TreatmentName);
            cmd.Parameters.AddWithValue("@nameTh", t.TreatmentNameTh);
            cmd.Parameters.AddWithValue("@cat", t.Category);
            cmd.Parameters.AddWithValue("@price", t.Price);
            cmd.Parameters.AddWithValue("@dur", t.Duration);
            cmd.Parameters.AddWithValue("@desc", t.Description);
            cmd.ExecuteNonQuery();
        }

        public void UpdateTreatment(Treatment t)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Treatments SET
                TreatmentCode=@code, TreatmentName=@name, TreatmentNameTh=@nameTh,
                Category=@cat, Price=@price, Duration=@dur, Description=@desc
                WHERE TreatmentID=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code", t.TreatmentCode);
            cmd.Parameters.AddWithValue("@name", t.TreatmentName);
            cmd.Parameters.AddWithValue("@nameTh", t.TreatmentNameTh);
            cmd.Parameters.AddWithValue("@cat", t.Category);
            cmd.Parameters.AddWithValue("@price", t.Price);
            cmd.Parameters.AddWithValue("@dur", t.Duration);
            cmd.Parameters.AddWithValue("@desc", t.Description);
            cmd.Parameters.AddWithValue("@id", t.TreatmentID);
            cmd.ExecuteNonQuery();
        }

        public void DeleteTreatment(int id)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE Treatments SET IsActive=0 WHERE TreatmentID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ── PACKAGES ──────────────────────────────────────
        public List<Package> GetAllPackages(string search = "")
        {
            var list = new List<Package>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT * FROM Packages WHERE IsActive=1";
            if (!string.IsNullOrEmpty(search))
                sql += " AND (PackageName LIKE @s OR PackageNameTh LIKE @s)";
            sql += " ORDER BY PackageName";
            using var cmd = new SqlCommand(sql, conn);
            if (!string.IsNullOrEmpty(search))
                cmd.Parameters.AddWithValue("@s", $"%{search}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapPackage(reader));
            return list;
        }

        public void AddPackage(Package p)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Packages
                (PackageCode, PackageName, PackageNameTh, Category,
                 TotalSessions, Price, ValidityDays, Description)
                VALUES (@code, @name, @nameTh, @cat,
                        @sessions, @price, @validity, @desc)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code", p.PackageCode);
            cmd.Parameters.AddWithValue("@name", p.PackageName);
            cmd.Parameters.AddWithValue("@nameTh", p.PackageNameTh);
            cmd.Parameters.AddWithValue("@cat", p.Category);
            cmd.Parameters.AddWithValue("@sessions", p.TotalSessions);
            cmd.Parameters.AddWithValue("@price", p.Price);
            cmd.Parameters.AddWithValue("@validity", p.ValidityDays);
            cmd.Parameters.AddWithValue("@desc", p.Description);
            cmd.ExecuteNonQuery();
        }

        public void UpdatePackage(Package p)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Packages SET
                PackageCode=@code, PackageName=@name, PackageNameTh=@nameTh,
                Category=@cat, TotalSessions=@sessions, Price=@price,
                ValidityDays=@validity, Description=@desc
                WHERE PackageID=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@code", p.PackageCode);
            cmd.Parameters.AddWithValue("@name", p.PackageName);
            cmd.Parameters.AddWithValue("@nameTh", p.PackageNameTh);
            cmd.Parameters.AddWithValue("@cat", p.Category);
            cmd.Parameters.AddWithValue("@sessions", p.TotalSessions);
            cmd.Parameters.AddWithValue("@price", p.Price);
            cmd.Parameters.AddWithValue("@validity", p.ValidityDays);
            cmd.Parameters.AddWithValue("@desc", p.Description);
            cmd.Parameters.AddWithValue("@id", p.PackageID);
            cmd.ExecuteNonQuery();
        }

        public void DeletePackage(int id)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE Packages SET IsActive=0 WHERE PackageID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        // ── PATIENT PACKAGES ──────────────────────────────
        public List<PatientPackage> GetPatientPackages(
            int patientId = 0, string status = "All")
        {
            var list = new List<PatientPackage>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT pp.*, p.FullName AS PatientName,
                           pk.PackageName, pk.PackageNameTh,
                           d.FullName AS DoctorName
                           FROM PatientPackages pp
                           JOIN Patients p  ON pp.PatientID  = p.PatientID
                           JOIN Packages pk ON pp.PackageID  = pk.PackageID
                           LEFT JOIN Doctors d ON pp.DoctorID = d.DoctorID
                           WHERE 1=1";
            if (patientId > 0) sql += " AND pp.PatientID=@pid";
            if (status != "All") sql += " AND pp.Status=@status";
            sql += " ORDER BY pp.PurchaseDate DESC";

            using var cmd = new SqlCommand(sql, conn);
            if (patientId > 0)
                cmd.Parameters.AddWithValue("@pid", patientId);
            if (status != "All")
                cmd.Parameters.AddWithValue("@status", status);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                list.Add(MapPatientPackage(reader));
            return list;
        }

        public void SellPackage(PatientPackage pp)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO PatientPackages
                (PatientID, PackageID, DoctorID, TotalSessions,
                 UsedSessions, RemainingSessions, PurchaseDate,
                 ExpiryDate, PricePaid, Status, Notes)
                VALUES (@pid, @pkid, @did, @total,
                        0, @total, @purchase, @expiry,
                        @price, 'Active', @notes)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@pid", pp.PatientID);
            cmd.Parameters.AddWithValue("@pkid", pp.PackageID);
            cmd.Parameters.AddWithValue("@did", pp.DoctorID == 0
                ? DBNull.Value : pp.DoctorID);
            cmd.Parameters.AddWithValue("@total", pp.TotalSessions);
            cmd.Parameters.AddWithValue("@purchase", pp.PurchaseDate);
            cmd.Parameters.AddWithValue("@expiry", pp.ExpiryDate);
            cmd.Parameters.AddWithValue("@price", pp.PricePaid);
            cmd.Parameters.AddWithValue("@notes", pp.Notes);
            cmd.ExecuteNonQuery();
        }

        public void UseSession(int patientPackageId, int treatmentId,
            int doctorId, string notes)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var trans = conn.BeginTransaction();
            try
            {
                // Get current usage
                var getCmd = new SqlCommand(
                    @"SELECT UsedSessions, RemainingSessions, TotalSessions
                      FROM PatientPackages WHERE PatientPackageID=@id",
                    conn, trans);
                getCmd.Parameters.AddWithValue("@id", patientPackageId);
                using var r = getCmd.ExecuteReader();
                r.Read();
                int used = (int)r["UsedSessions"];
                int remaining = (int)r["RemainingSessions"];
                int total = (int)r["TotalSessions"];
                r.Close();

                if (remaining <= 0)
                    throw new Exception("No remaining sessions!");

                int newUsed = used + 1;
                int newRemaining = remaining - 1;
                string newStatus = newRemaining == 0 ? "Completed" : "Active";

                // Update patient package
                var updateCmd = new SqlCommand(
                    @"UPDATE PatientPackages SET
                      UsedSessions=@used, RemainingSessions=@remaining,
                      Status=@status WHERE PatientPackageID=@id",
                    conn, trans);
                updateCmd.Parameters.AddWithValue("@used", newUsed);
                updateCmd.Parameters.AddWithValue("@remaining", newRemaining);
                updateCmd.Parameters.AddWithValue("@status", newStatus);
                updateCmd.Parameters.AddWithValue("@id", patientPackageId);
                updateCmd.ExecuteNonQuery();

                // Get patient ID
                var getPidCmd = new SqlCommand(
                    "SELECT PatientID FROM PatientPackages WHERE PatientPackageID=@id",
                    conn, trans);
                getPidCmd.Parameters.AddWithValue("@id", patientPackageId);
                int patientId = (int)getPidCmd.ExecuteScalar()!;

                // Log usage
                var logCmd = new SqlCommand(
                    @"INSERT INTO PackageUsage
                      (PatientPackageID, PatientID, TreatmentID,
                       DoctorID, UsageDate, Notes, CreatedBy)
                      VALUES (@ppid, @pid, @tid, @did,
                              GETDATE(), @notes, @by)",
                    conn, trans);
                logCmd.Parameters.AddWithValue("@ppid", patientPackageId);
                logCmd.Parameters.AddWithValue("@pid", patientId);
                logCmd.Parameters.AddWithValue("@tid", treatmentId == 0
                    ? DBNull.Value : treatmentId);
                logCmd.Parameters.AddWithValue("@did", doctorId == 0
                    ? DBNull.Value : doctorId);
                logCmd.Parameters.AddWithValue("@notes", notes);
                logCmd.Parameters.AddWithValue("@by",
                    Program.CurrentUser?.FullName ?? "System");
                logCmd.ExecuteNonQuery();

                trans.Commit();
            }
            catch
            {
                trans.Rollback();
                throw;
            }
        }

        public List<PackageUsage> GetUsageHistory(int patientPackageId)
        {
            var list = new List<PackageUsage>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT pu.*, p.FullName AS PatientName,
                           t.TreatmentName, d.FullName AS DoctorName
                           FROM PackageUsage pu
                           JOIN Patients p ON pu.PatientID = p.PatientID
                           LEFT JOIN Treatments t ON pu.TreatmentID = t.TreatmentID
                           LEFT JOIN Doctors d ON pu.DoctorID = d.DoctorID
                           WHERE pu.PatientPackageID=@id
                           ORDER BY pu.UsageDate DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", patientPackageId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new PackageUsage
                {
                    UsageID = (int)reader["UsageID"],
                    PatientPackageID = (int)reader["PatientPackageID"],
                    PatientID = (int)reader["PatientID"],
                    PatientName = reader["PatientName"].ToString()!,
                    TreatmentName = reader["TreatmentName"] == DBNull.Value
                        ? "-" : reader["TreatmentName"].ToString()!,
                    DoctorName = reader["DoctorName"] == DBNull.Value
                        ? "-" : reader["DoctorName"].ToString()!,
                    UsageDate = (DateTime)reader["UsageDate"],
                    Notes = reader["Notes"].ToString()!,
                    CreatedBy = reader["CreatedBy"].ToString()!,
                });
            }
            return list;
        }

        // ── MAPPERS ───────────────────────────────────────
        private static Treatment MapTreatment(SqlDataReader r) => new()
        {
            TreatmentID = (int)r["TreatmentID"],
            TreatmentCode = r["TreatmentCode"].ToString()!,
            TreatmentName = r["TreatmentName"].ToString()!,
            TreatmentNameTh = r["TreatmentNameTh"].ToString()!,
            Category = r["Category"].ToString()!,
            Price = (decimal)r["Price"],
            Duration = (int)r["Duration"],
            Description = r["Description"].ToString()!,
            IsActive = (bool)r["IsActive"]
        };

        private static Package MapPackage(SqlDataReader r) => new()
        {
            PackageID = (int)r["PackageID"],
            PackageCode = r["PackageCode"].ToString()!,
            PackageName = r["PackageName"].ToString()!,
            PackageNameTh = r["PackageNameTh"].ToString()!,
            Category = r["Category"].ToString()!,
            TotalSessions = (int)r["TotalSessions"],
            Price = (decimal)r["Price"],
            ValidityDays = (int)r["ValidityDays"],
            Description = r["Description"].ToString()!,
            IsActive = (bool)r["IsActive"]
        };

        private static PatientPackage MapPatientPackage(SqlDataReader r) => new()
        {
            PatientPackageID = (int)r["PatientPackageID"],
            PatientID = (int)r["PatientID"],
            PackageID = (int)r["PackageID"],
            DoctorID = r["DoctorID"] == DBNull.Value
                ? 0 : (int)r["DoctorID"],
            PatientName = r["PatientName"].ToString()!,
            PackageName = r["PackageName"].ToString()!,
            PackageNameTh = r["PackageNameTh"].ToString()!,
            DoctorName = r["DoctorName"] == DBNull.Value
                ? "-" : r["DoctorName"].ToString()!,
            TotalSessions = (int)r["TotalSessions"],
            UsedSessions = (int)r["UsedSessions"],
            RemainingSessions = (int)r["RemainingSessions"],
            PurchaseDate = (DateTime)r["PurchaseDate"],
            ExpiryDate = (DateTime)r["ExpiryDate"],
            PricePaid = (decimal)r["PricePaid"],
            Status = r["Status"].ToString()!,
            Notes = r["Notes"].ToString()!,
        };
    }
}