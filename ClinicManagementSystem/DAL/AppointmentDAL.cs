using Microsoft.Data.SqlClient;
using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;

namespace ClinicManagementSystem.DAL
{
    public class AppointmentDAL
    {
        public List<Appointment> GetAppointments(string search = "")
        {
            var list = new List<Appointment>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT a.*, p.FullName AS PatientName, d.FullName AS DoctorName
                           FROM Appointments a
                           JOIN Patients p ON a.PatientID = p.PatientID
                           JOIN Doctors  d ON a.DoctorID  = d.DoctorID
                           WHERE p.FullName LIKE @search OR d.FullName LIKE @search
                           ORDER BY a.AppointmentDate DESC";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@search", $"%{search}%");
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Appointment
                {
                    AppointmentID = (int)reader["AppointmentID"],
                    PatientID = (int)reader["PatientID"],
                    DoctorID = (int)reader["DoctorID"],
                    PatientName = reader["PatientName"].ToString()!,
                    DoctorName = reader["DoctorName"].ToString()!,
                    AppointmentDate = (DateTime)reader["AppointmentDate"],
                    Reason = reader["Reason"].ToString()!,
                    Status = reader["Status"].ToString()!,
                    Notes = reader["Notes"].ToString()!,
                    GoogleEventID = reader["GoogleEventID"] as string  // ← added
                });
            }
            return list;
        }

        public List<Appointment> GetByPatient(int patientID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
        SELECT a.*, p.FullName AS PatientName, d.FullName AS DoctorName
        FROM Appointments a
        LEFT JOIN Patients p ON a.PatientID = p.PatientID
        LEFT JOIN Doctors  d ON a.DoctorID  = d.DoctorID
        WHERE a.PatientID = @pid
        ORDER BY a.AppointmentDate DESC", conn);
            cmd.Parameters.AddWithValue("@pid", patientID);
            using var r = cmd.ExecuteReader();
            var list = new List<Appointment>();
            while (r.Read())
            {
                list.Add(new Appointment
                {
                    AppointmentID = (int)r["AppointmentID"],
                    PatientID = (int)r["PatientID"],
                    DoctorID = (int)r["DoctorID"],
                    PatientName = r["PatientName"].ToString()!,
                    DoctorName = r["DoctorName"].ToString()!,
                    AppointmentDate = (DateTime)r["AppointmentDate"],
                    Reason = r["Reason"]?.ToString() ?? "",
                    Status = r["Status"]?.ToString() ?? "",
                    Notes = r["Notes"]?.ToString() ?? ""
                });
            }
            return list;
        }

        public int AddAppointment(Appointment a)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"INSERT INTO Appointments 
                           (PatientID, DoctorID, AppointmentDate, Reason, Status, Notes)
                           VALUES (@pid, @did, @date, @reason, @status, @notes);
                           SELECT SCOPE_IDENTITY();";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@pid", a.PatientID);
            cmd.Parameters.AddWithValue("@did", a.DoctorID);
            cmd.Parameters.AddWithValue("@date", a.AppointmentDate);
            cmd.Parameters.AddWithValue("@reason", a.Reason);
            cmd.Parameters.AddWithValue("@status", a.Status);
            cmd.Parameters.AddWithValue("@notes", a.Notes);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void UpdateStatus(int appointmentID, string status, string notes = "")
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            var sql = !string.IsNullOrEmpty(notes)
                ? "UPDATE Appointments SET Status=@s, Notes=@n WHERE AppointmentID=@id"
                : "UPDATE Appointments SET Status=@s WHERE AppointmentID=@id";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@s", status);
            cmd.Parameters.AddWithValue("@id", appointmentID);
            if (!string.IsNullOrEmpty(notes))
                cmd.Parameters.AddWithValue("@n", notes);
            cmd.ExecuteNonQuery();
        }

        public void UpdateAppointment(Appointment a)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(@"
                UPDATE Appointments
                SET PatientID       = @pid,
                    DoctorID        = @did,
                    AppointmentDate = @date,
                    Reason          = @reason,
                    Status          = @status,
                    Notes           = @notes
                WHERE AppointmentID = @id", conn);
            cmd.Parameters.AddWithValue("@pid", a.PatientID);
            cmd.Parameters.AddWithValue("@did", a.DoctorID);
            cmd.Parameters.AddWithValue("@date", a.AppointmentDate);
            cmd.Parameters.AddWithValue("@reason", a.Reason);
            cmd.Parameters.AddWithValue("@status", a.Status);
            cmd.Parameters.AddWithValue("@notes", a.Notes);
            cmd.Parameters.AddWithValue("@id", a.AppointmentID);
            cmd.ExecuteNonQuery();
        }

        public void DeleteAppointment(int id)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "DELETE FROM Appointments WHERE AppointmentID=@id", conn);
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public Dictionary<string, int> GetMonthlyAppointments(int year)
        {
            var result = new Dictionary<string, int>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT MONTH(AppointmentDate) AS Month,
                           COUNT(*) AS Total
                           FROM Appointments
                           WHERE YEAR(AppointmentDate) = @year
                           GROUP BY MONTH(AppointmentDate)
                           ORDER BY MONTH(AppointmentDate)";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@year", year);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                int month = (int)reader["Month"];
                result[new DateTime(year, month, 1).ToString("MMM")] = (int)reader["Total"];
            }
            return result;
        }

        public Dictionary<string, int> GetAppointmentStatusCount()
        {
            var result = new Dictionary<string, int>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT Status, COUNT(*) AS Count
                           FROM Appointments GROUP BY Status";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
                result[reader["Status"].ToString()!] = (int)reader["Count"];
            return result;
        }

        public List<Appointment> GetTodayAppointments()
        {
            var list = new List<Appointment>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT a.*, p.FullName AS PatientName, d.FullName AS DoctorName
                           FROM Appointments a
                           JOIN Patients p ON a.PatientID = p.PatientID
                           JOIN Doctors  d ON a.DoctorID  = d.DoctorID
                           WHERE CAST(a.AppointmentDate AS DATE) = CAST(GETDATE() AS DATE)
                           ORDER BY a.AppointmentDate";
            using var cmd = new SqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Appointment
                {
                    AppointmentID = (int)reader["AppointmentID"],
                    PatientID = (int)reader["PatientID"],
                    DoctorID = (int)reader["DoctorID"],
                    PatientName = reader["PatientName"].ToString()!,
                    DoctorName = reader["DoctorName"].ToString()!,
                    AppointmentDate = (DateTime)reader["AppointmentDate"],
                    Reason = reader["Reason"].ToString()!,
                    Status = reader["Status"].ToString()!,
                    GoogleEventID = reader["GoogleEventID"] as string  // ← added
                });
            }
            return list;
        }

        public List<Appointment> GetByMonth(int year, int month)
        {
            var list = new List<Appointment>();
            using var conn = DBHelper.GetConnection();
            conn.Open();
            string sql = @"SELECT a.*, p.FullName AS PatientName, d.FullName AS DoctorName
                           FROM Appointments a
                           JOIN Patients p ON a.PatientID = p.PatientID
                           JOIN Doctors  d ON a.DoctorID  = d.DoctorID
                           WHERE YEAR(a.AppointmentDate)  = @year
                           AND   MONTH(a.AppointmentDate) = @month
                           ORDER BY a.AppointmentDate";
            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@year", year);
            cmd.Parameters.AddWithValue("@month", month);
            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Appointment
                {
                    AppointmentID = (int)reader["AppointmentID"],
                    PatientID = (int)reader["PatientID"],
                    DoctorID = (int)reader["DoctorID"],
                    PatientName = reader["PatientName"].ToString()!,
                    DoctorName = reader["DoctorName"].ToString()!,
                    AppointmentDate = (DateTime)reader["AppointmentDate"],
                    Reason = reader["Reason"].ToString()!,
                    Status = reader["Status"].ToString()!,
                    Notes = reader["Notes"].ToString()!,
                    GoogleEventID = reader["GoogleEventID"] as string  // ← added
                });
            }
            return list;
        }

        public void SaveGoogleEventID(int appointmentID, string googleEventID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "UPDATE Appointments SET GoogleEventID=@gid WHERE AppointmentID=@id",
                conn);
            cmd.Parameters.AddWithValue("@gid", googleEventID);
            cmd.Parameters.AddWithValue("@id", appointmentID);
            cmd.ExecuteNonQuery();
        }

        public string? GetGoogleEventID(int appointmentID)
        {
            using var conn = DBHelper.GetConnection();
            conn.Open();
            using var cmd = new SqlCommand(
                "SELECT GoogleEventID FROM Appointments WHERE AppointmentID=@id",
                conn);
            cmd.Parameters.AddWithValue("@id", appointmentID);
            var result = cmd.ExecuteScalar();
            return result as string;
        }
    }
}