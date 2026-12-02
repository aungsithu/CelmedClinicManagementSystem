namespace ClinicManagementSystem.Models
{
    public class Prescription
    {
        public int PrescriptionID { get; set; }
        public int PatientID { get; set; }
        public int AppointmentID { get; set; }
        public int DoctorID { get; set; }
        public string PatientName { get; set; } = "";
        public string DoctorName { get; set; } = "";
        public string MedicineName { get; set; } = "";
        public string Dosage { get; set; } = "";
        public string Frequency { get; set; } = "";
        public string Duration { get; set; } = "";
        public string Instructions { get; set; } = "";
        public string Notes { get; set; } = "";
        public int DrugID { get; set; } = 0;
        public int DrugQty { get; set; } = 0;
        public bool StockDeducted { get; set; } = false;
        public DateTime PrescribedDate { get; set; }
    }
}