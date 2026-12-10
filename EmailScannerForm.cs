using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace SecureShield
{
    public partial class EmailScannerForm : Form
    {
        private readonly DashboardForm dashboard;

        public EmailScannerForm(DashboardForm dashboard)
        {
            InitializeComponent();

            this.dashboard = dashboard;
        }

        private void lblSenderEmail_Click(object sender, EventArgs e)
        {

        }

        private void EmailScannerForm_Load(object sender, EventArgs e)
        {

        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
