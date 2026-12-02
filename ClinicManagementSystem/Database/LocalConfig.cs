using System.Text.Json;

namespace ClinicManagementSystem.Database
{
    public static class LocalConfig
    {
        private static readonly string ConfigPath = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "appsettings.json");

        private static Dictionary<string, object> _config = new();

        public static void Load()
        {
            try
            {
                if (!File.Exists(ConfigPath))
                {
                    // Create default config
                    Save("", false, false);
                    return;
                }
                var json = File.ReadAllText(ConfigPath);
                var doc = JsonDocument.Parse(json);

                _config = new Dictionary<string, object>();

                // Read ConnectionStrings
                if (doc.RootElement.TryGetProperty("ConnectionStrings", out var cs))
                    if (cs.TryGetProperty("DefaultConnection", out var conn))
                        _config["ConnectionString"] = conn.GetString() ?? "";

                // Read AppConfig
                if (doc.RootElement.TryGetProperty("AppConfig", out var ac))
                {
                    if (ac.TryGetProperty("IsConfigured", out var ic))
                        _config["IsConfigured"] = ic.GetString() ?? "false";
                    if (ac.TryGetProperty("IsServer", out var iS))
                        _config["IsServer"] = iS.GetString() ?? "false";
                }
            }
            catch
            {
                _config = new Dictionary<string, object>();
            }
        }

        public static string ConnectionString =>
            _config.GetValueOrDefault("ConnectionString", "")?.ToString() ?? "";

        public static bool IsConfigured =>
            _config.GetValueOrDefault("IsConfigured", "false")?.ToString() == "true";

        public static bool IsServer =>
            _config.GetValueOrDefault("IsServer", "false")?.ToString() == "true";

        public static void Save(string connectionString, bool isConfigured, bool isServer)
        {
            var json = JsonSerializer.Serialize(new
            {
                ConnectionStrings = new
                {
                    DefaultConnection = connectionString
                },
                AppConfig = new
                {
                    IsConfigured = isConfigured.ToString().ToLower(),
                    IsServer = isServer.ToString().ToLower()
                }
            }, new JsonSerializerOptions { WriteIndented = true });

            File.WriteAllText(ConfigPath, json);
            Load(); // Reload after save
        }

        public static bool TestConnection(string connectionString)
        {
            try
            {
                using var con = new Microsoft.Data.SqlClient.SqlConnection(connectionString);
                con.Open();
                return true;
            }
            catch { return false; }
        }
    }
}