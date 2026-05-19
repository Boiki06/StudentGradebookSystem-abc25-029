namespace StudentGradebookSystem_abc25_029
{
    partial class ViewResultsForm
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
            label1 = new Label();
            dataGridView1 = new DataGridView();
            colID = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colModule = new DataGridViewTextBoxColumn();
            colTest = new DataGridViewTextBoxColumn();
            colAssign = new DataGridViewTextBoxColumn();
            colExam = new DataGridViewTextBoxColumn();
            colMark = new DataGridViewTextBoxColumn();
            colGrade = new DataGridViewTextBoxColumn();
            btnLoadResults = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(0, 25);
            label1.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { colID, colName, colModule, colTest, colAssign, colExam, colMark, colGrade });
            dataGridView1.Location = new Point(8, 90);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 62;
            dataGridView1.Size = new Size(931, 208);
            dataGridView1.TabIndex = 1;
            // 
            // colID
            // 
            colID.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colID.HeaderText = "Student ID";
            colID.MinimumWidth = 8;
            colID.Name = "colID";
            colID.ReadOnly = true;
            // 
            // colName
            // 
            colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colName.HeaderText = "Full Name";
            colName.MinimumWidth = 8;
            colName.Name = "colName";
            colName.ReadOnly = true;
            // 
            // colModule
            // 
            colModule.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colModule.HeaderText = "Module";
            colModule.MinimumWidth = 8;
            colModule.Name = "colModule";
            colModule.ReadOnly = true;
            // 
            // colTest
            // 
            colTest.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colTest.HeaderText = "Test";
            colTest.MinimumWidth = 8;
            colTest.Name = "colTest";
            colTest.ReadOnly = true;
            // 
            // colAssign
            // 
            colAssign.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colAssign.HeaderText = "Assignment";
            colAssign.MinimumWidth = 8;
            colAssign.Name = "colAssign";
            colAssign.ReadOnly = true;
            // 
            // colExam
            // 
            colExam.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colExam.HeaderText = "Exam";
            colExam.MinimumWidth = 8;
            colExam.Name = "colExam";
            colExam.ReadOnly = true;
            // 
            // colMark
            // 
            colMark.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMark.HeaderText = "Final Mark";
            colMark.MinimumWidth = 8;
            colMark.Name = "colMark";
            colMark.ReadOnly = true;
            // 
            // colGrade
            // 
            colGrade.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colGrade.HeaderText = "Grade";
            colGrade.MinimumWidth = 8;
            colGrade.Name = "colGrade";
            colGrade.ReadOnly = true;
            // 
            // btnLoadResults
            // 
            btnLoadResults.Location = new Point(395, 34);
            btnLoadResults.Name = "btnLoadResults";
            btnLoadResults.Size = new Size(162, 34);
            btnLoadResults.TabIndex = 2;
            btnLoadResults.Text = "Load Results";
            btnLoadResults.UseVisualStyleBackColor = true;
            // 
            // ViewResultsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(951, 542);
            Controls.Add(btnLoadResults);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Name = "ViewResultsForm";
            Text = "View Results ";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn colID;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colModule;
        private DataGridViewTextBoxColumn colTest;
        private DataGridViewTextBoxColumn colAssign;
        private DataGridViewTextBoxColumn colExam;
        private DataGridViewTextBoxColumn colMark;
        private DataGridViewTextBoxColumn colGrade;
        private Button btnLoadResults;
    }
}