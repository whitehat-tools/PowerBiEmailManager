using System.Collections.Generic;
using System.Threading.Tasks;
using PowerBiEmailManager.Models;

namespace PowerBiEmailManager.Services
{
    /// <summary>
    /// Contract for future import/export extensibility (CSV, Excel, Batch Processing).
    /// </summary>
    public interface IExportImportService
    {
        /// <summary>
        /// Asynchronously exports loaded email items to a CSV file.
        /// </summary>
        Task ExportToCsvAsync(IEnumerable<EmailItem> emails, string destinationFilePath);

        /// <summary>
        /// Asynchronously imports emails from a CSV file.
        /// </summary>
        Task<List<EmailItem>> ImportFromCsvAsync(string sourceFilePath);
    }
}
