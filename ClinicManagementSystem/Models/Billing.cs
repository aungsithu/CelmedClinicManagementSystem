namespace ClinicManagementSystem.Models
{
    public class Billing
    {
        public int BillingID { get; set; }
        public int AppointmentID { get; set; }
        public int PatientID { get; set; }
        public string PatientName { get; set; } = "";
        public decimal Amount { get; set; }
        public decimal PaidAmount { get; set; }
        public string PaymentStatus { get; set; } = "Pending"; // Pending, Paid, Waived
        public decimal TotalAmount { get; set; } = 0;         // alias for Amount
        public string Status { get; set; } = "Unpaid";
        public DateTime BillingDate { get; set; }
        public string Notes { get; set; } = "";
        public string ItemType { get; set; } = ""; // Drug, Lab, Package, Treatment
    }
}