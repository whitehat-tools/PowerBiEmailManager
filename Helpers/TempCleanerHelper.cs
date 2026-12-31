using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace PowerBiEmailManager.Helpers
{
    /// <summary>
    /// Thread-safe helper that safely cleans system temporary files, Power BI cache,
    /// and WebView2 browser cache without touching user login sessions or cookies.
    /// Supports permanent deletion bypassing the Windows Recycle Bin.
    /// </summary>
    public static class TempCleanerHelper
    {
        [DllImport("Shell32.dll", CharSet = CharSet.Unicode)]
        private static extern uint SHEmptyRecycleBin(IntPtr hwnd, string? pszRootPath, uint dwFlags);

        private const uint SHERB_NOCONFIRMATION = 0x00000001;
        private const uint SHERB_NOPROGRESSUI = 0x00000002;
        private const uint SHERB_NOSOUND = 0x00000004;

        public class CleanupResult
        {
            public long BytesDeleted { get; set; }
            public int FilesDeleted { get; set; }
            public int FoldersDeleted { get; set; }
            public List<string> SkippedLockedFiles { get; } = new();

            public string FormattedSize
            {
                get
                {
                    double bytes = BytesDeleted;
                    if (bytes >= 1024 * 1024 * 1024)
                        return $"{(bytes / (1024.0 * 1024.0 * 1024.0)):F2} GB";
                    if (bytes >= 1024 * 1024)
                        return $"{(bytes / (1024.0 * 1024.0)):F2} MB";
                    if (bytes >= 1024)
                        return $"{(bytes / 1024.0):F2} KB";
                    return $"{bytes} Bytes";
                }
            }
        }

        public static async Task<CleanupResult> CleanTempFilesAsync(string appUserDataDir)
        {
            return await Task.Run(() =>
            {
                var result = new CleanupResult();

                // 1. User Temp Directory: %TEMP%
                try
                {
                    string userTemp = Path.GetTempPath();
                    CleanDirectory(userTemp, result, isUserTemp: true);
                }
                catch { }

                // 2. Windows System Temp: C:\Windows\Temp
                try
                {
                    string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                    string sysTemp = Path.Combine(winDir, "Temp");
                    CleanDirectory(sysTemp, result);
                }
                catch { }

                // 3. User Crash Dumps: %LOCALAPPDATA%\CrashDumps
                try
                {
                    string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    string crashDumps = Path.Combine(localAppData, "CrashDumps");
                    CleanDirectory(crashDumps, result);
                }
                catch { }

                // 4. Power BI Desktop Temp (if installed)
                try
                {
                    string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    string pbiTempSaves = Path.Combine(localAppData, "Microsoft", "Power BI Desktop", "TempSaves");
                    CleanDirectory(pbiTempSaves, result);

                    string pbiAsWorkspace = Path.Combine(localAppData, "Microsoft", "Power BI Desktop", "AnalysisServicesWorkspaces");
                    CleanDirectory(pbiAsWorkspace, result);

                    string pbiCef = Path.Combine(localAppData, "Microsoft", "Power BI Desktop", "CEF");
                    CleanDirectory(pbiCef, result);
                }
                catch { }

                // 5. WebView2 Cache inside App EdgeUserData Profiles
                // CRITICAL: ONLY delete Cache, Code Cache, GPUCache, Crashpad. NEVER delete Cookies/Login Data!
                try
                {
                    string profilesDir = Path.Combine(appUserDataDir, "Profiles");
                    if (Directory.Exists(profilesDir))
                    {
                        var profileDirs = Directory.GetDirectories(profilesDir);
                        foreach (var prof in profileDirs)
                        {
                            string defaultDir = Path.Combine(prof, "Default");
                            if (Directory.Exists(defaultDir))
                            {
                                CleanDirectory(Path.Combine(defaultDir, "Cache"), result);
                                CleanDirectory(Path.Combine(defaultDir, "Code Cache"), result);
                                CleanDirectory(Path.Combine(defaultDir, "GPUCache"), result);
                                CleanDirectory(Path.Combine(defaultDir, "Service Worker", "CacheStorage"), result);
                            }

                            string crashpad = Path.Combine(prof, "Crashpad", "reports");
                            CleanDirectory(crashpad, result);
                        }
                    }
                }
                catch { }

                // 6. Permanently Empty Recycle Bin (Bypassing Trash, Zero UI prompt)
                try
                {
                    SHEmptyRecycleBin(IntPtr.Zero, null, SHERB_NOCONFIRMATION | SHERB_NOPROGRESSUI | SHERB_NOSOUND);
                }
                catch { }

                return result;
            });
        }

        private static void CleanDirectory(string dirPath, CleanupResult result, bool isUserTemp = false)
        {
            if (!Directory.Exists(dirPath)) return;

            DirectoryInfo dir = new DirectoryInfo(dirPath);

            // Clean files
            try
            {
                foreach (FileInfo file in dir.GetFiles("*", SearchOption.TopDirectoryOnly))
                {
                    try
                    {
                        // Extra safety check: NEVER delete cookie or credential files
                        string name = file.Name.ToLowerInvariant();
                        if (name.Contains("cookie") || name.Contains("login data") || name.Contains("web data") || name.EndsWith(".json"))
                        {
                            continue;
                        }

                        long size = file.Length;
                        file.Attributes = FileAttributes.Normal;
                        file.Delete();
                        result.BytesDeleted += size;
                        result.FilesDeleted++;
                    }
                    catch
                    {
                        // File is currently locked or access denied
                        result.SkippedLockedFiles.Add(file.FullName);
                    }
                }
            }
            catch { }

            // Clean subfolders
            try
            {
                foreach (DirectoryInfo subDir in dir.GetDirectories("*", SearchOption.TopDirectoryOnly))
                {
                    try
                    {
                        CleanDirectory(subDir.FullName, result);

                        // Try to remove empty folder
                        if (!isUserTemp || (!subDir.Name.StartsWith("PowerBI", StringComparison.OrdinalIgnoreCase) && !subDir.Name.StartsWith("WebView2", StringComparison.OrdinalIgnoreCase)))
                        {
                            subDir.Delete(false);
                            result.FoldersDeleted++;
                        }
                    }
                    catch { }
                }
            }
            catch { }
        }
    }
}
