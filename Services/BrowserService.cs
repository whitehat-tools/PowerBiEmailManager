using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using PowerBiEmailManager.Forms;
using PowerBiEmailManager.Helpers;
using PowerBiEmailManager.Models;

namespace PowerBiEmailManager.Services
{
    /// <summary>
    /// Core service managing multi-session isolated WebView2 browser windows,
    /// 5-second post-launch auto-sort timers, and dual-mode (Sequential / Parallel) multi-window file uploading.
    /// </summary>
    public class BrowserService : IBrowserService
    {
        private readonly AppSettings _settings;
        private readonly ILoggerService _logger;
        private readonly Dictionary<string, BrowserWindow> _activeWindows = new(StringComparer.OrdinalIgnoreCase);

        public bool IsEdgeInstalled() => true;

        public BrowserService(AppSettings settings, ILoggerService logger)
        {
            _settings = settings;
            _logger = logger;
        }

        public string GetIsolatedProfilePath(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) email = "default";
            email = email.Trim();

            string profilesDir = Path.Combine(_settings.UserDataDir, "Profiles");
            Directory.CreateDirectory(profilesDir);

            // Backward compatibility checks for all 58 saved session profile folder naming conventions
            string legacyName1 = email.Replace("@", "_at_").Replace(".", "_"); // e.g. akshat_goyal_at_bonn_in
            string legacyName2 = email.Replace("@", "_at_");                 // e.g. akshat.goyal_at_bonn.in
            string safeName = string.Concat(email.Split(Path.GetInvalidFileNameChars()));

            string path1 = Path.Combine(profilesDir, legacyName1);
            if (Directory.Exists(path1)) return path1;

            string path2 = Path.Combine(profilesDir, legacyName2);
            if (Directory.Exists(path2)) return path2;

            string path3 = Path.Combine(profilesDir, safeName);
            if (Directory.Exists(path3)) return path3;

            string defaultPath = Path.Combine(profilesDir, legacyName1);
            Directory.CreateDirectory(defaultPath);
            return defaultPath;
        }

        public BrowserWindow ShowOrCreateBrowserWindow(string email, string profilePath, string targetUrl)
        {
            if (_activeWindows.TryGetValue(email, out var existing) && !existing.IsDisposed)
            {
                if (existing.WindowState == FormWindowState.Minimized)
                {
                    existing.WindowState = FormWindowState.Normal;
                }
                existing.BringToFront();
                existing.Focus();
                return existing;
            }

            var win = new BrowserWindow(email, profilePath, targetUrl);
            _activeWindows[email] = win;

            win.FormClosed += (s, e) =>
            {
                _activeWindows.Remove(email);
            };

            win.Show();
            return win;
        }

        public async Task OpenPowerBiAsync(string? email = null)
        {
            if (string.IsNullOrWhiteSpace(email)) return;

            email = email.Trim();
            string profilePath = GetIsolatedProfilePath(email);
            string targetUrl = $"{_settings.PowerBiUrl}&account={Uri.EscapeDataString(email)}";

            _logger.LogInfo($"[Built-In Window] Launching isolated browser window for: {email}");

            Form? activeForm = Application.OpenForms.Cast<Form>().FirstOrDefault();
            BrowserWindow win = null!;

            if (activeForm != null && activeForm.InvokeRequired)
            {
                activeForm.Invoke(new Action(() => win = ShowOrCreateBrowserWindow(email, profilePath, targetUrl)));
            }
            else
            {
                win = ShowOrCreateBrowserWindow(email, profilePath, targetUrl);
            }

            // 5-second delayed auto-sort on Refreshed column
            _ = Task.Run(async () =>
            {
                await Task.Delay(5000);
                if (win != null && !win.IsDisposed)
                {
                    await win.TriggerRefreshedColumnSortAsync();
                }
            });
        }

        public async Task<List<BrowserWindow>> OpenAllEmailsInPowerBiAsync(IEnumerable<string> emails)
        {
            var windows = new List<BrowserWindow>();
            var emailList = emails?.Where(e => !string.IsNullOrWhiteSpace(e)).Select(e => e.Trim()).ToList() ?? new List<string>();

            _logger.LogInfo($"Opening built-in browser windows for {emailList.Count} email(s)...");

            if (emailList.Count == 0)
            {
                return windows;
            }

            Form? activeForm = Application.OpenForms.Cast<Form>().FirstOrDefault();

            for (int i = 0; i < emailList.Count; i++)
            {
                string email = emailList[i];
                string profilePath = GetIsolatedProfilePath(email);
                string targetUrl = $"{_settings.PowerBiUrl}&account={Uri.EscapeDataString(email)}";

                _logger.LogInfo($"[Built-In Window {i + 1}/{emailList.Count}] Launching built-in window for: {email}");

                BrowserWindow win = null!;
                if (activeForm != null && activeForm.InvokeRequired)
                {
                    activeForm.Invoke(new Action(() => win = ShowOrCreateBrowserWindow(email, profilePath, targetUrl)));
                }
                else
                {
                    win = ShowOrCreateBrowserWindow(email, profilePath, targetUrl);
                }

                if (win != null)
                {
                    windows.Add(win);
                }

                await Task.Delay(250);
            }

            _logger.LogSuccess($"Launched {windows.Count} built-in browser windows successfully.");

            _ = Task.Run(async () =>
            {
                _logger.LogInfo("[Auto-Sort] Waiting 5 seconds after opening windows to auto-sort Refreshed column...");
                await Task.Delay(5000);
                foreach (var win in windows)
                {
                    if (win != null && !win.IsDisposed)
                    {
                        await win.TriggerRefreshedColumnSortAsync();
                    }
                }
            });

            return windows;
        }

        async Task IBrowserService.OpenAllEmailsInPowerBiAsync(IEnumerable<string> emails)
        {
            await OpenAllEmailsInPowerBiAsync(emails);
        }

        public async Task UploadFileToAllEmailsAsync(
            string filePath,
            IEnumerable<string> emails,
            bool isSequential = true,
            IProgress<(int Percent, string CurrentEmail)>? progress = null)
        {
            var emailList = emails?.Where(e => !string.IsNullOrWhiteSpace(e)).Select(e => e.Trim()).ToList() ?? new List<string>();
            var items = emailList.Select(e => (Email: e, FilePath: filePath));
            await UploadSelectedFilesAsync(items, isSequential, progress);
        }

        public async Task UploadSelectedFilesAsync(
            IEnumerable<(string Email, string FilePath)> items,
            bool isSequential = true,
            IProgress<(int Percent, string CurrentEmail)>? progress = null)
        {
            var itemList = items?.Where(x => !string.IsNullOrWhiteSpace(x.Email)).ToList() ?? new List<(string Email, string FilePath)>();
            if (itemList.Count == 0)
            {
                throw new InvalidOperationException("No email accounts selected to upload.");
            }

            // Safe concurrency limit to prevent network bandwidth choke or Power BI server rate-limiting
            int maxConcurrency = isSequential ? 1 : Math.Min(4, Math.Max(1, itemList.Count));
            using var semaphore = new SemaphoreSlim(maxConcurrency, maxConcurrency);

            string modeName = isSequential ? "ONE-BY-ONE SEQUENTIAL" : "SIMULTANEOUS PARALLEL";
            _logger.LogInfo($"Initiating {modeName} upload across {itemList.Count} selected account(s)...");

            var targetWindows = await OpenAllEmailsInPowerBiAsync(itemList.Select(x => x.Email));

            _logger.LogInfo($"All {targetWindows.Count} browser windows launched. Waiting 10 SECONDS for browser windows to settle...");

            for (int sec = 10; sec >= 1; sec--)
            {
                _logger.LogInfo($"[Startup Delay] Waiting for browser windows to open... ({sec} seconds remaining)");
                await Task.Delay(1000);
            }

            _logger.LogSuccess($"10-second wait complete! Starting {modeName} upload across selected accounts...");

            int completedCount = 0;

            // Initially set status for accounts waiting in queue
            for (int i = 0; i < itemList.Count; i++)
            {
                var itm = itemList[i];
                var w = targetWindows.FirstOrDefault(x => x.Email.Equals(itm.Email, StringComparison.OrdinalIgnoreCase));
                if (w != null && !w.IsDisposed)
                {
                    if (i >= maxConcurrency)
                    {
                        w.UpdateUploadProgress(0, 0, $"⏳ In Queue (Position #{i + 1}). Waiting for active upload slot...");
                    }
                    else
                    {
                        w.UpdateUploadProgress(0, 0, "🚀 Active in Queue: Preparing upload...");
                    }
                }
            }

            var uploadTasks = itemList.Select(async (item) =>
            {
                var browserWin = targetWindows.FirstOrDefault(w => w.Email.Equals(item.Email, StringComparison.OrdinalIgnoreCase));

                // If user closed the window before upload started, count as handled and release slot
                if (browserWin == null || browserWin.IsDisposed)
                {
                    Interlocked.Increment(ref completedCount);
                    return false;
                }

                await semaphore.WaitAsync();
                try
                {
                    string email = item.Email;
                    string targetFilePath = item.FilePath;

                    // If user closed the window while waiting in queue
                    if (browserWin.IsDisposed)
                    {
                        _logger.LogWarning($"Skipping upload for '{email}' because its browser window was closed.");
                        return false;
                    }

                    if (string.IsNullOrEmpty(targetFilePath) || !File.Exists(targetFilePath))
                    {
                        targetFilePath = FileMappingHelper.GetSavedFilePath(email) ?? string.Empty;
                    }

                    if (string.IsNullOrEmpty(targetFilePath) || !File.Exists(targetFilePath))
                    {
                        _logger.LogWarning($"Skipping upload for '{email}' because no valid dashboard file path was found.");
                        return false;
                    }

                    _logger.LogInfo($"[{modeName} Upload Active] Account: '{email}', File: '{Path.GetFileName(targetFilePath)}'...");

                    bool uploadSuccess = false;
                    for (int attempt = 1; attempt <= 1; attempt++) // Single robust attempt per account to prevent restarting 1GB uploads
                    {
                        if (browserWin.IsDisposed) break;

                        var tcs = new TaskCompletionSource<bool>();

                        // Hook up FormClosed so if user closes the window mid-upload, slot releases immediately!
                        FormClosedEventHandler onClosed = (s, e) => tcs.TrySetResult(false);
                        browserWin.FormClosed += onClosed;

                        try
                        {
                            if (!browserWin.IsHandleCreated)
                            {
                                browserWin.CreateControl();
                            }

                            browserWin.BeginInvoke(new Action(async () =>
                            {
                                try
                                {
                                    if (browserWin.IsDisposed)
                                    {
                                        tcs.TrySetResult(false);
                                        return;
                                    }

                                    await browserWin.WaitUntilReadyAsync(TimeSpan.FromSeconds(25));
                                    bool success = await browserWin.ExecuteAutomatedFileUploadAsync(targetFilePath);
                                    tcs.TrySetResult(success);
                                }
                                catch (Exception ex)
                                {
                                    _logger.LogError($"Upload attempt {attempt} failed for '{email}'", ex);
                                    tcs.TrySetResult(false);
                                }
                            }));

                            uploadSuccess = await tcs.Task;
                        }
                        finally
                        {
                            try { browserWin.FormClosed -= onClosed; } catch { }
                        }

                        if (uploadSuccess || browserWin.IsDisposed) break;

                        await Task.Delay(1000);
                    }

                    int currentCompleted = Interlocked.Increment(ref completedCount);
                    int percent = (int)((currentCompleted * 100.0) / itemList.Count);
                    progress?.Report((percent, email));

                    if (uploadSuccess)
                    {
                        _logger.LogSuccess($"[{modeName} Upload Finished] Account: '{email}'!");
                    }
                    else
                    {
                        _logger.LogError($"File upload failed or was cancelled for account '{email}'.", null);
                    }
                    return uploadSuccess;
                }
                finally
                {
                    semaphore.Release();
                }
            });

            await Task.WhenAll(uploadTasks);
            _logger.LogSuccess($"{modeName} file upload completed across all {itemList.Count} selected email accounts!");
        }
    }
}
