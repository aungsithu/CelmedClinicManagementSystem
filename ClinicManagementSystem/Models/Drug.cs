namespace ClinicManagementSystem.Models
{
    public class Drug
    {
        public int DrugID { get; set; }
        public string DrugCode { get; set; } = "";
        public string DrugName { get; set; } = "";
        public string DrugNameTh { get; set; } = "";
        public string Category { get; set; } = "";
        public string Unit { get; set; } = "";
        public string DisplayCode { get; set; } = "";
        public decimal UnitPrice { get; set; }
        public decimal SellPrice { get; set; }
        public string GenericName { get; set; } = "";
        public int MinStock { get; set; }
        public int CurrentStock { get; set; }
        public bool IsActive { get; set; } = true;
        public string Description { get; set; } = "";

        // Helper properties
        public string StockStatus =>
            CurrentStock <= 0 ? "Out of Stock" :
            CurrentStock <= MinStock ? "Low Stock" : "Normal";

        public string StockStatusTh =>
            CurrentStock <= 0 ? "หมดสต็อก" :
            CurrentStock <= MinStock ? "สต็อกต่ำ" : "ปกติ";
    }

    public class DrugBatch
    {
        public int BatchID { get; set; }
        public int DrugID { get; set; }
        public string DrugName { get; set; } = "";
        public string BatchNumber { get; set; } = "";
        public int Quantity { get; set; }
        public int RemainingQty { get; set; }
        public decimal CostPrice { get; set; }
        public DateTime ExpiryDate { get; set; }
        public DateTime ReceivedDate { get; set; }
        public string Supplier { get; set; } = "";
        public bool IsActive { get; set; } = true;

        public string ExpiryStatus =>
            ExpiryDate < DateTime.Today ? "Expired / หมดอายุ" :
            ExpiryDate < DateTime.Today.AddDays(90) ? "Expiring Soon / ใกล้หมดอายุ" :
            "Valid / ปกติ";

        public int DaysToExpiry =>
            (ExpiryDate - DateTime.Today).Days;
    }

    public class DrugStockMovement
    {
        public int MovementID { get; set; }
        public int DrugID { get; set; }
        public string DrugName { get; set; } = "";
        public string MovementType { get; set; } = "";
        public int Quantity { get; set; }
        public int BeforeStock { get; set; }
        public int AfterStock { get; set; }
        public string Reference { get; set; } = "";
        public string Remark { get; set; } = "";
        public string CreatedBy { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }
}