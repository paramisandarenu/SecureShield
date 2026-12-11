namespace SecureShield
{
    partial class EmailScannerForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EmailScannerForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            pnlMain = new Panel();
            picRecentScans = new PictureBox();
            picThreatAnalysis = new PictureBox();
            picEmailAnalysis = new PictureBox();
            dgvRecentEmailScans = new DataGridView();
            colEmailSubject = new DataGridViewTextBoxColumn();
            colSenderEmail = new DataGridViewTextBoxColumn();
            colEmailRiskScore = new DataGridViewTextBoxColumn();
            colEmailStatus = new DataGridViewTextBoxColumn();
            colEmailIndicators = new DataGridViewTextBoxColumn();
            colEmailScanDate = new DataGridViewTextBoxColumn();
            lblRecentScansTitle = new Label();
            pnlAnalysisResults = new Panel();
            picAnalysisSummary = new PictureBox();
            picDetectedIndicators = new PictureBox();
            picSecurityStatus = new PictureBox();
            picRiskScore = new PictureBox();
            lblAnalysisExplanation = new Label();
            lblAnalysisExplanationTitle = new Label();
            rtDetectedIndicators = new RichTextBox();
            lblDetectedIndicatorsTitle = new Label();
            lblSecurityStatus = new Label();
            lblSecurityStatusTitle = new Label();
            lblRiskScoreValue = new Label();
            lblRiskScoreTitle = new Label();
            lblResultsTitle = new Label();
            pnlEmailInput = new Panel();
            picEmailContent = new PictureBox();
            picSubject = new PictureBox();
            picSender = new PictureBox();
            btnClearEmail = new Button();
            btnAnalyzeEmail = new Button();
            txtEmailContent = new TextBox();
            lblEmailContent = new Label();
            txtEmailSubject = new TextBox();
            lblEmailSubject = new Label();
            txtSenderEmail = new TextBox();
            lblSenderEmail = new Label();
            lblAnalysisTitle = new Label();
            pnlThreadDetected = new Panel();
            lblThreatDetectedValue = new Label();
            lblThreatDetectedTitle = new Label();
            picThreatDetected = new PictureBox();
            pnlSuspeciousEmails = new Panel();
            lblSuspiciousEmailsValue = new Label();
            lblSuspiciousEmailsTitle = new Label();
            picSucpiciousEmails = new PictureBox();
            pnlEmailScanned = new Panel();
            lblEmailScannedValue = new Label();
            lblEmailScannedTitle = new Label();
            picEmailScanned = new PictureBox();
            lblStatisticsTitle = new Label();
            pnlHeader = new Panel();
            btnBackToDashboard = new Button();
            lblHeaderSubtitle = new Label();
            lblBrand = new Label();
            picBrandIcon = new PictureBox();
            pnlMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picRecentScans).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picThreatAnalysis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picEmailAnalysis).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentEmailScans).BeginInit();
            pnlAnalysisResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAnalysisSummary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDetectedIndicators).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSecurityStatus).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picRiskScore).BeginInit();
            pnlEmailInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEmailContent).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSubject).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picSender).BeginInit();
            pnlThreadDetected.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picThreatDetected).BeginInit();
            pnlSuspeciousEmails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSucpiciousEmails).BeginInit();
            pnlEmailScanned.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEmailScanned).BeginInit();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandIcon).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.AutoScroll = true;
            pnlMain.AutoScrollMinSize = new Size(1200, 1200);
            pnlMain.Controls.Add(picRecentScans);
            pnlMain.Controls.Add(picThreatAnalysis);
            pnlMain.Controls.Add(picEmailAnalysis);
            pnlMain.Controls.Add(dgvRecentEmailScans);
            pnlMain.Controls.Add(lblRecentScansTitle);
            pnlMain.Controls.Add(pnlAnalysisResults);
            pnlMain.Controls.Add(lblResultsTitle);
            pnlMain.Controls.Add(pnlEmailInput);
            pnlMain.Controls.Add(lblAnalysisTitle);
            pnlMain.Controls.Add(pnlThreadDetected);
            pnlMain.Controls.Add(pnlSuspeciousEmails);
            pnlMain.Controls.Add(pnlEmailScanned);
            pnlMain.Controls.Add(lblStatisticsTitle);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Dock = DockStyle.Fill;
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1182, 753);
            pnlMain.TabIndex = 0;
            pnlMain.Paint += pnlMain_Paint;
            // 
            // picRecentScans
            // 
            picRecentScans.BackColor = Color.Transparent;
            picRecentScans.Image = (Image)resources.GetObject("picRecentScans.Image");
            picRecentScans.Location = new Point(25, 848);
            picRecentScans.Name = "picRecentScans";
            picRecentScans.Size = new Size(24, 24);
            picRecentScans.SizeMode = PictureBoxSizeMode.Zoom;
            picRecentScans.TabIndex = 12;
            picRecentScans.TabStop = false;
            // 
            // picThreatAnalysis
            // 
            picThreatAnalysis.BackColor = Color.Transparent;
            picThreatAnalysis.Image = (Image)resources.GetObject("picThreatAnalysis.Image");
            picThreatAnalysis.Location = new Point(751, 360);
            picThreatAnalysis.Name = "picThreatAnalysis";
            picThreatAnalysis.Size = new Size(24, 24);
            picThreatAnalysis.SizeMode = PictureBoxSizeMode.Zoom;
            picThreatAnalysis.TabIndex = 11;
            picThreatAnalysis.TabStop = false;
            // 
            // picEmailAnalysis
            // 
            picEmailAnalysis.BackColor = Color.Transparent;
            picEmailAnalysis.Image = (Image)resources.GetObject("picEmailAnalysis.Image");
            picEmailAnalysis.Location = new Point(25, 360);
            picEmailAnalysis.Name = "picEmailAnalysis";
            picEmailAnalysis.Size = new Size(24, 24);
            picEmailAnalysis.SizeMode = PictureBoxSizeMode.Zoom;
            picEmailAnalysis.TabIndex = 8;
            picEmailAnalysis.TabStop = false;
            // 
            // dgvRecentEmailScans
            // 
            dgvRecentEmailScans.AllowUserToAddRows = false;
            dgvRecentEmailScans.AllowUserToDeleteRows = false;
            dgvRecentEmailScans.AllowUserToResizeColumns = false;
            dgvRecentEmailScans.AllowUserToResizeRows = false;
            dgvRecentEmailScans.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecentEmailScans.BackgroundColor = Color.FromArgb(31, 41, 55);
            dgvRecentEmailScans.BorderStyle = BorderStyle.None;
            dgvRecentEmailScans.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvRecentEmailScans.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvRecentEmailScans.ColumnHeadersHeight = 40;
            dgvRecentEmailScans.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRecentEmailScans.Columns.AddRange(new DataGridViewColumn[] { colEmailSubject, colSenderEmail, colEmailRiskScore, colEmailStatus, colEmailIndicators, colEmailScanDate });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(229, 231, 235);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(37, 99, 235);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvRecentEmailScans.DefaultCellStyle = dataGridViewCellStyle2;
            dgvRecentEmailScans.EnableHeadersVisualStyles = false;
            dgvRecentEmailScans.GridColor = Color.FromArgb(55, 65, 81);
            dgvRecentEmailScans.Location = new Point(25, 894);
            dgvRecentEmailScans.MultiSelect = false;
            dgvRecentEmailScans.Name = "dgvRecentEmailScans";
            dgvRecentEmailScans.ReadOnly = true;
            dgvRecentEmailScans.RowHeadersVisible = false;
            dgvRecentEmailScans.RowHeadersWidth = 51;
            dgvRecentEmailScans.RowTemplate.Height = 35;
            dgvRecentEmailScans.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecentEmailScans.Size = new Size(1116, 200);
            dgvRecentEmailScans.TabIndex = 10;
            // 
            // colEmailSubject
            // 
            colEmailSubject.FillWeight = 62.6632F;
            colEmailSubject.HeaderText = "Email Subject";
            colEmailSubject.MinimumWidth = 6;
            colEmailSubject.Name = "colEmailSubject";
            colEmailSubject.ReadOnly = true;
            // 
            // colSenderEmail
            // 
            colSenderEmail.FillWeight = 90.18135F;
            colSenderEmail.HeaderText = "Sender";
            colSenderEmail.MinimumWidth = 6;
            colSenderEmail.Name = "colSenderEmail";
            colSenderEmail.ReadOnly = true;
            // 
            // colEmailRiskScore
            // 
            colEmailRiskScore.FillWeight = 102.668243F;
            colEmailRiskScore.HeaderText = "Risk Score";
            colEmailRiskScore.MinimumWidth = 6;
            colEmailRiskScore.Name = "colEmailRiskScore";
            colEmailRiskScore.ReadOnly = true;
            // 
            // colEmailStatus
            // 
            colEmailStatus.FillWeight = 128.766937F;
            colEmailStatus.HeaderText = "Security Status";
            colEmailStatus.MinimumWidth = 6;
            colEmailStatus.Name = "colEmailStatus";
            colEmailStatus.ReadOnly = true;
            // 
            // colEmailIndicators
            // 
            colEmailIndicators.FillWeight = 140.755569F;
            colEmailIndicators.HeaderText = "Detected Indicators";
            colEmailIndicators.MinimumWidth = 6;
            colEmailIndicators.Name = "colEmailIndicators";
            colEmailIndicators.ReadOnly = true;
            // 
            // colEmailScanDate
            // 
            colEmailScanDate.FillWeight = 74.9647751F;
            colEmailScanDate.HeaderText = "Scan Date";
            colEmailScanDate.MinimumWidth = 6;
            colEmailScanDate.Name = "colEmailScanDate";
            colEmailScanDate.ReadOnly = true;
            // 
            // lblRecentScansTitle
            // 
            lblRecentScansTitle.BackColor = Color.Transparent;
            lblRecentScansTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRecentScansTitle.ForeColor = Color.FromArgb(249, 250, 251);
            lblRecentScansTitle.Location = new Point(55, 837);
            lblRecentScansTitle.Name = "lblRecentScansTitle";
            lblRecentScansTitle.Size = new Size(305, 35);
            lblRecentScansTitle.TabIndex = 9;
            lblRecentScansTitle.Text = "Recent Email Scans";
            // 
            // pnlAnalysisResults
            // 
            pnlAnalysisResults.BackColor = Color.FromArgb(31, 41, 55);
            pnlAnalysisResults.Controls.Add(picAnalysisSummary);
            pnlAnalysisResults.Controls.Add(picDetectedIndicators);
            pnlAnalysisResults.Controls.Add(picSecurityStatus);
            pnlAnalysisResults.Controls.Add(picRiskScore);
            pnlAnalysisResults.Controls.Add(lblAnalysisExplanation);
            pnlAnalysisResults.Controls.Add(lblAnalysisExplanationTitle);
            pnlAnalysisResults.Controls.Add(rtDetectedIndicators);
            pnlAnalysisResults.Controls.Add(lblDetectedIndicatorsTitle);
            pnlAnalysisResults.Controls.Add(lblSecurityStatus);
            pnlAnalysisResults.Controls.Add(lblSecurityStatusTitle);
            pnlAnalysisResults.Controls.Add(lblRiskScoreValue);
            pnlAnalysisResults.Controls.Add(lblRiskScoreTitle);
            pnlAnalysisResults.Location = new Point(751, 405);
            pnlAnalysisResults.Name = "pnlAnalysisResults";
            pnlAnalysisResults.Size = new Size(390, 390);
            pnlAnalysisResults.TabIndex = 8;
            // 
            // picAnalysisSummary
            // 
            picAnalysisSummary.BackColor = Color.Transparent;
            picAnalysisSummary.Image = (Image)resources.GetObject("picAnalysisSummary.Image");
            picAnalysisSummary.Location = new Point(13, 327);
            picAnalysisSummary.Name = "picAnalysisSummary";
            picAnalysisSummary.Size = new Size(20, 20);
            picAnalysisSummary.SizeMode = PictureBoxSizeMode.Zoom;
            picAnalysisSummary.TabIndex = 15;
            picAnalysisSummary.TabStop = false;
            // 
            // picDetectedIndicators
            // 
            picDetectedIndicators.BackColor = Color.Transparent;
            picDetectedIndicators.Image = (Image)resources.GetObject("picDetectedIndicators.Image");
            picDetectedIndicators.Location = new Point(13, 199);
            picDetectedIndicators.Name = "picDetectedIndicators";
            picDetectedIndicators.Size = new Size(20, 20);
            picDetectedIndicators.SizeMode = PictureBoxSizeMode.Zoom;
            picDetectedIndicators.TabIndex = 14;
            picDetectedIndicators.TabStop = false;
            // 
            // picSecurityStatus
            // 
            picSecurityStatus.BackColor = Color.Transparent;
            picSecurityStatus.Image = (Image)resources.GetObject("picSecurityStatus.Image");
            picSecurityStatus.Location = new Point(13, 116);
            picSecurityStatus.Name = "picSecurityStatus";
            picSecurityStatus.Size = new Size(20, 20);
            picSecurityStatus.SizeMode = PictureBoxSizeMode.Zoom;
            picSecurityStatus.TabIndex = 13;
            picSecurityStatus.TabStop = false;
            // 
            // picRiskScore
            // 
            picRiskScore.BackColor = Color.Transparent;
            picRiskScore.Image = (Image)resources.GetObject("picRiskScore.Image");
            picRiskScore.Location = new Point(13, 20);
            picRiskScore.Name = "picRiskScore";
            picRiskScore.Size = new Size(20, 20);
            picRiskScore.SizeMode = PictureBoxSizeMode.Zoom;
            picRiskScore.TabIndex = 12;
            picRiskScore.TabStop = false;
            // 
            // lblAnalysisExplanation
            // 
            lblAnalysisExplanation.ForeColor = Color.FromArgb(209, 213, 219);
            lblAnalysisExplanation.Location = new Point(20, 350);
            lblAnalysisExplanation.Name = "lblAnalysisExplanation";
            lblAnalysisExplanation.Size = new Size(397, 30);
            lblAnalysisExplanation.TabIndex = 7;
            lblAnalysisExplanation.Text = "Analysis details will appear here.";
            // 
            // lblAnalysisExplanationTitle
            // 
            lblAnalysisExplanationTitle.AutoSize = true;
            lblAnalysisExplanationTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnalysisExplanationTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblAnalysisExplanationTitle.Location = new Point(39, 330);
            lblAnalysisExplanationTitle.Name = "lblAnalysisExplanationTitle";
            lblAnalysisExplanationTitle.Size = new Size(161, 20);
            lblAnalysisExplanationTitle.TabIndex = 6;
            lblAnalysisExplanationTitle.Text = "ANALYSIS SUMMARY";
            // 
            // rtDetectedIndicators
            // 
            rtDetectedIndicators.BackColor = Color.FromArgb(17, 24, 39);
            rtDetectedIndicators.BorderStyle = BorderStyle.None;
            rtDetectedIndicators.ForeColor = Color.FromArgb(229, 231, 235);
            rtDetectedIndicators.Location = new Point(20, 225);
            rtDetectedIndicators.Name = "rtDetectedIndicators";
            rtDetectedIndicators.ReadOnly = true;
            rtDetectedIndicators.Size = new Size(354, 85);
            rtDetectedIndicators.TabIndex = 5;
            rtDetectedIndicators.Text = "";
            // 
            // lblDetectedIndicatorsTitle
            // 
            lblDetectedIndicatorsTitle.AutoSize = true;
            lblDetectedIndicatorsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetectedIndicatorsTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblDetectedIndicatorsTitle.Location = new Point(39, 202);
            lblDetectedIndicatorsTitle.Name = "lblDetectedIndicatorsTitle";
            lblDetectedIndicatorsTitle.Size = new Size(175, 20);
            lblDetectedIndicatorsTitle.TabIndex = 4;
            lblDetectedIndicatorsTitle.Text = "DETECTED INDICATORS";
            // 
            // lblSecurityStatus
            // 
            lblSecurityStatus.AutoSize = true;
            lblSecurityStatus.Font = new Font("Segoe UI", 13.2000008F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSecurityStatus.ForeColor = Color.FromArgb(96, 165, 250);
            lblSecurityStatus.Location = new Point(20, 145);
            lblSecurityStatus.Name = "lblSecurityStatus";
            lblSecurityStatus.Size = new Size(205, 31);
            lblSecurityStatus.TabIndex = 3;
            lblSecurityStatus.Text = "Awaiting Analysis";
            // 
            // lblSecurityStatusTitle
            // 
            lblSecurityStatusTitle.AutoSize = true;
            lblSecurityStatusTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSecurityStatusTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblSecurityStatusTitle.Location = new Point(39, 116);
            lblSecurityStatusTitle.Name = "lblSecurityStatusTitle";
            lblSecurityStatusTitle.Size = new Size(136, 20);
            lblSecurityStatusTitle.TabIndex = 2;
            lblSecurityStatusTitle.Text = "SECURITY STATUS";
            // 
            // lblRiskScoreValue
            // 
            lblRiskScoreValue.AutoSize = true;
            lblRiskScoreValue.Font = new Font("Segoe UI", 25.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRiskScoreValue.ForeColor = Color.FromArgb(249, 250, 251);
            lblRiskScoreValue.Location = new Point(20, 50);
            lblRiskScoreValue.Name = "lblRiskScoreValue";
            lblRiskScoreValue.Size = new Size(174, 57);
            lblRiskScoreValue.TabIndex = 1;
            lblRiskScoreValue.Text = "-- / 100";
            // 
            // lblRiskScoreTitle
            // 
            lblRiskScoreTitle.AutoSize = true;
            lblRiskScoreTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRiskScoreTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblRiskScoreTitle.Location = new Point(39, 20);
            lblRiskScoreTitle.Name = "lblRiskScoreTitle";
            lblRiskScoreTitle.Size = new Size(142, 20);
            lblRiskScoreTitle.TabIndex = 0;
            lblRiskScoreTitle.Text = "EMAIL RISK SCORE";
            // 
            // lblResultsTitle
            // 
            lblResultsTitle.BackColor = Color.Transparent;
            lblResultsTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultsTitle.ForeColor = Color.FromArgb(249, 250, 251);
            lblResultsTitle.Location = new Point(781, 349);
            lblResultsTitle.Name = "lblResultsTitle";
            lblResultsTitle.Size = new Size(284, 35);
            lblResultsTitle.TabIndex = 7;
            lblResultsTitle.Text = "Threat Analysis Results";
            // 
            // pnlEmailInput
            // 
            pnlEmailInput.BackColor = Color.FromArgb(31, 41, 55);
            pnlEmailInput.Controls.Add(picEmailContent);
            pnlEmailInput.Controls.Add(picSubject);
            pnlEmailInput.Controls.Add(picSender);
            pnlEmailInput.Controls.Add(btnClearEmail);
            pnlEmailInput.Controls.Add(btnAnalyzeEmail);
            pnlEmailInput.Controls.Add(txtEmailContent);
            pnlEmailInput.Controls.Add(lblEmailContent);
            pnlEmailInput.Controls.Add(txtEmailSubject);
            pnlEmailInput.Controls.Add(lblEmailSubject);
            pnlEmailInput.Controls.Add(txtSenderEmail);
            pnlEmailInput.Controls.Add(lblSenderEmail);
            pnlEmailInput.Location = new Point(25, 405);
            pnlEmailInput.Name = "pnlEmailInput";
            pnlEmailInput.Size = new Size(687, 390);
            pnlEmailInput.TabIndex = 6;
            // 
            // picEmailContent
            // 
            picEmailContent.BackColor = Color.Transparent;
            picEmailContent.Image = (Image)resources.GetObject("picEmailContent.Image");
            picEmailContent.Location = new Point(25, 184);
            picEmailContent.Name = "picEmailContent";
            picEmailContent.Size = new Size(20, 20);
            picEmailContent.SizeMode = PictureBoxSizeMode.Zoom;
            picEmailContent.TabIndex = 10;
            picEmailContent.TabStop = false;
            // 
            // picSubject
            // 
            picSubject.BackColor = Color.Transparent;
            picSubject.Image = (Image)resources.GetObject("picSubject.Image");
            picSubject.Location = new Point(25, 104);
            picSubject.Name = "picSubject";
            picSubject.Size = new Size(20, 20);
            picSubject.SizeMode = PictureBoxSizeMode.Zoom;
            picSubject.TabIndex = 9;
            picSubject.TabStop = false;
            // 
            // picSender
            // 
            picSender.BackColor = Color.Transparent;
            picSender.Image = (Image)resources.GetObject("picSender.Image");
            picSender.Location = new Point(25, 24);
            picSender.Name = "picSender";
            picSender.Size = new Size(20, 20);
            picSender.SizeMode = PictureBoxSizeMode.Zoom;
            picSender.TabIndex = 8;
            picSender.TabStop = false;
            // 
            // btnClearEmail
            // 
            btnClearEmail.BackColor = Color.FromArgb(55, 65, 81);
            btnClearEmail.Cursor = Cursors.Hand;
            btnClearEmail.FlatAppearance.BorderSize = 0;
            btnClearEmail.FlatStyle = FlatStyle.Flat;
            btnClearEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearEmail.ForeColor = Color.White;
            btnClearEmail.Image = (Image)resources.GetObject("btnClearEmail.Image");
            btnClearEmail.Location = new Point(545, 330);
            btnClearEmail.Name = "btnClearEmail";
            btnClearEmail.Size = new Size(115, 40);
            btnClearEmail.TabIndex = 7;
            btnClearEmail.Text = "Clear";
            btnClearEmail.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnClearEmail.UseVisualStyleBackColor = false;
            // 
            // btnAnalyzeEmail
            // 
            btnAnalyzeEmail.BackColor = Color.FromArgb(37, 99, 235);
            btnAnalyzeEmail.Cursor = Cursors.Hand;
            btnAnalyzeEmail.FlatAppearance.BorderSize = 0;
            btnAnalyzeEmail.FlatStyle = FlatStyle.Flat;
            btnAnalyzeEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnalyzeEmail.ForeColor = Color.White;
            btnAnalyzeEmail.Image = (Image)resources.GetObject("btnAnalyzeEmail.Image");
            btnAnalyzeEmail.ImageAlign = ContentAlignment.MiddleLeft;
            btnAnalyzeEmail.Location = new Point(348, 330);
            btnAnalyzeEmail.Name = "btnAnalyzeEmail";
            btnAnalyzeEmail.Size = new Size(170, 40);
            btnAnalyzeEmail.TabIndex = 6;
            btnAnalyzeEmail.Text = "Analyze Email";
            btnAnalyzeEmail.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnAnalyzeEmail.UseVisualStyleBackColor = false;
            // 
            // txtEmailContent
            // 
            txtEmailContent.BackColor = Color.FromArgb(17, 24, 39);
            txtEmailContent.BorderStyle = BorderStyle.FixedSingle;
            txtEmailContent.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmailContent.ForeColor = Color.FromArgb(249, 250, 251);
            txtEmailContent.Location = new Point(25, 210);
            txtEmailContent.Multiline = true;
            txtEmailContent.Name = "txtEmailContent";
            txtEmailContent.ScrollBars = ScrollBars.Vertical;
            txtEmailContent.Size = new Size(635, 105);
            txtEmailContent.TabIndex = 5;
            // 
            // lblEmailContent
            // 
            lblEmailContent.AutoSize = true;
            lblEmailContent.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailContent.ForeColor = Color.FromArgb(229, 231, 235);
            lblEmailContent.Location = new Point(51, 184);
            lblEmailContent.Name = "lblEmailContent";
            lblEmailContent.Size = new Size(196, 23);
            lblEmailContent.TabIndex = 4;
            lblEmailContent.Text = "Email Message Content";
            // 
            // txtEmailSubject
            // 
            txtEmailSubject.BackColor = Color.FromArgb(17, 24, 39);
            txtEmailSubject.BorderStyle = BorderStyle.FixedSingle;
            txtEmailSubject.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtEmailSubject.ForeColor = Color.FromArgb(249, 250, 251);
            txtEmailSubject.Location = new Point(25, 130);
            txtEmailSubject.Multiline = true;
            txtEmailSubject.Name = "txtEmailSubject";
            txtEmailSubject.Size = new Size(635, 35);
            txtEmailSubject.TabIndex = 3;
            // 
            // lblEmailSubject
            // 
            lblEmailSubject.AutoSize = true;
            lblEmailSubject.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailSubject.ForeColor = Color.FromArgb(229, 231, 235);
            lblEmailSubject.Location = new Point(51, 104);
            lblEmailSubject.Name = "lblEmailSubject";
            lblEmailSubject.Size = new Size(119, 23);
            lblEmailSubject.TabIndex = 2;
            lblEmailSubject.Text = "Email Subject";
            // 
            // txtSenderEmail
            // 
            txtSenderEmail.BackColor = Color.FromArgb(17, 24, 39);
            txtSenderEmail.BorderStyle = BorderStyle.FixedSingle;
            txtSenderEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSenderEmail.ForeColor = Color.FromArgb(249, 250, 251);
            txtSenderEmail.Location = new Point(25, 50);
            txtSenderEmail.Multiline = true;
            txtSenderEmail.Name = "txtSenderEmail";
            txtSenderEmail.Size = new Size(635, 35);
            txtSenderEmail.TabIndex = 1;
            // 
            // lblSenderEmail
            // 
            lblSenderEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenderEmail.ForeColor = Color.FromArgb(229, 231, 235);
            lblSenderEmail.Location = new Point(51, 24);
            lblSenderEmail.Name = "lblSenderEmail";
            lblSenderEmail.Size = new Size(184, 23);
            lblSenderEmail.TabIndex = 0;
            lblSenderEmail.Text = "Sender Email Address";
            lblSenderEmail.Click += lblSenderEmail_Click;
            // 
            // lblAnalysisTitle
            // 
            lblAnalysisTitle.BackColor = Color.Transparent;
            lblAnalysisTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnalysisTitle.ForeColor = Color.FromArgb(249, 250, 251);
            lblAnalysisTitle.Location = new Point(55, 349);
            lblAnalysisTitle.Name = "lblAnalysisTitle";
            lblAnalysisTitle.Size = new Size(305, 35);
            lblAnalysisTitle.TabIndex = 5;
            lblAnalysisTitle.Text = "Email Analysis Workpace";
            // 
            // pnlThreadDetected
            // 
            pnlThreadDetected.BackColor = Color.FromArgb(31, 41, 55);
            pnlThreadDetected.Controls.Add(lblThreatDetectedValue);
            pnlThreadDetected.Controls.Add(lblThreatDetectedTitle);
            pnlThreadDetected.Controls.Add(picThreatDetected);
            pnlThreadDetected.Location = new Point(786, 178);
            pnlThreadDetected.Name = "pnlThreadDetected";
            pnlThreadDetected.Size = new Size(355, 115);
            pnlThreadDetected.TabIndex = 4;
            // 
            // lblThreatDetectedValue
            // 
            lblThreatDetectedValue.AutoSize = true;
            lblThreatDetectedValue.Font = new Font("Segoe UI", 22.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThreatDetectedValue.ForeColor = Color.FromArgb(249, 250, 251);
            lblThreatDetectedValue.Location = new Point(90, 50);
            lblThreatDetectedValue.Name = "lblThreatDetectedValue";
            lblThreatDetectedValue.Size = new Size(66, 52);
            lblThreatDetectedValue.TabIndex = 4;
            lblThreatDetectedValue.Text = "00";
            // 
            // lblThreatDetectedTitle
            // 
            lblThreatDetectedTitle.AutoSize = true;
            lblThreatDetectedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThreatDetectedTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblThreatDetectedTitle.Location = new Point(90, 23);
            lblThreatDetectedTitle.Name = "lblThreatDetectedTitle";
            lblThreatDetectedTitle.Size = new Size(151, 20);
            lblThreatDetectedTitle.TabIndex = 3;
            lblThreatDetectedTitle.Text = "THREATS DETECTED";
            // 
            // picThreatDetected
            // 
            picThreatDetected.BackColor = Color.Transparent;
            picThreatDetected.Image = (Image)resources.GetObject("picThreatDetected.Image");
            picThreatDetected.Location = new Point(20, 30);
            picThreatDetected.Name = "picThreatDetected";
            picThreatDetected.Size = new Size(50, 50);
            picThreatDetected.SizeMode = PictureBoxSizeMode.Zoom;
            picThreatDetected.TabIndex = 2;
            picThreatDetected.TabStop = false;
            // 
            // pnlSuspeciousEmails
            // 
            pnlSuspeciousEmails.BackColor = Color.FromArgb(31, 41, 55);
            pnlSuspeciousEmails.Controls.Add(lblSuspiciousEmailsValue);
            pnlSuspeciousEmails.Controls.Add(lblSuspiciousEmailsTitle);
            pnlSuspeciousEmails.Controls.Add(picSucpiciousEmails);
            pnlSuspeciousEmails.Location = new Point(408, 178);
            pnlSuspeciousEmails.Name = "pnlSuspeciousEmails";
            pnlSuspeciousEmails.Size = new Size(355, 115);
            pnlSuspeciousEmails.TabIndex = 3;
            // 
            // lblSuspiciousEmailsValue
            // 
            lblSuspiciousEmailsValue.AutoSize = true;
            lblSuspiciousEmailsValue.Font = new Font("Segoe UI", 22.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSuspiciousEmailsValue.ForeColor = Color.FromArgb(249, 250, 251);
            lblSuspiciousEmailsValue.Location = new Point(90, 50);
            lblSuspiciousEmailsValue.Name = "lblSuspiciousEmailsValue";
            lblSuspiciousEmailsValue.Size = new Size(66, 52);
            lblSuspiciousEmailsValue.TabIndex = 3;
            lblSuspiciousEmailsValue.Text = "00";
            // 
            // lblSuspiciousEmailsTitle
            // 
            lblSuspiciousEmailsTitle.AutoSize = true;
            lblSuspiciousEmailsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSuspiciousEmailsTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblSuspiciousEmailsTitle.Location = new Point(90, 23);
            lblSuspiciousEmailsTitle.Name = "lblSuspiciousEmailsTitle";
            lblSuspiciousEmailsTitle.Size = new Size(152, 20);
            lblSuspiciousEmailsTitle.TabIndex = 2;
            lblSuspiciousEmailsTitle.Text = "SUSPICIOUS EMAILS";
            // 
            // picSucpiciousEmails
            // 
            picSucpiciousEmails.BackColor = Color.Transparent;
            picSucpiciousEmails.Image = (Image)resources.GetObject("picSucpiciousEmails.Image");
            picSucpiciousEmails.Location = new Point(20, 30);
            picSucpiciousEmails.Name = "picSucpiciousEmails";
            picSucpiciousEmails.Size = new Size(50, 50);
            picSucpiciousEmails.SizeMode = PictureBoxSizeMode.Zoom;
            picSucpiciousEmails.TabIndex = 1;
            picSucpiciousEmails.TabStop = false;
            // 
            // pnlEmailScanned
            // 
            pnlEmailScanned.BackColor = Color.FromArgb(31, 41, 55);
            pnlEmailScanned.Controls.Add(lblEmailScannedValue);
            pnlEmailScanned.Controls.Add(lblEmailScannedTitle);
            pnlEmailScanned.Controls.Add(picEmailScanned);
            pnlEmailScanned.Location = new Point(25, 178);
            pnlEmailScanned.Name = "pnlEmailScanned";
            pnlEmailScanned.Size = new Size(355, 115);
            pnlEmailScanned.TabIndex = 2;
            // 
            // lblEmailScannedValue
            // 
            lblEmailScannedValue.AutoSize = true;
            lblEmailScannedValue.Font = new Font("Segoe UI", 22.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailScannedValue.ForeColor = Color.FromArgb(249, 250, 251);
            lblEmailScannedValue.Location = new Point(90, 50);
            lblEmailScannedValue.Name = "lblEmailScannedValue";
            lblEmailScannedValue.Size = new Size(66, 52);
            lblEmailScannedValue.TabIndex = 2;
            lblEmailScannedValue.Text = "00";
            // 
            // lblEmailScannedTitle
            // 
            lblEmailScannedTitle.AutoSize = true;
            lblEmailScannedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailScannedTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblEmailScannedTitle.Location = new Point(90, 23);
            lblEmailScannedTitle.Name = "lblEmailScannedTitle";
            lblEmailScannedTitle.Size = new Size(187, 20);
            lblEmailScannedTitle.TabIndex = 1;
            lblEmailScannedTitle.Text = "TOTAL EMAILS SCANNED";
            // 
            // picEmailScanned
            // 
            picEmailScanned.BackColor = Color.Transparent;
            picEmailScanned.Image = (Image)resources.GetObject("picEmailScanned.Image");
            picEmailScanned.Location = new Point(20, 30);
            picEmailScanned.Name = "picEmailScanned";
            picEmailScanned.Size = new Size(50, 50);
            picEmailScanned.SizeMode = PictureBoxSizeMode.Zoom;
            picEmailScanned.TabIndex = 0;
            picEmailScanned.TabStop = false;
            // 
            // lblStatisticsTitle
            // 
            lblStatisticsTitle.BackColor = Color.Transparent;
            lblStatisticsTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatisticsTitle.ForeColor = Color.FromArgb(249, 250, 251);
            lblStatisticsTitle.Location = new Point(25, 120);
            lblStatisticsTitle.Name = "lblStatisticsTitle";
            lblStatisticsTitle.Size = new Size(300, 35);
            lblStatisticsTitle.TabIndex = 1;
            lblStatisticsTitle.Text = "Email Security Overview";
            // 
            // pnlHeader
            // 
            pnlHeader.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            pnlHeader.BackColor = Color.FromArgb(31, 41, 55);
            pnlHeader.Controls.Add(btnBackToDashboard);
            pnlHeader.Controls.Add(lblHeaderSubtitle);
            pnlHeader.Controls.Add(lblBrand);
            pnlHeader.Controls.Add(picBrandIcon);
            pnlHeader.Location = new Point(25, 15);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1116, 75);
            pnlHeader.TabIndex = 0;
            // 
            // btnBackToDashboard
            // 
            btnBackToDashboard.BackColor = Color.FromArgb(37, 99, 235);
            btnBackToDashboard.Cursor = Cursors.Hand;
            btnBackToDashboard.FlatAppearance.BorderSize = 0;
            btnBackToDashboard.FlatStyle = FlatStyle.Flat;
            btnBackToDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBackToDashboard.ForeColor = Color.White;
            btnBackToDashboard.Image = (Image)resources.GetObject("btnBackToDashboard.Image");
            btnBackToDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            btnBackToDashboard.Location = new Point(901, 18);
            btnBackToDashboard.Name = "btnBackToDashboard";
            btnBackToDashboard.Size = new Size(180, 40);
            btnBackToDashboard.TabIndex = 3;
            btnBackToDashboard.Text = "Back to Dashboard";
            btnBackToDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            btnBackToDashboard.UseVisualStyleBackColor = false;
            // 
            // lblHeaderSubtitle
            // 
            lblHeaderSubtitle.AutoSize = true;
            lblHeaderSubtitle.BackColor = Color.Transparent;
            lblHeaderSubtitle.Font = new Font("Segoe UI", 7.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeaderSubtitle.ForeColor = Color.FromArgb(96, 165, 250);
            lblHeaderSubtitle.Location = new Point(70, 53);
            lblHeaderSubtitle.Name = "lblHeaderSubtitle";
            lblHeaderSubtitle.Size = new Size(192, 17);
            lblHeaderSubtitle.TabIndex = 2;
            lblHeaderSubtitle.Text = "EMAIL THREAT INTELLIGENCE";
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.BackColor = Color.Transparent;
            lblBrand.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBrand.ForeColor = Color.FromArgb(249, 250, 251);
            lblBrand.Location = new Point(70, 14);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(185, 38);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "SecureShield";
            // 
            // picBrandIcon
            // 
            picBrandIcon.BackColor = Color.Transparent;
            picBrandIcon.Image = (Image)resources.GetObject("picBrandIcon.Image");
            picBrandIcon.Location = new Point(20, 18);
            picBrandIcon.Name = "picBrandIcon";
            picBrandIcon.Size = new Size(40, 40);
            picBrandIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picBrandIcon.TabIndex = 0;
            picBrandIcon.TabStop = false;
            // 
            // EmailScannerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(17, 24, 39);
            ClientSize = new Size(1182, 753);
            Controls.Add(pnlMain);
            MinimumSize = new Size(1200, 800);
            Name = "EmailScannerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SecureShield - Email Scanner";
            Load += EmailScannerForm_Load;
            pnlMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picRecentScans).EndInit();
            ((System.ComponentModel.ISupportInitialize)picThreatAnalysis).EndInit();
            ((System.ComponentModel.ISupportInitialize)picEmailAnalysis).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRecentEmailScans).EndInit();
            pnlAnalysisResults.ResumeLayout(false);
            pnlAnalysisResults.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picAnalysisSummary).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDetectedIndicators).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSecurityStatus).EndInit();
            ((System.ComponentModel.ISupportInitialize)picRiskScore).EndInit();
            pnlEmailInput.ResumeLayout(false);
            pnlEmailInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picEmailContent).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSubject).EndInit();
            ((System.ComponentModel.ISupportInitialize)picSender).EndInit();
            pnlThreadDetected.ResumeLayout(false);
            pnlThreadDetected.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picThreatDetected).EndInit();
            pnlSuspeciousEmails.ResumeLayout(false);
            pnlSuspeciousEmails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSucpiciousEmails).EndInit();
            pnlEmailScanned.ResumeLayout(false);
            pnlEmailScanned.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picEmailScanned).EndInit();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandIcon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMain;
        private Panel pnlHeader;
        private PictureBox picBrandIcon;
        private Label lblHeaderSubtitle;
        private Label lblBrand;
        private Button btnBackToDashboard;
        private Label lblStatisticsTitle;
        private Panel pnlEmailScanned;
        private PictureBox picEmailScanned;
        private Label lblEmailScannedValue;
        private Label lblEmailScannedTitle;
        private Panel pnlSuspeciousEmails;
        private Label lblSuspiciousEmailsTitle;
        private PictureBox picSucpiciousEmails;
        private Panel pnlThreadDetected;
        private Label lblSuspiciousEmailsValue;
        private Label lblThreatDetectedValue;
        private Label lblThreatDetectedTitle;
        private PictureBox picThreatDetected;
        private Panel pnlEmailInput;
        private Label lblAnalysisTitle;
        private TextBox txtSenderEmail;
        private Label lblSenderEmail;
        private TextBox txtEmailSubject;
        private Label lblEmailSubject;
        private Button btnAnalyzeEmail;
        private TextBox txtEmailContent;
        private Label lblEmailContent;
        private Button btnClearEmail;
        private Panel pnlAnalysisResults;
        private Label lblResultsTitle;
        private Label lblRiskScoreValue;
        private Label lblRiskScoreTitle;
        private Label lblSecurityStatus;
        private Label lblSecurityStatusTitle;
        private RichTextBox rtDetectedIndicators;
        private Label lblDetectedIndicatorsTitle;
        private Label lblAnalysisExplanation;
        private Label lblAnalysisExplanationTitle;
        private Label lblRecentScansTitle;
        private DataGridView dgvRecentEmailScans;
        private DataGridViewTextBoxColumn colEmailSubject;
        private DataGridViewTextBoxColumn colSenderEmail;
        private DataGridViewTextBoxColumn colEmailRiskScore;
        private DataGridViewTextBoxColumn colEmailStatus;
        private DataGridViewTextBoxColumn colEmailIndicators;
        private DataGridViewTextBoxColumn colEmailScanDate;
        private PictureBox picEmailAnalysis;
        private PictureBox picSender;
        private PictureBox picEmailContent;
        private PictureBox picSubject;
        private PictureBox picThreatAnalysis;
        private PictureBox picRiskScore;
        private PictureBox picAnalysisSummary;
        private PictureBox picDetectedIndicators;
        private PictureBox picSecurityStatus;
        private PictureBox picRecentScans;
    }
}