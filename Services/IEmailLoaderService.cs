using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using PowerBiEmailManager.Models;

namespace PowerBiEmailManager.Services
{
    /// <summary>
    /// Contract for loading and parsing email addresses from file sources.
    /// </summary>
    public interface IEmailLoaderService
    {
        /// <summary>
        /// Asynchronously reads emails from a plain text file, validates format, removes duplicates, and returns sorted EmailItem list.
        /// </summary>
        /// <param name="filePath">Path to the .txt file containing email addresses.</param>
        /// <param name="progress">Optional progress reporting instance (percentage 0..100).</param>
        /// <param name="cancellationToken">Cancellation token to cancel loading.</param>
        /// <returns>A task returning list of processed EmailItem objects.</returns>
        Task<List<EmailItem>> LoadEmailsAsync(
            string filePath,
            IProgress<int>? progress = null,
            CancellationToken cancellationToken = default
        );

        /// <summary>
        /// Validates whether a given string is a correctly formatted email address.
        /// </summary>
        bool IsValidEmail(string email);
    }
}
