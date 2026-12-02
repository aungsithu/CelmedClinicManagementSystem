namespace ClinicManagementSystem.Models
{
    public class LabOrder
    {
        public int LabOrderID { get; set; }
        public string OrderNo { get; set; } = "";
        public int PatientID { get; set; }
        public string PatientName { get; set; } = "";
        public int DoctorID { get; set; }
        public string DoctorName { get; set; } = "";
        public DateTime OrderDate { get; set; }
        public string Status { get; set; } = "Pending";
        public string Notes { get; set; } = "";
        public decimal TotalPrice { get; set; }
        public int TestCount { get; set; }
    }
}