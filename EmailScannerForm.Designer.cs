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
            pnlMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandIcon).BeginInit();
            pnlEmailScanned.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picEmailScanned).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
            pnlSuspeciousEmails.Location = new Point(405, 155);
            pnlSuspeciousEmails.Name = "pnlSuspeciousEmails";
            pnlSuspeciousEmails.Size = new Size(355, 115);
            pnlSuspeciousEmails.TabIndex = 3;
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
    }
}