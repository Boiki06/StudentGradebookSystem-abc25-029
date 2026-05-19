using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using static System.Collections.Specialized.BitVector32;

namespace StudentGradebookSystem_abc25_029
{
    public partial class StatisticsForm : Form
    {
        public StatisticsForm()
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

            btnCalculate.BackColor = Color.RoyalBlue;
            btnCalculate.ForeColor = Color.White;
            btnCalculate.FlatStyle = FlatStyle.Flat;
            btnCalculate.FlatAppearance.BorderSize = 0;
        }

        // =============================================
        // CALCULATE STATISTICS
        // =============================================
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // CHECK IF MARKS FILE EXISTS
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

                // READ MARKS FILE
                string[] lines =
                    File.ReadAllLines(Session.MarksFilePath);

                // REMOVE EMPTY LINES
                lines = lines
                    .Where(x => !string.IsNullOrWhiteSpace(x))
                    .ToArray();

                // CHECK IF FILE HAS DATA
                if (lines.Length == 0)
                {
                    MessageBox.Show(
                        "No marks records found",
                        "Information",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    ClearLabels();
                    return;
                }

                int totalStudents = 0;
                int totalWritten = 0;
                int passed = 0;
                int failed = 0;

                string moduleCode = "";
                string moduleName = "";

                // =============================================
                // PROCESS EACH RECORD
                // =============================================
                foreach (string line in lines)
                {
                    string[] data = line.Split('#');

                    // VALIDATE RECORD
                    if (data.Length < 7)
                        continue;

                    try
                    {
                        moduleCode = data[1];

                        int finalMark =
                            Convert.ToInt32(data[5]);

                        totalWritten++;

                        if (finalMark >= 40)
                            passed++;
                        else
                            failed++;
                    }
                    catch
                    {
                        continue;
                    }
                }

                // =============================================
                // COUNT TOTAL STUDENTS
                // =============================================
                if (File.Exists(Session.StudentsFilePath))
                {
                    string[] studentLines =
                        File.ReadAllLines(Session.StudentsFilePath);

                    totalStudents = studentLines
                        .Where(x => !string.IsNullOrWhiteSpace(x))
                        .Count();
                }

                // =============================================
                // GET MODULE NAME
                // =============================================
                moduleName = GetModuleName(moduleCode);

                // =============================================
                // CALCULATE PERCENTAGES
                // =============================================
                double passRate = 0;
                double failRate = 0;

                if (totalWritten > 0)
                {
                    passRate =
                        (passed * 100.0) / totalWritten;

                    failRate =
                        (failed * 100.0) / totalWritten;
                }

                // =============================================
                // DISPLAY RESULTS
                // =============================================
                // map to designer control names
                lblModuleM.Text = moduleCode;
                lblModuleN.Text = moduleName;

                lblStudents.Text = totalStudents.ToString();
                lblWritten.Text = totalWritten.ToString();

                lblPassed.Text = passed.ToString();
                lblFailed.Text = failed.ToString();

                lblPass.Text = passRate.ToString("F2") + "%";
                lblFail.Text = failRate.ToString("F2") + "%";

                MessageBox.Show(
                    "Statistics Calculated Successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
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
        // GET MODULE NAME
        // =============================================
        private string GetModuleName(string moduleCode)
        {
            switch (moduleCode)
            {
                case "ABC104":
                    return "Programming with C#";

                case "CSE105":
                    return "Web and Multimedia Development";

                case "CSE103":
                    return "Systems Development";

                default:
                    return "Unknown Module";
            }
        }

        // =============================================
        // CLEAR LABELS
        // =============================================
        private void ClearLabels()
        {
            lblModuleM.Text = "N/A";
            lblModuleN.Text = "N/A";

            lblStudents.Text = "0";
            lblWritten.Text = "0";
            lblPassed.Text = "0";
            lblFailed.Text = "0";

            lblPass.Text = "0%";
            lblFail.Text = "0%";
        }
    }
}
