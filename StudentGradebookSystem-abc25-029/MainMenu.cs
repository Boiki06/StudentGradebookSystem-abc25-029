using System;
using System.Drawing;
using System.Windows.Forms;

namespace StudentGradebookSystem_abc25_029
{
    public partial class MainMenu : Form
    {
        public MainMenu()
        {
            InitializeComponent();

            // =============================================
            // PROFESSIONAL UI DESIGN
            // =============================================
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            StyleButtons();
        }

        // =============================================
        // STYLE BUTTONS
        // =============================================
        private void StyleButtons()
        {
            Button[] buttons =
            {
                btnRegisterStaff,
                btnRegisterStudent,
                btnCaptureMarks,
                btnViewResults,
                btnStatistics,
                btnLogout
            };

            foreach (Button btn in buttons)
            {
                btn.BackColor = Color.RoyalBlue;
                btn.ForeColor = Color.White;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Height = 40;
                btn.Font = new Font(
                    "Segoe UI",
                    10,
                    FontStyle.Bold
                );
            }

            // LOGOUT BUTTON STYLE
            btnLogout.BackColor = Color.Crimson;
        }

        // =============================================
        // FORM LOAD
        // =============================================
        private void MainMenu_Load(
            object sender,
            EventArgs e)
        {
            lblRole.Text = $"Logged in as: {Session.UserRole}";

            ApplyPermissions();
        }

        // =============================================
        // APPLY ROLE PERMISSIONS
        // =============================================
        private void ApplyPermissions()
        {
            // DISABLE ALL FIRST
            btnRegisterStaff.Enabled = false;
            btnRegisterStudent.Enabled = false;
            btnCaptureMarks.Enabled = false;

            // ADMIN
            if (Session.UserRole == "Admin")
            {
                btnRegisterStaff.Enabled = true;
                btnRegisterStudent.Enabled = true;
                btnCaptureMarks.Enabled = true;
            }

            // REGISTRAR
            else if (Session.UserRole == "Registrar")
            {
                btnRegisterStudent.Enabled = true;
            }

            // LECTURER
            else if (Session.UserRole == "Lecturer")
            {
                btnCaptureMarks.Enabled = true;
            }

            // EVERYONE
            btnViewResults.Enabled = true;
            btnStatistics.Enabled = true;
        }

        // =============================================
        // REGISTER STAFF
        // =============================================
        private void btnRegisterStaff_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                RegisterForm frm =
                    new RegisterForm();

                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =============================================
        // REGISTER STUDENT
        // =============================================
        private void btnRegisterStudent_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                RegisterStudentsForm frm =
                    new RegisterStudentsForm();

                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =============================================
        // CAPTURE MARKS
        // =============================================
        private void btnCaptureMarks_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                CaptureMarksForm frm =
                    new CaptureMarksForm();

                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =============================================
        // VIEW RESULTS
        // =============================================
        private void btnViewResults_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                ViewResultsForm frm =
                    new ViewResultsForm();

                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =============================================
        // VIEW STATISTICS
        // =============================================
        private void btnStatistics_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                StatisticsForm frm =
                    new StatisticsForm();

                frm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =============================================
        // LOGOUT
        // =============================================
        private void btnLogout_Click(
            object sender,
            EventArgs e)
        {
            DialogResult result =
                MessageBox.Show(
                    "Are you sure you want to logout?",
                    "Confirm Logout",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

            if (result == DialogResult.Yes)
            {
                // CLEAR SESSION
                Session.ClearSession();

                // OPEN LOGIN FORM
                LoginForm login =
                    new LoginForm();

                login.Show();

                // CLOSE MAIN MENU
                this.Close();
            }
        }

        // =============================================
        // LABEL CLICK
        // =============================================
        private void lblRole_Click(
            object sender,
            EventArgs e)
        {

        }
    }
}