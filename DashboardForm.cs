
using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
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

        public int UserID
        {
            get { return userID; }
        }

        public DashboardForm(string userName)
        {
            InitializeComponent();

            pnlUserInfo.Visible = false;

            loggedInUsername = userName;

            InitializeScanStatistics();

            LoadUserProfile();

            // Load previously saved scans after retrieving UserID
            if (userID > 0)
            {
                LoadScanHistory();
            }
        }

        // Initialize dashboard statistics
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

        // Save a completed URL scan into SQL Server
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

            if (riskScore >= 60)
            {
                securityStatus = "High Risk";
            }
            else if (riskScore >= 30)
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
                            "@UserID",
                            SqlDbType.Int
                        ).Value = userID;

                        command.Parameters.Add(
                            "@ScannedURL",
                            SqlDbType.NVarChar,
                            2048
                        ).Value = scannedURL;

                        command.Parameters.Add(
                            "@RiskScore",
                            SqlDbType.Int
                        ).Value = riskScore;

                        command.Parameters.Add(
                            "@SecurityStatus",
                            SqlDbType.NVarChar,
                            50
                        ).Value = securityStatus;

                        command.ExecuteNonQuery();
                    }
                }

                // Refresh dashboard using saved database records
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

        // Load scan history and statistics from SQL Server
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
                            "@UserID",
                            SqlDbType.Int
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

                                // Calculate category statistics
                                if (riskScore >= 60)
                                {
                                    threatURLScans++;
                                }
                                else if (riskScore >= 30)
                                {
                                    suspiciousURLScans++;
                                }
                                else
                                {
                                    safeURLScans++;
                                }

                                // Display only the latest 10 records
                                if (dgvRecentScans.Columns.Count >= 4 &&
                                    dgvRecentScans.Rows.Count < 10)
                                {
                                    int rowIndex =
                                        dgvRecentScans.Rows.Add();

                                    DataGridViewRow row =
                                        dgvRecentScans.Rows[rowIndex];

                                    if (dgvRecentScans.Columns.Contains("colScanTarget"))
                                        row.Cells["colScanTarget"].Value = scannedURL;
                                    else
                                        row.Cells[0].Value = scannedURL;

                                    if (dgvRecentScans.Columns.Contains("colScanType"))
                                        row.Cells["colScanType"].Value = "URL Scan";
                                    else
                                        row.Cells[1].Value = "URL Scan";

                                    if (dgvRecentScans.Columns.Contains("colScanResult"))
                                        row.Cells["colScanResult"].Value = securityStatus;
                                    else
                                        row.Cells[2].Value = securityStatus;

                                    if (dgvRecentScans.Columns.Contains("colScanDate"))
                                        row.Cells["colScanDate"].Value =
                                            scanDate.ToString("dd MMM yyyy, hh:mm tt");
                                    else
                                        row.Cells[3].Value =
                                            scanDate.ToString("dd MMM yyyy, hh:mm tt");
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

        // Update dashboard cards and scan activity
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
                    "Unable to load profile information.\n\n" + ex.Message,
                    "SecureShield",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
        }

        private void pnlProfile_Click(object sender, EventArgs e)
        {
            pnlUserInfo.Visible = !pnlUserInfo.Visible;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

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

        private void btnCancelProfile_Click(object sender, EventArgs e)
        {
            LoadUserProfile();

            txtProfilePassword.Clear();

            pnlUserInfo.Visible = false;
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

        private void btnURLScanner_Click(object sender, EventArgs e)
        {
            URLScannerForm scannerForm = new URLScannerForm(this);

            this.Hide();

            scannerForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
        }

        private void lblScanActivityData_Click(object sender, EventArgs e)
        {
        }
    }
}
