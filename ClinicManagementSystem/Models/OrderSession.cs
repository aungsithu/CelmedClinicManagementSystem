namespace ClinicManagementSystem.Models
{
    public class OrderSession
    {
        public int SessionID { get; set; }
        public int PatientID { get; set; }
        public int DoctorID { get; set; }
        public DateTime SessionDate { get; set; }
        public string Status { get; set; } = "Open";
        public string? Notes { get; set; }
        public decimal GrandTotal { get; set; }
        public int ItemCount { get; set; }
    }

    public class OrderItem
    {
        public int ItemID { get; set; }
        public int SessionID { get; set; }
        public string ItemType { get; set; } = ""; // Drug, Lab, Package
        public string ItemName { get; set; } = "";
        public string ItemCode { get; set; } = "";
        public int Qty { get; set; } = 1;
        public decimal UnitPrice { get; set; }
        public decimal Discount { get; set; }
        public decimal Total { get; set; }
        public int DrugID { get; set; }
        public string? Notes { get; set; }
    }
}