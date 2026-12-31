using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using PowerBiEmailManager.Helpers;
using PowerBiEmailManager.Models;

namespace PowerBiEmailManager.Services
{
    /// <summary>
    /// High-performance asynchronous email file loader and parser implementation.
    /// Supports parsing email addresses and optional full dashboard file paths per email.
    /// </summary>
    public class EmailLoaderService : IEmailLoaderService
    {
        private static readonly Regex EmailRegex = new(
            @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase
        );

        private readonly ILoggerService _logger;

        public EmailLoaderService(ILoggerService logger)
        {
            _logger = logger;
        }

        public async Task<List<EmailItem>> LoadEmailsAsync(
            string filePath,
            IProgress<int>? progress = null,
            CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(filePath) || !File.Exists(filePath))
            {
                _logger.LogWarning($"File not found or invalid path specified: {filePath}");
                throw new FileNotFoundException("The specified text file was not found.", filePath);
            }

            _logger.LogInfo($"Starting asynchronous read from file: {filePath}");

            var uniqueEmails = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var result = new List<EmailItem>(10000);

            try
            {
                FileInfo fileInfo = new FileInfo(filePath);
                long totalBytes = fileInfo.Length;
                long bytesRead = 0;

                using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, bufferSize: 65536, useAsync: true))
                using (var reader = new StreamReader(stream))
                {
                    string? line;
                    int lineCount = 0;

                    while ((line = await reader.ReadLineAsync(cancellationToken).ConfigureAwait(false)) != null)
                    {
                        cancellationToken.ThrowIfCancellationRequested();
                        lineCount++;
                        bytesRead += (line.Length + 2);

                        if (totalBytes > 0 && lineCount % 500 == 0)
                        {
                            int percent = (int)Math.Min(100, (bytesRead * 100) / totalBytes);
                            progress?.Report(percent);
                        }

                        string trimmed = line.Trim();
                        if (string.IsNullOrEmpty(trimmed))
                        {
                            continue;
                        }

                        string parsedEmail = trimmed;
                        string parsedPath = string.Empty;

                        // Check if line contains a separator (| or , or Tab) for email and file path
                        if (trimmed.Contains('|'))
                        {
                            var parts = trimmed.Split('|', 2);
                            parsedEmail = parts[0].Trim();
                            parsedPath = parts[1].Trim();
                        }
                        else if (trimmed.Contains('\t'))
                        {
                            var parts = trimmed.Split('\t', 2);
                            parsedEmail = parts[0].Trim();
                            parsedPath = parts[1].Trim();
                        }

                        if (uniqueEmails.Add(parsedEmail))
                        {
                            // Check if FileMappingHelper has a remembered file path for this email
                            if (string.IsNullOrEmpty(parsedPath))
                            {
                                parsedPath = FileMappingHelper.GetSavedFilePath(parsedEmail, filePath) ?? string.Empty;
                            }
                            else
                            {
                                FileMappingHelper.SaveFilePath(parsedEmail, parsedPath, filePath);
                            }

                            result.Add(new EmailItem(parsedEmail, parsedPath));
                        }
                    }
                }

                progress?.Report(90);
                result.Sort((x, y) => string.Compare(x.Email, y.Email, StringComparison.OrdinalIgnoreCase));
                progress?.Report(100);

                _logger.LogSuccess($"Successfully loaded {result.Count} email entries.");
                return result;
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Email loading operation was canceled by the user.");
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to read emails from '{filePath}'", ex);
                throw;
            }
        }

        public bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            return EmailRegex.IsMatch(email.Trim());
        }
    }
}
