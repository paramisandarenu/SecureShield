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
            picSafe = new PictureBox();
            lblSafeTitle = new Label();
            lblSafeCount = new Label();
            pnlSuspicious = new Panel();
            lblSuspiciousCount = new Label();
            lblSuspiciousTitle = new Label();
            picSuspicious = new PictureBox();
            pnlThreats = new Panel();
            lblThreatsCount = new Label();
            lblThreatsTitle = new Label();
            picThreats = new PictureBox();
            pnlURLInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLink).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picShield).BeginInit();
            pnlSafe.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSafe).BeginInit();
            pnlSuspicious.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picSuspicious).BeginInit();
            pnlThreats.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picThreats).BeginInit();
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
            pnlURLInput.Size = new Size(920, 155);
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
            btnScanURL.Location = new Point(740, 57);
            btnScanURL.Name = "btnScanURL";
            btnScanURL.Size = new Size(150, 40);
            btnScanURL.TabIndex = 2;
            btnScanURL.Text = "Scan URL";
            btnScanURL.UseVisualStyleBackColor = false;
            // 
            // txtURL
            // 
            txtURL.BackColor = Color.FromArgb(249, 250, 251);
            txtURL.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtURL.ForeColor = Color.FromArgb(17, 24, 39);
            txtURL.Location = new Point(20, 58);
            txtURL.Multiline = true;
            txtURL.Name = "txtURL";
            txtURL.PlaceholderText = "https://example.com";
            txtURL.Size = new Size(700, 38);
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
            // pnlSuspicious
            // 
            pnlSuspicious.BackColor = Color.FromArgb(31, 41, 55);
            pnlSuspicious.BorderStyle = BorderStyle.FixedSingle;
            pnlSuspicious.Controls.Add(lblSuspiciousCount);
            pnlSuspicious.Controls.Add(lblSuspiciousTitle);
            pnlSuspicious.Controls.Add(picSuspicious);
            pnlSuspicious.Location = new Point(346, 315);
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
            pnlThreats.Location = new Point(665, 315);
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
            // URLScannerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.FromArgb(17, 24, 39);
            ClientSize = new Size(982, 703);
            Controls.Add(pnlThreats);
            Controls.Add(pnlSuspicious);
            Controls.Add(pnlSafe);
            Controls.Add(picShield);
            Controls.Add(pnlURLInput);
            Controls.Add(lblDescription);
            Controls.Add(lblPageTitle);
            ForeColor = Color.FromArgb(249, 250, 251);
            Name = "URLScannerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SecureShield - URL Scanner";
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
    }
}