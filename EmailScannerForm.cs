
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace SecureShield
{
    public partial class EmailScannerForm : Form
    {
        private readonly DashboardForm dashboard;

        private const int SafeThreshold = 30;
        private const int ThreatThreshold = 60;

        private int totalEmails = 0;
        private int suspiciousEmails = 0;
        private int threatsDetected = 0;

        private readonly Color safeColor = Color.FromArgb(52, 211, 153);
        private readonly Color warningColor = Color.FromArgb(251, 191, 36);
        private readonly Color threatColor = Color.FromArgb(248, 113, 113);
        private readonly Color normalTextColor = Color.FromArgb(249, 250, 251);

        public EmailScannerForm(DashboardForm dashboard)
        {
            InitializeComponent();

            this.dashboard = dashboard;

            btnBackToDashboard.Click += btnBackToDashboard_Click;
            btnAnalyzeEmail.Click += btnAnalyzeEmail_Click;
            btnClearEmail.Click += btnClearEmail_Click;
        }

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void EmailScannerForm_Load(object sender, EventArgs e)
        {
            InitializeResults();
            LoadEmailStatistics();
            LoadRecentEmailScans();
        }

        // ==========================================
        // INITIALIZE RESULTS
        // ==========================================

        private void InitializeResults()
        {
            lblRiskScoreValue.Text = "0/100";
            lblSecurityStatus.Text = "Waiting for analysis";

            lblRiskScoreValue.ForeColor = normalTextColor;
            lblSecurityStatus.ForeColor = normalTextColor;

            rtDetectedIndicators.Clear();

            lblAnalysisExplanation.Text =
                "Enter an email and click Analyze Email to begin.";
        }

        // ==========================================
        // BACK TO DASHBOARD
        // ==========================================

        private void btnBackToDashboard_Click(object sender, EventArgs e)
        {
            dashboard.Show();
            this.Close();
        }

        // ==========================================
        // CLEAR EMAIL
        // ==========================================

        private void btnClearEmail_Click(object sender, EventArgs e)
        {
            txtSenderEmail.Clear();
            txtEmailSubject.Clear();
            txtEmailContent.Clear();

            InitializeResults();

            txtSenderEmail.Focus();
        }

        // ==========================================
        // ANALYZE EMAIL
        // ==========================================

        private void btnAnalyzeEmail_Click(object sender, EventArgs e)
        {
            string senderEmail = txtSenderEmail.Text.Trim();
            string subject = txtEmailSubject.Text.Trim();
            string emailContent = txtEmailContent.Text.Trim();

            if (string.IsNullOrWhiteSpace(senderEmail) ||
                string.IsNullOrWhiteSpace(subject) ||
                string.IsNullOrWhiteSpace(emailContent))
            {
                MessageBox.Show(
                    "Please enter the sender email, subject and email content.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            if (!IsValidEmail(senderEmail))
            {
                MessageBox.Show(
                    "Please enter a valid sender email address.",
                    "Invalid Email",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtSenderEmail.Focus();
                return;
            }

            List<string> indicators = new List<string>();

            int riskScore = CalculateEmailRisk(
                senderEmail,
                subject,
                emailContent,
                indicators
            );

            riskScore = Math.Min(100, Math.Max(0, riskScore));

            string securityStatus;
            Color statusColor;

            if (riskScore >= ThreatThreshold)
            {
                securityStatus = "High Risk";
                statusColor = threatColor;
            }
            else if (riskScore >= SafeThreshold)
            {
                securityStatus = "Suspicious";
                statusColor = warningColor;
            }
            else
            {
                securityStatus = "Safe";
                statusColor = safeColor;
            }

            DisplayAnalysisResults(
                riskScore,
                securityStatus,
                statusColor,
                indicators
            );

            SaveEmailScan(
                senderEmail,
                subject,
                riskScore,
                securityStatus,
                indicators
            );

            LoadEmailStatistics();
            LoadRecentEmailScans();
        }

        // ==========================================
        // EMAIL VALIDATION
        // ==========================================

        private bool IsValidEmail(string email)
        {
            try
            {
                MailAddress address = new MailAddress(email);

                return address.Address.Equals(
                    email,
                    StringComparison.OrdinalIgnoreCase
                );
            }
            catch
            {
                return false;
            }
        }

        // ==========================================
        // EMAIL RISK ANALYSIS
        // ==========================================

        private int CalculateEmailRisk(
            string senderEmail,
            string subject,
            string content,
            List<string> indicators)
        {
            int score = 0;

            string fullMessage = (subject + " " + content).ToLowerInvariant();

            string senderDomain = senderEmail
                .Substring(senderEmail.LastIndexOf('@') + 1)
                .ToLowerInvariant();

            // 1. Urgent language
            string[] urgencyWords =
            {
                "urgent",
                "immediately",
                "within 24 hours",
                "suspended",
                "verify now",
                "act now",
                "limited time"
            };

            if (urgencyWords.Any(word => fullMessage.Contains(word)))
            {
                score += 10;
                indicators.Add("Urgent or pressuring language detected.");
            }

            // 2. Requests for sensitive information
            string[] credentialWords =
            {
                "password",
                "login",
                "verify your account",
                "one-time code",
                "otp",
                "pin",
                "security code"
            };

            if (credentialWords.Any(word => fullMessage.Contains(word)))
            {
                score += 20;
                indicators.Add("Possible request for sensitive account information.");
            }

            // 3. Financial pressure
            string[] financialWords =
            {
                "payment",
                "bank",
                "transfer",
                "invoice",
                "refund",
                "wire transfer",
                "credit card"
            };

            if (financialWords.Any(word => fullMessage.Contains(word)))
            {
                score += 15;
                indicators.Add("Financial or payment-related language detected.");
            }

            // 4. Free email provider impersonation signals
            string[] freeEmailDomains =
            {
                "gmail.com",
                "yahoo.com",
                "outlook.com",
                "hotmail.com"
            };

            string[] officialServiceWords =
            {
                "bank",
                "official account",
                "account verification",
                "customer support",
                "security department"
            };

            if (freeEmailDomains.Contains(senderDomain) &&
                officialServiceWords.Any(word => fullMessage.Contains(word)))
            {
                score += 15;
                indicators.Add("Free email address used with official-service claims.");
            }

            // 5. Extract URLs from message
            MatchCollection urlMatches = Regex.Matches(
                content,
                @"(?:https?://|www\.)[^\s<>""']+",
                RegexOptions.IgnoreCase
            );

            if (urlMatches.Count > 0)
            {
                score += 10;
                indicators.Add("External link detected in the email.");
            }

            bool shortenerDetected = false;
            bool suspiciousUrlDetected = false;

            string[] shortenerDomains =
            {
                "bit.ly",
                "tinyurl.com",
                "t.co",
                "is.gd",
                "cutt.ly",
                "ow.ly"
            };

            foreach (Match match in urlMatches)
            {
                string rawUrl = match.Value.TrimEnd('.', ',', ')', ']', ';');

                if (rawUrl.StartsWith(
                    "www.",
                    StringComparison.OrdinalIgnoreCase))
                {
                    rawUrl = "https://" + rawUrl;
                }

                if (!Uri.TryCreate(rawUrl, UriKind.Absolute, out Uri uri))
                {
                    continue;
                }

                string host = uri.Host.ToLowerInvariant();

                if (shortenerDomains.Contains(host) && !shortenerDetected)
                {
                    score += 20;
                    shortenerDetected = true;

                    indicators.Add("URL shortening service detected.");
                }

                bool containsIpAddress = IPAddress.TryParse(host, out _);

                bool containsPunycode = host.Contains("xn--");

                bool excessiveHyphens = host.Count(c => c == '-') >= 3;

                string[] deceptiveWords =
                {
                    "secure-login",
                    "account-verify",
                    "password-reset",
                    "login-update"
                };

                bool deceptiveKeyword = deceptiveWords.Any(
                    word => host.Contains(word)
                );

                if ((containsIpAddress ||
                     containsPunycode ||
                     excessiveHyphens ||
                     deceptiveKeyword) &&
                    !suspiciousUrlDetected)
                {
                    score += 15;
                    suspiciousUrlDetected = true;

                    indicators.Add("Suspicious URL structure or domain pattern detected.");
                }
            }

            if (indicators.Count == 0)
            {
                indicators.Add("No common phishing indicators were detected.");
            }

            return Math.Min(score, 100);
        }

        // ==========================================
        // DISPLAY ANALYSIS RESULTS
        // ==========================================

        private void DisplayAnalysisResults(
            int riskScore,
            string securityStatus,
            Color statusColor,
            List<string> indicators)
        {
            lblRiskScoreValue.Text = riskScore + "/100";
            lblSecurityStatus.Text = securityStatus;

            lblRiskScoreValue.ForeColor = statusColor;
            lblSecurityStatus.ForeColor = statusColor;

            rtDetectedIndicators.Clear();

            foreach (string indicator in indicators)
            {
                rtDetectedIndicators.AppendText(
                    "• " + indicator + Environment.NewLine
                );
            }

            if (securityStatus == "High Risk")
            {
                lblAnalysisExplanation.Text =
                    "Several risk indicators were identified. Avoid interacting " +
                    "with links or sharing sensitive information.";
            }
            else if (securityStatus == "Suspicious")
            {
                lblAnalysisExplanation.Text =
                    "Some potentially suspicious characteristics were identified. " +
                    "Verify the sender through an independent channel.";
            }
            else
            {
                lblAnalysisExplanation.Text =
                    "No major indicators were detected by the current rules. " +
                    "This does not guarantee that the email is safe.";
            }
        }

        // ==========================================
        // SAVE EMAIL SCAN
        // ==========================================

        private void SaveEmailScan(
            string senderEmail,
            string subject,
            int riskScore,
            string securityStatus,
            List<string> indicators)
        {
            if (dashboard.UserID <= 0)
            {
                MessageBox.Show(
                    "The logged-in user could not be identified. " +
                    "The scan result was displayed but not saved.",
                    "Save Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO dbo.EmailScanHistory
                        (
                            UserID,
                            SenderEmail,
                            EmailSubject,
                            RiskScore,
                            SecurityStatus,
                            DetectedIndicators
                        )
                        VALUES
                        (
                            @UserID,
                            @SenderEmail,
                            @EmailSubject,
                            @RiskScore,
                            @SecurityStatus,
                            @DetectedIndicators
                        )";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@UserID", SqlDbType.Int
                        ).Value = dashboard.UserID;

                        command.Parameters.Add(
                            "@SenderEmail", SqlDbType.NVarChar, 320
                        ).Value = senderEmail;

                        command.Parameters.Add(
                            "@EmailSubject", SqlDbType.NVarChar, 500
                        ).Value = subject.Length > 500
                            ? subject.Substring(0, 500)
                            : subject;

                        command.Parameters.Add(
                            "@RiskScore", SqlDbType.Int
                        ).Value = riskScore;

                        command.Parameters.Add(
                            "@SecurityStatus", SqlDbType.NVarChar, 50
                        ).Value = securityStatus;

                        command.Parameters.Add(
                            "@DetectedIndicators", SqlDbType.NVarChar, -1
                        ).Value = string.Join(
                            Environment.NewLine,
                            indicators
                        );

                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The analysis was completed, but the result could not be saved.\n\n" +
                    ex.Message,
                    "Database Save Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        // ==========================================
        // LOAD EMAIL STATISTICS
        // ==========================================

        private void LoadEmailStatistics()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            COUNT(*) AS TotalEmails,
                            SUM(CASE WHEN SecurityStatus = 'Suspicious'
                                THEN 1 ELSE 0 END) AS SuspiciousEmails,
                            SUM(CASE WHEN SecurityStatus = 'High Risk'
                                THEN 1 ELSE 0 END) AS ThreatsDetected
                        FROM dbo.EmailScanHistory
                        WHERE UserID = @UserID";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@UserID", SqlDbType.Int
                        ).Value = dashboard.UserID;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                totalEmails = Convert.ToInt32(reader["TotalEmails"]);

                                suspiciousEmails = Convert.ToInt32(
                                    reader["SuspiciousEmails"] == DBNull.Value
                                        ? 0
                                        : reader["SuspiciousEmails"]
                                );

                                threatsDetected = Convert.ToInt32(
                                    reader["ThreatsDetected"] == DBNull.Value
                                        ? 0
                                        : reader["ThreatsDetected"]
                                );
                            }
                        }
                    }
                }

                lblEmailScannedValue.Text = totalEmails.ToString();
                lblSuspiciousEmailsValue.Text = suspiciousEmails.ToString();
                lblThreatDetectedValue.Text = threatsDetected.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load email statistics.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // LOAD RECENT EMAIL SCANS
        // ==========================================

        private void LoadRecentEmailScans()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT TOP 10
                            EmailSubject,
                            SenderEmail,
                            RiskScore,
                            SecurityStatus,
                            DetectedIndicators,
                            ScanDate
                        FROM dbo.EmailScanHistory
                        WHERE UserID = @UserID
                        ORDER BY ScanDate DESC";

                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@UserID", SqlDbType.Int
                        ).Value = dashboard.UserID;

                        using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                        {
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            dgvRecentEmailScans.Rows.Clear();

                            foreach (DataRow row in table.Rows)
                            {
                                string indicators =
                                    row["DetectedIndicators"] == DBNull.Value
                                        ? ""
                                        : row["DetectedIndicators"].ToString()
                                            .Replace(Environment.NewLine, "; ");

                                if (indicators.Length > 70)
                                {
                                    indicators = indicators.Substring(0, 67) + "...";
                                }

                                dgvRecentEmailScans.Rows.Add(
                                    row["EmailSubject"].ToString(),
                                    row["SenderEmail"].ToString(),
                                    row["RiskScore"].ToString() + "/100",
                                    row["SecurityStatus"].ToString(),
                                    indicators,
                                    Convert.ToDateTime(row["ScanDate"])
                                        .ToString("yyyy-MM-dd HH:mm")
                                );
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load recent email scans.\n\n" + ex.Message,
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

       

        private void lblSenderEmail_Click(object sender, EventArgs e)
        {
        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {
            // No custom painting is required.
        }
    }
}
