using System;

namespace PowerBiEmailManager.Models
{
    /// <summary>
    /// Represents a strongly-typed email address item along with its mapped dashboard file path.
    /// </summary>
    public class EmailItem
    {
        public string Email { get; set; } = string.Empty;
        public DateTime LoadedTime { get; set; } = DateTime.Now;
        public string Domain { get; set; } = string.Empty;
        public string Status { get; set; } = "Loaded";
        public string FilePath { get; set; } = string.Empty;

        public EmailItem()
        {
            Domain = string.Empty;
            FilePath = string.Empty;
        }

        public EmailItem(string email, string filePath = "")
        {
            Email = email?.Trim() ?? string.Empty;
            FilePath = filePath?.Trim() ?? string.Empty;
            LoadedTime = DateTime.Now;
            Domain = ExtractDomain(Email);
            Status = "Loaded";
        }

        private static string ExtractDomain(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return string.Empty;
            int atIndex = email.LastIndexOf('@');
            return (atIndex >= 0 && atIndex < email.Length - 1) ? email[(atIndex + 1)..].ToLowerInvariant() : string.Empty;
        }

        public override string ToString()
        {
            return string.IsNullOrEmpty(FilePath) ? Email : $"{Email} | {FilePath}";
        }
    }
}
