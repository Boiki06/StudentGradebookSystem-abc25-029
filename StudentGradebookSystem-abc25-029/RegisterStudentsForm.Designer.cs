namespace StudentGradebookSystem_abc25_029
{
    partial class RegisterStudentsForm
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
            components = new System.ComponentModel.Container();
            lblStudentID = new Label();
            txtSurname = new TextBox();
            txtFirstName = new TextBox();
            txtStudentID = new TextBox();
            txtProgram = new TextBox();
            txtCellNo = new TextBox();
            cmbGender = new ComboBox();
            dtpDOB = new DateTimePicker();
            cmbModule = new ComboBox();
            txtLevel = new TextBox();
            btnRegisterStudent = new Button();
            lblProgram = new Label();
            lblFirstName = new Label();
            imageList1 = new ImageList(components);
            lblLevel = new Label();
            lblCellNo = new Label();
            lblGender = new Label();
            lblDOB = new Label();
            lblModule = new Label();
            lblSurname = new Label();
            SuspendLayout();
            // 
            // lblStudentID
            // 
            lblStudentID.AutoSize = true;
            lblStudentID.Location = new Point(32, 18);
            lblStudentID.Name = "lblStudentID";
            lblStudentID.Size = new Size(96, 25);
            lblStudentID.TabIndex = 0;
            lblStudentID.Text = "Student ID";
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(155, 107);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(150, 31);
            txtSurname.TabIndex = 1;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(155, 59);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(150, 31);
            txtFirstName.TabIndex = 2;
            // 
            // txtStudentID
            // 
            txtStudentID.Location = new Point(155, 12);
            txtStudentID.Name = "txtStudentID";
            txtStudentID.Size = new Size(150, 31);
            txtStudentID.TabIndex = 3;
            // 
            // txtProgram
            // 
            txtProgram.Location = new Point(155, 296);
            txtProgram.Name = "txtProgram";
            txtProgram.Size = new Size(150, 31);
            txtProgram.TabIndex = 4;
            // 
            // txtCellNo
            // 
            txtCellNo.Location = new Point(155, 249);
            txtCellNo.Name = "txtCellNo";
            txtCellNo.Size = new Size(150, 31);
            txtCellNo.TabIndex = 5;
            txtCellNo.KeyPress += txtCellNo_KeyPress;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(155, 154);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(182, 33);
            cmbGender.TabIndex = 6;
            // 
            // dtpDOB
            // 
            dtpDOB.Location = new Point(155, 202);
            dtpDOB.Name = "dtpDOB";
            dtpDOB.Size = new Size(300, 31);
            dtpDOB.TabIndex = 7;
            // 
            // cmbModule
            // 
            cmbModule.FormattingEnabled = true;
            cmbModule.Items.AddRange(new object[] { "ABC104", "CSE103", "CSE105" });
            cmbModule.Location = new Point(155, 389);
            cmbModule.Name = "cmbModule";
            cmbModule.Size = new Size(182, 33);
            cmbModule.TabIndex = 8;
            // 
            // txtLevel
            // 
            txtLevel.Location = new Point(155, 343);
            txtLevel.Name = "txtLevel";
            txtLevel.Size = new Size(150, 31);
            txtLevel.TabIndex = 9;
            // 
            // btnRegisterStudent
            // 
            btnRegisterStudent.Location = new Point(72, 437);
            btnRegisterStudent.Name = "btnRegisterStudent";
            btnRegisterStudent.Size = new Size(186, 53);
            btnRegisterStudent.TabIndex = 10;
            btnRegisterStudent.Text = "Register Student";
            btnRegisterStudent.UseVisualStyleBackColor = true;
            // 
            // lblProgram
            // 
            lblProgram.AutoSize = true;
            lblProgram.Location = new Point(32, 302);
            lblProgram.Name = "lblProgram";
            lblProgram.Size = new Size(81, 25);
            lblProgram.TabIndex = 11;
            lblProgram.Text = "Program";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(32, 65);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 25);
            lblFirstName.TabIndex = 12;
            lblFirstName.Text = "First Name";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageSize = new Size(16, 16);
            imageList1.TransparentColor = Color.Transparent;
            // 
            // lblLevel
            // 
            lblLevel.AutoSize = true;
            lblLevel.Location = new Point(32, 349);
            lblLevel.Name = "lblLevel";
            lblLevel.Size = new Size(51, 25);
            lblLevel.TabIndex = 14;
            lblLevel.Text = "Level";
            // 
            // lblCellNo
            // 
            lblCellNo.AutoSize = true;
            lblCellNo.Location = new Point(32, 255);
            lblCellNo.Name = "lblCellNo";
            lblCellNo.Size = new Size(69, 25);
            lblCellNo.TabIndex = 15;
            lblCellNo.Text = "Cell No";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(32, 162);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(69, 25);
            lblGender.TabIndex = 16;
            lblGender.Text = "Gender";
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Location = new Point(32, 208);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(49, 25);
            lblDOB.TabIndex = 17;
            lblDOB.Text = "DOB";
            // 
            // lblModule
            // 
            lblModule.AutoSize = true;
            lblModule.Location = new Point(32, 397);
            lblModule.Name = "lblModule";
            lblModule.Size = new Size(73, 25);
            lblModule.TabIndex = 18;
            lblModule.Text = "Module";
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Location = new Point(32, 113);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(82, 25);
            lblSurname.TabIndex = 19;
            lblSurname.Text = "Surname";
            // 
            // RegisterStudentsForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(505, 502);
            Controls.Add(lblSurname);
            Controls.Add(lblModule);
            Controls.Add(lblDOB);
            Controls.Add(lblGender);
            Controls.Add(lblCellNo);
            Controls.Add(lblLevel);
            Controls.Add(lblFirstName);
            Controls.Add(lblProgram);
            Controls.Add(btnRegisterStudent);
            Controls.Add(txtLevel);
            Controls.Add(cmbModule);
            Controls.Add(dtpDOB);
            Controls.Add(cmbGender);
            Controls.Add(txtCellNo);
            Controls.Add(txtProgram);
            Controls.Add(txtStudentID);
            Controls.Add(txtFirstName);
            Controls.Add(txtSurname);
            Controls.Add(lblStudentID);
            Name = "RegisterStudentsForm";
            Text = "RegisterStudentsForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentID;
        private TextBox txtSurname;
        private TextBox txtFirstName;
        private TextBox txtStudentID;
        private TextBox txtProgram;
        private TextBox txtCellNo;
        private ComboBox cmbGender;
        private DateTimePicker dtpDOB;
        private ComboBox cmbModule;
        private TextBox txtLevel;
        private Button btnRegisterStudent;
        private Label lblProgram;
        private Label lblFirstName;
        private ImageList imageList1;
        private Label lblLevel;
        private Label lblCellNo;
        private Label lblGender;
        private Label lblDOB;
        private Label lblModule;
        private Label lblSurname;
    }
}