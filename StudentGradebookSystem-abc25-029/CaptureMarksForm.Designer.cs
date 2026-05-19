namespace StudentGradebookSystem_abc25_029
{
    partial class CaptureMarksForm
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
            lblStudentID = new Label();
            txtStudentID = new TextBox();
            lblModule = new Label();
            cmbModule = new ComboBox();
            lblTest = new Label();
            txtTest = new TextBox();
            lblAssignment = new Label();
            txtAssignment = new TextBox();
            lblFinal = new Label();
            txtFinal = new TextBox();
            btnSave = new Button();
            SuspendLayout();
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Location = new Point(24, 24);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(96, 25);
            lblStudentID.TabIndex = 0;
            lblStudentID.Text = "Student ID";
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(160, 18);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(200, 31);
            txtStudentID.TabIndex = 1;
            // 
            // lblModule
            // 
            lblModule.AutoSize = true;
            lblModule.Location = new Point(24, 68);
            lblModule.Name = "lblModule";
            lblModule.Size = new Size(69, 25);
            lblModule.TabIndex = 2;
            lblModule.Text = "Module";
            // 
            // cmbModule
            // 
            cmbModule.FormattingEnabled = true;
            cmbModule.Items.AddRange(new object[] { "ABC104", "CSE103", "CSE105" });
            cmbModule.Location = new Point(160, 60);
            cmbModule.Name = "cmbModule";
            cmbModule.Size = new Size(200, 33);
            cmbModule.TabIndex = 3;
            // 
            // lblTest
            // 
            lblTest.AutoSize = true;
            lblTest.Location = new Point(24, 112);
            lblTest.Name = "lblTest";
            lblTest.Size = new Size(45, 25);
            lblTest.TabIndex = 4;
            lblTest.Text = "Test";
            // 
            // txtTest
            // 
            txtTest.Location = new Point(160, 106);
            txtTest.Name = "txtTest";
            txtTest.Size = new Size(100, 31);
            txtTest.TabIndex = 5;
            // 
            // lblAssignment
            // 
            lblAssignment.AutoSize = true;
            lblAssignment.Location = new Point(24, 156);
            lblAssignment.Name = "lblAssignment";
            lblAssignment.Size = new Size(106, 25);
            lblAssignment.TabIndex = 6;
            lblAssignment.Text = "Assignment";
            // 
            // txtAssignment
            // 
            txtAssignment.Location = new Point(160, 150);
            txtAssignment.Name = "txtAssignment";
            txtAssignment.Size = new Size(100, 31);
            txtAssignment.TabIndex = 7;
            // 
            // lblFinal
            // 
            lblFinal.AutoSize = true;
            lblFinal.Location = new Point(24, 200);
            lblFinal.Name = "lblFinal";
            lblFinal.Size = new Size(57, 25);
            lblFinal.TabIndex = 8;
            lblFinal.Text = "Final";
            // 
            // txtFinal
            // 
            txtFinal.Location = new Point(160, 194);
            txtFinal.Name = "txtFinal";
            txtFinal.Size = new Size(100, 31);
            txtFinal.TabIndex = 9;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(160, 242);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(112, 34);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save Marks";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += this.btnSave_Click;
            // 
            // CaptureMarksForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(400, 320);
            Controls.Add(btnSave);
            Controls.Add(txtFinal);
            Controls.Add(lblFinal);
            Controls.Add(txtAssignment);
            Controls.Add(lblAssignment);
            Controls.Add(txtTest);
            Controls.Add(lblTest);
            Controls.Add(cmbModule);
            Controls.Add(lblModule);
            Controls.Add(txtStudentID);
            Controls.Add(lblStudentID);
            Name = "CaptureMarksForm";
            Text = "Capture Marks";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentID;
        private TextBox txtStudentID;
        private Label lblModule;
        private ComboBox cmbModule;
        private Label lblTest;
        private TextBox txtTest;
        private Label lblAssignment;
        private TextBox txtAssignment;
        private Label lblFinal;
        private TextBox txtFinal;
        private Button btnSave;
    }
}
