using System;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace StudentGradebookSystem_abc25_029
{
    public partial class RegisterStudentsForm : Form
    {
        public RegisterStudentsForm()
        {
            InitializeComponent();

            // =============================================
            // PROFESSIONAL UI
            // =============================================
            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            btnRegisterStudent.BackColor =
                Color.RoyalBlue;

            btnRegisterStudent.ForeColor =
                Color.White;

            btnRegisterStudent.FlatStyle =
                FlatStyle.Flat;

            btnRegisterStudent.FlatAppearance.BorderSize = 0;
        }

        // =============================================
        // REGISTER BUTTON
        // =============================================
        private void btnRegisterStudent_Click(
            object sender,
            EventArgs e)
        {
            try
            {
                // VALIDATION
                if (string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtSurname.Text) ||
                    cmbGender.SelectedIndex == -1 ||
                    string.IsNullOrWhiteSpace(txtCellNo.Text) ||
                    string.IsNullOrWhiteSpace(txtProgram.Text) ||
                    string.IsNullOrWhiteSpace(txtLevel.Text) ||
                    cmbModule.SelectedIndex == -1)
                {
                    MessageBox.Show(
                        "Please fill in all fields",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // PHONE VALIDATION
                if (!Regex.IsMatch(
                    txtCellNo.Text,
                    @"^\d{8,}$"))
                {
                    MessageBox.Show(
                        "Phone number must contain at least 8 digits",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // LEVEL VALIDATION
                if (!Regex.IsMatch(
                    txtLevel.Text,
                    @"^\d+$"))
                {
                    MessageBox.Show(
                        "Level must be numeric",
                        "Validation Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                    return;
                }

                // CHECK IF STUDENT EXISTS
                if (StudentExists(txtStudentID.Text))
                {
                    MessageBox.Show(
                        "Student ID already exists",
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
                    txtStudentID.Text + "#" +
                    txtFirstName.Text + "#" +
                    txtSurname.Text + "#" +
                    cmbGender.Text + "#" +
                    dtpDOB.Value.ToShortDateString() + "#" +
                    txtCellNo.Text + "#" +
                    txtProgram.Text + "#" +
                    txtLevel.Text + "#" +
                    cmbModule.Text;

                // =============================================
                // SAVE TO FILE
                // =============================================
                File.AppendAllText(
                    Session.StudentsFilePath,
                    record + Environment.NewLine
                );

                MessageBox.Show(
                    "Student Registered Successfully!",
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
        // CHECK IF STUDENT EXISTS
        // =============================================
        private bool StudentExists(string studentID)
        {
            try
            {
                if (!File.Exists(Session.StudentsFilePath))
                    return false;

                string[] lines =
                    File.ReadAllLines(Session.StudentsFilePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] data = line.Split('#');

                    if (data.Length > 0)
                    {
                        if (data[0].Trim().ToLower() ==
                            studentID.Trim().ToLower())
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
            txtStudentID.Clear();
            txtFirstName.Clear();
            txtSurname.Clear();
            txtCellNo.Clear();
            txtProgram.Clear();
            txtLevel.Clear();

            cmbGender.SelectedIndex = -1;
            cmbModule.SelectedIndex = -1;

            dtpDOB.Value = DateTime.Now;

            txtStudentID.Focus();
        }

        // =============================================
        // PHONE NUMBER VALIDATION
        // =============================================
        private void txtCellNo_KeyPress(
            object sender,
            KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) &&
                !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        // designer event wired directly to txtCellNo_KeyPress above
    }
}