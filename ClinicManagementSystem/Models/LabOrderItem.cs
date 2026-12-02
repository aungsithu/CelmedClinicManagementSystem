namespace ClinicManagementSystem.Models
{
    public class LabOrderItem
    {
        public int ItemID { get; set; }
        public int LabOrderID { get; set; }
        public int LabTestID { get; set; }
        public string TestCode { get; set; } = "";
        public string TestName { get; set; } = "";
        public string TestNameTh { get; set; } = "";
        public string Category { get; set; } = "";
        public decimal Price { get; set; }
        public string Result { get; set; } = "";
        public DateTime? ResultDate { get; set; }
        public string Flag { get; set; } = "";
    }
}