using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace StudentGradebookSystem_abc25_029
{
    public partial class CaptureMarksForm : Form
    {
        public CaptureMarksForm()
        {
            InitializeComponent();
            this.Load += CaptureMarksForm_Load;
        }

        private void CaptureMarksForm_Load(object? sender, EventArgs e)
        {
            // set defaults
            cmbModule.SelectedIndex = 0;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // validation
                if (string.IsNullOrWhiteSpace(txtStudentID.Text))
                {
                    MessageBox.Show("Enter student ID");
                    return;
                }

                if (!int.TryParse(txtTest.Text, out int test)) test = 0;
                if (!int.TryParse(txtAssignment.Text, out int assignment)) assignment = 0;
                if (!int.TryParse(txtFinal.Text, out int finalExam)) finalExam = 0;

                // read assessment model
                string[] model = File.ReadAllLines(Session.AssessmentModelFilePath);
                double wtTest = 0, wtAssign = 0, wtCourse = 0, wtFinal = 0;
                if (model.Length > 0)
                {
                    string[] parts = model[0].Split('#');
                    if (parts.Length >= 4)
                    {
                        double.TryParse(parts[0], out wtTest);
                        double.TryParse(parts[1], out wtAssign);
                        double.TryParse(parts[2], out wtCourse);
                        double.TryParse(parts[3], out wtFinal);
                    }
                }

                // compute module mark using weighted components (weights are percentages)
                double moduleMark = (test * wtTest / 100.0) + (assignment * wtAssign / 100.0) + (finalExam * wtFinal / 100.0);
                int moduleMarkRounded = (int)Math.Round(moduleMark);

                // compute grade using settings
                string grade = "Unknown";
                if (File.Exists(Session.SettingsFilePath))
                {
                    var lines = File.ReadAllLines(Session.SettingsFilePath);
                    foreach (var line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        var s = line.Split('#');
                        if (s.Length < 3) continue;
                        if (int.TryParse(s[0], out int from) && int.TryParse(s[1], out int to))
                        {
                            if (moduleMarkRounded >= from && moduleMarkRounded <= to)
                            {
                                grade = s[2];
                                break;
                            }
                        }
                    }
                }

                // save to marks file
                string record = string.Join('#', new string[] {
                    txtStudentID.Text.Trim(),
                    cmbModule.Text,
                    test.ToString(),
                    assignment.ToString(),
                    finalExam.ToString(),
                    moduleMarkRounded.ToString(),
                    grade,
                    DateTime.Now.ToString("dd/MM/yyyy"),
                    Session.StaffID
                });

                File.AppendAllText(Session.MarksFilePath, record + Environment.NewLine);

                MessageBox.Show("Marks saved.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}
