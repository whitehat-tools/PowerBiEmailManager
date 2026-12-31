using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using PowerBiEmailManager.Helpers;
using PowerBiEmailManager.Models;

namespace PowerBiEmailManager.Services
{
    /// <summary>
    /// Implements extensible CSV export and import capabilities.
    /// </summary>
    public class ExportImportService : IExportImportService
    {
        private readonly ILoggerService _logger;

        public ExportImportService(ILoggerService logger)
        {
            _logger = logger;
        }

        public async Task ExportToCsvAsync(IEnumerable<EmailItem> emails, string destinationFilePath)
        {
            _logger.LogInfo($"Exporting email list to CSV: {destinationFilePath}");
            var sb = new StringBuilder();
            sb.AppendLine("Email,Domain,LoadedTime,Status");

            foreach (var item in emails)
            {
                sb.AppendLine($"\"{item.Email}\",\"{item.Domain}\",\"{item.LoadedTime:yyyy-MM-dd HH:mm:ss}\",\"{item.Status}\"");
            }

            await File.WriteAllTextAsync(destinationFilePath, sb.ToString(), Encoding.UTF8).ConfigureAwait(false);
            _logger.LogSuccess($"Exported {emails} items to CSV successfully.");
        }

        public async Task<List<EmailItem>> ImportFromCsvAsync(string sourceFilePath)
        {
            _logger.LogInfo($"Importing email list from CSV: {sourceFilePath}");
            var list = new List<EmailItem>();

            string[] lines = await File.ReadAllLinesAsync(sourceFilePath, Encoding.UTF8).ConfigureAwait(false);
            for (int i = 1; i < lines.Length; i++) // Skip header
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                string[] parts = line.Split(',');
                if (parts.Length > 0)
                {
                    string emailStr = parts[0].Trim('"').Trim();
                    if (!string.IsNullOrEmpty(emailStr))
                    {
                        list.Add(new EmailItem(emailStr));
                    }
                }
            }

            return list;
        }
    }
}
