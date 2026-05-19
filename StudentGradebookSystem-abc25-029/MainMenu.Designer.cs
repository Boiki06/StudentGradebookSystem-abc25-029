namespace StudentGradebookSystem_abc25_029
{
    partial class MainMenu
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblRole = new Label();
            btnRegisterStaff = new Button();
            btnRegisterStudent = new Button();
            btnCaptureMarks = new Button();
            btnViewResults = new Button();
            btnStatistics = new Button();
            btnLogout = new Button();
            SuspendLayout();
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new Font("Segoe UI", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            lblRole.Location = new Point(35, 26);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(129, 25);
            lblRole.TabIndex = 0;
            lblRole.Text = "Logged in as: ";
            // 
            // btnRegisterStaff
            // 
            btnRegisterStaff.Location = new Point(24, 80);
            btnRegisterStaff.Name = "btnRegisterStaff";
            btnRegisterStaff.Size = new Size(179, 34);
            btnRegisterStaff.TabIndex = 3;
            btnRegisterStaff.Text = "Register Staff";
            btnRegisterStaff.UseVisualStyleBackColor = true;
            btnRegisterStaff.Click += btnRegisterStaff_Click;
            // 
            // btnRegisterStudent
            // 
            btnRegisterStudent.Location = new Point(241, 80);
            btnRegisterStudent.Name = "btnRegisterStudent";
            btnRegisterStudent.Size = new Size(179, 34);
            btnRegisterStudent.TabIndex = 4;
            btnRegisterStudent.Text = "Register Student";
            btnRegisterStudent.UseVisualStyleBackColor = true;
            btnRegisterStudent.Click += btnRegisterStudent_Click;
            // 
            // btnCaptureMarks
            // 
            btnCaptureMarks.Location = new Point(24, 139);
            btnCaptureMarks.Name = "btnCaptureMarks";
            btnCaptureMarks.Size = new Size(179, 34);
            btnCaptureMarks.TabIndex = 5;
            btnCaptureMarks.Text = "Capture Marks";
            btnCaptureMarks.UseVisualStyleBackColor = true;
            btnCaptureMarks.Click += btnCaptureMarks_Click;
            // 
            // btnViewResults
            // 
            btnViewResults.Location = new Point(241, 139);
            btnViewResults.Name = "btnViewResults";
            btnViewResults.Size = new Size(179, 34);
            btnViewResults.TabIndex = 6;
            btnViewResults.Text = "View Results";
            btnViewResults.UseVisualStyleBackColor = true;
            btnViewResults.Click += btnViewResults_Click;
            // 
            // btnStatistics
            // 
            btnStatistics.Location = new Point(24, 200);
            btnStatistics.Name = "btnStatistics";
            btnStatistics.Size = new Size(179, 34);
            btnStatistics.TabIndex = 7;
            btnStatistics.Text = "Statistics";
            btnStatistics.UseVisualStyleBackColor = true;
            btnStatistics.Click += btnStatistics_Click;
            // 
            // btnLogout
            // 
            btnLogout.Location = new Point(52, 262);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(112, 44);
            btnLogout.TabIndex = 8;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // MainMenu
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(444, 341);
            Controls.Add(btnLogout);
            Controls.Add(btnStatistics);
            Controls.Add(btnViewResults);
            Controls.Add(btnCaptureMarks);
            Controls.Add(btnRegisterStudent);
            Controls.Add(btnRegisterStaff);
            Controls.Add(lblRole);
            Name = "MainMenu";
            Text = "Main Menu";
            Load += MainMenu_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblRole;
        private Button btnRegisterStaff;
        private Button btnRegisterStudent;
        private Button btnCaptureMarks;
        private Button btnViewResults;
        private Button btnStatistics;
        private Button btnLogout;
    }
}