using ClinicManagementSystem.Database;
using ClinicManagementSystem.Models;
using Microsoft.Data.SqlClient;

namespace ClinicManagementSystem.DAL
{
    public class MedicalCertificateDAL
    {
        private string _conn => DBHelper.ConnectionString;

        public List<MedicalCertificate> GetAll(int patientID = 0, string search = "")
        {
            var list = new List<MedicalCertificate>();
            using var con = new SqlConnection(_conn);
            var sql = @"
                SELECT c.*, 
                       p.FullName AS PatientName,
                       CONVERT(NVARCHAR,p.DateOfBirth,105) AS PatientDOB,
                       p.Gender   AS PatientGender,
                       d.FullName AS DoctorName
                FROM MedicalCertificates c
                JOIN Patients p ON c.PatientID = p.PatientID
                JOIN Doctors  d ON c.DoctorID  = d.DoctorID
                WHERE (@PID = 0 OR c.PatientID = @PID)
                  AND (p.FullName LIKE @S OR c.CertNo LIKE @S)
                ORDER BY c.IssueDate DESC";
            using var cmd = new SqlCommand(sql, con);
            cmd.Parameters.AddWithValue("@PID", patientID);
            cmd.Parameters.AddWithValue("@S", $"%{search}%");
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }

        public MedicalCertificate? GetByID(int certID)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(@"
                SELECT c.*,
                       p.FullName AS PatientName,
                       CONVERT(NVARCHAR,p.DateOfBirth,105) AS PatientDOB,
                       p.Gender   AS PatientGender,
                       d.FullName AS DoctorName
                FROM MedicalCertificates c
                JOIN Patients p ON c.PatientID = p.PatientID
                JOIN Doctors  d ON c.DoctorID  = d.DoctorID
                WHERE c.CertID = @ID", con);
            cmd.Parameters.AddWithValue("@ID", certID);
            con.Open();
            using var r = cmd.ExecuteReader();
            return r.Read() ? Map(r) : null;
        }

        public string GenerateCertNo()
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(
                "SELECT COUNT(*)+1 FROM MedicalCertificates WHERE CAST(IssueDate AS DATE)=CAST(GETDATE() AS DATE)", con);
            con.Open();
            int seq = Convert.ToInt32(cmd.ExecuteScalar());
            return $"MC{DateTime.Now:yyyyMMdd}{seq:D3}";
        }

        public int Create(MedicalCertificate c, int createdBy)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(@"
                INSERT INTO MedicalCertificates
                    (CertNo,PatientID,DoctorID,IssueDate,ExamDate,
                     Diagnosis,DiagnosisTh,RestDays,RestFrom,RestTo,
                     Purpose,BloodPressure,Pulse,Weight,Height,Temperature,
                     Remarks,RemarksTh,CreatedBy)
                VALUES
                    (@No,@PID,@DID,GETDATE(),@Exam,
                     @Diag,@DiagTh,@Days,@From,@To,
                     @Purpose,@BP,@Pulse,@Weight,@Height,@Temp,
                     @Remarks,@RemarksTh,@By);
                SELECT SCOPE_IDENTITY();", con);

            cmd.Parameters.AddWithValue("@No", c.CertNo);
            cmd.Parameters.AddWithValue("@PID", c.PatientID);
            cmd.Parameters.AddWithValue("@DID", c.DoctorID);
            cmd.Parameters.AddWithValue("@Exam", c.ExamDate);
            cmd.Parameters.AddWithValue("@Diag", c.Diagnosis);
            cmd.Parameters.AddWithValue("@DiagTh", c.DiagnosisTh);
            cmd.Parameters.AddWithValue("@Days", c.RestDays);
            cmd.Parameters.AddWithValue("@From", (object?)c.RestFrom ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@To", (object?)c.RestTo ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Purpose", c.Purpose);
            cmd.Parameters.AddWithValue("@BP", c.BloodPressure);
            cmd.Parameters.AddWithValue("@Pulse", c.Pulse);
            cmd.Parameters.AddWithValue("@Weight", c.Weight);
            cmd.Parameters.AddWithValue("@Height", c.Height);
            cmd.Parameters.AddWithValue("@Temp", c.Temperature);
            cmd.Parameters.AddWithValue("@Remarks", c.Remarks);
            cmd.Parameters.AddWithValue("@RemarksTh", c.RemarksTh);
            cmd.Parameters.AddWithValue("@By", createdBy);

            con.Open();
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void Delete(int certID)
        {
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(
                "DELETE FROM MedicalCertificates WHERE CertID=@ID", con);
            cmd.Parameters.AddWithValue("@ID", certID);
            con.Open(); cmd.ExecuteNonQuery();
        }
        public List<MedicalCertificate> GetByPatient(int patientID)
        {
            var list = new List<MedicalCertificate>();
            using var con = new SqlConnection(_conn);
            using var cmd = new SqlCommand(@"
                SELECT c.*,
                       p.FullName AS PatientName,
                       CONVERT(NVARCHAR,p.DateOfBirth,105) AS PatientDOB,
                       p.Gender   AS PatientGender,
                       d.FullName AS DoctorName
                FROM MedicalCertificates c
                JOIN Patients p ON c.PatientID = p.PatientID
                JOIN Doctors  d ON c.DoctorID  = d.DoctorID
                WHERE c.PatientID = @PID
                ORDER BY c.IssueDate DESC", con);
            cmd.Parameters.AddWithValue("@PID", patientID);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
                list.Add(Map(r));
            return list;
        }
        private MedicalCertificate Map(SqlDataReader r) => new()
        {
            CertID = (int)r["CertID"],
            CertNo = r["CertNo"].ToString()!,
            PatientID = (int)r["PatientID"],
            PatientName = r["PatientName"].ToString()!,
            PatientDOB = r["PatientDOB"].ToString()!,
            PatientGender = r["PatientGender"].ToString()!,
            DoctorID = (int)r["DoctorID"],
            DoctorName = r["DoctorName"].ToString()!,
            IssueDate = (DateTime)r["IssueDate"],
            ExamDate = (DateTime)r["ExamDate"],
            Diagnosis = r["Diagnosis"].ToString()!,
            DiagnosisTh = r["DiagnosisTh"].ToString()!,
            RestDays = (int)r["RestDays"],
            RestFrom = r["RestFrom"] as DateTime?,
            RestTo = r["RestTo"] as DateTime?,
            Purpose = r["Purpose"]?.ToString() ?? "",
            BloodPressure = r["BloodPressure"]?.ToString() ?? "",
            Pulse = r["Pulse"]?.ToString() ?? "",
            Weight = r["Weight"]?.ToString() ?? "",
            Height = r["Height"]?.ToString() ?? "",
            Temperature = r["Temperature"]?.ToString() ?? "",
            Remarks = r["Remarks"]?.ToString() ?? "",
            RemarksTh = r["RemarksTh"]?.ToString() ?? ""
        };
    }
}