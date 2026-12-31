using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using PowerBiEmailManager.Models;

namespace PowerBiEmailManager.Helpers
{
    /// <summary>
    /// Thread-safe helper that automatically backs up dashboard files into the
    /// portable Backup folder and notepad email list files every Monday into "email backup"
    /// next to the executable.
    /// </summary>
    public static class FileBackupHelper
    {
        private static readonly string BackupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Backup");
        private static readonly string EmailBackupDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "email backup");
        private static readonly string LastMondayBackupMarker = Path.Combine(EmailBackupDir, ".last_monday_backup");
        private static readonly ConcurrentDictionary<string, object> FileLocks = new(StringComparer.OrdinalIgnoreCase);
        private static readonly object EmailBackupLock = new();

        public static void BackupFile(string sourceFilePath)
        {
            if (string.IsNullOrWhiteSpace(sourceFilePath) || !File.Exists(sourceFilePath)) return;

            string fileName = Path.GetFileName(sourceFilePath);
            object fileLock = FileLocks.GetOrAdd(fileName, _ => new object());

            lock (fileLock)
            {
                try
                {
                    Directory.CreateDirectory(BackupDir);
                    string destPath = Path.Combine(BackupDir, fileName);

                    var srcInfo = new FileInfo(sourceFilePath);
                    if (File.Exists(destPath))
                    {
                        var destInfo = new FileInfo(destPath);
                        if (destInfo.Length == srcInfo.Length &&
                            destInfo.LastWriteTimeUtc == srcInfo.LastWriteTimeUtc)
                        {
                            // Backup is already up-to-date
                            return;
                        }
                    }

                    File.Copy(sourceFilePath, destPath, overwrite: true);
                }
                catch
                {
                    // Do not fail upload if backup fails (e.g., low disk space)
                }
            }
        }

        /// <summary>
        /// Automatically backs up all saved notepad (.txt) files into the "email backup" folder
        /// next to the executable every Monday when a file is opened.
        /// </summary>
        public static int BackupNotepadFilesIfMonday(IEnumerable<SavedFileProfile> profiles)
        {
            if (DateTime.Today.DayOfWeek != DayOfWeek.Monday) return 0;

            string todayStr = DateTime.Today.ToString("yyyy-MM-dd");
            int backedUpCount = 0;

            lock (EmailBackupLock)
            {
                try
                {
                    Directory.CreateDirectory(EmailBackupDir);

                    bool alreadyRanToday = File.Exists(LastMondayBackupMarker) &&
                                           File.ReadAllText(LastMondayBackupMarker).Trim() == todayStr;

                    foreach (var profile in profiles)
                    {
                        if (string.IsNullOrWhiteSpace(profile.FilePath) || !File.Exists(profile.FilePath)) continue;

                        string destPath = Path.Combine(EmailBackupDir, Path.GetFileName(profile.FilePath));
                        if (alreadyRanToday && File.Exists(destPath)) continue;

                        File.Copy(profile.FilePath, destPath, overwrite: true);
                        backedUpCount++;
                    }

                    if (!alreadyRanToday)
                    {
                        File.WriteAllText(LastMondayBackupMarker, todayStr);
                    }
                }
                catch
                {
                    // Never interrupt normal file opening if backup fails
                }
            }

            return backedUpCount;
        }
    }
}
