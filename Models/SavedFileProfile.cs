using System;

namespace PowerBiEmailManager.Models
{
    /// <summary>
    /// Model for saved Notepad email list file profile persistent entry.
    /// </summary>
    public class SavedFileProfile
    {
        public string FilePath { get; set; } = string.Empty;
        public string FileName { get; set; } = string.Empty;
        public int EmailCount { get; set; } = 0;
        public DateTime LastLoaded { get; set; } = DateTime.Now;
        public DateTime? LastOpened { get; set; }

        public override string ToString()
        {
            return $"📄 {FileName} ({EmailCount} emails)";
        }
    }
}
