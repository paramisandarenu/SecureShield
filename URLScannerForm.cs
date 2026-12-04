
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Linq;

namespace SecureShield
{
    public partial class URLScannerForm : Form
    {
        private DashboardForm dashboard;

        public URLScannerForm(DashboardForm dashboardForm)
        {
            InitializeComponent();

            dashboard = dashboardForm;
        }

        private void pnlScanAnalysis_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblResultTitle_Click(object sender, EventArgs e)
        {

        }

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            dashboard.Show();
            this.Close();
        }

        private void URLScannerForm_Load(object sender, EventArgs e)
        {
        }
            private bool IsValidURL(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show(
                    "Please enter a URL to scan.",
                    "SecureShield - URL Scanner",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (!Uri.TryCreate(url.Trim(), UriKind.Absolute, out Uri uri))
            {
                MessageBox.Show(
                    "Please enter a valid URL.",
                    "Invalid URL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (uri.Scheme != Uri.UriSchemeHttp &&
                uri.Scheme != Uri.UriSchemeHttps)
            {
                MessageBox.Show(
                    "Only HTTP and HTTPS URLs are supported.",
                    "Invalid URL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            if (string.IsNullOrWhiteSpace(uri.Host) ||
                !uri.Host.Contains("."))
            {
                MessageBox.Show(
                    "Please enter a valid website address.",
                    "Invalid URL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return false;
            }

            return true;
        }
        
        private void btnScanURL_Click(object sender, EventArgs e)
        {
            string enteredURL = txtURL.Text.Trim();

            if (!IsValidURL(enteredURL))
            {
                return;
            }

            MessageBox.Show(
                "URL format is valid. Ready for security analysis.",
                "SecureShield - URL Scanner",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}

