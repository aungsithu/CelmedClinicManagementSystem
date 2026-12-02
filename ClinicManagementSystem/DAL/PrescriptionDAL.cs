using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using iText.Commons.Internal.Runtime;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.DAL
{
    public class PrescriptionDAL
    {
        public List<Prescription> GetByPatient(int patientId)
{
            var list = new List<Prescription>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        SELECT pr.*,
               p.FullName AS PatientName,
               d.FullName AS DoctorName
        FROM Prescriptions pr
        LEFT JOIN Patients p ON pr.PatientID = p.PatientID
        LEFT JOIN Doctors  d ON pr.DoctorID  = d.DoctorID
        WHERE pr.PatientID = @pid
        ORDER BY pr.PrescribedDate DESC", conn);
            cmd.Parameters.AddWithValue("@pid", patientId);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var rx = MapRow(reader);
                // Add extra fields if they exist
                try { rx.DrugID = reader["DrugID"] != DBNull.Value ? (int)reader["DrugID"] : 0; } catch { }
                try { rx.DrugQty = reader["DrugQty"] != DBNull.Value ? (int)reader["DrugQty"] : 0; } catch { }
                try { rx.StockDeducted = reader["StockDeducted"] != DBNull.Value && (bool)reader["StockDeducted"]; } catch { }
                list.Add(rx);
            }
            return list;
        }

        public List<Prescription> GetAll(string search = "")
        {
            var list = new List<Prescription>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT pr.*, p.FullName AS PatientName, d.FullName AS DoctorName
                           FROM Prescriptions pr
                           JOIN Patients p ON pr.PatientID = p.PatientID
                           JOIN Doctors  d ON pr.DoctorID  = d.DoctorID
                           WHERE p.FullName LIKE @search 
                              OR pr.MedicineName LIKE @search
                              OR d.FullName LIKE @search
                           ORDER BY pr.PrescribedDate DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search", $"%{search}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(MapRow(reader));
            }
            return list;
        }

        public int Add(Prescription p)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        INSERT INTO Prescriptions
            (PatientID, DoctorID, AppointmentID, MedicineName,
             Dosage, Frequency, Duration, Instructions, Notes, PrescribedDate)
        VALUES
            (@pid, @did, @aid, @med, @dos, @freq, @dur, @inst, @notes, @date);
        SELECT SCOPE_IDENTITY();", conn);
            cmd.Parameters.AddWithValue("@pid", p.PatientID);
            cmd.Parameters.AddWithValue("@did", p.DoctorID);
            cmd.Parameters.AddWithValue("@aid", p.AppointmentID);
            cmd.Parameters.AddWithValue("@med", p.MedicineName);
            cmd.Parameters.AddWithValue("@dos", p.Dosage);
            cmd.Parameters.AddWithValue("@freq", p.Frequency);
            cmd.Parameters.AddWithValue("@dur", p.Duration);
            cmd.Parameters.AddWithValue("@inst", p.Instructions);
            cmd.Parameters.AddWithValue("@notes", p.Notes);
            cmd.Parameters.AddWithValue("@date", p.PrescribedDate);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Update(Prescription p)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"UPDATE Prescriptions SET
                           PatientID=@pid, AppointmentID=@aid, DoctorID=@did,
                           MedicineName=@med, Dosage=@dosage, Frequency=@freq,
                           Duration=@dur, Instructions=@inst, Notes=@notes,
                           PrescribedDate=@date
                           WHERE PrescriptionID=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@pid", p.PatientID);
            cmd.Parameters.AddWithValue("@aid", p.AppointmentID == 0 ? DBNull.Value : p.AppointmentID);
            cmd.Parameters.AddWithValue("@did", p.DoctorID);
            cmd.Parameters.AddWithValue("@med", p.MedicineName);
            cmd.Parameters.AddWithValue("@dosage", p.Dosage);
            cmd.Parameters.AddWithValue("@freq", p.Frequency);
            cmd.Parameters.AddWithValue("@dur", p.Duration);
            cmd.Parameters.AddWithValue("@inst", p.Instructions);
            cmd.Parameters.AddWithValue("@notes", p.Notes);
            cmd.Parameters.AddWithValue("@date", p.PrescribedDate);
            cmd.Parameters.AddWithValue("@id", p.PrescriptionID);
            cmd.ExecuteNonQuery();
        }

        public void SaveDrugRef(int prescriptionID, int drugID, int qty)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        UPDATE Prescriptions 
        SET DrugID = @did, DrugQty = @qty 
        WHERE PrescriptionID = @pid", conn);
            cmd.Parameters.AddWithValue("@did", drugID);
            cmd.Parameters.AddWithValue("@qty", qty);
            cmd.Parameters.AddWithValue("@pid", prescriptionID);
            cmd.ExecuteNonQuery();
        }

        public List<Prescription> GetPendingDrugDeductions(int patientID)
        {
            var list = new List<Prescription>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        SELECT * FROM Prescriptions 
        WHERE PatientID  = @pid 
          AND DrugID     > 0 
          AND DrugQty    > 0
          AND StockDeducted = 0
        ORDER BY PrescribedDate DESC", conn);
            cmd.Parameters.AddWithValue("@pid", patientID);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Prescription
                {
                    PrescriptionID = (int)r["PrescriptionID"],
                    MedicineName = r["MedicineName"].ToString()!,
                    DrugID = (int)r["DrugID"],
                    DrugQty = (int)r["DrugQty"]
                });
            }
            return list;
        }

        public void MarkStockDeducted(int prescriptionID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        UPDATE Prescriptions 
        SET StockDeducted = 1 
        WHERE PrescriptionID = @pid", conn);
            cmd.Parameters.AddWithValue("@pid", prescriptionID);
            cmd.ExecuteNonQuery();
        }


        public void Delete(int id)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "DELETE FROM Prescriptions WHERE PrescriptionID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        private static Prescription MapRow(SqlDataReader r) => new()
        {
            PrescriptionID = (int)r["PrescriptionID"],
            PatientID = (int)r["PatientID"],
            DoctorID = (int)r["DoctorID"],
            AppointmentID = r["AppointmentID"] == DBNull.Value ? 0 : (int)r["AppointmentID"],
            PatientName = r["PatientName"].ToString()!,
            DoctorName = r["DoctorName"].ToString()!,
            MedicineName = r["MedicineName"].ToString()!,
            Dosage = r["Dosage"].ToString()!,
            Frequency = r["Frequency"].ToString()!,
            Duration = r["Duration"].ToString()!,
            Instructions = r["Instructions"].ToString()!,
            Notes = r["Notes"].ToString()!,
            PrescribedDate = (DateTime)r["PrescribedDate"],
        };
    }
}