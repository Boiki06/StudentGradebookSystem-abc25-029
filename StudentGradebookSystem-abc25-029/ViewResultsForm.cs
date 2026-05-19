using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace StudentGradebookSystem_abc25_029
{
    public partial class ViewResultsForm : Form
    {
        public ViewResultsForm()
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

            // =============================================
            // DATAGRIDVIEW SETTINGS
            // =============================================
            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.ReadOnly = true;

            dataGridView1.AllowUserToAddRows = false;

            dataGridView1.AllowUserToDeleteRows = false;

            dataGridView1.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dataGridView1.MultiSelect = false;

            // =============================================
            // BUTTON DESIGN
            // =============================================
            btnLoadResults.BackColor = Color.RoyalBlue;
            btnLoadResults.ForeColor = Color.White;
            btnLoadResults.FlatStyle = FlatStyle.Flat;
            btnLoadResults.FlatAppearance.BorderSize = 0;
        }

        // =============================================
        // FORM LOAD
        // =============================================
        private void ViewResultsForm_Load(
            object sender,
            EventArgs e)
        {
            LoadResults();
        }

        // =============================================
        // LOAD BUTTON
        // =============================================
        private void btnLoadResults_Click(
            object sender,
            EventArgs e)
        {
            LoadResults();
        }

        // =============================================
        // LOAD RESULTS METHOD
        // =============================================
        private void LoadResults()
        {
            try
            {
                // CLEAR EXISTING ROWS
                dataGridView1.Rows.Clear();

                // CHECK IF FILE EXISTS
                if (!File.Exists(Session.MarksFilePath))
                {
                    MessageBox.Show(
                        "Marks file not found",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // READ FILE
                string[] lines =
                    File.ReadAllLines(Session.MarksFilePath);

                // CHECK IF FILE EMPTY
                if (lines.Length == 0)
                {
                    MessageBox.Show(
                        "No results found",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                int recordsLoaded = 0;

                // =============================================
                // PROCESS EACH LINE
                // =============================================
                foreach (string line in lines)
                {
                    // SKIP EMPTY LINES
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] data = line.Split('#');

                    // VALIDATE RECORD
                    if (data.Length < 7)
                        continue;

                    try
                    {
                        string studentID = data[0];
                        string module = data[1];
                        string test = data[2];
                        string assignment = data[3];
                        string exam = data[4];
                        string finalMark = data[5];
                        string grade = data[6];

                        // GET FULL NAME
                        string fullName =
                            GetStudentName(studentID);

                        // =============================================
                        // ADD TO GRID
                        // =============================================
                        dataGridView1.Rows.Add(
                            studentID,
                            fullName,
                            module,
                            test,
                            assignment,
                            exam,
                            finalMark,
                            grade
                        );

                        recordsLoaded++;
                    }
                    catch
                    {
                        continue;
                    }
                }

                // =============================================
                // RESULTS MESSAGE
                // =============================================
                if (recordsLoaded > 0)
                {
                    MessageBox.Show(
                        recordsLoaded +
                        " records loaded successfully",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show(
                        "No valid records found",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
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
        // GET STUDENT NAME
        // =============================================
        private string GetStudentName(
            string studentID)
        {
            try
            {
                // CHECK FILE
                if (!File.Exists(Session.StudentsFilePath))
                    return "Unknown";

                // READ FILE
                string[] lines =
                    File.ReadAllLines(Session.StudentsFilePath);

                foreach (string line in lines)
                {
                    // SKIP EMPTY LINES
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] data = line.Split('#');

                    // VALIDATE RECORD
                    if (data.Length < 3)
                        continue;

                    // FIND STUDENT
                    if (data[0] == studentID)
                    {
                        return data[1] + " " + data[2];
                    }
                }
            }
            catch
            {
                return "Unknown";
            }

            return "Unknown";
        }
    }
}