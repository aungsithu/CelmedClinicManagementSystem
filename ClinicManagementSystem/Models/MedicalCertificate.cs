namespace ClinicManagementSystem.Models
{
    public class MedicalCertificate
    {
        public int CertID { get; set; }
        public string CertNo { get; set; } = "";
        public int PatientID { get; set; }
        public string PatientName { get; set; } = "";
        public string PatientDOB { get; set; } = "";
        public string PatientGender { get; set; } = "";
        public int DoctorID { get; set; }
        public string DoctorName { get; set; } = "";
        public DateTime IssueDate { get; set; }
        public DateTime ExamDate { get; set; }
        public string Diagnosis { get; set; } = "";
        public string DiagnosisTh { get; set; } = "";
        public int RestDays { get; set; }
        public DateTime? RestFrom { get; set; }
        public DateTime? RestTo { get; set; }
        public string Purpose { get; set; } = "";
        public string BloodPressure { get; set; } = "";
        public string Pulse { get; set; } = "";
        public string Weight { get; set; } = "";
        public string Height { get; set; } = "";
        public string Temperature { get; set; } = "";
        public string Remarks { get; set; } = "";
        public string RemarksTh { get; set; } = "";
    }
}