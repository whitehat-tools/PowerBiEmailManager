using System;
using System.Collections.Concurrent;
using System.IO;
using System.Text.Json;

namespace PowerBiEmailManager.Helpers
{
    public class EmailUploadStats
    {
        public string Email { get; set; } = string.Empty;
        public string LastFileName { get; set; } = string.Empty;
        public long CurrentUploadedBytes { get; set; }
        public long TotalBytes { get; set; }
        public long MaxUploadedBytesToday { get; set; }
        public string StatusText { get; set; } = "Ready";
        public DateTime LastUpdated { get; set; } = DateTime.Now;
    }

    public static class UploadTelemetryHelper
    {
        private static readonly string _filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EdgeUserData", "UploadTelemetry.json");
        private static readonly ConcurrentDictionary<string, EmailUploadStats> _telemetryCache = new(StringComparer.OrdinalIgnoreCase);

        static UploadTelemetryHelper()
        {
            LoadTelemetry();
        }

        public static void UpdateProgress(string email, string fileName, long currentBytes, long totalBytes, string statusText)
        {
            if (string.IsNullOrWhiteSpace(email)) return;
            email = email.Trim();

            var stats = _telemetryCache.GetOrAdd(email, e => new EmailUploadStats { Email = e });
            stats.LastFileName = fileName;
            stats.CurrentUploadedBytes = currentBytes;
            stats.TotalBytes = totalBytes;
            if (currentBytes > stats.MaxUploadedBytesToday)
            {
                stats.MaxUploadedBytesToday = currentBytes;
            }
            stats.StatusText = statusText;
            stats.LastUpdated = DateTime.Now;

            SaveTelemetry();
        }

        public static EmailUploadStats? GetStats(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return null;
            _telemetryCache.TryGetValue(email.Trim(), out var stats);
            return stats;
        }

        private static void LoadTelemetry()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    string json = File.ReadAllText(_filePath);
                    var list = JsonSerializer.Deserialize<EmailUploadStats[]>(json);
                    if (list != null)
                    {
                        foreach (var item in list)
                        {
                            _telemetryCache[item.Email] = item;
                        }
                    }
                }
            }
            catch { }
        }

        private static void SaveTelemetry()
        {
            try
            {
                string dir = Path.GetDirectoryName(_filePath)!;
                Directory.CreateDirectory(dir);
                string json = JsonSerializer.Serialize(_telemetryCache.Values, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_filePath, json);
            }
            catch { }
        }
    }
}
