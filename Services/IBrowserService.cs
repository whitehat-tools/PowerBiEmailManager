using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace PowerBiEmailManager.Services
{
    /// <summary>
    /// Contract for managing multi-session isolated browser windows, batch opening, and automated file uploads.
    /// </summary>
    public interface IBrowserService
    {
        Task OpenPowerBiAsync(string? targetEmail = null);
        Task OpenAllEmailsInPowerBiAsync(IEnumerable<string> emails);
        Task UploadFileToAllEmailsAsync(
            string filePath,
            IEnumerable<string> emails,
            bool isSequential = true,
            IProgress<(int Percent, string CurrentEmail)>? progress = null
        );
        Task UploadSelectedFilesAsync(
            IEnumerable<(string Email, string FilePath)> items,
            bool isSequential = true,
            IProgress<(int Percent, string CurrentEmail)>? progress = null
        );
    }
}
