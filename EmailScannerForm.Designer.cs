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
            picBrandIcon = new PictureBox();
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
            pnlHeader.Controls.Add(picBrandIcon);
            pnlHeader.Location = new Point(25, 15);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1150, 75);
            pnlHeader.TabIndex = 0;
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
            ((System.ComponentModel.ISupportInitialize)picBrandIcon).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMain;
        private Panel pnlHeader;
        private PictureBox picBrandIcon;
    }
}