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
            lblHeaderSubtitle = new Label();
            lblBrand = new Label();
            picBrandIcon = new PictureBox();
            btnBackToDashboard = new Button();
            pnlMain.SuspendLayout();
            pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBrandIcon).BeginInit();
            SuspendLayout();
            // 
            // pnlMain
            // 
            pnlMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
    }
}