using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using PowerBiEmailManager.Helpers;
using PowerBiEmailManager.Models;
using PowerBiEmailManager.Services;

namespace PowerBiEmailManager.Forms
{
    public partial class MainForm : Form
    {
        private readonly AppSettings _settings;
        private readonly ILoggerService _logger;
        private readonly IEmailLoaderService _emailLoaderService;
        private readonly IBrowserService _browserService;
        private readonly IExportImportService _exportImportService;

        private readonly List<EmailItem> _loadedEmails = new();
        private readonly List<SavedFileProfile> _savedFileProfiles = new();
        private readonly string _savedFilesStoragePath;
        private string? _currentActiveFilePath;
        private bool _isUpdatingSavedFilesList;
        private Point _dragStartPoint;
        private int _dragSourceIndex = -1;
        private DateTime _lastHighlightCheckDate = DateTime.Today;

        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public MainForm(
            AppSettings settings,
            ILoggerService logger,
            IEmailLoaderService emailLoaderService,
            IBrowserService browserService,
            IExportImportService exportImportService)
        {
            _settings = settings;
            _logger = logger;
            _emailLoaderService = emailLoaderService;
            _browserService = browserService;
            _exportImportService = exportImportService;

            _savedFilesStoragePath = Path.Combine(_settings.UserDataDir, "SavedFiles.json");

            InitializeComponent();
            LoadAppLogoAndIcon();
            ApplyCustomStyling();
            InitializeSavedFilesDragAndHighlight();
            LoadSavedFileProfilesFromDisk();

            var refreshTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            refreshTimer.Tick += (s, e) =>
            {
                if (_loadedEmails.Count > 0)
                {
                    FilterAndRefreshGrid();
                }

                if (DateTime.Today != _lastHighlightCheckDate)
                {
                    _lastHighlightCheckDate = DateTime.Today;
                    lstSavedFiles.Invalidate();
                }
            };
            refreshTimer.Start();
        }

        private void LoadAppLogoAndIcon()
        {
            try
            {
                string logoPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Resources", "app_logo.jpg");
                if (!File.Exists(logoPath))
                {
                    string rootResources = Path.Combine(Directory.GetCurrentDirectory(), "Resources", "app_logo.jpg");
                    if (File.Exists(rootResources)) logoPath = rootResources;
                }

                if (File.Exists(logoPath))
                {
                    using var bmp = new Bitmap(logoPath);
                    picLogo.Image = (Image)bmp.Clone();
                    Icon = Icon.FromHandle(bmp.GetHicon());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Unable to load header logo and icon", ex);
            }
        }

        private void ApplyCustomStyling()
        {
            UIHelper.StylePrimaryButton(btnLoadFile);
            UIHelper.StylePrimaryButton(btnOpenAllEmails);
            UIHelper.StylePrimaryButton(btnUploadFileToAll);
            UIHelper.StyleSecondaryButton(btnExportCsv);
            UIHelper.StyleSecondaryButton(btnCompareProfiles);
            UIHelper.StyleDangerButton(btnCleanTemp);
            UIHelper.StylePrimaryButton(btnOpenSelectedFileEmails);
            UIHelper.StyleSecondaryButton(btnRemoveSavedFile);

            UIHelper.StylePrimaryButton(btnUploadIndividual);
            UIHelper.StylePrimaryButton(btnAddEmail);
            UIHelper.StyleSecondaryButton(btnEditEmail);
            UIHelper.StyleDangerButton(btnDeleteEmail);
        }

        private void LoadSavedFileProfilesFromDisk()
        {
            try
            {
                if (File.Exists(_savedFilesStoragePath))
                {
                    string json = File.ReadAllText(_savedFilesStoragePath);
                    var profiles = JsonSerializer.Deserialize<List<SavedFileProfile>>(json);
                    if (profiles != null)
                    {
                        _savedFileProfiles.Clear();
                        _savedFileProfiles.AddRange(profiles);
                        RefreshSavedFilesListBox();
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to load saved file profiles from disk", ex);
            }
        }

        private void SaveFileProfilesToDisk()
        {
            try
            {
                Directory.CreateDirectory(_settings.UserDataDir);
                string json = JsonSerializer.Serialize(_savedFileProfiles, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(_savedFilesStoragePath, json);
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed to save file profiles to disk", ex);
            }
        }

        private void RefreshSavedFilesListBox(SavedFileProfile? selectedToKeep = null)
        {
            _isUpdatingSavedFilesList = true;
            try
            {
                lstSavedFiles.Items.Clear();
                foreach (var profile in _savedFileProfiles)
                {
                    lstSavedFiles.Items.Add(profile);
                }

                if (selectedToKeep != null)
                {
                    lstSavedFiles.SelectedItem = selectedToKeep;
                }
                else if (lstSavedFiles.Items.Count > 0 && lstSavedFiles.SelectedIndex < 0)
                {
                    lstSavedFiles.SelectedIndex = 0;
                }
            }
            finally
            {
                _isUpdatingSavedFilesList = false;
            }
        }

        private void InitializeSavedFilesDragAndHighlight()
        {
            lstSavedFiles.DrawItem += lstSavedFiles_DrawItem;
            lstSavedFiles.MouseDown += lstSavedFiles_MouseDown;
            lstSavedFiles.MouseMove += lstSavedFiles_MouseMove;
            lstSavedFiles.DragOver += lstSavedFiles_DragOver;
            lstSavedFiles.DragDrop += lstSavedFiles_DragDrop;
        }

        private void lstSavedFiles_DrawItem(object? sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= lstSavedFiles.Items.Count) return;

            if (lstSavedFiles.Items[e.Index] is not SavedFileProfile profile)
            {
                e.DrawBackground();
                return;
            }

            bool isSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            bool isOpenedToday = profile.LastOpened.HasValue && profile.LastOpened.Value.Date == DateTime.Today;

            Color bgColor;
            Color textColor;
            Font itemFont = e.Font ?? lstSavedFiles.Font;

            if (isSelected)
            {
                bgColor = Color.FromArgb(15, 108, 189);
                textColor = Color.White;
            }
            else if (!isOpenedToday)
            {
                // Highlight files that have NOT been opened today
                bgColor = Color.FromArgb(255, 243, 205);
                textColor = Color.FromArgb(146, 64, 14);
                itemFont = new Font(itemFont, FontStyle.Bold);
            }
            else
            {
                bgColor = Color.White;
                textColor = Color.FromArgb(31, 41, 55);
            }

            using (var bgBrush = new SolidBrush(bgColor))
            {
                e.Graphics.FillRectangle(bgBrush, e.Bounds);
            }

            if (!isOpenedToday)
            {
                // Subtle left accent bar so un-opened files stand out even when selected
                using var accentBrush = new SolidBrush(Color.FromArgb(217, 119, 6));
                e.Graphics.FillRectangle(accentBrush, e.Bounds.X, e.Bounds.Y + 2, 4, e.Bounds.Height - 4);
            }

            string displayText = isOpenedToday
                ? profile.ToString()
                : $"⏳ {profile.FileName} ({profile.EmailCount} emails)";

            var textRect = new Rectangle(e.Bounds.X + 6, e.Bounds.Y, e.Bounds.Width - 8, e.Bounds.Height);
            TextRenderer.DrawText(
                e.Graphics,
                displayText,
                itemFont,
                textRect,
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);

            if (!ReferenceEquals(itemFont, e.Font) && !ReferenceEquals(itemFont, lstSavedFiles.Font))
            {
                itemFont.Dispose();
            }

            e.DrawFocusRectangle();
        }

        private void lstSavedFiles_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left)
            {
                _dragSourceIndex = -1;
                return;
            }

            _dragSourceIndex = lstSavedFiles.IndexFromPoint(e.Location);
            _dragStartPoint = e.Location;
        }

        private void lstSavedFiles_MouseMove(object? sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left || _dragSourceIndex < 0 || _dragSourceIndex >= lstSavedFiles.Items.Count)
            {
                return;
            }

            var dragRect = new Rectangle(
                _dragStartPoint.X - SystemInformation.DragSize.Width / 2,
                _dragStartPoint.Y - SystemInformation.DragSize.Height / 2,
                SystemInformation.DragSize.Width,
                SystemInformation.DragSize.Height);

            if (!dragRect.Contains(e.Location))
            {
                var item = lstSavedFiles.Items[_dragSourceIndex];
                lstSavedFiles.DoDragDrop(item, DragDropEffects.Move);
                _dragSourceIndex = -1;
            }
        }

        private void lstSavedFiles_DragOver(object? sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(typeof(SavedFileProfile)))
            {
                e.Effect = DragDropEffects.Move;
            }
            else
            {
                e.Effect = DragDropEffects.None;
            }
        }

        private void lstSavedFiles_DragDrop(object? sender, DragEventArgs e)
        {
            if (e.Data == null || !e.Data.GetDataPresent(typeof(SavedFileProfile))) return;
            if (e.Data.GetData(typeof(SavedFileProfile)) is not SavedFileProfile draggedProfile) return;

            int sourceIndex = _savedFileProfiles.IndexOf(draggedProfile);
            if (sourceIndex < 0) return;

            Point clientPoint = lstSavedFiles.PointToClient(new Point(e.X, e.Y));
            int targetIndex = lstSavedFiles.IndexFromPoint(clientPoint);
            if (targetIndex < 0)
            {
                targetIndex = _savedFileProfiles.Count - 1;
            }

            if (sourceIndex == targetIndex) return;

            _savedFileProfiles.RemoveAt(sourceIndex);
            _savedFileProfiles.Insert(targetIndex, draggedProfile);

            SaveFileProfilesToDisk();
            RefreshSavedFilesListBox(draggedProfile);
            lblStatus.Text = $"Reordered '{draggedProfile.FileName}' in Saved Notepad Files.";
        }

        private async void btnLoadFile_Click(object sender, EventArgs e)
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Select Email List Notepad (.txt) File",
                Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*",
                Multiselect = false
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                await LoadEmailsFromFileAsync(dialog.FileName, isFromUserSelection: false);
            }
        }

        private async Task LoadEmailsFromFileAsync(string filePath, bool isFromUserSelection)
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show(this, $"File not found: '{filePath}'", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _currentActiveFilePath = filePath;
            string fileName = Path.GetFileName(filePath);

            lblStatus.Text = $"Loading emails from '{fileName}'...";
            progressBar.Visible = true;

            try
            {
                var emails = await _emailLoaderService.LoadEmailsAsync(filePath);

                _loadedEmails.Clear();
                _loadedEmails.AddRange(emails);

                FilterAndRefreshGrid();

                var existingProfile = _savedFileProfiles.FirstOrDefault(p => p.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase));
                if (existingProfile != null)
                {
                    existingProfile.EmailCount = _loadedEmails.Count;
                    existingProfile.LastLoaded = DateTime.Now;
                }
                else
                {
                    existingProfile = new SavedFileProfile
                    {
                        FilePath = filePath,
                        FileName = fileName,
                        EmailCount = _loadedEmails.Count,
                        LastLoaded = DateTime.Now
                    };
                    _savedFileProfiles.Insert(0, existingProfile);
                }

                SaveFileProfilesToDisk();

                if (!isFromUserSelection)
                {
                    RefreshSavedFilesListBox(existingProfile);
                }
                else
                {
                    lstSavedFiles.Invalidate();
                }

                lblStatus.Text = $"Successfully loaded {_loadedEmails.Count:N0} entries from '{fileName}'";
                _logger.LogSuccess($"Loaded {_loadedEmails.Count} items from '{filePath}'.");

                int backedUp = FileBackupHelper.BackupNotepadFilesIfMonday(_savedFileProfiles);
                if (backedUp > 0)
                {
                    _logger.LogSuccess($"Weekly Monday backup created for {backedUp} notepad file(s) in 'email backup' folder.");
                }
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Error loading file: {ex.Message}";
                MessageBox.Show(this, $"Failed to load emails from file:\n{ex.Message}", "File Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logger.LogError($"Failed to load file '{filePath}'", ex);
            }
            finally
            {
                progressBar.Visible = false;
            }
        }

        private async void lstSavedFiles_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingSavedFilesList) return;

            if (lstSavedFiles.SelectedItem is SavedFileProfile profile)
            {
                if (File.Exists(profile.FilePath))
                {
                    await LoadEmailsFromFileAsync(profile.FilePath, isFromUserSelection: true);
                }
                else
                {
                    lblStatus.Text = $"Saved file notice: '{profile.FileName}' path not found.";
                }
            }
        }

        private async void dgvEmails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvEmails.Rows.Count)
            {
                string? email = dgvEmails.Rows[e.RowIndex].Cells[1].Value?.ToString();
                if (string.IsNullOrWhiteSpace(email)) return;

                if (e.ColumnIndex == 2)
                {
                    string? currentPath = dgvEmails.Rows[e.RowIndex].Cells[2].Value?.ToString();
                    using var dialog = new OpenFileDialog
                    {
                        Title = $"Select Dashboard File (.pbix) for '{email}'",
                        Filter = "Power BI Files (*.pbix)|*.pbix|Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                        Multiselect = false
                    };

                    if (!string.IsNullOrEmpty(currentPath) && File.Exists(currentPath))
                    {
                        dialog.InitialDirectory = Path.GetDirectoryName(currentPath);
                        dialog.FileName = Path.GetFileName(currentPath);
                    }

                    if (dialog.ShowDialog(this) == DialogResult.OK)
                    {
                        string newPath = dialog.FileName;
                        FileMappingHelper.SaveFilePath(email, newPath, _currentActiveFilePath);

                        var item = _loadedEmails.FirstOrDefault(x => x.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
                        if (item != null)
                        {
                            item.FilePath = newPath;
                        }

                        FilterAndRefreshGrid();
                        await SaveCurrentEmailsToActiveNotepadFileAsync();
                        lblStatus.Text = $"Assigned file '{Path.GetFileName(newPath)}' to '{email}'.";
                    }
                }
                else
                {
                    MarkActiveNotepadFileOpenedToday();
                    lblStatus.Text = $"Opening built-in browser window for '{email}'...";
                    await _browserService.OpenPowerBiAsync(email);
                    lblStatus.Text = $"Opened built-in browser window for '{email}'.";
                }
            }
        }

        #region AUTOMATED PER-EMAIL UPLOAD & CRUD OPERATIONS

        private async void btnUploadIndividual_Click(object sender, EventArgs e)
        {
            if (_loadedEmails.Count == 0)
            {
                MessageBox.Show(this, "No email addresses loaded. Please load a notepad file first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<EmailItem> targetList;
            if (dgvEmails.SelectedRows.Count > 1)
            {
                var selectedEmails = dgvEmails.SelectedRows.Cast<DataGridViewRow>()
                    .Select(r => r.Cells[1].Value?.ToString())
                    .Where(eStr => !string.IsNullOrEmpty(eStr))
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                targetList = _loadedEmails.Where(x => selectedEmails.Contains(x.Email)).ToList();
            }
            else
            {
                targetList = _loadedEmails;
            }

            if (targetList.Count == 0) return;

            // Check assigned paths per notepad file context without prompt if already present
            foreach (var item in targetList)
            {
                if (string.IsNullOrEmpty(item.FilePath) || !File.Exists(item.FilePath))
                {
                    string? saved = FileMappingHelper.GetSavedFilePath(item.Email, _currentActiveFilePath);
                    if (!string.IsNullOrEmpty(saved) && File.Exists(saved))
                    {
                        item.FilePath = saved;
                    }
                }
            }

            var validItems = targetList
                .Where(x => !string.IsNullOrEmpty(x.FilePath) && File.Exists(x.FilePath))
                .Select(x => (Email: x.Email, FilePath: x.FilePath))
                .ToList();

            if (validItems.Count == 0)
            {
                MessageBox.Show(this, "No valid dashboard file paths assigned to the target accounts in the table.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // NO POPUP! Instantly start uploading across all assigned email accounts!
            MarkActiveNotepadFileOpenedToday();
            lblStatus.Text = $"Starting automated upload across {validItems.Count} email account(s)...";
            progressBar.Visible = true;

            var progressHandler = new Progress<(int Percent, string CurrentEmail)>(report =>
            {
                lblStatus.Text = $"Uploading: {report.Percent}% complete (Current Account: '{report.CurrentEmail}')";
                FilterAndRefreshGrid();
            });

            try
            {
                await _browserService.UploadSelectedFilesAsync(validItems, isSequential: false, progressHandler);
                lblStatus.Text = $"Automated upload completed across {validItems.Count} email account(s).";
                _logger.LogSuccess($"Completed upload across {validItems.Count} email accounts.");
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Upload error: {ex.Message}";
                MessageBox.Show(this, $"Error during upload process:\n{ex.Message}", "Upload Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logger.LogError("Upload error", ex);
            }
            finally
            {
                progressBar.Visible = false;
                FilterAndRefreshGrid();
            }
        }

        private async void btnAddEmail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_currentActiveFilePath))
            {
                MessageBox.Show(this, "Please select or load a notepad file first before adding emails.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string newEmail = PromptInput("Add New Email Entry", "Enter email address:", "");
            if (string.IsNullOrWhiteSpace(newEmail)) return;

            newEmail = newEmail.Trim();
            if (!EmailRegex.IsMatch(newEmail))
            {
                MessageBox.Show(this, "Invalid email address format. Please enter a valid email.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_loadedEmails.Any(x => x.Email.Equals(newEmail, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(this, $"The email address '{newEmail}' already exists in this file.", "Duplicate Email", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string newFilePath = PromptInput("Assign Dashboard File Path (Optional)", "Enter full path to .pbix file (or leave empty):", "");
            if (!string.IsNullOrWhiteSpace(newFilePath) && File.Exists(newFilePath.Trim()))
            {
                FileMappingHelper.SaveFilePath(newEmail, newFilePath.Trim(), _currentActiveFilePath);
            }

            _loadedEmails.Add(new EmailItem(newEmail, newFilePath.Trim()));

            FilterAndRefreshGrid();
            await SaveCurrentEmailsToActiveNotepadFileAsync();

            lblStatus.Text = $"Added new email '{newEmail}' and updated Notepad file.";
        }

        private async void btnEditEmail_Click(object sender, EventArgs e)
        {
            if (dgvEmails.CurrentRow == null || dgvEmails.CurrentRow.Index < 0)
            {
                MessageBox.Show(this, "Please select an email entry from the table to edit.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? selectedEmailStr = dgvEmails.CurrentRow.Cells[1].Value?.ToString();
            int index = _loadedEmails.FindIndex(x => x.Email.Equals(selectedEmailStr, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
            {
                MessageBox.Show(this, "Selected email not found in loaded list.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var currentItem = _loadedEmails[index];
            string updatedEmail = PromptInput("Edit Email Address", "Modify email address:", currentItem.Email);
            if (string.IsNullOrWhiteSpace(updatedEmail)) return;

            updatedEmail = updatedEmail.Trim();
            if (!EmailRegex.IsMatch(updatedEmail))
            {
                MessageBox.Show(this, "Invalid email address format.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string updatedPath = PromptInput("Edit Assigned Dashboard File Path", "Modify full file path:", currentItem.FilePath);
            updatedPath = updatedPath.Trim();

            if (!string.IsNullOrEmpty(updatedPath))
            {
                FileMappingHelper.SaveFilePath(updatedEmail, updatedPath, _currentActiveFilePath);
            }

            _loadedEmails[index] = new EmailItem(updatedEmail, updatedPath);

            FilterAndRefreshGrid();
            await SaveCurrentEmailsToActiveNotepadFileAsync();

            lblStatus.Text = $"Updated entry '{updatedEmail}' and saved Notepad file.";
        }

        private async void btnDeleteEmail_Click(object sender, EventArgs e)
        {
            if (dgvEmails.CurrentRow == null || dgvEmails.CurrentRow.Index < 0)
            {
                MessageBox.Show(this, "Please select an email entry from the table to delete.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string? selectedEmailStr = dgvEmails.CurrentRow.Cells[1].Value?.ToString();
            int index = _loadedEmails.FindIndex(x => x.Email.Equals(selectedEmailStr, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
            {
                MessageBox.Show(this, "Selected email not found in loaded list.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var targetItem = _loadedEmails[index];
            var confirm = MessageBox.Show(this, $"Are you sure you want to delete '{targetItem.Email}' from the loaded file?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                _loadedEmails.RemoveAt(index);
                FilterAndRefreshGrid();
                await SaveCurrentEmailsToActiveNotepadFileAsync();

                lblStatus.Text = $"Deleted email '{targetItem.Email}' and updated Notepad file.";
            }
        }

        private async Task SaveCurrentEmailsToActiveNotepadFileAsync()
        {
            if (string.IsNullOrEmpty(_currentActiveFilePath)) return;

            try
            {
                var lines = _loadedEmails.Select(x => string.IsNullOrEmpty(x.FilePath) ? x.Email : $"{x.Email} | {x.FilePath}");
                await File.WriteAllLinesAsync(_currentActiveFilePath, lines);

                var profile = _savedFileProfiles.FirstOrDefault(p => p.FilePath.Equals(_currentActiveFilePath, StringComparison.OrdinalIgnoreCase));
                if (profile != null)
                {
                    profile.EmailCount = _loadedEmails.Count;
                    profile.LastLoaded = DateTime.Now;
                    SaveFileProfilesToDisk();
                    RefreshSavedFilesListBox(profile);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Failed to save updated emails to '{_currentActiveFilePath}'", ex);
            }
        }

        private string PromptInput(string title, string prompt, string defaultValue)
        {
            using Form promptForm = new Form
            {
                Width = 520,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label { Left = 20, Top = 15, Text = prompt, AutoSize = true, Font = new Font("Segoe UI", 10F) };
            TextBox textBox = new TextBox { Left = 20, Top = 45, Width = 460, Text = defaultValue, Font = new Font("Segoe UI", 10.5F) };
            Button confirmation = new Button { Text = "OK", Left = 280, Width = 95, Top = 90, DialogResult = DialogResult.OK, Height = 36, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            Button cancel = new Button { Text = "Cancel", Left = 385, Width = 95, Top = 90, DialogResult = DialogResult.Cancel, Height = 36, Font = new Font("Segoe UI", 9.5F) };

            UIHelper.StylePrimaryButton(confirmation);
            UIHelper.StyleSecondaryButton(cancel);

            promptForm.Controls.Add(textLabel);
            promptForm.Controls.Add(textBox);
            promptForm.Controls.Add(confirmation);
            promptForm.Controls.Add(cancel);
            promptForm.AcceptButton = confirmation;
            promptForm.CancelButton = cancel;

            return promptForm.ShowDialog() == DialogResult.OK ? textBox.Text : string.Empty;
        }

        #endregion

        private void MarkActiveNotepadFileOpenedToday()
        {
            if (string.IsNullOrEmpty(_currentActiveFilePath)) return;

            var profile = _savedFileProfiles.FirstOrDefault(p => p.FilePath.Equals(_currentActiveFilePath, StringComparison.OrdinalIgnoreCase));
            if (profile != null)
            {
                profile.LastOpened = DateTime.Now;
                SaveFileProfilesToDisk();
                lstSavedFiles.Invalidate();
            }

            int backedUp = FileBackupHelper.BackupNotepadFilesIfMonday(_savedFileProfiles);
            if (backedUp > 0)
            {
                _logger.LogSuccess($"Weekly Monday backup created for {backedUp} notepad file(s) in 'email backup' folder.");
            }
        }

        private async void btnOpenSelectedFileEmails_Click(object sender, EventArgs e)
        {
            if (_loadedEmails.Count == 0)
            {
                MessageBox.Show(this, "Please select or load a notepad file with email addresses first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MarkActiveNotepadFileOpenedToday();
            lblStatus.Text = $"Opening built-in browser windows for {_loadedEmails.Count} email accounts...";
            await _browserService.OpenAllEmailsInPowerBiAsync(_loadedEmails.Select(x => x.Email));
            lblStatus.Text = $"Launched {_loadedEmails.Count} built-in browser windows successfully.";
        }

        private void btnRemoveSavedFile_Click(object sender, EventArgs e)
        {
            if (lstSavedFiles.SelectedItem is SavedFileProfile profile)
            {
                var confirm = MessageBox.Show(
                    this,
                    $"Are you sure you want to remove '{profile.FileName}' from Saved Notepad Files?",
                    "Confirm Remove Notepad File",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (confirm != DialogResult.Yes) return;

                _savedFileProfiles.Remove(profile);
                SaveFileProfilesToDisk();
                RefreshSavedFilesListBox();
                lblStatus.Text = $"Removed '{profile.FileName}' from saved files list.";
            }
        }

        private async void btnOpenAllEmails_Click(object sender, EventArgs e)
        {
            if (_loadedEmails.Count == 0)
            {
                MessageBox.Show(this, "No email addresses loaded. Please load a notepad file first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            MarkActiveNotepadFileOpenedToday();
            lblStatus.Text = $"Opening built-in browser windows for ALL {_loadedEmails.Count} loaded emails...";
            await _browserService.OpenAllEmailsInPowerBiAsync(_loadedEmails.Select(x => x.Email));
            lblStatus.Text = $"Launched {_loadedEmails.Count} built-in browser windows successfully.";
        }

        private async void btnUploadFileToAll_Click(object sender, EventArgs e)
        {
            if (_loadedEmails.Count == 0)
            {
                MessageBox.Show(this, "No email addresses loaded. Please load a notepad file first.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new OpenFileDialog
            {
                Title = "Select Power BI Dashboard File (.pbix) to Upload to ALL Accounts",
                Filter = "Power BI Files (*.pbix)|*.pbix|Excel Files (*.xlsx)|*.xlsx|All Files (*.*)|*.*",
                Multiselect = false
            };

            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            string selectedFilePath = dialog.FileName;
            string fileName = Path.GetFileName(selectedFilePath);

            foreach (var item in _loadedEmails)
            {
                item.FilePath = selectedFilePath;
                FileMappingHelper.SaveFilePath(item.Email, selectedFilePath, _currentActiveFilePath);
            }
            FilterAndRefreshGrid();
            await SaveCurrentEmailsToActiveNotepadFileAsync();

            MarkActiveNotepadFileOpenedToday();
            lblStatus.Text = $"Initiating upload of '{fileName}' across {_loadedEmails.Count} email accounts...";
            progressBar.Visible = true;

            var progressHandler = new Progress<(int Percent, string CurrentEmail)>(report =>
            {
                lblStatus.Text = $"Uploading: {report.Percent}% complete (Current Account: '{report.CurrentEmail}')";
                FilterAndRefreshGrid();
            });

            try
            {
                await _browserService.UploadFileToAllEmailsAsync(selectedFilePath, _loadedEmails.Select(x => x.Email), isSequential: false, progressHandler);
                lblStatus.Text = $"Upload of '{fileName}' completed across ALL {_loadedEmails.Count} account(s).";
                _logger.LogSuccess($"Batch upload completed for '{fileName}'.");
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Batch upload error: {ex.Message}";
                MessageBox.Show(this, $"Error during batch upload process:\n{ex.Message}", "Upload Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _logger.LogError("Batch upload error", ex);
            }
            finally
            {
                progressBar.Visible = false;
                FilterAndRefreshGrid();
            }
        }

        private async void btnExportCsv_Click(object sender, EventArgs e)
        {
            if (_loadedEmails.Count == 0)
            {
                MessageBox.Show(this, "No email data to export.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Title = "Export Email List to CSV",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"PowerBi_Emails_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };

            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                await _exportImportService.ExportToCsvAsync(_loadedEmails, dialog.FileName);
                lblStatus.Text = $"Successfully exported {_loadedEmails.Count} items to '{Path.GetFileName(dialog.FileName)}'.";
            }
        }

        private void btnCompareProfiles_Click(object sender, EventArgs e)
        {
            string profilesDir = Path.Combine(_settings.UserDataDir, "Profiles");
            using var dialog = new ProfileCompareDialog(profilesDir, _savedFileProfiles, _loadedEmails, _emailLoaderService);
            dialog.ShowDialog(this);
        }

        private async void btnCleanTemp_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(this,
                "Are you sure you want to clean temporary files and empty the Recycle Bin permanently?\n\n" +
                "• All temporary & cache files will be permanently deleted to free up C: drive space.\n" +
                "• Your Power BI login sessions, cookies, and saved file mappings will remain 100% SAFE and untouched.",
                "Confirm Permanent Temp Cleanup",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            btnCleanTemp.Enabled = false;
            progressBar.Visible = true;
            lblStatus.Text = "Cleaning temporary files and freeing C: drive space...";

            try
            {
                var result = await TempCleanerHelper.CleanTempFilesAsync(_settings.UserDataDir);
                lblStatus.Text = $"Cleanup Complete: Freed {result.FormattedSize} across {result.FilesDeleted:N0} files.";
                _logger.LogSuccess($"Temporary files cleanup freed {result.FormattedSize} across {result.FilesDeleted} files.");

                MessageBox.Show(this,
                    $"Cleanup Completed Successfully!\n\n" +
                    $"• Space Freed: {result.FormattedSize}\n" +
                    $"• Files Deleted: {result.FilesDeleted:N0}\n" +
                    $"• Recycle Bin: Emptied\n" +
                    $"• Login Sessions: 100% Preserved & Active",
                    "Cleanup Complete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                lblStatus.Text = $"Cleanup error: {ex.Message}";
                _logger.LogError("Error cleaning temp files", ex);
                MessageBox.Show(this, $"Error during temp files cleanup: {ex.Message}", "Cleanup Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCleanTemp.Enabled = true;
                progressBar.Visible = false;
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            FilterAndRefreshGrid();
        }

        private void FilterAndRefreshGrid()
        {
            string query = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                UpdateEmailListView(_loadedEmails);
            }
            else
            {
                var filtered = _loadedEmails
                    .Where(x => x.Email.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                x.FilePath.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                                (!string.IsNullOrEmpty(x.Email) && FileMappingHelper.GetSavedFilePath(x.Email, _currentActiveFilePath)?.Contains(query, StringComparison.OrdinalIgnoreCase) == true))
                    .ToList();

                UpdateEmailListView(filtered);
            }
        }

        private void UpdateEmailListView(List<EmailItem> emails)
        {
            string? selectedEmail = dgvEmails.CurrentRow != null && dgvEmails.CurrentRow.Index < dgvEmails.Rows.Count
                ? dgvEmails.Rows[dgvEmails.CurrentRow.Index].Cells[1].Value?.ToString()
                : null;

            dgvEmails.SuspendLayout();
            try
            {
                if (dgvEmails.Rows.Count == emails.Count)
                {
                    for (int i = 0; i < emails.Count; i++)
                    {
                        var item = emails[i];
                        string displayPath = !string.IsNullOrEmpty(item.FilePath) ? item.FilePath : FileMappingHelper.GetSavedFilePath(item.Email, _currentActiveFilePath) ?? "None (Double click to assign path)";

                        var row = dgvEmails.Rows[i];
                        row.Cells[0].Value = $"{(i + 1):D4}";
                        row.Cells[1].Value = item.Email;
                        row.Cells[2].Value = displayPath;
                    }
                }
                else
                {
                    dgvEmails.Rows.Clear();
                    for (int i = 0; i < emails.Count; i++)
                    {
                        var item = emails[i];
                        string displayPath = !string.IsNullOrEmpty(item.FilePath) ? item.FilePath : FileMappingHelper.GetSavedFilePath(item.Email, _currentActiveFilePath) ?? "None (Double click to assign path)";

                        dgvEmails.Rows.Add(
                            $"{(i + 1):D4}",
                            item.Email,
                            displayPath
                        );
                    }
                }

                if (!string.IsNullOrEmpty(selectedEmail))
                {
                    foreach (DataGridViewRow r in dgvEmails.Rows)
                    {
                        if (r.Cells[1].Value?.ToString() == selectedEmail)
                        {
                            r.Selected = true;
                            break;
                        }
                    }
                }
            }
            finally
            {
                dgvEmails.ResumeLayout();
            }
            lblTotalCountBadge.Text = $"{emails.Count:N0} Email Addresses Loaded";
        }
    }
}
