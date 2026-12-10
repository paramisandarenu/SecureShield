namespace SecureShield
{
    partial class URLScannerForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(URLScannerForm));
            lblPageTitle = new Label();
            lblDescription = new Label();
            pnlURLInput = new Panel();
            picLink = new PictureBox();
            btnScanURL = new Button();
            txtURL = new TextBox();
            lblEnterURL = new Label();
            picShield = new PictureBox();
            pnlSafe = new Panel();
            lblSafeCount = new Label();
            lblSafeTitle = new Label();
            picSafe = new PictureBox();
            pnlSuspicious = new Panel();
            lblSuspiciousCount = new Label();
            lblSuspiciousTitle = new Label();
            picSuspicious = new PictureBox();
            pnlThreats = new Panel();
            lblThreatsCount = new Label();
            lblThreatsTitle = new Label();
            picThreats = new PictureBox();
            pnlScanAnalysis = new Panel();
            lblPhishingStatus = new Label();
            lblPhishingDetail = new Label();
            lblPhishing = new Label();
            picPhishing = new PictureBox();
            lblDomainStatus = new Label();
            lblDomainDetail = new Label();
            lblDomain = new Label();
            picDomain = new PictureBox();
            lblURLStructureStatus = new Label();
            lblURLStructureDetail = new Label();
            lblURLStructure = new Label();
            picURLStructure = new PictureBox();
            lblAnalysisTitle = new Label();
            picAnalysis = new PictureBox();
            pnlScanResult = new Panel();
            lblResultExplanation = new Label();
            lblRiskScore = new Label();
            lblRiskScoreTitle = new Label();
            lblSecurityStatus = new Label();
            lblResultTitle = new Label();
            picResult = new PictureBox();
            btnBackToDashboard = new Button();
            pnlURLInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLink).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picShield).BeginInit();
            pnlSafe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSafe).BeginInit();
            pnlSuspicious.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSuspicious).BeginInit();
            pnlThreats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picThreats).BeginInit();
            pnlScanAnalysis.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPhishing).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picDomain).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picURLStructure).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picAnalysis).BeginInit();
            pnlScanResult.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picResult).BeginInit();
            SuspendLayout();
            // 
            // lblPageTitle
            // 
            lblPageTitle.AutoSize = true;
            lblPageTitle.BackColor = Color.Transparent;
            lblPageTitle.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPageTitle.Location = new Point(85, 30);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Size = new Size(391, 50);
            lblPageTitle.TabIndex = 0;
            lblPageTitle.Text = "URL Security Scanner";
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.BackColor = Color.Transparent;
            lblDescription.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblDescription.ForeColor = Color.FromArgb(156, 163, 175);
            lblDescription.Location = new Point(87, 78);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(526, 23);
            lblDescription.TabIndex = 1;
            lblDescription.Text = "Analyze URLs for suspicious patterns and potential phishing threats.";
            // 
            // pnlURLInput
            // 
            pnlURLInput.BackColor = Color.FromArgb(31, 41, 55);
            pnlURLInput.BorderStyle = BorderStyle.FixedSingle;
            pnlURLInput.Controls.Add(picLink);
            pnlURLInput.Controls.Add(btnScanURL);
            pnlURLInput.Controls.Add(txtURL);
            pnlURLInput.Controls.Add(lblEnterURL);
            pnlURLInput.Location = new Point(30, 135);
            pnlURLInput.Name = "pnlURLInput";
            pnlURLInput.Size = new Size(1202, 155);
            pnlURLInput.TabIndex = 2;
            // 
            // picLink
            // 
            picLink.BackColor = Color.Transparent;
            picLink.Image = (Image)resources.GetObject("picLink.Image");
            picLink.Location = new Point(20, 17);
            picLink.Name = "picLink";
            picLink.Size = new Size(25, 25);
            picLink.SizeMode = PictureBoxSizeMode.Zoom;
            picLink.TabIndex = 3;
            picLink.TabStop = false;
            // 
            // btnScanURL
            // 
            btnScanURL.BackColor = Color.FromArgb(37, 99, 235);
            btnScanURL.Cursor = Cursors.Hand;
            btnScanURL.FlatAppearance.BorderSize = 0;
            btnScanURL.FlatStyle = FlatStyle.Flat;
            btnScanURL.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnScanURL.ForeColor = Color.White;
            btnScanURL.Location = new Point(1011, 58);
            btnScanURL.Name = "btnScanURL";
            btnScanURL.Size = new Size(150, 40);
            btnScanURL.TabIndex = 2;
            btnScanURL.Text = "Scan URL";
            btnScanURL.UseVisualStyleBackColor = false;
            btnScanURL.Click += btnScanURL_Click;
            // 
            // txtURL
            // 
            txtURL.BackColor = Color.FromArgb(249, 250, 251);
            txtURL.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtURL.ForeColor = Color.FromArgb(17, 24, 39);
            txtURL.Location = new Point(54, 58);
            txtURL.Multiline = true;
            txtURL.Name = "txtURL";
            txtURL.PlaceholderText = "https://example.com";
            txtURL.Size = new Size(923, 38);
            txtURL.TabIndex = 1;
            // 
            // lblEnterURL
            // 
            lblEnterURL.AutoSize = true;
            lblEnterURL.BackColor = Color.Transparent;
            lblEnterURL.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEnterURL.Location = new Point(55, 18);
            lblEnterURL.Name = "lblEnterURL";
            lblEnterURL.Size = new Size(189, 25);
            lblEnterURL.TabIndex = 0;
            lblEnterURL.Text = "Enter URL to analyze";
            // 
            // picShield
            // 
            picShield.BackColor = Color.Transparent;
            picShield.Image = (Image)resources.GetObject("picShield.Image");
            picShield.Location = new Point(21, 41);
            picShield.Name = "picShield";
            picShield.Size = new Size(60, 60);
            picShield.SizeMode = PictureBoxSizeMode.Zoom;
            picShield.TabIndex = 3;
            picShield.TabStop = false;
            // 
            // pnlSafe
            // 
            pnlSafe.BackColor = Color.FromArgb(31, 41, 55);
            pnlSafe.BorderStyle = BorderStyle.FixedSingle;
            pnlSafe.Controls.Add(lblSafeCount);
            pnlSafe.Controls.Add(lblSafeTitle);
            pnlSafe.Controls.Add(picSafe);
            pnlSafe.Location = new Point(30, 315);
            pnlSafe.Name = "pnlSafe";
            pnlSafe.Size = new Size(285, 125);
            pnlSafe.TabIndex = 4;
            // 
            // lblSafeCount
            // 
            lblSafeCount.AutoSize = true;
            lblSafeCount.BackColor = Color.Transparent;
            lblSafeCount.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSafeCount.Location = new Point(75, 52);
            lblSafeCount.Name = "lblSafeCount";
            lblSafeCount.Size = new Size(43, 50);
            lblSafeCount.TabIndex = 2;
            lblSafeCount.Text = "0";
            // 
            // lblSafeTitle
            // 
            lblSafeTitle.AutoSize = true;
            lblSafeTitle.BackColor = Color.Transparent;
            lblSafeTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSafeTitle.ForeColor = Color.FromArgb(52, 211, 153);
            lblSafeTitle.Location = new Point(75, 20);
            lblSafeTitle.Name = "lblSafeTitle";
            lblSafeTitle.Size = new Size(96, 25);
            lblSafeTitle.TabIndex = 1;
            lblSafeTitle.Text = "Safe URLs";
            // 
            // picSafe
            // 
            picSafe.BackColor = Color.Transparent;
            picSafe.Image = (Image)resources.GetObject("picSafe.Image");
            picSafe.Location = new Point(18, 18);
            picSafe.Name = "picSafe";
            picSafe.Size = new Size(42, 42);
            picSafe.SizeMode = PictureBoxSizeMode.Zoom;
            picSafe.TabIndex = 0;
            picSafe.TabStop = false;
            // 
            // pnlSuspicious
            // 
            pnlSuspicious.BackColor = Color.FromArgb(31, 41, 55);
            pnlSuspicious.BorderStyle = BorderStyle.FixedSingle;
            pnlSuspicious.Controls.Add(lblSuspiciousCount);
            pnlSuspicious.Controls.Add(lblSuspiciousTitle);
            pnlSuspicious.Controls.Add(picSuspicious);
            pnlSuspicious.Location = new Point(488, 315);
            pnlSuspicious.Name = "pnlSuspicious";
            pnlSuspicious.Size = new Size(285, 125);
            pnlSuspicious.TabIndex = 5;
            // 
            // lblSuspiciousCount
            // 
            lblSuspiciousCount.AutoSize = true;
            lblSuspiciousCount.BackColor = Color.Transparent;
            lblSuspiciousCount.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSuspiciousCount.Location = new Point(75, 52);
            lblSuspiciousCount.Name = "lblSuspiciousCount";
            lblSuspiciousCount.Size = new Size(43, 50);
            lblSuspiciousCount.TabIndex = 2;
            lblSuspiciousCount.Text = "0";
            // 
            // lblSuspiciousTitle
            // 
            lblSuspiciousTitle.AutoSize = true;
            lblSuspiciousTitle.BackColor = Color.Transparent;
            lblSuspiciousTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSuspiciousTitle.ForeColor = Color.FromArgb(251, 191, 36);
            lblSuspiciousTitle.Location = new Point(75, 20);
            lblSuspiciousTitle.Name = "lblSuspiciousTitle";
            lblSuspiciousTitle.Size = new Size(101, 25);
            lblSuspiciousTitle.TabIndex = 1;
            lblSuspiciousTitle.Text = "Suspicious";
            // 
            // picSuspicious
            // 
            picSuspicious.BackColor = Color.Transparent;
            picSuspicious.Image = (Image)resources.GetObject("picSuspicious.Image");
            picSuspicious.Location = new Point(18, 18);
            picSuspicious.Name = "picSuspicious";
            picSuspicious.Size = new Size(42, 42);
            picSuspicious.SizeMode = PictureBoxSizeMode.Zoom;
            picSuspicious.TabIndex = 0;
            picSuspicious.TabStop = false;
            // 
            // pnlThreats
            // 
            pnlThreats.BackColor = Color.FromArgb(31, 41, 55);
            pnlThreats.BorderStyle = BorderStyle.FixedSingle;
            pnlThreats.Controls.Add(lblThreatsCount);
            pnlThreats.Controls.Add(lblThreatsTitle);
            pnlThreats.Controls.Add(picThreats);
            pnlThreats.Location = new Point(947, 315);
            pnlThreats.Name = "pnlThreats";
            pnlThreats.Size = new Size(285, 125);
            pnlThreats.TabIndex = 6;
            // 
            // lblThreatsCount
            // 
            lblThreatsCount.AutoSize = true;
            lblThreatsCount.BackColor = Color.Transparent;
            lblThreatsCount.Font = new Font("Segoe UI", 22.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThreatsCount.Location = new Point(75, 52);
            lblThreatsCount.Name = "lblThreatsCount";
            lblThreatsCount.Size = new Size(43, 50);
            lblThreatsCount.TabIndex = 2;
            lblThreatsCount.Text = "0";
            // 
            // lblThreatsTitle
            // 
            lblThreatsTitle.AutoSize = true;
            lblThreatsTitle.BackColor = Color.Transparent;
            lblThreatsTitle.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblThreatsTitle.ForeColor = Color.FromArgb(248, 113, 113);
            lblThreatsTitle.Location = new Point(75, 20);
            lblThreatsTitle.Name = "lblThreatsTitle";
            lblThreatsTitle.Size = new Size(158, 25);
            lblThreatsTitle.TabIndex = 1;
            lblThreatsTitle.Text = "Threats Detected";
            // 
            // picThreats
            // 
            picThreats.BackColor = Color.Transparent;
            picThreats.Image = (Image)resources.GetObject("picThreats.Image");
            picThreats.Location = new Point(18, 18);
            picThreats.Name = "picThreats";
            picThreats.Size = new Size(42, 42);
            picThreats.SizeMode = PictureBoxSizeMode.Zoom;
            picThreats.TabIndex = 0;
            picThreats.TabStop = false;
            // 
            // pnlScanAnalysis
            // 
            pnlScanAnalysis.BackColor = Color.FromArgb(31, 41, 55);
            pnlScanAnalysis.BorderStyle = BorderStyle.FixedSingle;
            pnlScanAnalysis.Controls.Add(lblPhishingStatus);
            pnlScanAnalysis.Controls.Add(lblPhishingDetail);
            pnlScanAnalysis.Controls.Add(lblPhishing);
            pnlScanAnalysis.Controls.Add(picPhishing);
            pnlScanAnalysis.Controls.Add(lblDomainStatus);
            pnlScanAnalysis.Controls.Add(lblDomainDetail);
            pnlScanAnalysis.Controls.Add(lblDomain);
            pnlScanAnalysis.Controls.Add(picDomain);
            pnlScanAnalysis.Controls.Add(lblURLStructureStatus);
            pnlScanAnalysis.Controls.Add(lblURLStructureDetail);
            pnlScanAnalysis.Controls.Add(lblURLStructure);
            pnlScanAnalysis.Controls.Add(picURLStructure);
            pnlScanAnalysis.Controls.Add(lblAnalysisTitle);
            pnlScanAnalysis.Controls.Add(picAnalysis);
            pnlScanAnalysis.Location = new Point(30, 465);
            pnlScanAnalysis.Name = "pnlScanAnalysis";
            pnlScanAnalysis.Size = new Size(1202, 249);
            pnlScanAnalysis.TabIndex = 7;
            pnlScanAnalysis.Paint += pnlScanAnalysis_Paint;
            // 
            // lblPhishingStatus
            // 
            lblPhishingStatus.AutoSize = true;
            lblPhishingStatus.BackColor = Color.Transparent;
            lblPhishingStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhishingStatus.ForeColor = Color.FromArgb(156, 163, 175);
            lblPhishingStatus.Location = new Point(1043, 207);
            lblPhishingStatus.Name = "lblPhishingStatus";
            lblPhishingStatus.Size = new Size(63, 20);
            lblPhishingStatus.TabIndex = 13;
            lblPhishingStatus.Text = "Waiting";
            // 
            // lblPhishingDetail
            // 
            lblPhishingDetail.AutoSize = true;
            lblPhishingDetail.BackColor = Color.Transparent;
            lblPhishingDetail.ForeColor = Color.FromArgb(156, 163, 175);
            lblPhishingDetail.Location = new Point(65, 207);
            lblPhishingDetail.Name = "lblPhishingDetail";
            lblPhishingDetail.Size = new Size(414, 20);
            lblPhishingDetail.TabIndex = 12;
            lblPhishingDetail.Text = "Checks for characteristics commonly associated with phishing";
            // 
            // lblPhishing
            // 
            lblPhishing.AutoSize = true;
            lblPhishing.BackColor = Color.Transparent;
            lblPhishing.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblPhishing.Location = new Point(65, 182);
            lblPhishing.Name = "lblPhishing";
            lblPhishing.Size = new Size(175, 25);
            lblPhishing.TabIndex = 11;
            lblPhishing.Text = "Phishing Indicators";
            // 
            // picPhishing
            // 
            picPhishing.BackColor = Color.Transparent;
            picPhishing.Image = (Image)resources.GetObject("picPhishing.Image");
            picPhishing.Location = new Point(22, 184);
            picPhishing.Name = "picPhishing";
            picPhishing.Size = new Size(28, 28);
            picPhishing.SizeMode = PictureBoxSizeMode.Zoom;
            picPhishing.TabIndex = 10;
            picPhishing.TabStop = false;
            // 
            // lblDomainStatus
            // 
            lblDomainStatus.AutoSize = true;
            lblDomainStatus.BackColor = Color.Transparent;
            lblDomainStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDomainStatus.ForeColor = Color.FromArgb(156, 163, 175);
            lblDomainStatus.Location = new Point(1043, 156);
            lblDomainStatus.Name = "lblDomainStatus";
            lblDomainStatus.Size = new Size(63, 20);
            lblDomainStatus.TabIndex = 9;
            lblDomainStatus.Text = "Waiting";
            // 
            // lblDomainDetail
            // 
            lblDomainDetail.AutoSize = true;
            lblDomainDetail.BackColor = Color.Transparent;
            lblDomainDetail.ForeColor = Color.FromArgb(156, 163, 175);
            lblDomainDetail.Location = new Point(65, 156);
            lblDomainDetail.Name = "lblDomainDetail";
            lblDomainDetail.Size = new Size(254, 20);
            lblDomainDetail.TabIndex = 8;
            lblDomainDetail.Text = "Evaluates domain-related risk signals";
            // 
            // lblDomain
            // 
            lblDomain.AutoSize = true;
            lblDomain.BackColor = Color.Transparent;
            lblDomain.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDomain.Location = new Point(65, 128);
            lblDomain.Name = "lblDomain";
            lblDomain.Size = new Size(160, 25);
            lblDomain.TabIndex = 7;
            lblDomain.Text = "Domain Indicator";
            // 
            // picDomain
            // 
            picDomain.BackColor = Color.Transparent;
            picDomain.Image = (Image)resources.GetObject("picDomain.Image");
            picDomain.Location = new Point(22, 130);
            picDomain.Name = "picDomain";
            picDomain.Size = new Size(28, 28);
            picDomain.SizeMode = PictureBoxSizeMode.Zoom;
            picDomain.TabIndex = 6;
            picDomain.TabStop = false;
            // 
            // lblURLStructureStatus
            // 
            lblURLStructureStatus.AutoSize = true;
            lblURLStructureStatus.BackColor = Color.Transparent;
            lblURLStructureStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblURLStructureStatus.ForeColor = Color.FromArgb(156, 163, 175);
            lblURLStructureStatus.Location = new Point(1043, 98);
            lblURLStructureStatus.Name = "lblURLStructureStatus";
            lblURLStructureStatus.Size = new Size(63, 20);
            lblURLStructureStatus.TabIndex = 5;
            lblURLStructureStatus.Text = "Waiting";
            // 
            // lblURLStructureDetail
            // 
            lblURLStructureDetail.AutoSize = true;
            lblURLStructureDetail.BackColor = Color.Transparent;
            lblURLStructureDetail.ForeColor = Color.FromArgb(156, 163, 175);
            lblURLStructureDetail.Location = new Point(65, 98);
            lblURLStructureDetail.Name = "lblURLStructureDetail";
            lblURLStructureDetail.Size = new Size(390, 20);
            lblURLStructureDetail.TabIndex = 4;
            lblURLStructureDetail.Text = "Checks for unusual URL patterns and suspicious characters";
            // 
            // lblURLStructure
            // 
            lblURLStructure.AutoSize = true;
            lblURLStructure.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblURLStructure.Location = new Point(65, 70);
            lblURLStructure.Name = "lblURLStructure";
            lblURLStructure.Size = new Size(205, 25);
            lblURLStructure.TabIndex = 3;
            lblURLStructure.Text = "URL Structure Analysis";
            // 
            // picURLStructure
            // 
            picURLStructure.BackColor = Color.Transparent;
            picURLStructure.Image = (Image)resources.GetObject("picURLStructure.Image");
            picURLStructure.Location = new Point(22, 72);
            picURLStructure.Name = "picURLStructure";
            picURLStructure.Size = new Size(28, 28);
            picURLStructure.SizeMode = PictureBoxSizeMode.Zoom;
            picURLStructure.TabIndex = 2;
            picURLStructure.TabStop = false;
            // 
            // lblAnalysisTitle
            // 
            lblAnalysisTitle.AutoSize = true;
            lblAnalysisTitle.BackColor = Color.Transparent;
            lblAnalysisTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnalysisTitle.Location = new Point(60, 19);
            lblAnalysisTitle.Name = "lblAnalysisTitle";
            lblAnalysisTitle.Size = new Size(158, 31);
            lblAnalysisTitle.TabIndex = 1;
            lblAnalysisTitle.Text = "Scan Analysis";
            // 
            // picAnalysis
            // 
            picAnalysis.Image = (Image)resources.GetObject("picAnalysis.Image");
            picAnalysis.Location = new Point(20, 17);
            picAnalysis.Name = "picAnalysis";
            picAnalysis.Size = new Size(32, 32);
            picAnalysis.SizeMode = PictureBoxSizeMode.Zoom;
            picAnalysis.TabIndex = 0;
            picAnalysis.TabStop = false;
            // 
            // pnlScanResult
            // 
            pnlScanResult.BackColor = Color.FromArgb(31, 41, 55);
            pnlScanResult.BorderStyle = BorderStyle.FixedSingle;
            pnlScanResult.Controls.Add(lblResultExplanation);
            pnlScanResult.Controls.Add(lblRiskScore);
            pnlScanResult.Controls.Add(lblRiskScoreTitle);
            pnlScanResult.Controls.Add(lblSecurityStatus);
            pnlScanResult.Controls.Add(lblResultTitle);
            pnlScanResult.Controls.Add(picResult);
            pnlScanResult.ImeMode = ImeMode.NoControl;
            pnlScanResult.Location = new Point(30, 744);
            pnlScanResult.Name = "pnlScanResult";
            pnlScanResult.Size = new Size(1202, 246);
            pnlScanResult.TabIndex = 8;
            // 
            // lblResultExplanation
            // 
            lblResultExplanation.BackColor = Color.Transparent;
            lblResultExplanation.ForeColor = Color.FromArgb(156, 163, 175);
            lblResultExplanation.Location = new Point(25, 160);
            lblResultExplanation.Name = "lblResultExplanation";
            lblResultExplanation.Size = new Size(840, 65);
            lblResultExplanation.TabIndex = 5;
            lblResultExplanation.Text = "Scan results and security analysis will appear here.";
            // 
            // lblRiskScore
            // 
            lblRiskScore.AutoSize = true;
            lblRiskScore.BackColor = Color.Transparent;
            lblRiskScore.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRiskScore.Location = new Point(120, 125);
            lblRiskScore.Name = "lblRiskScore";
            lblRiskScore.Size = new Size(119, 23);
            lblRiskScore.TabIndex = 4;
            lblRiskScore.Text = "Not Available";
            // 
            // lblRiskScoreTitle
            // 
            lblRiskScoreTitle.AutoSize = true;
            lblRiskScoreTitle.BackColor = Color.Transparent;
            lblRiskScoreTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRiskScoreTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblRiskScoreTitle.Location = new Point(25, 125);
            lblRiskScoreTitle.Name = "lblRiskScoreTitle";
            lblRiskScoreTitle.Size = new Size(92, 23);
            lblRiskScoreTitle.TabIndex = 3;
            lblRiskScoreTitle.Text = "Risk Score";
            // 
            // lblSecurityStatus
            // 
            lblSecurityStatus.AutoSize = true;
            lblSecurityStatus.BackColor = Color.Transparent;
            lblSecurityStatus.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSecurityStatus.ForeColor = Color.FromArgb(96, 165, 250);
            lblSecurityStatus.Location = new Point(25, 75);
            lblSecurityStatus.Name = "lblSecurityStatus";
            lblSecurityStatus.Size = new Size(219, 41);
            lblSecurityStatus.TabIndex = 2;
            lblSecurityStatus.Text = "Awaiting Scan";
            // 
            // lblResultTitle
            // 
            lblResultTitle.AutoSize = true;
            lblResultTitle.BackColor = Color.Transparent;
            lblResultTitle.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultTitle.Location = new Point(60, 20);
            lblResultTitle.Name = "lblResultTitle";
            lblResultTitle.Size = new Size(303, 31);
            lblResultTitle.TabIndex = 1;
            lblResultTitle.Text = "Security Assessment Result";
            lblResultTitle.Click += lblResultTitle_Click;
            // 
            // picResult
            // 
            picResult.BackColor = Color.Transparent;
            picResult.Image = (Image)resources.GetObject("picResult.Image");
            picResult.Location = new Point(20, 18);
            picResult.Name = "picResult";
            picResult.Size = new Size(30, 30);
            picResult.SizeMode = PictureBoxSizeMode.Zoom;
            picResult.TabIndex = 0;
            picResult.TabStop = false;
            // 
            // btnBackToDashboard
            // 
            btnBackToDashboard.BackColor = Color.FromArgb(31, 41, 55);
            btnBackToDashboard.Cursor = Cursors.Hand;
            btnBackToDashboard.FlatAppearance.BorderColor = Color.FromArgb(37, 99, 235);
            btnBackToDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(38, 52, 73);
            btnBackToDashboard.FlatStyle = FlatStyle.Flat;
            btnBackToDashboard.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBackToDashboard.ForeColor = Color.FromArgb(96, 165, 250);
            btnBackToDashboard.Location = new Point(1102, 45);
            btnBackToDashboard.Name = "btnBackToDashboard";
            btnBackToDashboard.Size = new Size(130, 38);
            btnBackToDashboard.TabIndex = 9;
            btnBackToDashboard.Text = "← Dashboard";
            btnBackToDashboard.UseVisualStyleBackColor = false;
            btnBackToDashboard.Click += btnBackToDashboard_Click;
            // 
            // URLScannerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoScroll = true;
            AutoScrollMinSize = new Size(0, 1200);
            BackColor = Color.FromArgb(17, 24, 39);
            ClientSize = new Size(1277, 1031);
            Controls.Add(btnBackToDashboard);
            Controls.Add(pnlScanResult);
            Controls.Add(pnlScanAnalysis);
            Controls.Add(pnlThreats);
            Controls.Add(pnlSuspicious);
            Controls.Add(pnlSafe);
            Controls.Add(picShield);
            Controls.Add(pnlURLInput);
            Controls.Add(lblDescription);
            Controls.Add(lblPageTitle);
            ForeColor = Color.FromArgb(249, 250, 251);
            MinimumSize = new Size(1200, 800);
            Name = "URLScannerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SecureShield - URL Scanner";
            WindowState = FormWindowState.Maximized;
            Load += URLScannerForm_Load;
            pnlURLInput.ResumeLayout(false);
            pnlURLInput.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLink).EndInit();
            ((System.ComponentModel.ISupportInitialize)picShield).EndInit();
            pnlSafe.ResumeLayout(false);
            pnlSafe.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSafe).EndInit();
            pnlSuspicious.ResumeLayout(false);
            pnlSuspicious.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSuspicious).EndInit();
            pnlThreats.ResumeLayout(false);
            pnlThreats.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picThreats).EndInit();
            pnlScanAnalysis.ResumeLayout(false);
            pnlScanAnalysis.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPhishing).EndInit();
            ((System.ComponentModel.ISupportInitialize)picDomain).EndInit();
            ((System.ComponentModel.ISupportInitialize)picURLStructure).EndInit();
            ((System.ComponentModel.ISupportInitialize)picAnalysis).EndInit();
            pnlScanResult.ResumeLayout(false);
            pnlScanResult.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picResult).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblPageTitle;
        private Label lblDescription;
        private Panel pnlURLInput;
        private TextBox txtURL;
        private Label lblEnterURL;
        private Button btnScanURL;
        private PictureBox picShield;
        private PictureBox picLink;
        private Panel pnlSafe;
        private PictureBox picSafe;
        private Label lblSafeTitle;
        private Label lblSafeCount;
        private Panel pnlSuspicious;
        private Label lblSuspiciousCount;
        private Label lblSuspiciousTitle;
        private PictureBox picSuspicious;
        private Panel pnlThreats;
        private Label lblThreatsCount;
        private Label lblThreatsTitle;
        private PictureBox picThreats;
        private Panel pnlScanAnalysis;
        private PictureBox picAnalysis;
        private Label lblAnalysisTitle;
        private Label lblURLStructureDetail;
        private Label lblURLStructure;
        private PictureBox picURLStructure;
        private Label lblURLStructureStatus;
        private Label lblDomain;
        private PictureBox picDomain;
        private PictureBox picPhishing;
        private Label lblDomainStatus;
        private Label lblDomainDetail;
        private Label lblPhishing;
        private Label lblPhishingStatus;
        private Label lblPhishingDetail;
        private Panel pnlScanResult;
        private Label lblResultTitle;
        private PictureBox picResult;
        private Label lblSecurityStatus;
        private Label lblRiskScore;
        private Label lblRiskScoreTitle;
        private Label lblResultExplanation;
        private Button btnBackToDashboard;
    }
}