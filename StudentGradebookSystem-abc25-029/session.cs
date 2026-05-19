using System;
using System.IO;
using System.Windows.Forms;

namespace StudentGradebookSystem_abc25_029
{
    public static class Session
    {
        // =============================================
        // LOGGED IN USER DETAILS
        // =============================================
        public static string StaffID = "";
        public static string UserRole = "";
        public static string FullName = "";

        // =============================================
        // FILE PATHS
        // REPLACE THESE WITH YOUR ACTUAL FILE PATHS
        // =============================================

        public static string UsersFilePath =
            @"C:\Users\boiki\source\repos\StudentGradebookSystem-abc25-029\StudentGradebookSystem-abc25-029\users.txt";

        public static string StudentsFilePath =
            @"C:\Users\boiki\source\repos\StudentGradebookSystem-abc25-029\StudentGradebookSystem-abc25-029\students.txt";

        public static string MarksFilePath =
          @"C:\Users\boiki\source\repos\StudentGradebookSystem-abc25-029\StudentGradebookSystem-abc25-029\marks.txt";

        public static string AssessmentModelFilePath =
            @"C:\Users\boiki\source\repos\StudentGradebookSystem-abc25-029\StudentGradebookSystem-abc25-029\assessmentmodel.txt";

        public static string SettingsFilePath =
            @"C:\Users\boiki\source\repos\StudentGradebookSystem-abc25-029\StudentGradebookSystem-abc25-029\settings.txt";

        // =============================================
        // INITIALIZE FILES
        // =============================================
        public static void InitializeFiles()
        {
            try
            {
                // USERS FILE
                if (!File.Exists(UsersFilePath))
                {
                    File.Create(UsersFilePath).Dispose();
                }

                // STUDENTS FILE
                if (!File.Exists(StudentsFilePath))
                {
                    File.Create(StudentsFilePath).Dispose();
                }

                // MARKS FILE
                if (!File.Exists(MarksFilePath))
                {
                    File.Create(MarksFilePath).Dispose();
                }

                // ASSESSMENT MODEL FILE
                if (!File.Exists(AssessmentModelFilePath))
                {
                    File.WriteAllText(
                        AssessmentModelFilePath,
                        "20#30#30#40"
                    );
                }

                // SETTINGS FILE
                if (!File.Exists(SettingsFilePath))
                {
                    File.WriteAllLines(
                        SettingsFilePath,
                        new string[]
                        {
                            "0#34#Fail",
                            "35#39#Supp",
                            "40#59#Pass",
                            "60#69#Credit",
                            "70#79#Merit",
                            "80#100#Distinction"
                        }
                    );
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error Initializing Files: " + ex.Message,
                    "System Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // =============================================
        // CLEAR SESSION
        // =============================================
        public static void ClearSession()
        {
            StaffID = "";
            UserRole = "";
            FullName = "";
        }
    }
}