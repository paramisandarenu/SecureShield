
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace SecureShield
{
    public partial class URLScannerForm : Form
    {
        private DashboardForm dashboard;

        private int safeCount = 0;
        private int suspiciousCount = 0;
        private int threatCount = 0;

        public URLScannerForm(DashboardForm dashboardForm)
        {
            InitializeComponent();

            dashboard = dashboardForm;

            this.AutoScroll = true;
            this.AutoSize = false;
            this.AutoScrollMinSize = new Size(0, 1010);

            LoadScannerStatistics();
        }

        private void LoadScannerStatistics()
        {
            try
            {
                if (dashboard == null || dashboard.UserID <= 0)
                    return;

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                SELECT
                    COUNT(*) AS TotalScans,
                    SUM(CASE WHEN RiskScore < 30 THEN 1 ELSE 0 END) AS SafeScans,
                    SUM(CASE WHEN RiskScore >= 30 AND RiskScore < 60 THEN 1 ELSE 0 END) AS SuspiciousScans,
                    SUM(CASE WHEN RiskScore >= 60 THEN 1 ELSE 0 END) AS ThreatScans
                FROM dbo.URLScanHistory
                WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@UserID",
                            System.Data.SqlDbType.Int
                        ).Value = dashboard.UserID;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                safeCount = Convert.ToInt32(reader["SafeScans"]);
                                suspiciousCount = Convert.ToInt32(reader["SuspiciousScans"]);
                                threatCount = Convert.ToInt32(reader["ThreatScans"]);
                            }
                        }
                    }
                }

                lblSafeCount.Text = safeCount.ToString();
                lblSuspiciousCount.Text = suspiciousCount.ToString();
                lblThreatsCount.Text = threatCount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load URL scanner statistics.\n\n" + ex.Message,
                    "SecureShield",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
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
            dashboard.BringToFront();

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

            if (!Uri.TryCreate(
                url.Trim(),
                UriKind.Absolute,
                out Uri uri))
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

            try
            {
                // Run the three analysis components
                var structureResult =
                    AnalyzeURLStructure(enteredURL);

                var domainResult =
                    AnalyzeDomainIndicators(enteredURL);

                var phishingResult =
                    AnalyzePhishingIndicators(enteredURL);

                // Calculate overall risk score
                int overallRiskScore = (int)Math.Round(
                    (structureResult.RiskScore +
                     domainResult.RiskScore +
                     phishingResult.RiskScore) / 3.0
                );

                // Display individual analysis results
                lblURLStructureStatus.Text =
                    structureResult.RiskScore + "/100 Risk";

                lblDomainStatus.Text =
                    domainResult.RiskScore + "/100 Risk";

                lblPhishingStatus.Text =
                    phishingResult.RiskScore + "/100 Risk";

                // Determine overall security assessment
                string securityStatus;
                Color statusColor;

                if (overallRiskScore >= 60)
                {
                    securityStatus = "High Risk";

                    statusColor = Color.FromArgb(
                        248, 113, 113);
                }
                else if (overallRiskScore >= 30)
                {
                    securityStatus = "Suspicious";

                    statusColor = Color.FromArgb(
                        251, 191, 36);
                }
                else
                {
                    securityStatus =
                        "No Major Indicators Detected";

                    statusColor = Color.FromArgb(
                        52, 211, 153);
                }

                // Update local scanner counters
                if (overallRiskScore < 30)
                {
                    safeCount++;
                }
                else if (overallRiskScore < 60)
                {
                    suspiciousCount++;
                }
                else
                {
                    threatCount++;
                }

                // Update scanner category cards
                lblSafeCount.Text = safeCount.ToString();

                lblSuspiciousCount.Text =
                    suspiciousCount.ToString();

                lblThreatsCount.Text =
                    threatCount.ToString();

                // Update assessment panel
                lblSecurityStatus.Text = securityStatus;

                lblSecurityStatus.ForeColor = statusColor;

                lblRiskScore.Text =
                    overallRiskScore + "/100";

                // Combine analysis findings
                List<string> allFindings =
                    new List<string>();

                if (structureResult.Details !=
                    "No suspicious URL structure indicators detected.")
                {
                    allFindings.AddRange(
                        structureResult.Details.Split(
                            new string[] { ", " },
                            StringSplitOptions.RemoveEmptyEntries
                        )
                    );
                }

                if (domainResult.Details !=
                    "No suspicious domain indicators detected.")
                {
                    allFindings.AddRange(
                        domainResult.Details.Split(
                            new string[] { ", " },
                            StringSplitOptions.RemoveEmptyEntries
                        )
                    );
                }

                if (phishingResult.Details !=
                    "No common phishing indicators detected.")
                {
                    allFindings.AddRange(
                        phishingResult.Details.Split(
                            new string[] { ", " },
                            StringSplitOptions.RemoveEmptyEntries
                        )
                    );
                }

                List<string> uniqueFindings =
                    allFindings.Distinct().ToList();

                lblResultExplanation.Text =
                    uniqueFindings.Count == 0
                    ? "No suspicious indicators detected by the current heuristic checks."
                    : "Detected Indicators:\n• " +
                      string.Join("\n• ", uniqueFindings);

                // Send the completed scan result to Dashboard
                if (dashboard != null && !dashboard.IsDisposed)
                {
                    dashboard.RegisterURLScan(
                        enteredURL,
                        overallRiskScore
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred during URL analysis.\n\n" +
                    ex.Message,
                    "SecureShield",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private (int RiskScore, string Details)
            AnalyzeURLStructure(string url)
        {
            int riskScore = 0;

            List<string> findings = new List<string>();

            Uri uri = new Uri(url);

            // Check URL length
            if (url.Length > 100)
            {
                riskScore += 15;
                findings.Add("Unusually long URL");
            }

            // Check whether host is an IP address
            if (System.Net.IPAddress.TryParse(uri.Host, out _))
            {
                riskScore += 25;

                findings.Add(
                    "IP address used instead of a domain name");
            }

            // Check excessive subdomains
            string[] domainParts = uri.Host.Split('.');

            if (domainParts.Length > 3)
            {
                riskScore += 15;
                findings.Add("Excessive subdomains");
            }

            // Check suspicious characters
            if (url.Contains("@"))
            {
                riskScore += 20;
                findings.Add("Contains an @ symbol");
            }

            if (url.Contains("%"))
            {
                riskScore += 10;
                findings.Add("Contains URL-encoded characters");
            }

            // Check unusual hyphen usage
            if (uri.Host.Count(c => c == '-') >= 3)
            {
                riskScore += 15;

                findings.Add(
                    "Multiple hyphens in domain name");
            }

            riskScore = Math.Min(riskScore, 100);

            string details = findings.Count == 0
                ? "No suspicious URL structure indicators detected."
                : string.Join(", ", findings);

            return (riskScore, details);
        }

        private (int RiskScore, string Details)
            AnalyzeDomainIndicators(string url)
        {
            int riskScore = 0;

            List<string> findings = new List<string>();

            Uri uri = new Uri(url);

            string host = uri.Host.ToLowerInvariant();

            // Check for IP address
            if (System.Net.IPAddress.TryParse(host, out _))
            {
                riskScore += 25;

                findings.Add(
                    "Domain uses an IP address");
            }

            // Check excessive subdomains
            string[] domainParts = host.Split('.');

            if (domainParts.Length > 3)
            {
                riskScore += 15;

                findings.Add(
                    "Domain contains multiple subdomains");
            }

            // Check potentially suspicious domain keywords
            string[] suspiciousKeywords =
            {
                "login",
                "verify",
                "secure",
                "account",
                "update",
                "password",
                "confirm",
                "banking"
            };

            foreach (string keyword in suspiciousKeywords)
            {
                if (host.Contains(keyword))
                {
                    riskScore += 10;

                    findings.Add(
                        "Contains potentially sensitive keyword: " +
                        keyword);
                }
            }

            // Check excessive hyphens
            if (host.Count(c => c == '-') >= 3)
            {
                riskScore += 15;

                findings.Add(
                    "Domain contains multiple hyphens");
            }

            riskScore = Math.Min(riskScore, 100);

            string details = findings.Count == 0
                ? "No suspicious domain indicators detected."
                : string.Join(", ", findings.Distinct());

            return (riskScore, details);
        }

        private (int RiskScore, string Details)
            AnalyzePhishingIndicators(string url)
        {
            int riskScore = 0;

            List<string> findings = new List<string>();

            Uri uri = new Uri(url);

            string host = uri.Host.ToLowerInvariant();

            string fullURL = url.ToLowerInvariant();

            // Check @ symbol
            if (url.Contains("@"))
            {
                riskScore += 20;

                findings.Add(
                    "Contains a potentially misleading @ symbol");
            }

            // Check URL shorteners
            string[] shorteners =
            {
                "bit.ly",
                "tinyurl.com",
                "t.co",
                "is.gd",
                "shorturl.at",
                "ow.ly"
            };

            if (shorteners.Contains(host))
            {
                riskScore += 20;

                findings.Add(
                    "Uses a URL shortening service");
            }

            // Check phishing-related words
            string[] phishingKeywords =
            {
                "login",
                "verify",
                "password",
                "account",
                "signin",
                "banking",
                "wallet",
                "confirm"
            };

            foreach (string keyword in phishingKeywords)
            {
                if (fullURL.Contains(keyword))
                {
                    riskScore += 10;

                    findings.Add(
                        "Contains phishing-related keyword: " +
                        keyword);
                }
            }

            // Check IP address
            if (System.Net.IPAddress.TryParse(host, out _))
            {
                riskScore += 25;

                findings.Add(
                    "Uses an IP address instead of a domain name");
            }

            riskScore = Math.Min(riskScore, 100);

            string details = findings.Count == 0
                ? "No common phishing indicators detected."
                : string.Join(", ", findings.Distinct());

            return (riskScore, details);
        }
    }
}
