namespace PowerBiEmailManager.Forms
{
    partial class BrowserWindow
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
            components = new System.ComponentModel.Container();
            toolTipHeader = new System.Windows.Forms.ToolTip(components);
            pnlHeader = new System.Windows.Forms.Panel();
            lblAccountTitle = new System.Windows.Forms.Label();
            flpNav = new System.Windows.Forms.FlowLayoutPanel();
            btnUploadCurrentFile = new System.Windows.Forms.Button();
            lblUploadingFileName = new System.Windows.Forms.Label();
            pnlProgress = new System.Windows.Forms.Panel();
            lblUploadProgress = new System.Windows.Forms.Label();
            pbUploadProgress = new System.Windows.Forms.ProgressBar();
            webView = new Microsoft.Web.WebView2.WinForms.WebView2();
            statusStrip = new System.Windows.Forms.StatusStrip();
            lblStatus = new System.Windows.Forms.ToolStripStatusLabel();

            pnlHeader.SuspendLayout();
            flpNav.SuspendLayout();
            pnlProgress.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
            statusStrip.SuspendLayout();
            SuspendLayout();

            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = System.Drawing.Color.FromArgb(243, 244, 246);
            pnlHeader.Controls.Add(pnlProgress);
            pnlHeader.Controls.Add(lblUploadingFileName);
            pnlHeader.Controls.Add(flpNav);
            pnlHeader.Controls.Add(lblAccountTitle);
            pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            pnlHeader.Location = new System.Drawing.Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Padding = new System.Windows.Forms.Padding(8, 6, 8, 6);
            pnlHeader.Size = new System.Drawing.Size(1280, 56);
            pnlHeader.TabIndex = 0;

            // 
            // lblAccountTitle
            // 
            lblAccountTitle.AutoEllipsis = true;
            lblAccountTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            lblAccountTitle.ForeColor = System.Drawing.Color.FromArgb(15, 108, 189);
            lblAccountTitle.Location = new System.Drawing.Point(12, 14);
            lblAccountTitle.MaximumSize = new System.Drawing.Size(250, 28);
            lblAccountTitle.Name = "lblAccountTitle";
            lblAccountTitle.Size = new System.Drawing.Size(250, 28);
            lblAccountTitle.TabIndex = 0;
            lblAccountTitle.Text = "Power BI Session: -";

            // 
            // flpNav
            // 
            flpNav.AutoSize = true;
            flpNav.Controls.Add(btnUploadCurrentFile);
            flpNav.Location = new System.Drawing.Point(268, 7);
            flpNav.Name = "flpNav";
            flpNav.Size = new System.Drawing.Size(240, 42);
            flpNav.TabIndex = 1;
            flpNav.WrapContents = false;

            // 
            // btnUploadCurrentFile
            // 
            btnUploadCurrentFile.BackColor = System.Drawing.Color.FromArgb(15, 108, 189);
            btnUploadCurrentFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnUploadCurrentFile.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnUploadCurrentFile.ForeColor = System.Drawing.Color.White;
            btnUploadCurrentFile.Location = new System.Drawing.Point(3, 3);
            btnUploadCurrentFile.Name = "btnUploadCurrentFile";
            btnUploadCurrentFile.Size = new System.Drawing.Size(230, 36);
            btnUploadCurrentFile.TabIndex = 0;
            btnUploadCurrentFile.Text = "🚀 Upload Assigned File";
            btnUploadCurrentFile.UseVisualStyleBackColor = false;
            btnUploadCurrentFile.Click += btnUploadCurrentFile_Click;

            // 
            // lblUploadingFileName
            // 
            lblUploadingFileName.AutoEllipsis = true;
            lblUploadingFileName.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblUploadingFileName.ForeColor = System.Drawing.Color.FromArgb(31, 41, 55);
            lblUploadingFileName.Location = new System.Drawing.Point(515, 14);
            lblUploadingFileName.Name = "lblUploadingFileName";
            lblUploadingFileName.Size = new System.Drawing.Size(245, 28);
            lblUploadingFileName.TabIndex = 3;
            lblUploadingFileName.Text = "";
            lblUploadingFileName.Visible = false;

            // 
            // pnlProgress
            // 
            pnlProgress.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            pnlProgress.Controls.Add(lblUploadProgress);
            pnlProgress.Controls.Add(pbUploadProgress);
            pnlProgress.Location = new System.Drawing.Point(770, 7);
            pnlProgress.Name = "pnlProgress";
            pnlProgress.Size = new System.Drawing.Size(500, 42);
            pnlProgress.TabIndex = 2;
            pnlProgress.Visible = false;

            // 
            // lblUploadProgress
            // 
            lblUploadProgress.AutoSize = true;
            lblUploadProgress.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            lblUploadProgress.ForeColor = System.Drawing.Color.FromArgb(15, 108, 189);
            lblUploadProgress.Location = new System.Drawing.Point(3, 11);
            lblUploadProgress.Name = "lblUploadProgress";
            lblUploadProgress.Size = new System.Drawing.Size(100, 20);
            lblUploadProgress.TabIndex = 0;
            lblUploadProgress.Text = "Uploading: 0%";

            // 
            // pbUploadProgress
            // 
            pbUploadProgress.Location = new System.Drawing.Point(110, 10);
            pbUploadProgress.Name = "pbUploadProgress";
            pbUploadProgress.Size = new System.Drawing.Size(230, 22);
            pbUploadProgress.TabIndex = 1;

            // 
            // webView
            // 
            webView.AllowExternalDrop = true;
            webView.CreationProperties = null;
            webView.DefaultBackgroundColor = System.Drawing.Color.White;
            webView.Dock = System.Windows.Forms.DockStyle.Fill;
            webView.Location = new System.Drawing.Point(0, 56);
            webView.Name = "webView";
            webView.Size = new System.Drawing.Size(1280, 644);
            webView.TabIndex = 1;
            webView.ZoomFactor = 1D;

            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { lblStatus });
            statusStrip.Location = new System.Drawing.Point(0, 700);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(1280, 26);
            statusStrip.TabIndex = 2;

            // 
            // lblStatus
            // 
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 9F);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(1265, 20);
            lblStatus.Spring = true;
            lblStatus.Text = "Initializing...";
            lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;

            // 
            // BrowserWindow
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(9F, 21F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1280, 726);
            Controls.Add(webView);
            Controls.Add(statusStrip);
            Controls.Add(pnlHeader);
            Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            Name = "BrowserWindow";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Power BI Browser Session";
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            flpNav.ResumeLayout(false);
            pnlProgress.ResumeLayout(false);
            pnlProgress.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)webView).EndInit();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblAccountTitle;
        private System.Windows.Forms.FlowLayoutPanel flpNav;
        private System.Windows.Forms.Button btnUploadCurrentFile;
        private System.Windows.Forms.Label lblUploadingFileName;
        private System.Windows.Forms.Panel pnlProgress;
        private System.Windows.Forms.Label lblUploadProgress;
        private System.Windows.Forms.ProgressBar pbUploadProgress;
        private Microsoft.Web.WebView2.WinForms.WebView2 webView;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        private System.Windows.Forms.ToolTip toolTipHeader;
    }
}
