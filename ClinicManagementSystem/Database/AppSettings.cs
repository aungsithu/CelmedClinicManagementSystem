namespace ClinicManagementSystem.Database
{
    public static class AppSettings
    {
        private static DAL.SettingsDAL? _dal;
        private static Dictionary<string, string> _cache = new();

        static AppSettings() => Reload();

        public static void Reload()
        {
            try
            {
                // Only load from DB if we have a valid connection
                if (LocalConfig.IsConfigured &&
                    LocalConfig.TestConnection(LocalConfig.ConnectionString))
                {
                    _dal = new DAL.SettingsDAL();
                    _cache = _dal.GetAll();
                }
                else
                {
                    // Use defaults on first launch
                    _cache = new Dictionary<string, string>();
                }
            }
            catch
            {
                _cache = new Dictionary<string, string>();
            }
        }

        public static string Get(string key, string defaultValue = "") =>
            _cache.GetValueOrDefault(key, defaultValue);

        public static string ClinicName => Get("clinic_name", "Celmed Clinic");
        public static string ClinicNameTh => Get("clinic_name_th", "คลินิกเซลเมด");
        public static string LicenseNumber => Get("license_number", "ใบอนุญาตเลขที่ 10101027060");
        public static string DefaultPrinter => Get("default_printer", "");   // ← Invoice printer
        public static string LabelPrinter => Get("label_printer", "");     // ← Label printer
        public static float LabelWidthMm => float.TryParse(Get("label_width_mm", "74"), out float w) ? w : 74f;
        public static float LabelHeightMm => float.TryParse(Get("label_height_mm", "44"), out float h) ? h : 44f;
        public static string Address => Get("clinic_address", "147 Soi Inthamara 33 Yak 2, Bangkok");
        public static string AddressTh => Get("clinic_address_th", "กรุงเทพมหานคร");
        public static string Phone => Get("clinic_phone", "+66 (0) 94 464 4651");
        public static string Email => Get("clinic_email", "info@celmedclinic.com");
        public static string Website => Get("clinic_website", "celmedclinic.com");
        public static string TaxId => Get("tax_id", "");
        public static string LogoPath => Get("clinic_logo", "");
        public static string InvoiceFooter => Get("invoice_footer", "Thank you for choosing Celmed Clinic!");
        public static string InvoiceFooterTh => Get("invoice_footer_th", "ขอบคุณที่ไว้วางใจใช้บริการของเรา");
    }
}