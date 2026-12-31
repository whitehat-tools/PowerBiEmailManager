namespace PowerBiEmailManager.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            pnlHeader = new System.Windows.Forms.Panel();
            picLogo = new System.Windows.Forms.PictureBox();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            flpToolbar = new System.Windows.Forms.FlowLayoutPanel();
            btnLoadFile = new System.Windows.Forms.Button();
            btnOpenAllEmails = new System.Windows.Forms.Button();
            btnUploadFileToAll = new System.Windows.Forms.Button();
            btnExportCsv = new System.Windows.Forms.Button();
            btnCompareProfiles = new System.Windows.Forms.Button();
            btnCleanTemp = new System.Windows.Forms.Button();
            scMain = new System.Windows.Forms.SplitContainer();
            pnlSavedFiles = new System.Windows.Forms.Panel();
            lblSavedFilesTitle = new System.Windows.Forms.Label();
            lstSavedFiles = new System.Windows.Forms.ListBox();
            flpSavedFilesActions = new System.Windows.Forms.FlowLayoutPanel();
            btnOpenSelectedFileEmails = new System.Windows.Forms.Button();
            btnRemoveSavedFile = new System.Windows.Forms.Button();
            pnlEmailListContainer = new System.Windows.Forms.Panel();
            flpCrudToolbar = new System.Windows.Forms.FlowLayoutPanel();
            btnUploadIndividual = new System.Windows.Forms.Button();
            btnAddEmail = new System.Windows.Forms.Button();
            btnEditEmail = new System.Windows.Forms.Button();
            btnDeleteEmail = new System.Windows.Forms.Button();
            pnlSearch = new System.Windows.Forms.Panel();
            lblSearchIcon = new System.Windows.Forms.Label();
            txtSearch = new System.Windows.Forms.TextBox();
            lblTotalCountBadge = new System.Windows.Forms.Label();
            dgvEmails = new System.Windows.Forms.DataGridView();
            colIndex = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colEmail = new System.Windows.Forms.DataGridViewTextBoxColumn();
            colFilePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            statusStrip = new System.Windows.Forms.StatusStrip();
            lblStatus = new System.Windows.Forms.ToolStripStatusLabel();
            progressBar = new System.Windows.Forms.ToolStripProgressBar();

            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            flpToolbar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)scMain).BeginInit();
            scMain.Panel1.SuspendLayout();
            scMain.Panel2.SuspendLayout();
            scMain.SuspendLayout();
            pnlSavedFiles.SuspendLayout();
            flpSavedFilesActions.SuspendLayout();
            pnlEmailListContainer.SuspendLayout();
            flpCrudToolbar.SuspendLayout();
            pnlSearch.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmails).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(15, 108, 189);
            pnlHeader.Controls.Add(lblSubtitle);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Controls.Add(picLogo);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            pnlHeader.Size = new System.Drawing.Size(1350, 70);
            pnlHeader.TabIndex = 0;

            // 
            // picLogo
            // 
            picLogo.Location = new System.Drawing.Point(16, 10);
            picLogo.Name = "picLogo";
            picLogo.Size = new System.Drawing.Size(50, 50);
            picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.White;
            lblTitle.Location = new System.Drawing.Point(76, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(273, 32);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "Power BI Email Manager";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(220, 235, 252);
            lblSubtitle.Location = new System.Drawing.Point(76, 40);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(430, 21);
            lblSubtitle.TabIndex = 2;
            lblSubtitle.Text = "Multi-Session Isolated Browser & Automated Upload Management";

            // 
            // flpToolbar
            // 
            flpToolbar.AutoSize = true;
            flpToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flpToolbar.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            flpToolbar.Controls.Add(btnLoadFile);
            flpToolbar.Controls.Add(btnOpenAllEmails);
            flpToolbar.Controls.Add(btnUploadFileToAll);
            flpToolbar.Controls.Add(btnExportCsv);
            flpToolbar.Controls.Add(btnCompareProfiles);
            flpToolbar.Controls.Add(btnCleanTemp);
            flpToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            flpToolbar.Location = new System.Drawing.Point(0, 70);
            flpToolbar.Name = "flpToolbar";
            flpToolbar.Padding = new System.Windows.Forms.Padding(12, 8, 12, 8);
            flpToolbar.Size = new System.Drawing.Size(1350, 62);
            flpToolbar.TabIndex = 1;
            flpToolbar.WrapContents = true;

            // 
            // btnLoadFile
            // 
            btnLoadFile.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnLoadFile.Location = new System.Drawing.Point(15, 11);
            btnLoadFile.Name = "btnLoadFile";
            btnLoadFile.Size = new System.Drawing.Size(240, 44);
            btnLoadFile.TabIndex = 0;
            btnLoadFile.Text = "📁 Load Notepad File";
            btnLoadFile.UseVisualStyleBackColor = true;
            btnLoadFile.Click += btnLoadFile_Click;

            // 
            // btnOpenAllEmails
            // 
            btnOpenAllEmails.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnOpenAllEmails.Location = new System.Drawing.Point(261, 11);
            btnOpenAllEmails.Name = "btnOpenAllEmails";
            btnOpenAllEmails.Size = new System.Drawing.Size(240, 44);
            btnOpenAllEmails.TabIndex = 1;
            btnOpenAllEmails.Text = "🌐 Open All Emails";
            btnOpenAllEmails.UseVisualStyleBackColor = true;
            btnOpenAllEmails.Click += btnOpenAllEmails_Click;

            // 
            // btnUploadFileToAll
            // 
            btnUploadFileToAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnUploadFileToAll.Location = new System.Drawing.Point(507, 11);
            btnUploadFileToAll.Name = "btnUploadFileToAll";
            btnUploadFileToAll.Size = new System.Drawing.Size(250, 44);
            btnUploadFileToAll.TabIndex = 2;
            btnUploadFileToAll.Text = "☁️ Upload File To All Emails";
            btnUploadFileToAll.UseVisualStyleBackColor = true;
            btnUploadFileToAll.Click += btnUploadFileToAll_Click;

            // 
            // btnExportCsv
            // 
            btnExportCsv.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnExportCsv.Location = new System.Drawing.Point(763, 11);
            btnExportCsv.Name = "btnExportCsv";
            btnExportCsv.Size = new System.Drawing.Size(170, 44);
            btnExportCsv.TabIndex = 3;
            btnExportCsv.Text = "📊 Export CSV";
            btnExportCsv.UseVisualStyleBackColor = true;
            btnExportCsv.Click += btnExportCsv_Click;

            // 
            // btnCompareProfiles
            // 
            btnCompareProfiles.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnCompareProfiles.Location = new System.Drawing.Point(939, 11);
            btnCompareProfiles.Name = "btnCompareProfiles";
            btnCompareProfiles.Size = new System.Drawing.Size(210, 44);
            btnCompareProfiles.TabIndex = 4;
            btnCompareProfiles.Text = "📂 Compare Profiles";
            btnCompareProfiles.UseVisualStyleBackColor = true;
            btnCompareProfiles.Click += btnCompareProfiles_Click;

            // 
            // btnCleanTemp
            // 
            btnCleanTemp.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            btnCleanTemp.Location = new System.Drawing.Point(1155, 11);
            btnCleanTemp.Name = "btnCleanTemp";
            btnCleanTemp.Size = new System.Drawing.Size(210, 44);
            btnCleanTemp.TabIndex = 5;
            btnCleanTemp.Text = "🧹 Clean Temp Files";
            btnCleanTemp.UseVisualStyleBackColor = true;
            btnCleanTemp.Click += btnCleanTemp_Click;

            // 
            // scMain
            // 
            scMain.Dock = System.Windows.Forms.DockStyle.Fill;
            scMain.Location = new System.Drawing.Point(0, 132);
            scMain.Name = "scMain";

            // 
            // scMain.Panel1
            // 
            scMain.Panel1.Controls.Add(pnlSavedFiles);
            scMain.Panel1.Padding = new System.Windows.Forms.Padding(12, 12, 6, 12);

            // 
            // scMain.Panel2
            // 
            scMain.Panel2.Controls.Add(pnlEmailListContainer);
            scMain.Panel2.Padding = new System.Windows.Forms.Padding(6, 12, 12, 12);
            scMain.Size = new System.Drawing.Size(1350, 573);
            scMain.SplitterDistance = 340;
            scMain.TabIndex = 2;

            // 
            // pnlSavedFiles
            // 
            pnlSavedFiles.BackColor = System.Drawing.Color.White;
            pnlSavedFiles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlSavedFiles.Controls.Add(lstSavedFiles);
            pnlSavedFiles.Controls.Add(flpSavedFilesActions);
            pnlSavedFiles.Controls.Add(lblSavedFilesTitle);
            pnlSavedFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlSavedFiles.Location = new System.Drawing.Point(12, 12);
            pnlSavedFiles.Name = "pnlSavedFiles";
            pnlSavedFiles.Padding = new System.Windows.Forms.Padding(8);
            pnlSavedFiles.Size = new System.Drawing.Size(322, 549);
            pnlSavedFiles.TabIndex = 0;

            // 
            // lblSavedFilesTitle
            // 
            lblSavedFilesTitle.Dock = System.Windows.Forms.DockStyle.Top;
            lblSavedFilesTitle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            lblSavedFilesTitle.ForeColor = System.Drawing.Color.FromArgb(15, 108, 189);
            lblSavedFilesTitle.Location = new System.Drawing.Point(8, 8);
            lblSavedFilesTitle.Name = "lblSavedFilesTitle";
            lblSavedFilesTitle.Size = new System.Drawing.Size(304, 30);
            lblSavedFilesTitle.TabIndex = 0;
            lblSavedFilesTitle.Text = "📁 Saved Notepad Files";

            // 
            // lstSavedFiles
            // 
            lstSavedFiles.AllowDrop = true;
            lstSavedFiles.Dock = System.Windows.Forms.DockStyle.Fill;
            lstSavedFiles.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            lstSavedFiles.Font = new System.Drawing.Font("Segoe UI", 10F);
            lstSavedFiles.FormattingEnabled = true;
            lstSavedFiles.ItemHeight = 28;
            lstSavedFiles.Location = new System.Drawing.Point(8, 38);
            lstSavedFiles.Name = "lstSavedFiles";
            lstSavedFiles.Size = new System.Drawing.Size(304, 445);
            lstSavedFiles.TabIndex = 1;
            lstSavedFiles.SelectedIndexChanged += lstSavedFiles_SelectedIndexChanged;

            // 
            // flpSavedFilesActions
            // 
            flpSavedFilesActions.AutoSize = true;
            flpSavedFilesActions.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flpSavedFilesActions.Controls.Add(btnOpenSelectedFileEmails);
            flpSavedFilesActions.Controls.Add(btnRemoveSavedFile);
            flpSavedFilesActions.Dock = System.Windows.Forms.DockStyle.Bottom;
            flpSavedFilesActions.Location = new System.Drawing.Point(8, 483);
            flpSavedFilesActions.Name = "flpSavedFilesActions";
            flpSavedFilesActions.Size = new System.Drawing.Size(304, 58);
            flpSavedFilesActions.TabIndex = 2;
            flpSavedFilesActions.WrapContents = true;

            // 
            // btnOpenSelectedFileEmails
            // 
            btnOpenSelectedFileEmails.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnOpenSelectedFileEmails.Location = new System.Drawing.Point(3, 3);
            btnOpenSelectedFileEmails.Name = "btnOpenSelectedFileEmails";
            btnOpenSelectedFileEmails.Size = new System.Drawing.Size(180, 44);
            btnOpenSelectedFileEmails.TabIndex = 0;
            btnOpenSelectedFileEmails.Text = "🌐 Open File Emails";
            btnOpenSelectedFileEmails.UseVisualStyleBackColor = true;
            btnOpenSelectedFileEmails.Click += btnOpenSelectedFileEmails_Click;

            // 
            // btnRemoveSavedFile
            // 
            btnRemoveSavedFile.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnRemoveSavedFile.ForeColor = System.Drawing.Color.FromArgb(196, 43, 28);
            btnRemoveSavedFile.Location = new System.Drawing.Point(189, 3);
            btnRemoveSavedFile.Name = "btnRemoveSavedFile";
            btnRemoveSavedFile.Size = new System.Drawing.Size(110, 44);
            btnRemoveSavedFile.TabIndex = 1;
            btnRemoveSavedFile.Text = "🗑️ Remove";
            btnRemoveSavedFile.UseVisualStyleBackColor = true;
            btnRemoveSavedFile.Click += btnRemoveSavedFile_Click;

            // 
            // pnlEmailListContainer
            // 
            pnlEmailListContainer.BackColor = System.Drawing.Color.White;
            pnlEmailListContainer.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlEmailListContainer.Controls.Add(dgvEmails);
            pnlEmailListContainer.Controls.Add(flpCrudToolbar);
            pnlEmailListContainer.Controls.Add(pnlSearch);
            pnlEmailListContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            pnlEmailListContainer.Location = new System.Drawing.Point(6, 12);
            pnlEmailListContainer.Name = "pnlEmailListContainer";
            pnlEmailListContainer.Padding = new System.Windows.Forms.Padding(12);
            pnlEmailListContainer.Size = new System.Drawing.Size(988, 549);
            pnlEmailListContainer.TabIndex = 0;

            // 
            // pnlSearch
            // 
            pnlSearch.Controls.Add(lblTotalCountBadge);
            pnlSearch.Controls.Add(txtSearch);
            pnlSearch.Controls.Add(lblSearchIcon);
            pnlSearch.Dock = System.Windows.Forms.DockStyle.Top;
            pnlSearch.Location = new System.Drawing.Point(12, 12);
            pnlSearch.Name = "pnlSearch";
            pnlSearch.Size = new System.Drawing.Size(964, 45);
            pnlSearch.TabIndex = 0;

            // 
            // lblSearchIcon
            // 
            lblSearchIcon.AutoSize = true;
            lblSearchIcon.Font = new System.Drawing.Font("Segoe UI", 11F);
            lblSearchIcon.Location = new System.Drawing.Point(4, 8);
            lblSearchIcon.Name = "lblSearchIcon";
            lblSearchIcon.Size = new System.Drawing.Size(31, 25);
            lblSearchIcon.TabIndex = 0;
            lblSearchIcon.Text = "🔍";

            // 
            // txtSearch
            // 
            txtSearch.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            txtSearch.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            txtSearch.Location = new System.Drawing.Point(40, 5);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search email addresses or dashboard file paths...";
            txtSearch.Size = new System.Drawing.Size(665, 31);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;

            // 
            // lblTotalCountBadge
            // 
            lblTotalCountBadge.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            lblTotalCountBadge.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblTotalCountBadge.ForeColor = System.Drawing.Color.FromArgb(15, 108, 189);
            lblTotalCountBadge.Location = new System.Drawing.Point(717, 8);
            lblTotalCountBadge.Name = "lblTotalCountBadge";
            lblTotalCountBadge.Size = new System.Drawing.Size(240, 25);
            lblTotalCountBadge.TabIndex = 2;
            lblTotalCountBadge.Text = "0 Email Addresses Loaded";
            lblTotalCountBadge.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // 
            // flpCrudToolbar
            // 
            flpCrudToolbar.AutoSize = true;
            flpCrudToolbar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            flpCrudToolbar.Controls.Add(btnUploadIndividual);
            flpCrudToolbar.Controls.Add(btnAddEmail);
            flpCrudToolbar.Controls.Add(btnEditEmail);
            flpCrudToolbar.Controls.Add(btnDeleteEmail);
            flpCrudToolbar.Dock = System.Windows.Forms.DockStyle.Top;
            flpCrudToolbar.Location = new System.Drawing.Point(12, 57);
            flpCrudToolbar.Name = "flpCrudToolbar";
            flpCrudToolbar.Padding = new System.Windows.Forms.Padding(0, 0, 0, 4);
            flpCrudToolbar.Size = new System.Drawing.Size(964, 50);
            flpCrudToolbar.TabIndex = 1;
            flpCrudToolbar.WrapContents = true;

            // 
            // btnUploadIndividual
            // 
            btnUploadIndividual.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnUploadIndividual.Location = new System.Drawing.Point(3, 3);
            btnUploadIndividual.Name = "btnUploadIndividual";
            btnUploadIndividual.Size = new System.Drawing.Size(210, 40);
            btnUploadIndividual.TabIndex = 0;
            btnUploadIndividual.Text = "🚀 Upload Individual File";
            btnUploadIndividual.UseVisualStyleBackColor = true;
            btnUploadIndividual.Click += btnUploadIndividual_Click;

            // 
            // btnAddEmail
            // 
            btnAddEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnAddEmail.Location = new System.Drawing.Point(219, 3);
            btnAddEmail.Name = "btnAddEmail";
            btnAddEmail.Size = new System.Drawing.Size(150, 40);
            btnAddEmail.TabIndex = 1;
            btnAddEmail.Text = "➕ Add New Email";
            btnAddEmail.UseVisualStyleBackColor = true;
            btnAddEmail.Click += btnAddEmail_Click;

            // 
            // btnEditEmail
            // 
            btnEditEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnEditEmail.Location = new System.Drawing.Point(375, 3);
            btnEditEmail.Name = "btnEditEmail";
            btnEditEmail.Size = new System.Drawing.Size(140, 40);
            btnEditEmail.TabIndex = 2;
            btnEditEmail.Text = "✏️ Edit Selected";
            btnEditEmail.UseVisualStyleBackColor = true;
            btnEditEmail.Click += btnEditEmail_Click;

            // 
            // btnDeleteEmail
            // 
            btnDeleteEmail.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            btnDeleteEmail.ForeColor = System.Drawing.Color.FromArgb(196, 43, 28);
            btnDeleteEmail.Location = new System.Drawing.Point(521, 3);
            btnDeleteEmail.Name = "btnDeleteEmail";
            btnDeleteEmail.Size = new System.Drawing.Size(150, 40);
            btnDeleteEmail.TabIndex = 3;
            btnDeleteEmail.Text = "🗑️ Delete Selected";
            btnDeleteEmail.UseVisualStyleBackColor = true;
            btnDeleteEmail.Click += btnDeleteEmail_Click;

            // 
            // dgvEmails
            // 
            dgvEmails.AllowUserToAddRows = false;
            dgvEmails.AllowUserToDeleteRows = false;
            dgvEmails.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
            dgvEmails.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvEmails.BackgroundColor = System.Drawing.Color.White;
            dgvEmails.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dgvEmails.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dgvEmails.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(15, 108, 189);
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(15, 108, 189);
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            dgvEmails.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvEmails.ColumnHeadersHeight = 38;
            dgvEmails.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEmails.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { colIndex, colEmail, colFilePath });
            dgvEmails.Dock = System.Windows.Forms.DockStyle.Fill;
            dgvEmails.EnableHeadersVisualStyles = false;
            dgvEmails.GridColor = System.Drawing.Color.FromArgb(226, 232, 240);
            dgvEmails.Location = new System.Drawing.Point(12, 107);
            dgvEmails.MultiSelect = true;
            dgvEmails.Name = "dgvEmails";
            dgvEmails.ReadOnly = true;
            dgvEmails.RowHeadersVisible = false;
            dgvEmails.RowHeadersWidth = 51;
            dgvEmails.RowTemplate.Height = 34;
            dgvEmails.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvEmails.Size = new System.Drawing.Size(964, 428);
            dgvEmails.TabIndex = 2;
            dgvEmails.CellDoubleClick += dgvEmails_CellDoubleClick;

            // 
            // colIndex
            // 
            colIndex.HeaderText = "#";
            colIndex.MinimumWidth = 40;
            colIndex.Name = "colIndex";
            colIndex.ReadOnly = true;
            colIndex.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            colIndex.Width = 45;

            // 
            // colEmail
            // 
            colEmail.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            colEmail.FillWeight = 35F;
            colEmail.HeaderText = "Email Address";
            colEmail.MinimumWidth = 180;
            colEmail.Name = "colEmail";
            colEmail.ReadOnly = true;

            // 
            // colFilePath
            // 
            colFilePath.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            colFilePath.FillWeight = 65F;
            colFilePath.HeaderText = "Dashboard File Path (Full Path with File Name)";
            colFilePath.MinimumWidth = 250;
            colFilePath.Name = "colFilePath";
            colFilePath.ReadOnly = true;

            // 
            // statusStrip
            // 
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { lblStatus, progressBar });
            statusStrip.Location = new System.Drawing.Point(0, 705);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(1350, 26);
            statusStrip.TabIndex = 3;

            // 
            // lblStatus
            // 
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(1183, 20);
            lblStatus.Spring = true;
            lblStatus.Text = "Ready";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // progressBar
            // 
            progressBar.Name = "progressBar";
            progressBar.Size = new System.Drawing.Size(150, 18);
            progressBar.Visible = false;

            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1350, 731);
            Controls.Add(scMain);
            Controls.Add(flpToolbar);
            Controls.Add(pnlHeader);
            Controls.Add(statusStrip);
            Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            MinimumSize = new System.Drawing.Size(760, 500);
            Name = "MainForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Power BI Email Manager (.NET 10 Edition)";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            flpToolbar.ResumeLayout(false);
            scMain.Panel1.ResumeLayout(false);
            scMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)scMain).EndInit();
            scMain.ResumeLayout(false);
            pnlSavedFiles.ResumeLayout(false);
            flpSavedFilesActions.ResumeLayout(false);
            pnlEmailListContainer.ResumeLayout(false);
            flpCrudToolbar.ResumeLayout(false);
            pnlSearch.ResumeLayout(false);
            pnlSearch.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvEmails).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.PictureBox picLogo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.FlowLayoutPanel flpToolbar;
        private System.Windows.Forms.Button btnLoadFile;
        private System.Windows.Forms.Button btnOpenAllEmails;
        private System.Windows.Forms.Button btnUploadFileToAll;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnCompareProfiles;
        private System.Windows.Forms.Button btnCleanTemp;
        private System.Windows.Forms.SplitContainer scMain;
        private System.Windows.Forms.Panel pnlSavedFiles;
        private System.Windows.Forms.Label lblSavedFilesTitle;
        private System.Windows.Forms.ListBox lstSavedFiles;
        private System.Windows.Forms.FlowLayoutPanel flpSavedFilesActions;
        private System.Windows.Forms.Button btnOpenSelectedFileEmails;
        private System.Windows.Forms.Button btnRemoveSavedFile;
        private System.Windows.Forms.Panel pnlEmailListContainer;
        private System.Windows.Forms.Panel pnlSearch;
        private System.Windows.Forms.Label lblSearchIcon;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblTotalCountBadge;
        private System.Windows.Forms.FlowLayoutPanel flpCrudToolbar;
        private System.Windows.Forms.Button btnUploadIndividual;
        private System.Windows.Forms.Button btnAddEmail;
        private System.Windows.Forms.Button btnEditEmail;
        private System.Windows.Forms.Button btnDeleteEmail;
        private System.Windows.Forms.DataGridView dgvEmails;
        private System.Windows.Forms.DataGridViewTextBoxColumn colIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEmail;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFilePath;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;
    }
}
