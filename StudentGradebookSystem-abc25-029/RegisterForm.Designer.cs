namespace StudentGradebookSystem_abc25_029
{
    partial class RegisterForm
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
            lblStaffID = new Label();
            lblEmail = new Label();
            lblPassword = new Label();
            lblFirstName = new Label();
            lblSurname = new Label();
            lblGender = new Label();
            lblCellNo = new Label();
            lblPosition = new Label();
            btnRegister = new Button();
            txtID = new TextBox();
            txtName = new TextBox();
            txtCell = new TextBox();
            txtEmail = new TextBox();
            txtPassword = new TextBox();
            chkShowPassword = new CheckBox();
            txtSurname = new TextBox();
            cmbGender = new ComboBox();
            cmbPosition = new ComboBox();
            SuspendLayout();
            // 
            // lblStaffID
            // 
            lblStaffID.AutoSize = true;
            lblStaffID.Location = new Point(40, 20);
            lblStaffID.Name = "lblStaffID";
            lblStaffID.Size = new Size(71, 25);
            lblStaffID.TabIndex = 0;
            lblStaffID.Text = "Staff ID";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(40, 62);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(40, 109);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(87, 25);
            lblPassword.TabIndex = 2;
            lblPassword.Text = "Password";
            // 
            // lblFirstName
            // 
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(40, 156);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Size = new Size(97, 25);
            lblFirstName.TabIndex = 3;
            lblFirstName.Text = "First Name";
            // 
            // lblSurname
            // 
            lblSurname.AutoSize = true;
            lblSurname.Location = new Point(40, 200);
            lblSurname.Name = "lblSurname";
            lblSurname.Size = new Size(82, 25);
            lblSurname.TabIndex = 4;
            lblSurname.Text = "Surname";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.Location = new Point(40, 245);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(69, 25);
            lblGender.TabIndex = 5;
            lblGender.Text = "Gender";
            // 
            // lblCellNo
            // 
            lblCellNo.AutoSize = true;
            lblCellNo.Location = new Point(40, 288);
            lblCellNo.Name = "lblCellNo";
            lblCellNo.Size = new Size(110, 25);
            lblCellNo.TabIndex = 6;
            lblCellNo.Text = "Cell Number";
            // 
            // lblPosition
            // 
            lblPosition.AutoSize = true;
            lblPosition.Location = new Point(40, 333);
            lblPosition.Name = "lblPosition";
            lblPosition.Size = new Size(75, 25);
            lblPosition.TabIndex = 7;
            lblPosition.Text = "Position";
            // 
            // btnRegister
            // 
            btnRegister.Location = new Point(40, 384);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(112, 47);
            btnRegister.TabIndex = 8;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // txtID
            // 
            txtID.Location = new Point(148, 14);
            txtID.Name = "txtID";
            txtID.Size = new Size(150, 31);
            txtID.TabIndex = 9;
            // 
            // txtName
            // 
            txtName.Location = new Point(148, 150);
            txtName.Name = "txtName";
            txtName.Size = new Size(150, 31);
            txtName.TabIndex = 10;
            // 
            // txtCell
            // 
            txtCell.Location = new Point(148, 282);
            txtCell.Name = "txtCell";
            txtCell.Size = new Size(150, 31);
            txtCell.TabIndex = 11;
            txtCell.KeyPress += txtCell_KeyPress;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(148, 56);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(150, 31);
            txtEmail.TabIndex = 12;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(148, 103);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(150, 31);
            txtPassword.TabIndex = 13;
            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.Location = new Point(310, 106);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new Size(162, 29);
            chkShowPassword.TabIndex = 17;
            chkShowPassword.Text = "Show Password";
            chkShowPassword.UseVisualStyleBackColor = true;
            // 
            // txtSurname
            // 
            txtSurname.Location = new Point(148, 194);
            txtSurname.Name = "txtSurname";
            txtSurname.Size = new Size(150, 31);
            txtSurname.TabIndex = 14;
            // 
            // cmbGender
            // 
            cmbGender.FormattingEnabled = true;
            cmbGender.Items.AddRange(new object[] { "Male", "Female" });
            cmbGender.Location = new Point(148, 237);
            cmbGender.Name = "cmbGender";
            cmbGender.Size = new Size(182, 33);
            cmbGender.TabIndex = 15;
            // 
            // cmbPosition
            // 
            cmbPosition.FormattingEnabled = true;
            cmbPosition.Items.AddRange(new object[] { "Admin", "Lecturer ", "Registrar", "Admin Assistant" });
            cmbPosition.Location = new Point(148, 325);
            cmbPosition.Name = "cmbPosition";
            cmbPosition.Size = new Size(182, 33);
            cmbPosition.TabIndex = 16;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(527, 443);
            Controls.Add(cmbPosition);
            Controls.Add(cmbGender);
            Controls.Add(txtSurname);
            Controls.Add(txtPassword);
            Controls.Add(chkShowPassword);
            Controls.Add(txtEmail);
            Controls.Add(txtCell);
            Controls.Add(txtName);
            Controls.Add(txtID);
            Controls.Add(btnRegister);
            Controls.Add(lblPosition);
            Controls.Add(lblCellNo);
            Controls.Add(lblGender);
            Controls.Add(lblSurname);
            Controls.Add(lblFirstName);
            Controls.Add(lblPassword);
            Controls.Add(lblEmail);
            Controls.Add(lblStaffID);
            Name = "RegisterForm";
            Text = "Register";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStaffID;
        private Label lblEmail;
        private Label lblPassword;
        private Label lblFirstName;
        private Label lblSurname;
        private Label lblGender;
        private Label lblCellNo;
        private Label lblPosition;
        private Button btnRegister;
        private TextBox txtID;
        private TextBox txtName;
            private TextBox txtCell;
            private CheckBox chkShowPassword;
        private TextBox txtEmail;
        private TextBox txtPassword;
        private TextBox txtSurname;
        private ComboBox cmbGender;
        private ComboBox cmbPosition;
    }
}