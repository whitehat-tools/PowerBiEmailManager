using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using PowerBiEmailManager.Helpers;

namespace PowerBiEmailManager.Forms
{
    /// <summary>
    /// Multi-Session Isolated WebView2 Form for Power BI.
    /// Uses Saturday's proven Streamed REST API uploader with intercepted Bearer token, per-email file path memory, and Refreshed ↓ auto-sorting.
    /// </summary>
    public partial class BrowserWindow : Form
    {
        private readonly string _email;
        private readonly string _profilePath;
        private readonly string _targetUrl;

        private string? _interceptedAuthToken;
        private string? _activeFilePathForUpload;
        private bool _isPageFullyLoaded;

        public string Email => _email;
        public bool IsPageFullyLoaded => _isPageFullyLoaded;

        public BrowserWindow(string email, string profilePath, string targetUrl)
        {
            _email = email;
            _profilePath = profilePath;
            _targetUrl = targetUrl;

            InitializeComponent();
            WindowState = FormWindowState.Maximized;
            LoadWindowIcon();
            UIHelper.StylePrimaryButton(btnUploadCurrentFile);

            // Set Window Title and Header Label to ONLY the Email Address
            this.Text = email;
            lblAccountTitle.Text = email;

            this.Resize += (s, e) => UpdateHeaderFileNameLayout();

            string? initialPath = FileMappingHelper.GetSavedFilePath(_email);
            if (!string.IsNullOrEmpty(initialPath))
            {
                SetFileNameDisplay(initialPath);
            }

            _ = InitializeWebViewAsync();
        }

        private void UpdateHeaderFileNameLayout()
        {
            if (lblUploadingFileName == null || pnlProgress == null) return;
            int avail = pnlProgress.Left - lblUploadingFileName.Left - 12;
            if (avail >= 40)
            {
                lblUploadingFileName.Width = avail;
                if (!string.IsNullOrEmpty(lblUploadingFileName.Text))
                {
                    lblUploadingFileName.Visible = true;
                }
            }
            else
            {
                lblUploadingFileName.Visible = false;
            }
        }

        private void SetFileNameDisplay(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return;
            string fileName = Path.GetFileName(filePath);
            lblUploadingFileName.Text = $"📄 {fileName}";
            lblUploadingFileName.Visible = true;
            toolTipHeader.SetToolTip(lblUploadingFileName, fileName);
            UpdateHeaderFileNameLayout();
        }

        private void LoadWindowIcon()
        {
            try
            {
                string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "app_logo.jpg");
                if (!File.Exists(logoPath))
                {
                    string root = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "app_logo.jpg");
                    if (File.Exists(root)) logoPath = root;
                }

                if (File.Exists(logoPath))
                {
                    using var bmp = new Bitmap(logoPath);
                    Icon = Icon.FromHandle(bmp.GetHicon());
                }
            }
            catch { }
        }

        private async Task InitializeWebViewAsync()
        {
            try
            {
                lblStatus.Text = $"Initializing profile for '{_email}'...";

                var environment = await CoreWebView2Environment.CreateAsync(null, _profilePath);
                await webView.EnsureCoreWebView2Async(environment);

                webView.CoreWebView2.Settings.IsGeneralAutofillEnabled = true;
                webView.CoreWebView2.Settings.AreDevToolsEnabled = true;

                // Add WebResourceRequested filter for Bearer Token Interception
                webView.CoreWebView2.AddWebResourceRequestedFilter("https://*.powerbi.com/*", CoreWebView2WebResourceContext.All);
                webView.CoreWebView2.WebResourceRequested += OnWebResourceRequested;

                webView.NavigationCompleted += async (s, e) =>
                {
                    _isPageFullyLoaded = e.IsSuccess;
                    lblStatus.Text = e.IsSuccess 
                        ? $"Ready - Account: {_email}" 
                        : $"Navigation incomplete ({e.WebErrorStatus}). Please check network/login.";

                    if (e.IsSuccess)
                    {
                        await Task.Delay(1500);
                        await AutoSortRefreshedColumnNewestFirstAsync();
                    }
                };

                webView.Source = new Uri(_targetUrl);
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Error initializing WebView2: {ex.Message}";
            }
        }

        private void OnWebResourceRequested(object? sender, CoreWebView2WebResourceRequestedEventArgs e)
        {
            try
            {
                foreach (var header in e.Request.Headers)
                {
                    if (header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase) &&
                        header.Value.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    {
                        _interceptedAuthToken = header.Value;
                        break;
                    }
                }
            }
            catch { }
        }

        public async Task WaitUntilReadyAsync(TimeSpan timeout)
        {
            var start = DateTime.Now;
            while (!_isPageFullyLoaded && (DateTime.Now - start) < timeout)
            {
                await Task.Delay(500);
            }
        }

        public void UpdateUploadProgress(
            long uploadedBytes,
            long totalBytes,
            string statusText,
            bool isError = false,
            string? speedText = null,
            string? customBadgeText = null,
            bool isVerifiedSuccess = false)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => UpdateUploadProgress(uploadedBytes, totalBytes, statusText, isError, speedText, customBadgeText, isVerifiedSuccess)));
                return;
            }

            pnlProgress.Visible = true;
            if (!string.IsNullOrEmpty(_activeFilePathForUpload))
            {
                SetFileNameDisplay(_activeFilePathForUpload);
            }

            if (totalBytes <= 0)
            {
                pbUploadProgress.Visible = false;
                lblUploadProgress.Visible = false;
                lblStatus.Text = statusText;
                return;
            }

            pbUploadProgress.Visible = true;
            lblUploadProgress.Visible = true;

            if (isError)
            {
                lblUploadProgress.ForeColor = Color.Red;
                if (!string.IsNullOrEmpty(customBadgeText))
                {
                    lblUploadProgress.Text = customBadgeText;
                    lblUploadProgress.Refresh();
                    int errNextLeft = lblUploadProgress.Left + lblUploadProgress.Width + 10;
                    pbUploadProgress.Left = errNextLeft;
                    pbUploadProgress.Width = Math.Max(60, pnlProgress.Width - errNextLeft - 10);
                }
                lblStatus.Text = statusText;
                return;
            }

            lblUploadProgress.ForeColor = isVerifiedSuccess
                ? Color.FromArgb(22, 163, 74)
                : Color.FromArgb(15, 108, 189);

            int percent = (int)Math.Clamp((uploadedBytes * 100.0) / totalBytes, 0, 100);
            pbUploadProgress.Value = percent;

            if (!string.IsNullOrEmpty(customBadgeText))
            {
                lblUploadProgress.Text = customBadgeText;
            }
            else
            {
                double uploadedMb = uploadedBytes / (1024.0 * 1024.0);
                double totalMb = totalBytes / (1024.0 * 1024.0);
                string sizePart = totalMb >= 1000.0
                    ? $"{(uploadedMb / 1024.0):F2}/{(totalMb / 1024.0):F2} GB"
                    : $"{uploadedMb:F1}/{totalMb:F1} MB";

                lblUploadProgress.Text = !string.IsNullOrEmpty(speedText)
                    ? $"{percent}% ({sizePart}) • {speedText}"
                    : $"{percent}% ({sizePart})";
            }

            // Dynamic layout calculations to eliminate text-progress bar overlap
            lblUploadProgress.Refresh();
            int nextLeft = lblUploadProgress.Left + lblUploadProgress.Width + 10;
            pbUploadProgress.Left = nextLeft;
            pbUploadProgress.Width = Math.Max(60, pnlProgress.Width - nextLeft - 10);

            lblStatus.Text = statusText;

            try
            {
                string fn = !string.IsNullOrEmpty(_activeFilePathForUpload) ? Path.GetFileName(_activeFilePathForUpload) : "File";
                UploadTelemetryHelper.UpdateProgress(_email, fn, uploadedBytes, totalBytes, statusText);
            }
            catch { }
        }

        public async Task<bool> ExecuteAutomatedFileUploadAsync(string filePath)
        {
            if (!File.Exists(filePath)) return false;

            FileMappingHelper.SaveFilePath(_email, filePath);
            _activeFilePathForUpload = filePath;

            var fileInfo = new FileInfo(filePath);
            long totalBytes = fileInfo.Length;
            string fileName = fileInfo.Name;

            SetFileNameDisplay(filePath);

            UpdateUploadProgress(0, totalBytes, $"Creating backup & starting upload of '{fileName}' ({totalBytes / (1024 * 1024):N0} MB)...");
            await Task.Run(() => FileBackupHelper.BackupFile(filePath));

            // Wait up to 30 seconds for intercepted Auth Token if not captured yet
            var tokenStart = DateTime.Now;
            while (string.IsNullOrEmpty(_interceptedAuthToken) && (DateTime.Now - tokenStart) < TimeSpan.FromSeconds(30))
            {
                await Task.Delay(500);
            }

            if (!string.IsNullOrEmpty(_interceptedAuthToken))
            {
                return await StreamedRestApiUploadAsync(filePath, totalBytes);
            }

            // Fallback: If token not ready, reload and retry token capture once
            lblStatus.Text = "Auth token pending, refreshing page to re-authenticate...";
            webView.Reload();
            tokenStart = DateTime.Now;
            while (string.IsNullOrEmpty(_interceptedAuthToken) && (DateTime.Now - tokenStart) < TimeSpan.FromSeconds(25))
            {
                await Task.Delay(500);
            }

            if (!string.IsNullOrEmpty(_interceptedAuthToken))
            {
                return await StreamedRestApiUploadAsync(filePath, totalBytes);
            }

            UpdateUploadProgress(0, totalBytes, "❌ Session expired or Auth Token not captured. Please re-login.", isError: true);
            return false;
        }

        private async Task<bool> StreamedRestApiUploadAsync(string filePath, long totalBytes)
        {
            string fileName = Path.GetFileName(filePath);
            string uploadUrl = "https://api.powerbi.com/v1.0/myorg/imports?datasetDisplayName=" + Uri.EscapeDataString(fileName) + "&nameConflict=Overwrite";

            var handler = new SocketsHttpHandler
            {
                PooledConnectionIdleTimeout = TimeSpan.FromMinutes(60),
                KeepAlivePingTimeout = TimeSpan.FromMinutes(30),
                KeepAlivePingDelay = TimeSpan.FromSeconds(15),
                EnableMultipleHttp2Connections = true
            };

            using var client = new HttpClient(handler);
            client.Timeout = TimeSpan.FromHours(3);
            client.DefaultRequestHeaders.Add("Authorization", _interceptedAuthToken);
            client.DefaultRequestHeaders.ExpectContinue = false; // Prevents Power BI intermediate 100-continue drops

            var uploadStopwatch = System.Diagnostics.Stopwatch.StartNew();
            long lastSampleBytes = 0;
            double lastSampleSeconds = 0;
            string currentSpeedDisplay = "Calculating...";

            using var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 4 * 1024 * 1024, useAsync: true);
            using var progressContent = new ProgressableStreamContent(fileStream, 1024 * 1024, (uploaded, total) =>
            {
                double elapsedSec = uploadStopwatch.Elapsed.TotalSeconds;
                double deltaSec = elapsedSec - lastSampleSeconds;

                if (deltaSec >= 0.35 || uploaded == total)
                {
                    long deltaBytes = uploaded - lastSampleBytes;
                    double instantBps = deltaSec > 0.001 ? deltaBytes / deltaSec : (elapsedSec > 0.001 ? uploaded / elapsedSec : 0);
                    currentSpeedDisplay = FormatSpeed(instantBps);
                    lastSampleBytes = uploaded;
                    lastSampleSeconds = elapsedSec;
                }

                UpdateUploadProgress(
                    uploaded,
                    totalBytes,
                    $"Uploading '{fileName}': {(uploaded * 100.0 / totalBytes):F1}% • Speed: {currentSpeedDisplay}",
                    speedText: currentSpeedDisplay);
            });

            // Set octet-stream header for pbix multipart payload
            progressContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

            using var formData = new MultipartFormDataContent();
            formData.Add(progressContent, "file", fileName);

            HttpResponseMessage response;
            try
            {
                response = await client.PostAsync(uploadUrl, formData);
            }
            catch (Exception ex)
            {
                UpdateUploadProgress(0, totalBytes, $"❌ Network Drop: {ex.Message}", isError: true);
                UploadTelemetryHelper.UpdateProgress(_email, fileName, 0, totalBytes, $"Error: {ex.Message}");
                // DO NOT trigger automatic retry loop for 1GB files on network drop - let user see exact error
                return true; 
            }

            uploadStopwatch.Stop();
            double avgBps = uploadStopwatch.Elapsed.TotalSeconds > 0.001
                ? totalBytes / uploadStopwatch.Elapsed.TotalSeconds
                : 0;
            string avgSpeedStr = FormatSpeed(avgBps);

            if (!response.IsSuccessStatusCode)
            {
                string errorBody = await response.Content.ReadAsStringAsync();
                UpdateUploadProgress(0, totalBytes, $"❌ Server Error ({(int)response.StatusCode}): {errorBody}", isError: true);
                UploadTelemetryHelper.UpdateProgress(_email, fileName, 0, totalBytes, $"Server Error ({(int)response.StatusCode}): {errorBody}");
                return false;
            }

            // Silent verification against Power BI Imports API (NO popups / NO disturbance)
            string importResponseBody = string.Empty;
            try { importResponseBody = await response.Content.ReadAsStringAsync(); } catch { }

            UpdateUploadProgress(
                totalBytes,
                totalBytes,
                $"🔍 Verifying '{fileName}' on Power BI... (Avg Speed: {avgSpeedStr})",
                customBadgeText: $"100% • Verifying...");

            bool? verified = await VerifyImportSilentlyAsync(client, importResponseBody, fileName, totalBytes, avgSpeedStr);

            if (verified == true)
            {
                UpdateUploadProgress(
                    totalBytes,
                    totalBytes,
                    $"✅ Verified & Published: '{fileName}' (Avg Speed: {avgSpeedStr})",
                    customBadgeText: $"✅ 100% Verified • {avgSpeedStr}",
                    isVerifiedSuccess: true);
            }
            else if (verified == false)
            {
                UpdateUploadProgress(
                    totalBytes,
                    totalBytes,
                    $"❌ Upload verification failed on Power BI for '{fileName}' (Server reported Failed).",
                    isError: true,
                    customBadgeText: "❌ Verify Failed");
            }
            else
            {
                UpdateUploadProgress(
                    totalBytes,
                    totalBytes,
                    $"ℹ️ Upload 100% complete for '{fileName}' (Avg Speed: {avgSpeedStr}) • Verification still processing.",
                    customBadgeText: $"100% Uploaded • {avgSpeedStr}");
            }

            webView.Reload();
            await Task.Delay(3000);
            await AutoSortRefreshedColumnNewestFirstAsync();
            return true;
        }

        private static string FormatSpeed(double bytesPerSecond)
        {
            if (bytesPerSecond >= 1024.0 * 1024.0)
                return $"{bytesPerSecond / (1024.0 * 1024.0):F2} MB/s";
            if (bytesPerSecond >= 1024.0)
                return $"{bytesPerSecond / 1024.0:F0} KB/s";
            return $"{Math.Max(0, bytesPerSecond):F0} B/s";
        }

        private async Task<bool?> VerifyImportSilentlyAsync(
            HttpClient client,
            string importResponseJson,
            string fileName,
            long totalBytes,
            string avgSpeedStr)
        {
            try
            {
                string? importId = null;
                string? importState = null;

                if (!string.IsNullOrWhiteSpace(importResponseJson))
                {
                    using var doc = System.Text.Json.JsonDocument.Parse(importResponseJson);
                    var root = doc.RootElement;
                    if (root.TryGetProperty("id", out var idProp))
                        importId = idProp.GetString();
                    if (root.TryGetProperty("importState", out var stateProp))
                        importState = stateProp.GetString();
                }

                if (string.Equals(importState, "Succeeded", StringComparison.OrdinalIgnoreCase))
                    return true;
                if (string.Equals(importState, "Failed", StringComparison.OrdinalIgnoreCase))
                    return false;

                if (string.IsNullOrWhiteSpace(importId))
                    return null;

                string checkUrl = $"https://api.powerbi.com/v1.0/myorg/imports/{Uri.EscapeDataString(importId)}";
                for (int i = 0; i < 20; i++)
                {
                    await Task.Delay(2000);

                    using var checkResp = await client.GetAsync(checkUrl);
                    if (!checkResp.IsSuccessStatusCode) continue;

                    string body = await checkResp.Content.ReadAsStringAsync();
                    using var doc = System.Text.Json.JsonDocument.Parse(body);
                    if (doc.RootElement.TryGetProperty("importState", out var stateProp))
                    {
                        string? state = stateProp.GetString();
                        if (string.Equals(state, "Succeeded", StringComparison.OrdinalIgnoreCase))
                            return true;
                        if (string.Equals(state, "Failed", StringComparison.OrdinalIgnoreCase))
                            return false;

                        UpdateUploadProgress(
                            totalBytes,
                            totalBytes,
                            $"🔍 Verifying '{fileName}' ({state ?? "Publishing"})... Avg Speed: {avgSpeedStr}",
                            customBadgeText: "100% • Verifying...");
                    }
                }
            }
            catch
            {
                // Silent verification: never interrupt the user with popups
            }

            return null;
        }

        public async Task TriggerRefreshedColumnSortAsync()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(async () => await TriggerRefreshedColumnSortAsync()));
                return;
            }
            await AutoSortRefreshedColumnNewestFirstAsync();
        }

        private async Task AutoSortRefreshedColumnNewestFirstAsync()
        {
            try
            {
                string script = @"
                    (function() {
                        try {
                            var refreshedHeaders = Array.from(document.querySelectorAll('span, div, th')).filter(el => 
                                el.innerText && el.innerText.trim().startsWith('Refreshed')
                            );

                            var targetHeader = document.querySelector('[data-testid=""fluentListHeader.last-refresh""]') ||
                                                 document.querySelector('.col-last-refresh') ||
                                                 refreshedHeaders[0];

                            if (targetHeader) {
                                var clickable = targetHeader.querySelector('.mat-sort-header-container') || 
                                                targetHeader.querySelector('[role=""button""]') || 
                                                targetHeader;

                                var isDescending = clickable.classList.contains('mat-sort-header-descending') ||
                                                   targetHeader.innerHTML.includes('mat-sort-header-descending') ||
                                                   (clickable.getAttribute('aria-sort') === 'descending');

                                if (!isDescending) {
                                    clickable.click();
                                    setTimeout(function() {
                                        var isNowDesc = clickable.classList.contains('mat-sort-header-descending') ||
                                                        targetHeader.innerHTML.includes('mat-sort-header-descending') ||
                                                        (clickable.getAttribute('aria-sort') === 'descending');
                                        if (!isNowDesc) {
                                            clickable.click();
                                        }
                                    }, 350);
                                }
                                return true;
                            }
                        } catch(e) { }
                        return false;
                    })();
                ";

                await webView.ExecuteScriptAsync(script);
            }
            catch { }
        }

        private async void btnUploadCurrentFile_Click(object sender, EventArgs e)
        {
            string? targetPath = FileMappingHelper.GetSavedFilePath(_email);

            if (!string.IsNullOrEmpty(targetPath) && File.Exists(targetPath))
            {
                lblStatus.Text = $"Initiating upload of assigned file '{Path.GetFileName(targetPath)}'...";
                await ExecuteAutomatedFileUploadAsync(targetPath);
                lblStatus.Text = $"Uploaded '{Path.GetFileName(targetPath)}' to account '{_email}'.";
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = $"Select Dashboard File (.pbix) for '{_email}'",
                Filter = "Power BI Files (*.pbix)|*.pbix|Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                Multiselect = false
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                string chosenPath = dialog.FileName;
                FileMappingHelper.SaveFilePath(_email, chosenPath);
                lblStatus.Text = $"Assigned '{Path.GetFileName(chosenPath)}' and starting upload...";
                await ExecuteAutomatedFileUploadAsync(chosenPath);
                lblStatus.Text = $"Uploaded '{Path.GetFileName(chosenPath)}' to account '{_email}'.";
            }
        }
    }
}
