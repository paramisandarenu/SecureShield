
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Windows.Forms;

namespace SecureShield
{
    public partial class DashboardForm : Form
    {
        private string loggedInUsername;
        private int userID;

        // URL scan statistics
        private int totalURLScans = 0;
        private int safeURLScans = 0;
        private int suspiciousURLScans = 0;
        private int threatURLScans = 0;
        private int totalRiskScore = 0;

        private const int SafeThreshold = 30;
        private const int ThreatThreshold = 60;

        public int UserID
        {
            get { return userID; }
        }

        public DashboardForm(string userName)
        {
            InitializeComponent();
            btnEmailScanner.Click += btnEmailScanner_Click;

            pnlUserInfo.Visible = false;

            loggedInUsername = userName;

            // Connect buttons that do not have Designer events
            btnQuickScan.Click += btnQuickScan_Click;

            InitializeScanStatistics();

            LoadUserProfile();

            if (userID > 0)
            {
                LoadScanHistory();
            }
        }

        // ==========================================
        // INITIALIZE DASHBOARD STATISTICS
        // ==========================================

        private void InitializeScanStatistics()
        {
            totalURLScans = 0;
            safeURLScans = 0;
            suspiciousURLScans = 0;
            threatURLScans = 0;
            totalRiskScore = 0;

            lblTotalScansValue.Text = "0";
            lblThreatsValue.Text = "0";
            lblSafeURLsValue.Text = "0";
            lblRiskScoreValue.Text = "0/100";

            lblSafeCount.Text = "🟢 Safe: 0";
            lblSuspiciousCount.Text = "🟡 Suspicious: 0";
            lblThreatCount.Text = "🔴 Threats: 0";

            lblScanActivityData.Text = "No scan activity yet.";

            dgvRecentScans.Rows.Clear();
        }

        // ==========================================
        // SAVE URL SCAN TO DATABASE
        // ==========================================

        public void RegisterURLScan(string scannedURL, int riskScore)
        {
            if (userID <= 0)
            {
                MessageBox.Show(
                    "Unable to save the scan because the logged-in user could not be identified.",
                    "SecureShield",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                return;
            }

            string securityStatus;

            if (riskScore >= ThreatThreshold)
            {
                securityStatus = "High Risk";
            }
            else if (riskScore >= SafeThreshold)
            {
                securityStatus = "Suspicious";
            }
            else
            {
                securityStatus = "No Major Indicators Detected";
            }

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        INSERT INTO dbo.URLScanHistory
                        (
                            UserID,
                            ScannedURL,
                            RiskScore,
                            SecurityStatus
                        )
                        VALUES
                        (
                            @UserID,
                            @ScannedURL,
                            @RiskScore,
                            @SecurityStatus
                        )";

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@UserID", SqlDbType.Int
                        ).Value = userID;

                        command.Parameters.Add(
                            "@ScannedURL", SqlDbType.NVarChar, 2048
                        ).Value = scannedURL;

                        command.Parameters.Add(
                            "@RiskScore", SqlDbType.Int
                        ).Value = riskScore;

                        command.Parameters.Add(
                            "@SecurityStatus", SqlDbType.NVarChar, 50
                        ).Value = securityStatus;

                        command.ExecuteNonQuery();
                    }
                }

                // Refresh Dashboard from saved records
                LoadScanHistory();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "The URL was analysed, but its scan history could not be saved.\n\n" +
                    ex.Message,
                    "Scan History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // LOAD SCAN HISTORY FROM DATABASE
        // ==========================================

        private void LoadScanHistory()
        {
            try
            {
                totalURLScans = 0;
                safeURLScans = 0;
                suspiciousURLScans = 0;
                threatURLScans = 0;
                totalRiskScore = 0;

                dgvRecentScans.Rows.Clear();

                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT
                            ScannedURL,
                            RiskScore,
                            SecurityStatus,
                            ScanDate
                        FROM dbo.URLScanHistory
                        WHERE UserID = @UserID
                        ORDER BY ScanDate DESC, ScanID DESC";

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        command.Parameters.Add(
                            "@UserID", SqlDbType.Int
                        ).Value = userID;

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string scannedURL =
                                    reader["ScannedURL"].ToString();

                                int riskScore =
                                    Convert.ToInt32(reader["RiskScore"]);

                                string securityStatus =
                                    reader["SecurityStatus"].ToString();

                                DateTime scanDate =
                                    Convert.ToDateTime(reader["ScanDate"]);

                                totalURLScans++;
                                totalRiskScore += riskScore;

                                if (riskScore >= ThreatThreshold)
                                {
                                    threatURLScans++;
                                }
                                else if (riskScore >= SafeThreshold)
                                {
                                    suspiciousURLScans++;
                                }
                                else
                                {
                                    safeURLScans++;
                                }

                                // Display latest 10 scans
                                if (dgvRecentScans.Columns.Count >= 4 &&
                                    dgvRecentScans.Rows.Count < 10)
                                {
                                    int rowIndex =
                                        dgvRecentScans.Rows.Add();

                                    DataGridViewRow row =
                                        dgvRecentScans.Rows[rowIndex];

                                    row.Cells["colScanTarget"].Value =
                                        scannedURL;

                                    row.Cells["colScanType"].Value =
                                        "URL Scan";

                                    row.Cells["colScanResult"].Value =
                                        securityStatus;

                                    row.Cells["colScanDate"].Value =
                                        scanDate.ToString(
                                            "dd MMM yyyy, hh:mm tt"
                                        );
                                }
                            }
                        }
                    }
                }

                UpdateDashboardStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load URL scan history.\n\n" + ex.Message,
                    "Scan History Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // UPDATE DASHBOARD STATISTICS
        // ==========================================

        private void UpdateDashboardStatistics()
        {
            lblTotalScansValue.Text =
                totalURLScans.ToString();

            lblThreatsValue.Text =
                threatURLScans.ToString();

            lblSafeURLsValue.Text =
                safeURLScans.ToString();

            int averageRiskScore = 0;

            if (totalURLScans > 0)
            {
                averageRiskScore = (int)Math.Round(
                    totalRiskScore / (double)totalURLScans
                );
            }

            lblRiskScoreValue.Text =
                averageRiskScore + "/100";

            lblSafeCount.Text =
                "🟢 Safe: " + safeURLScans;

            lblSuspiciousCount.Text =
                "🟡 Suspicious: " + suspiciousURLScans;

            lblThreatCount.Text =
                "🔴 Threats: " + threatURLScans;

            if (totalURLScans == 0)
            {
                lblScanActivityData.Text =
                    "No scan activity yet.";
            }
            else
            {
                lblScanActivityData.Text =
                    "Total Scans: " + totalURLScans +
                    "   |   Safe: " + safeURLScans +
                    "   |   Suspicious: " + suspiciousURLScans +
                    "   |   Threats: " + threatURLScans;
            }
        }

        // ==========================================
        // QUICK SCAN BUTTON
        // ==========================================

        private void btnQuickScan_Click(object sender, EventArgs e)
        {
            string enteredURL = txtQuickScanUrl.Text.Trim();

            if (string.IsNullOrWhiteSpace(enteredURL))
            {
                MessageBox.Show(
                    "Please enter a URL to scan.",
                    "Quick Scan",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtQuickScanUrl.Focus();
                return;
            }

            if (!IsValidQuickScanURL(enteredURL))
            {
                MessageBox.Show(
                    "Please enter a valid HTTP or HTTPS website address.\n\n" +
                    "Example: https://example.com",
                    "Invalid URL",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtQuickScanUrl.Focus();
                return;
            }

            try
            {
                btnQuickScan.Enabled = false;
                btnQuickScan.Text = "Scanning...";

                // Use the same three analysis categories
                var structureResult =
                    AnalyzeURLStructure(enteredURL);

                var domainResult =
                    AnalyzeDomainIndicators(enteredURL);

                var phishingResult =
                    AnalyzePhishingIndicators(enteredURL);

                int riskScore = (int)Math.Round(
                    (structureResult.RiskScore +
                     domainResult.RiskScore +
                     phishingResult.RiskScore) / 3.0
                );

                string securityStatus;

                if (riskScore >= ThreatThreshold)
                {
                    securityStatus = "High Risk";
                }
                else if (riskScore >= SafeThreshold)
                {
                    securityStatus = "Suspicious";
                }
                else
                {
                    securityStatus = "No Major Indicators Detected";
                }

                // Save the scan and refresh Dashboard
                RegisterURLScan(enteredURL, riskScore);

                // Display result
                string explanation =
                    "URL: " + enteredURL +
                    "\n\nRisk Score: " + riskScore + "/100" +
                    "\nSecurity Status: " + securityStatus +
                    "\n\nURL Structure: " +
                    structureResult.Details +
                    "\n\nDomain Analysis: " +
                    domainResult.Details +
                    "\n\nPhishing Analysis: " +
                    phishingResult.Details +
                    "\n\nNote: This is a heuristic analysis, not a guarantee that a website is safe.";

                MessageBox.Show(
                    explanation,
                    "Quick Scan Result",
                    MessageBoxButtons.OK,
                    riskScore >= ThreatThreshold
                        ? MessageBoxIcon.Error
                        : riskScore >= SafeThreshold
                            ? MessageBoxIcon.Warning
                            : MessageBoxIcon.Information
                );

                txtQuickScanUrl.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred during Quick Scan.\n\n" +
                    ex.Message,
                    "Quick Scan Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            finally
            {
                btnQuickScan.Enabled = true;
                btnQuickScan.Text = "Scan URL";
            }
        }

        // ==========================================
        // QUICK SCAN URL VALIDATION
        // ==========================================

        private bool IsValidQuickScanURL(string url)
        {
            if (!Uri.TryCreate(
                url,
                UriKind.Absolute,
                out Uri uri))
            {
                return false;
            }

            if (uri.Scheme != Uri.UriSchemeHttp &&
                uri.Scheme != Uri.UriSchemeHttps)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(uri.Host) ||
                !uri.Host.Contains("."))
            {
                return false;
            }

            return true;
        }

        // ==========================================
        // 1. URL STRUCTURE ANALYSIS
        // ==========================================

        private (int RiskScore, string Details)
            AnalyzeURLStructure(string url)
        {
            int riskScore = 0;
            List<string> findings = new List<string>();

            Uri uri = new Uri(url);

            if (url.Length > 100)
            {
                riskScore += 15;
                findings.Add("Unusually long URL");
            }

            if (IPAddress.TryParse(uri.Host, out _))
            {
                riskScore += 25;
                findings.Add("IP address used instead of a domain name");
            }

            string[] domainParts = uri.Host.Split('.');

            if (domainParts.Length > 3)
            {
                riskScore += 15;
                findings.Add("Excessive subdomains");
            }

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

            if (uri.Host.Count(c => c == '-') >= 3)
            {
                riskScore += 15;
                findings.Add("Multiple hyphens in domain name");
            }

            riskScore = Math.Min(riskScore, 100);

            string details = findings.Count == 0
                ? "No suspicious URL structure indicators detected."
                : string.Join(", ", findings);

            return (riskScore, details);
        }

        // ==========================================
        // 2. DOMAIN INDICATOR ANALYSIS
        // ==========================================

        private (int RiskScore, string Details)
            AnalyzeDomainIndicators(string url)
        {
            int riskScore = 0;
            List<string> findings = new List<string>();

            Uri uri = new Uri(url);
            string host = uri.Host.ToLowerInvariant();

            if (IPAddress.TryParse(host, out _))
            {
                riskScore += 25;
                findings.Add("Domain uses an IP address");
            }

            string[] domainParts = host.Split('.');

            if (domainParts.Length > 3)
            {
                riskScore += 15;
                findings.Add("Domain contains multiple subdomains");
            }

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
                        keyword
                    );
                }
            }

            if (host.Count(c => c == '-') >= 3)
            {
                riskScore += 15;
                findings.Add("Domain contains multiple hyphens");
            }

            riskScore = Math.Min(riskScore, 100);

            string details = findings.Count == 0
                ? "No suspicious domain indicators detected."
                : string.Join(", ", findings.Distinct());

            return (riskScore, details);
        }

        // ==========================================
        // 3. PHISHING INDICATOR ANALYSIS
        // ==========================================

        private (int RiskScore, string Details)
            AnalyzePhishingIndicators(string url)
        {
            int riskScore = 0;
            List<string> findings = new List<string>();

            Uri uri = new Uri(url);

            string host = uri.Host.ToLowerInvariant();
            string fullURL = url.ToLowerInvariant();

            if (url.Contains("@"))
            {
                riskScore += 20;
                findings.Add("Contains a potentially misleading @ symbol");
            }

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
                findings.Add("Uses a URL shortening service");
            }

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
                        keyword
                    );
                }
            }

            if (IPAddress.TryParse(host, out _))
            {
                riskScore += 25;
                findings.Add("Uses an IP address instead of a domain name");
            }

            riskScore = Math.Min(riskScore, 100);

            string details = findings.Count == 0
                ? "No common phishing indicators detected."
                : string.Join(", ", findings.Distinct());

            return (riskScore, details);
        }

        // ==========================================
        // LOAD USER PROFILE
        // ==========================================

        private void LoadUserProfile()
        {
            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    string query = @"
                        SELECT UserID, FullName, Username, Email, CreatedAt
                        FROM Users
                        WHERE Username = @Username";

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@Username",
                            loggedInUsername
                        );

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                userID = Convert.ToInt32(reader["UserID"]);

                                string fullName =
                                    reader["FullName"].ToString();

                                string username =
                                    reader["Username"].ToString();

                                string email =
                                    reader["Email"].ToString();

                                lblUserName.Text = fullName;
                                lblProfileName.Text = fullName;

                                txtProfileFullName.Text = fullName;
                                txtProfileUsername.Text = username;
                                txtProfileEmail.Text = email;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to load profile information.\n\n" +
                    ex.Message,
                    "SecureShield",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // LOGOUT
        // ==========================================

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to log out?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                LoginForm loginForm = new LoginForm();

                loginForm.Show();

                this.Close();
            }
        }

        // ==========================================
        // PROFILE PANEL
        // ==========================================

        private void pnlProfile_Click(object sender, EventArgs e)
        {
            pnlUserInfo.Visible = !pnlUserInfo.Visible;
        }

        // ==========================================
        // SAVE PROFILE
        // ==========================================

        private void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string fullName = txtProfileFullName.Text.Trim();
            string username = txtProfileUsername.Text.Trim();
            string email = txtProfileEmail.Text.Trim();

            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtProfilePassword.Text;
            string confirmPassword = txtConfirmNewPassword.Text;

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show(
                    "Please fill in all required fields.",
                    "SecureShield",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            bool changingPassword =
                !string.IsNullOrWhiteSpace(currentPassword) ||
                !string.IsNullOrWhiteSpace(newPassword) ||
                !string.IsNullOrWhiteSpace(confirmPassword);

            try
            {
                using (SqlConnection connection = DatabaseHelper.GetConnection())
                {
                    connection.Open();

                    if (changingPassword)
                    {
                        if (string.IsNullOrWhiteSpace(currentPassword) ||
                            string.IsNullOrWhiteSpace(newPassword) ||
                            string.IsNullOrWhiteSpace(confirmPassword))
                        {
                            MessageBox.Show(
                                "Please complete all password fields.",
                                "SecureShield",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return;
                        }

                        if (newPassword != confirmPassword)
                        {
                            MessageBox.Show(
                                "New password and confirmation password do not match.",
                                "SecureShield",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning
                            );

                            return;
                        }

                        string passwordQuery = @"
                            SELECT PasswordHash
                            FROM Users
                            WHERE UserID = @UserID";

                        using (SqlCommand passwordCommand =
                               new SqlCommand(passwordQuery, connection))
                        {
                            passwordCommand.Parameters.AddWithValue(
                                "@UserID",
                                userID
                            );

                            object result =
                                passwordCommand.ExecuteScalar();

                            if (result == null)
                            {
                                MessageBox.Show(
                                    "User account could not be found.",
                                    "SecureShield",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );

                                return;
                            }

                            string storedHash = result.ToString();

                            if (!PasswordHasher.VerifyPassword(
                                currentPassword,
                                storedHash))
                            {
                                MessageBox.Show(
                                    "Current password is incorrect.",
                                    "SecureShield",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );

                                return;
                            }
                        }
                    }

                    string query;

                    if (changingPassword)
                    {
                        query = @"
                            UPDATE Users
                            SET FullName = @FullName,
                                Username = @Username,
                                Email = @Email,
                                PasswordHash = @PasswordHash
                            WHERE UserID = @UserID";
                    }
                    else
                    {
                        query = @"
                            UPDATE Users
                            SET FullName = @FullName,
                                Username = @Username,
                                Email = @Email
                            WHERE UserID = @UserID";
                    }

                    using (SqlCommand command =
                           new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue(
                            "@FullName", fullName);

                        command.Parameters.AddWithValue(
                            "@Username", username);

                        command.Parameters.AddWithValue(
                            "@Email", email);

                        command.Parameters.AddWithValue(
                            "@UserID", userID);

                        if (changingPassword)
                        {
                            string hashedPassword =
                                PasswordHasher.HashPassword(newPassword);

                            command.Parameters.AddWithValue(
                                "@PasswordHash",
                                hashedPassword
                            );
                        }

                        command.ExecuteNonQuery();
                    }
                }

                loggedInUsername = username;

                lblUserName.Text = fullName;
                lblProfileName.Text = fullName;

                txtCurrentPassword.Clear();
                txtProfilePassword.Clear();
                txtConfirmNewPassword.Clear();

                MessageBox.Show(
                    "Profile updated successfully!",
                    "SecureShield",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                pnlUserInfo.Visible = false;
            }
            catch (SqlException ex) when (
                ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(
                    "Username or email already exists.",
                    "Update Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Unable to update profile.\n\n" + ex.Message,
                    "SecureShield",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // ==========================================
        // CANCEL PROFILE EDITING
        // ==========================================

        private void btnCancelProfile_Click(object sender, EventArgs e)
        {
            LoadUserProfile();

            txtProfilePassword.Clear();
            txtCurrentPassword.Clear();
            txtConfirmNewPassword.Clear();

            pnlUserInfo.Visible = false;
        }

        // ==========================================
        // URL SCANNER NAVIGATION
        // ==========================================

        private void btnURLScanner_Click(object sender, EventArgs e)
        {
            URLScannerForm scannerForm = new URLScannerForm(this);

            this.Hide();

            scannerForm.Show();
        }

        // ==========================================
        // EMAIL SCANNER NAVIGATION
        // ==========================================
        private void btnEmailScanner_Click(object sender, EventArgs e)
        {
            EmailScannerForm emailScannerForm = new EmailScannerForm(this);

            this.Hide();

            emailScannerForm.Show();
        }

        // ==========================================
        // EXISTING DESIGNER EVENT HANDLERS
        // ==========================================

        private void button4_Click(object sender, EventArgs e)
        {
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            LoadScanHistory();
            pnlUserInfo.Visible = false;
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }

        private void pnlUserInfo_Paint(object sender, PaintEventArgs e)
        {
        }

        private void lblProfileTitle_Click(object sender, EventArgs e)
        {
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
        }

        private void pnlScanActivity_Paint(object sender, PaintEventArgs e)
        {
        }

        private void panel1_Paint_1(object sender, PaintEventArgs e)
        {
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void panel1_Paint_2(object sender, PaintEventArgs e)
        {
        }

        private void lblRecentScansTitle_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void lblScanActivityData_Click(object sender, EventArgs e)
        {
        }
    }
}
