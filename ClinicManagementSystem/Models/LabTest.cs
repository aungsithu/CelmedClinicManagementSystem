namespace ClinicManagementSystem.Models
{
    public class LabTest
    {
        public int LabTestID { get; set; }
        public string TestCode { get; set; } = "";
        public string TestName { get; set; } = "";
        public string TestNameTh { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public int TurnaroundH { get; set; }
        public bool IsActive { get; set; }
    }
}