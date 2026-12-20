using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using phase_2.Data;
using System.IO;
using System.Data.SqlClient;
using phase_2.Models;
namespace phase_2
{
    public partial class Group12LoginForm : Form
    {
        public Group12LoginForm()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi;
            errorProvider1.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        }

        private void LblSubtitle_Click(object sender, EventArgs e)
        {

        }
        private void BtnLogin_Click(object sender, EventArgs e)
        {
            errorProvider1.Clear();
            bool isValid = true;

            // Username Validation
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                errorProvider1.SetError(txtUsername, "Please enter your username.");
                isValid = false;
            }

            // Password Validation
            if (string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                errorProvider1.SetError(txtPassword, "Please enter your password.");
                isValid = false;
            }

            // Role Validation
            if (cmbRole.SelectedIndex == -1)
            {
                errorProvider1.SetError(cmbRole, "Please select your role.");
                isValid = false;
            }

            if (!isValid)
                return;

            // Ensure the database file exists where the connection string expects it
            try
            {
                var dataDirObj = AppDomain.CurrentDomain.GetData("DataDirectory");
                string dataDir = dataDirObj != null ? dataDirObj.ToString() : AppDomain.CurrentDomain.BaseDirectory;
                string dbPath = Path.Combine(dataDir, "Group12PluggedInDB.mdf");

                if (!File.Exists(dbPath))
                {
                    MessageBox.Show($"Database file not found: {dbPath}\nMake sure the MDF is copied to the application's runtime folder.",
                        "Database Missing", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // ===== Use the real database =====
                Group12User loggedInUser;
                try
                {
                    loggedInUser = Group12DatabaseHelper.Login(
                        txtUsername.Text.Trim(),
                        txtPassword.Text.Trim()
                    );
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.ToString(),
                        "Database Connection Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    return;
                }

                // Check if user exists + role matches
                if (loggedInUser == null || loggedInUser.Role != cmbRole.Text)
                {
                    MessageBox.Show(
                        "Invalid username, password or role.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                // Login successful
                MessageBox.Show(
                    "Welcome " + loggedInUser.FullName + "!",
                    "Login Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // Open Dashboard and pass the user
                Group12DashboardForm dashboard = new Group12DashboardForm(loggedInUser);
                dashboard.Show();
                this.Hide();
                return;
            }
            catch (Exception outerEx)
            {
                MessageBox.Show(outerEx.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }
        private void BtnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnClear_Click(object sender, EventArgs e)
        {
            txtUsername.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;

            txtUsername.Focus();
        }

        private void BtnForgotPassword_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
             "Please contact the system administrator to reset your password.",
             "Forgot Password",
             MessageBoxButtons.OK,
             MessageBoxIcon.Information
    );
        }

        // Designer event handler stubs
        private void lblTitle_Click(object sender, EventArgs e) { }
        private void lblUsername_Click(object sender, EventArgs e) { }
        private void txtUsername_TextChanged(object sender, EventArgs e) { }
        private void lblPassword_Click(object sender, EventArgs e) { }
        private void txtPassword_TextChanged(object sender, EventArgs e) { }
        private void lblRole_Click(object sender, EventArgs e) { }
        private void cmbRole_SelectedIndexChanged(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void Group12LoginForm_Load(object sender, EventArgs e)
        {
            // populate roles if not already set in designer
            if (cmbRole.Items.Count == 0)
            {
                cmbRole.Items.AddRange(new object[] { "Admin", "Staff" });
            }
        }
  
    }
}
