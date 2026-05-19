using System;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace StudentGradebookSystem_abc25_029
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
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

            btnRegister.BackColor = Color.RoyalBlue;
            btnRegister.ForeColor = Color.White;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.FlatAppearance.BorderSize = 0;

            txtPassword.UseSystemPasswordChar = true;
        }

        // =============================================
        // REGISTER BUTTON
        // =============================================
        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // VALIDATION
                if (string.IsNullOrWhiteSpace(txtID.Text) ||
                    string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text) ||
                    string.IsNullOrWhiteSpace(txtName.Text) ||
                    string.IsNullOrWhiteSpace(txtSurname.Text) ||
                    cmbGender.SelectedIndex == -1 ||
                    string.IsNullOrWhiteSpace(txtCell.Text) ||
                    cmbPosition.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Please fill in all fields",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // EMAIL VALIDATION
                if (!Regex.IsMatch(
                    txtEmail.Text,
                    @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                {
                    MessageBox.Show(
                        "Please enter a valid email address",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // PHONE VALIDATION
                if (!Regex.IsMatch(txtCell.Text, @"^\d{8,}$"))
                {
                    MessageBox.Show(
                        "Phone number must contain at least 8 digits",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // CHECK IF USER EXISTS
                if (UserExists(txtEmail.Text))
                {
                    MessageBox.Show(
                        "User already exists in the system",
                        "Duplicate Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // =============================================
                // CREATE RECORD
                // =============================================
                string record =
                    txtID.Text + "#" +
                    txtEmail.Text + "#" +
                    txtPassword.Text + "#" +
                    txtName.Text + "#" +
                    txtSurname.Text + "#" +
                    cmbGender.Text + "#" +
                    txtCell.Text + "#" +
                    cmbPosition.Text + "#" +
                    DateTime.Now.ToString("dd/MM/yyyy");

                // =============================================
                // SAVE TO FILE
                // =============================================
                File.AppendAllText(
                    Session.UsersFilePath,
                    record + Environment.NewLine
                );

                MessageBox.Show(
                    "Staff Registered Successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                // CLEAR FIELDS
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =============================================
        // CHECK IF USER EXISTS
        // =============================================
        private bool UserExists(string email)
        {
            try
            {
                if (!File.Exists(Session.UsersFilePath))
                    return false;

                string[] lines =
                    File.ReadAllLines(Session.UsersFilePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] data = line.Split('#');

                    if (data.Length > 1)
                    {
                        if (data[1].Trim().ToLower() ==
                            email.Trim().ToLower())
                        {
                            return true;
                        }
                    }
                }
            }
            catch
            {
                return false;
            }

            return false;
        }

        // =============================================
        // CLEAR FIELDS
        // =============================================
        private void ClearFields()
        {
            txtID.Clear();
            txtEmail.Clear();
            txtPassword.Clear();
            txtName.Clear();
            txtSurname.Clear();
            txtCell.Clear();

            cmbGender.SelectedIndex = -1;
            cmbPosition.SelectedIndex = -1;

            txtID.Focus();
        }

        // =============================================
        // SHOW PASSWORD
        // =============================================
        private void chkShowPassword_CheckedChanged(
            object sender,
            EventArgs e)
        {
            // Safely toggle password visibility if controls exist
            if (txtPassword != null && chkShowPassword != null)
            {
                txtPassword.UseSystemPasswordChar =
                    !chkShowPassword.Checked;
            }
        }

        // =============================================
        // ALLOW ONLY NUMBERS FOR PHONE
        // =============================================
        private void txtCell_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            // Allow digits, control chars (like backspace), and common phone symbols
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar) &&
                e.KeyChar != '+' &&
                e.KeyChar != '-' &&
                e.KeyChar != ' ' &&
                e.KeyChar != '(' &&
                e.KeyChar != ')')
            {
                e.Handled = true;
            }
        }

        // expose for designer wiring
        private void txtCell_KeyPress_Expose(object sender, KeyPressEventArgs e) => txtCell_KeyPress(sender, e);
    }
}