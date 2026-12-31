using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using PowerBiEmailManager.Helpers;
using PowerBiEmailManager.Models;
using PowerBiEmailManager.Services;

namespace PowerBiEmailManager.Forms
{
    /// <summary>
    /// Read-only comparison dialog that compares saved browser profile folders on disk
    /// against all emails across all saved Notepad files. Highlights unmatched/orphan folders
    /// and lets the user jump directly to the folder path in Windows Explorer.
    /// </summary>
    public class ProfileCompareDialog : Form
    {
        private readonly string _profilesDir;
        private readonly List<SavedFileProfile> _savedFileProfiles;
        private readonly List<EmailItem> _currentlyLoadedEmails;
        private readonly IEmailLoaderService _emailLoaderService;

        private readonly Label _lblSummary;
        private readonly CheckBox _chkOnlyUnmatched;
        private readonly Button _btnRefresh;
        private readonly Button _btnOpenSelectedFolder;
        private readonly Button _btnOpenProfilesRoot;
        private readonly DataGridView _dgvProfiles;

        private List<ProfileComparisonItem> _allResults = new();

        private class ProfileComparisonItem
        {
            public string FolderName { get; set; } = string.Empty;
            public string FullPath { get; set; } = string.Empty;
            public bool IsMatched { get; set; }
            public long SizeBytes { get; set; }
            public string StatusText => IsMatched ? "✅ Matched (In Notepad)" : "⚠️ Not in Notepad Files";
            public string FormattedSize => FormatBytes(SizeBytes);

            private static string FormatBytes(long bytes)
            {
                if (bytes >= 1024L * 1024 * 1024) return $"{bytes / (1024.0 * 1024 * 1024):F2} GB";
                if (bytes >= 1024L * 1024) return $"{bytes / (1024.0 * 1024):F1} MB";
                if (bytes >= 1024L) return $"{bytes / 1024.0:F0} KB";
                return $"{bytes} B";
            }
        }

        public ProfileCompareDialog(
            string profilesDir,
            IEnumerable<SavedFileProfile> savedFileProfiles,
            IEnumerable<EmailItem> currentlyLoadedEmails,
            IEmailLoaderService emailLoaderService)
        {
            _profilesDir = profilesDir;
            _savedFileProfiles = savedFileProfiles.ToList();
            _currentlyLoadedEmails = currentlyLoadedEmails.ToList();
            _emailLoaderService = emailLoaderService;

            Text = "Compare Profile Folders with Notepad Files";
            Size = new Size(920, 600);
            MinimumSize = new Size(680, 420);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9.5F);
            BackColor = Color.FromArgb(248, 250, 252);

            // Header / Summary Panel
            var pnlTop = new Panel
            {
                Dock = DockStyle.Top,
                Height = 62,
                BackColor = Color.FromArgb(15, 108, 189),
                Padding = new Padding(14, 10, 14, 10)
            };

            var lblHeaderTitle = new Label
            {
                Text = "🔍 Profile Folder Comparison (Read-Only)",
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(14, 8)
            };

            _lblSummary = new Label
            {
                Text = "Scanning saved notepad files and profile folders...",
                Font = new Font("Segoe UI", 9.5F),
                ForeColor = Color.FromArgb(220, 235, 252),
                AutoSize = true,
                Location = new Point(16, 34)
            };

            pnlTop.Controls.Add(lblHeaderTitle);
            pnlTop.Controls.Add(_lblSummary);

            // Toolbar Panel
            var flpActions = new FlowLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                BackColor = Color.FromArgb(243, 244, 246),
                Padding = new Padding(12, 8, 12, 8)
            };

            _btnOpenSelectedFolder = new Button
            {
                Text = "📂 Open Selected Folder",
                Size = new Size(200, 38),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            UIHelper.StylePrimaryButton(_btnOpenSelectedFolder);
            _btnOpenSelectedFolder.Click += (_, _) => OpenSelectedProfileFolder();

            _btnOpenProfilesRoot = new Button
            {
                Text = "📁 Open Profiles Folder",
                Size = new Size(190, 38),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            UIHelper.StyleSecondaryButton(_btnOpenProfilesRoot);
            _btnOpenProfilesRoot.Click += (_, _) => OpenFolderInExplorer(_profilesDir, selectItem: false);

            _btnRefresh = new Button
            {
                Text = "🔄 Refresh Compare",
                Size = new Size(165, 38),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            UIHelper.StyleSecondaryButton(_btnRefresh);
            _btnRefresh.Click += async (_, _) => await RunComparisonAsync();

            _chkOnlyUnmatched = new CheckBox
            {
                Text = "Show Only Unmatched (Extra) Folders",
                AutoSize = true,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(153, 27, 27),
                Margin = new Padding(14, 10, 4, 4)
            };
            _chkOnlyUnmatched.CheckedChanged += (_, _) => RenderGrid();

            flpActions.Controls.Add(_btnOpenSelectedFolder);
            flpActions.Controls.Add(_btnOpenProfilesRoot);
            flpActions.Controls.Add(_btnRefresh);
            flpActions.Controls.Add(_chkOnlyUnmatched);

            // DataGridView
            _dgvProfiles = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                GridColor = Color.FromArgb(226, 232, 240),
                EnableHeadersVisualStyles = false,
                RowTemplate = { Height = 32 }
            };

            _dgvProfiles.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(15, 108, 189),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                SelectionBackColor = Color.FromArgb(15, 108, 189),
                SelectionForeColor = Color.White
            };
            _dgvProfiles.ColumnHeadersHeight = 36;
            _dgvProfiles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            _dgvProfiles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colStatus",
                HeaderText = "Status",
                Width = 200,
                MinimumWidth = 150
            });
            _dgvProfiles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFolderName",
                HeaderText = "Profile Folder Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 38,
                MinimumWidth = 180
            });
            _dgvProfiles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colSize",
                HeaderText = "Size",
                Width = 100,
                MinimumWidth = 80
            });
            _dgvProfiles.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colFullPath",
                HeaderText = "Full Folder Path",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 62,
                MinimumWidth = 220
            });

            _dgvProfiles.CellDoubleClick += (_, e) =>
            {
                if (e.RowIndex >= 0) OpenSelectedProfileFolder();
            };

            var pnlGridContainer = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(12)
            };
            pnlGridContainer.Controls.Add(_dgvProfiles);

            Controls.Add(pnlGridContainer);
            Controls.Add(flpActions);
            Controls.Add(pnlTop);

            Shown += async (_, _) => await RunComparisonAsync();
        }

        private async Task RunComparisonAsync()
        {
            _btnRefresh.Enabled = false;
            _lblSummary.Text = "Scanning saved notepad files and calculating profile folder sizes...";

            try
            {
                if (!Directory.Exists(_profilesDir))
                {
                    _allResults = new List<ProfileComparisonItem>();
                    _lblSummary.Text = $"Profiles folder not found: {_profilesDir}";
                    RenderGrid();
                    return;
                }

                // 1. Collect all emails from ALL saved notepad files + currently loaded list
                var validFolderNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

                void AddEmailFolderVariants(string? email)
                {
                    if (string.IsNullOrWhiteSpace(email)) return;
                    string e = email.Trim();
                    string legacyName1 = e.Replace("@", "_at_").Replace(".", "_");
                    string legacyName2 = e.Replace("@", "_at_");
                    string safeName = string.Concat(e.Split(Path.GetInvalidFileNameChars()));

                    validFolderNames.Add(legacyName1);
                    validFolderNames.Add(legacyName2);
                    validFolderNames.Add(safeName);
                }

                foreach (var item in _currentlyLoadedEmails)
                {
                    AddEmailFolderVariants(item.Email);
                }

                foreach (var profile in _savedFileProfiles)
                {
                    if (string.IsNullOrWhiteSpace(profile.FilePath) || !File.Exists(profile.FilePath)) continue;
                    try
                    {
                        var emails = await _emailLoaderService.LoadEmailsAsync(profile.FilePath);
                        foreach (var emailItem in emails)
                        {
                            AddEmailFolderVariants(emailItem.Email);
                        }
                    }
                    catch { }
                }

                // 2. Scan all profile directories on disk and compute sizes on background thread
                var results = await Task.Run(() =>
                {
                    var list = new List<ProfileComparisonItem>();
                    var dirs = Directory.GetDirectories(_profilesDir);

                    foreach (var dir in dirs)
                    {
                        string folderName = Path.GetFileName(dir);
                        bool isMatched = validFolderNames.Contains(folderName);
                        long sizeBytes = GetDirectorySizeSafe(dir);

                        list.Add(new ProfileComparisonItem
                        {
                            FolderName = folderName,
                            FullPath = dir,
                            IsMatched = isMatched,
                            SizeBytes = sizeBytes
                        });
                    }

                    // Show unmatched folders FIRST, largest first
                    return list
                        .OrderBy(x => x.IsMatched)
                        .ThenByDescending(x => x.SizeBytes)
                        .ThenBy(x => x.FolderName, StringComparer.OrdinalIgnoreCase)
                        .ToList();
                });

                _allResults = results;
                int unmatchedCount = _allResults.Count(x => !x.IsMatched);
                long unmatchedBytes = _allResults.Where(x => !x.IsMatched).Sum(x => x.SizeBytes);
                double unmatchedMb = unmatchedBytes / (1024.0 * 1024.0);
                string unmatchedSizeStr = unmatchedMb >= 1024.0
                    ? $"{unmatchedMb / 1024.0:F2} GB"
                    : $"{unmatchedMb:F1} MB";

                _lblSummary.Text = $"Total Folders: {_allResults.Count}   |   Matched: {_allResults.Count - unmatchedCount}   |   ⚠️ Unmatched (Extra): {unmatchedCount} ({unmatchedSizeStr})";
                RenderGrid();
            }
            catch (Exception ex)
            {
                _lblSummary.Text = $"Error comparing profiles: {ex.Message}";
            }
            finally
            {
                _btnRefresh.Enabled = true;
            }
        }

        private void RenderGrid()
        {
            var items = _chkOnlyUnmatched.Checked
                ? _allResults.Where(x => !x.IsMatched).ToList()
                : _allResults;

            _dgvProfiles.SuspendLayout();
            try
            {
                _dgvProfiles.Rows.Clear();
                foreach (var item in items)
                {
                    int rowIdx = _dgvProfiles.Rows.Add(
                        item.StatusText,
                        item.FolderName,
                        item.FormattedSize,
                        item.FullPath);

                    var row = _dgvProfiles.Rows[rowIdx];
                    row.Tag = item;

                    if (!item.IsMatched)
                    {
                        // Highlight unmatched/orphan profile folder clearly
                        row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(153, 27, 27);
                        row.DefaultCellStyle.Font = new Font(_dgvProfiles.Font, FontStyle.Bold);
                        row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(185, 28, 28);
                        row.DefaultCellStyle.SelectionForeColor = Color.White;
                    }
                    else
                    {
                        row.DefaultCellStyle.BackColor = Color.White;
                        row.DefaultCellStyle.ForeColor = Color.FromArgb(31, 41, 55);
                        row.DefaultCellStyle.SelectionBackColor = Color.FromArgb(15, 108, 189);
                        row.DefaultCellStyle.SelectionForeColor = Color.White;
                    }
                }
            }
            finally
            {
                _dgvProfiles.ResumeLayout();
            }
        }

        private void OpenSelectedProfileFolder()
        {
            if (_dgvProfiles.CurrentRow?.Tag is ProfileComparisonItem item)
            {
                OpenFolderInExplorer(item.FullPath, selectItem: true);
            }
            else
            {
                OpenFolderInExplorer(_profilesDir, selectItem: false);
            }
        }

        private static void OpenFolderInExplorer(string path, bool selectItem)
        {
            try
            {
                if (selectItem && Directory.Exists(path))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "explorer.exe",
                        Arguments = $"/select,\"{path}\"",
                        UseShellExecute = true
                    });
                }
                else if (Directory.Exists(path))
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = "explorer.exe",
                        Arguments = $"\"{path}\"",
                        UseShellExecute = true
                    });
                }
                else
                {
                    MessageBox.Show($"Folder not found:\n{path}", "Folder Missing", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open Explorer:\n{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static long GetDirectorySizeSafe(string dirPath)
        {
            long total = 0;
            try
            {
                var stack = new Stack<string>();
                stack.Push(dirPath);

                while (stack.Count > 0)
                {
                    string current = stack.Pop();
                    try
                    {
                        foreach (var file in Directory.EnumerateFiles(current))
                        {
                            try { total += new FileInfo(file).Length; } catch { }
                        }

                        foreach (var subDir in Directory.EnumerateDirectories(current))
                        {
                            stack.Push(subDir);
                        }
                    }
                    catch { }
                }
            }
            catch { }
            return total;
        }
    }
}
