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
            pnlMain = new Panel();
            pnlHeader = new Panel();
            btnBackToDashboard = new Button();
            lblHeaderSubtitle = new Label();
            lblBrand = new Label();
            picBrandIcon = new PictureBox();
            lblStatisticsTitle = new Label();
            pnlEmailScanned = new Panel();
            picEmailScanned = new PictureBox();
            lblEmailScannedTitle = new Label();
            lblEmailScannedValue = new Label();
            pnlSuspeciousEmails = new Panel();
            picSucpiciousEmails = new PictureBox();
            lblSuspiciousEmailsTitle = new Label();
            lblSuspiciousEmailsValue = new Label();
            pnlThreadDetected = new Panel();
            picThreatDetected = new PictureBox();
            lblThreatDetectedTitle = new Label();
            lblThreatDetectedValue = new Label();
            lblAnalysisTitle = new Label();
            pnlEmailInput = new Panel();
            lblSenderEmail = new Label();
            txtSenderEmail = new TextBox();
            lblEmailSubject = new Label();
            txtEmailSubject = new TextBox();
            lblEmailContent = new Label();
            txtEmailContent = new TextBox();
            btnAnalyzeEmail = new Button();
            btnClearEmail = new Button();
            lblResultsTitle = new Label();
            pnlAnalysisResults = new Panel();
            lblRiskScoreTitle = new Label();
            lblRiskScoreValue = new Label();
            lblSecurityStatusTitle = new Label();
            lblSecurityStatus = new Label();
            lblDetectedIndicatorsTitle = new Label();
            rtDetectedIndicators = new RichTextBox();
            lblAnalysisExplanationTitle = new Label();
            lblAnalysisExplanation = new Label();
            pnlMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandIcon).BeginInit();
            pnlEmailScanned.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEmailScanned).BeginInit();
            pnlSuspeciousEmails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSucpiciousEmails).BeginInit();
            pnlThreadDetected.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picThreatDetected).BeginInit();
            pnlEmailInput.SuspendLayout();
            pnlAnalysisResults.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            pnlMain.Controls.Add(pnlAnalysisResults);
            pnlMain.Controls.Add(lblResultsTitle);
            pnlMain.Controls.Add(pnlEmailInput);
            pnlMain.Controls.Add(lblAnalysisTitle);
            pnlMain.Controls.Add(pnlThreadDetected);
            pnlMain.Controls.Add(pnlSuspeciousEmails);
            pnlMain.Controls.Add(pnlEmailScanned);
            pnlMain.Controls.Add(lblStatisticsTitle);
            pnlMain.Controls.Add(pnlHeader);
            pnlMain.Location = new Point(0, 0);
            pnlMain.Name = "pnlMain";
            pnlMain.Size = new Size(1200, 800);
            pnlMain.TabIndex = 0;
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
            pnlHeader.Size = new Size(1150, 75);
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
            btnBackToDashboard.Location = new Point(970, 18);
            btnBackToDashboard.Name = "btnBackToDashboard";
            btnBackToDashboard.Size = new Size(160, 40);
            btnBackToDashboard.TabIndex = 3;
            btnBackToDashboard.Text = "Back to Dashboard";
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
            lblBrand.Location = new Point(70, 15);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(185, 38);
            lblBrand.TabIndex = 1;
            lblBrand.Text = "SecureShield";
            // 
            // picBrandIcon
            // 
            picBrandIcon.BackColor = Color.Transparent;
            picBrandIcon.Location = new Point(20, 18);
            picBrandIcon.Name = "picBrandIcon";
            picBrandIcon.Size = new Size(40, 40);
            picBrandIcon.SizeMode = PictureBoxSizeMode.Zoom;
            picBrandIcon.TabIndex = 0;
            picBrandIcon.TabStop = false;
            // 
            // lblStatisticsTitle
            // 
            lblStatisticsTitle.AutoSize = true;
            lblStatisticsTitle.BackColor = Color.Transparent;
            lblStatisticsTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblStatisticsTitle.ForeColor = Color.FromArgb(249, 250, 251);
            lblStatisticsTitle.Location = new Point(25, 110);
            lblStatisticsTitle.Name = "lblStatisticsTitle";
            lblStatisticsTitle.Size = new Size(300, 35);
            lblStatisticsTitle.TabIndex = 1;
            lblStatisticsTitle.Text = "Email Security Overview";
            // 
            // pnlEmailScanned
            // 
            pnlEmailScanned.BackColor = Color.FromArgb(31, 41, 55);
            pnlEmailScanned.Controls.Add(lblEmailScannedValue);
            pnlEmailScanned.Controls.Add(lblEmailScannedTitle);
            pnlEmailScanned.Controls.Add(picEmailScanned);
            pnlEmailScanned.Location = new Point(25, 155);
            pnlEmailScanned.Name = "pnlEmailScanned";
            pnlEmailScanned.Size = new Size(355, 115);
            pnlEmailScanned.TabIndex = 2;
            // 
            // picEmailScanned
            // 
            picEmailScanned.BackColor = Color.FromArgb(17, 39, 65);
            picEmailScanned.Location = new Point(20, 30);
            picEmailScanned.Name = "picEmailScanned";
            picEmailScanned.Size = new Size(50, 50);
            picEmailScanned.SizeMode = PictureBoxSizeMode.Zoom;
            picEmailScanned.TabIndex = 0;
            picEmailScanned.TabStop = false;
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
            // pnlSuspeciousEmails
            // 
            pnlSuspeciousEmails.BackColor = Color.FromArgb(31, 41, 55);
            pnlSuspeciousEmails.Controls.Add(lblSuspiciousEmailsValue);
            pnlSuspeciousEmails.Controls.Add(lblSuspiciousEmailsTitle);
            pnlSuspeciousEmails.Controls.Add(picSucpiciousEmails);
            pnlSuspeciousEmails.Location = new Point(405, 155);
            pnlSuspeciousEmails.Name = "pnlSuspeciousEmails";
            pnlSuspeciousEmails.Size = new Size(355, 115);
            pnlSuspeciousEmails.TabIndex = 3;
            // 
            // picSucpiciousEmails
            // 
            picSucpiciousEmails.BackColor = Color.FromArgb(66, 48, 20);
            picSucpiciousEmails.Location = new Point(20, 30);
            picSucpiciousEmails.Name = "picSucpiciousEmails";
            picSucpiciousEmails.Size = new Size(50, 50);
            picSucpiciousEmails.SizeMode = PictureBoxSizeMode.Zoom;
            picSucpiciousEmails.TabIndex = 1;
            picSucpiciousEmails.TabStop = false;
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
            // pnlThreadDetected
            // 
            pnlThreadDetected.BackColor = Color.FromArgb(31, 41, 55);
            pnlThreadDetected.Controls.Add(lblThreatDetectedValue);
            pnlThreadDetected.Controls.Add(lblThreatDetectedTitle);
            pnlThreadDetected.Controls.Add(picThreatDetected);
            pnlThreadDetected.Location = new Point(785, 155);
            pnlThreadDetected.Name = "pnlThreadDetected";
            pnlThreadDetected.Size = new Size(390, 115);
            pnlThreadDetected.TabIndex = 4;
            // 
            // picThreatDetected
            // 
            picThreatDetected.BackColor = Color.FromArgb(70, 35, 40);
            picThreatDetected.Location = new Point(20, 30);
            picThreatDetected.Name = "picThreatDetected";
            picThreatDetected.Size = new Size(50, 50);
            picThreatDetected.SizeMode = PictureBoxSizeMode.Zoom;
            picThreatDetected.TabIndex = 2;
            picThreatDetected.TabStop = false;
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
            // lblAnalysisTitle
            // 
            lblAnalysisTitle.AutoSize = true;
            lblAnalysisTitle.BackColor = Color.Transparent;
            lblAnalysisTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnalysisTitle.ForeColor = Color.FromArgb(249, 250, 251);
            lblAnalysisTitle.Location = new Point(25, 290);
            lblAnalysisTitle.Name = "lblAnalysisTitle";
            lblAnalysisTitle.Size = new Size(305, 35);
            lblAnalysisTitle.TabIndex = 5;
            lblAnalysisTitle.Text = "Email Analysis Workpace";
            // 
            // pnlEmailInput
            // 
            pnlEmailInput.BackColor = Color.FromArgb(31, 41, 55);
            pnlEmailInput.Controls.Add(btnClearEmail);
            pnlEmailInput.Controls.Add(btnAnalyzeEmail);
            pnlEmailInput.Controls.Add(txtEmailContent);
            pnlEmailInput.Controls.Add(lblEmailContent);
            pnlEmailInput.Controls.Add(txtEmailSubject);
            pnlEmailInput.Controls.Add(lblEmailSubject);
            pnlEmailInput.Controls.Add(txtSenderEmail);
            pnlEmailInput.Controls.Add(lblSenderEmail);
            pnlEmailInput.Location = new Point(25, 335);
            pnlEmailInput.Name = "pnlEmailInput";
            pnlEmailInput.Size = new Size(740, 390);
            pnlEmailInput.TabIndex = 6;
            // 
            // lblSenderEmail
            // 
            lblSenderEmail.AutoSize = true;
            lblSenderEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSenderEmail.ForeColor = Color.FromArgb(229, 231, 235);
            lblSenderEmail.Location = new Point(25, 20);
            lblSenderEmail.Name = "lblSenderEmail";
            lblSenderEmail.Size = new Size(184, 23);
            lblSenderEmail.TabIndex = 0;
            lblSenderEmail.Text = "Sender Email Address";
            lblSenderEmail.Click += lblSenderEmail_Click;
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
            txtSenderEmail.Size = new Size(680, 35);
            txtSenderEmail.TabIndex = 1;
            // 
            // lblEmailSubject
            // 
            lblEmailSubject.AutoSize = true;
            lblEmailSubject.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailSubject.ForeColor = Color.FromArgb(229, 231, 235);
            lblEmailSubject.Location = new Point(25, 100);
            lblEmailSubject.Name = "lblEmailSubject";
            lblEmailSubject.Size = new Size(119, 23);
            lblEmailSubject.TabIndex = 2;
            lblEmailSubject.Text = "Email Subject";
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
            txtEmailSubject.Size = new Size(680, 35);
            txtEmailSubject.TabIndex = 3;
            // 
            // lblEmailContent
            // 
            lblEmailContent.AutoSize = true;
            lblEmailContent.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblEmailContent.ForeColor = Color.FromArgb(229, 231, 235);
            lblEmailContent.Location = new Point(25, 180);
            lblEmailContent.Name = "lblEmailContent";
            lblEmailContent.Size = new Size(196, 23);
            lblEmailContent.TabIndex = 4;
            lblEmailContent.Text = "Email Message Content";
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
            txtEmailContent.Size = new Size(680, 105);
            txtEmailContent.TabIndex = 5;
            // 
            // btnAnalyzeEmail
            // 
            btnAnalyzeEmail.BackColor = Color.FromArgb(37, 99, 235);
            btnAnalyzeEmail.Cursor = Cursors.Hand;
            btnAnalyzeEmail.FlatAppearance.BorderSize = 0;
            btnAnalyzeEmail.FlatStyle = FlatStyle.Flat;
            btnAnalyzeEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAnalyzeEmail.ForeColor = Color.White;
            btnAnalyzeEmail.Location = new Point(405, 335);
            btnAnalyzeEmail.Name = "btnAnalyzeEmail";
            btnAnalyzeEmail.Size = new Size(170, 40);
            btnAnalyzeEmail.TabIndex = 6;
            btnAnalyzeEmail.Text = "Analyze Email";
            btnAnalyzeEmail.UseVisualStyleBackColor = false;
            // 
            // btnClearEmail
            // 
            btnClearEmail.BackColor = Color.FromArgb(55, 65, 81);
            btnClearEmail.Cursor = Cursors.Hand;
            btnClearEmail.FlatAppearance.BorderSize = 0;
            btnClearEmail.FlatStyle = FlatStyle.Flat;
            btnClearEmail.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClearEmail.ForeColor = Color.White;
            btnClearEmail.Location = new Point(590, 335);
            btnClearEmail.Name = "btnClearEmail";
            btnClearEmail.Size = new Size(115, 40);
            btnClearEmail.TabIndex = 7;
            btnClearEmail.Text = "Clear";
            btnClearEmail.UseVisualStyleBackColor = false;
            // 
            // lblResultsTitle
            // 
            lblResultsTitle.AutoSize = true;
            lblResultsTitle.BackColor = Color.Transparent;
            lblResultsTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultsTitle.ForeColor = Color.FromArgb(249, 250, 251);
            lblResultsTitle.Location = new Point(790, 290);
            lblResultsTitle.Name = "lblResultsTitle";
            lblResultsTitle.Size = new Size(284, 35);
            lblResultsTitle.TabIndex = 7;
            lblResultsTitle.Text = "Threat Analysis Results";
            // 
            // pnlAnalysisResults
            // 
            pnlAnalysisResults.BackColor = Color.FromArgb(31, 41, 55);
            pnlAnalysisResults.Controls.Add(lblAnalysisExplanation);
            pnlAnalysisResults.Controls.Add(lblAnalysisExplanationTitle);
            pnlAnalysisResults.Controls.Add(rtDetectedIndicators);
            pnlAnalysisResults.Controls.Add(lblDetectedIndicatorsTitle);
            pnlAnalysisResults.Controls.Add(lblSecurityStatus);
            pnlAnalysisResults.Controls.Add(lblSecurityStatusTitle);
            pnlAnalysisResults.Controls.Add(lblRiskScoreValue);
            pnlAnalysisResults.Controls.Add(lblRiskScoreTitle);
            pnlAnalysisResults.Location = new Point(790, 335);
            pnlAnalysisResults.Name = "pnlAnalysisResults";
            pnlAnalysisResults.Size = new Size(385, 390);
            pnlAnalysisResults.TabIndex = 8;
            // 
            // lblRiskScoreTitle
            // 
            lblRiskScoreTitle.AutoSize = true;
            lblRiskScoreTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRiskScoreTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblRiskScoreTitle.Location = new Point(20, 20);
            lblRiskScoreTitle.Name = "lblRiskScoreTitle";
            lblRiskScoreTitle.Size = new Size(142, 20);
            lblRiskScoreTitle.TabIndex = 0;
            lblRiskScoreTitle.Text = "EMAIL RISK SCORE";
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
            // lblSecurityStatusTitle
            // 
            lblSecurityStatusTitle.AutoSize = true;
            lblSecurityStatusTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblSecurityStatusTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblSecurityStatusTitle.Location = new Point(20, 115);
            lblSecurityStatusTitle.Name = "lblSecurityStatusTitle";
            lblSecurityStatusTitle.Size = new Size(136, 20);
            lblSecurityStatusTitle.TabIndex = 2;
            lblSecurityStatusTitle.Text = "SECURITY STATUS";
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
            // lblDetectedIndicatorsTitle
            // 
            lblDetectedIndicatorsTitle.AutoSize = true;
            lblDetectedIndicatorsTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetectedIndicatorsTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblDetectedIndicatorsTitle.Location = new Point(20, 195);
            lblDetectedIndicatorsTitle.Name = "lblDetectedIndicatorsTitle";
            lblDetectedIndicatorsTitle.Size = new Size(175, 20);
            lblDetectedIndicatorsTitle.TabIndex = 4;
            lblDetectedIndicatorsTitle.Text = "DETECTED INDICATORS";
            // 
            // rtDetectedIndicators
            // 
            rtDetectedIndicators.BackColor = Color.FromArgb(17, 24, 39);
            rtDetectedIndicators.BorderStyle = BorderStyle.None;
            rtDetectedIndicators.ForeColor = Color.FromArgb(229, 231, 235);
            rtDetectedIndicators.Location = new Point(20, 225);
            rtDetectedIndicators.Name = "rtDetectedIndicators";
            rtDetectedIndicators.ReadOnly = true;
            rtDetectedIndicators.Size = new Size(345, 85);
            rtDetectedIndicators.TabIndex = 5;
            rtDetectedIndicators.Text = "";
            // 
            // lblAnalysisExplanationTitle
            // 
            lblAnalysisExplanationTitle.AutoSize = true;
            lblAnalysisExplanationTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAnalysisExplanationTitle.ForeColor = Color.FromArgb(156, 163, 175);
            lblAnalysisExplanationTitle.Location = new Point(20, 325);
            lblAnalysisExplanationTitle.Name = "lblAnalysisExplanationTitle";
            lblAnalysisExplanationTitle.Size = new Size(161, 20);
            lblAnalysisExplanationTitle.TabIndex = 6;
            lblAnalysisExplanationTitle.Text = "ANALYSIS SUMMARY";
            // 
            // lblAnalysisExplanation
            // 
            lblAnalysisExplanation.ForeColor = Color.FromArgb(209, 213, 219);
            lblAnalysisExplanation.Location = new Point(20, 350);
            lblAnalysisExplanation.Name = "lblAnalysisExplanation";
            lblAnalysisExplanation.Size = new Size(345, 30);
            lblAnalysisExplanation.TabIndex = 7;
            lblAnalysisExplanation.Text = "Analysis details will appear here.";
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
            pnlMain.ResumeLayout(false);
            pnlMain.PerformLayout();
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandIcon).EndInit();
            pnlEmailScanned.ResumeLayout(false);
            pnlEmailScanned.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picEmailScanned).EndInit();
            pnlSuspeciousEmails.ResumeLayout(false);
            pnlSuspeciousEmails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picSucpiciousEmails).EndInit();
            pnlThreadDetected.ResumeLayout(false);
            pnlThreadDetected.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picThreatDetected).EndInit();
            pnlEmailInput.ResumeLayout(false);
            pnlEmailInput.PerformLayout();
            pnlAnalysisResults.ResumeLayout(false);
            pnlAnalysisResults.PerformLayout();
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
    }
}