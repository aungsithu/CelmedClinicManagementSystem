namespace ClinicManagementSystem.Models
{
    public class Treatment
    {
        public int TreatmentID { get; set; }
        public string TreatmentCode { get; set; } = "";
        public string TreatmentName { get; set; } = "";
        public string TreatmentNameTh { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int Duration { get; set; }
        public string Description { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }

    public class Package
    {
        public int PackageID { get; set; }
        public string PackageCode { get; set; } = "";
        public string PackageName { get; set; } = "";
        public string PackageNameTh { get; set; } = "";
        public string Category { get; set; } = "";
        public int TotalSessions { get; set; }
        public decimal Price { get; set; }
        public int ValidityDays { get; set; }
        public string Description { get; set; } = "";
        public bool IsActive { get; set; } = true;
    }

    public class PatientPackage
    {
        public int PatientPackageID { get; set; }
        public int PatientID { get; set; }
        public int PackageID { get; set; }
        public int DoctorID { get; set; }
        public string PatientName { get; set; } = "";
        public string PackageName { get; set; } = "";
        public string PackageNameTh { get; set; } = "";
        public string DoctorName { get; set; } = "";
        public int TotalSessions { get; set; }
        public int UsedSessions { get; set; }
        public int RemainingSessions { get; set; }
        public DateTime PurchaseDate { get; set; }
        public DateTime ExpiryDate { get; set; }
        public decimal PricePaid { get; set; }
        public string Status { get; set; } = "Active";
        public string Notes { get; set; } = "";

        public string ProgressText =>
            $"{UsedSessions}/{TotalSessions} sessions used";
        public bool IsExpired =>
            ExpiryDate < DateTime.Today && Status == "Active";
    }

    public class PackageUsage
    {
        public int UsageID { get; set; }
        public int PatientPackageID { get; set; }
        public int PatientID { get; set; }
        public int TreatmentID { get; set; }
        public int DoctorID { get; set; }
        public string PatientName { get; set; } = "";
        public string TreatmentName { get; set; } = "";
        public string DoctorName { get; set; } = "";
        public DateTime UsageDate { get; set; }
        public string Notes { get; set; } = "";
        public string CreatedBy { get; set; } = "";
    }
}