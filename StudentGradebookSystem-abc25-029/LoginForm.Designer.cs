namespace StudentGradebookSystem_abc25_029
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblEmail = new Label();
            lblPassword = new Label();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            chkShow = new CheckBox();
            btnOpenRegister = new Button();
            btnLogin = new Button();
            SuspendLayout();
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(25, 40);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(54, 25);
            lblEmail.TabIndex = 0;
            lblEmail.Text = "Email";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Location = new Point(25, 89);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(87, 25);
            lblPassword.TabIndex = 1;
            lblPassword.Text = "Password";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(119, 83);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(166, 31);
            txtPassword.TabIndex = 2;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(119, 34);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(166, 31);
            txtEmail.TabIndex = 3;
            // 
            // chkShow
            // 
            chkShow.AutoSize = true;
            chkShow.Location = new Point(25, 134);
            chkShow.Name = "chkShow";
            chkShow.Size = new Size(162, 29);
            chkShow.TabIndex = 4;
            chkShow.Text = "Show Password";
            chkShow.UseVisualStyleBackColor = true;
            chkShow.CheckedChanged += chkShow_CheckedChanged;
            // 
            // btnOpenRegister
            // 
            btnOpenRegister.Location = new Point(150, 189);
            btnOpenRegister.Name = "btnOpenRegister";
            btnOpenRegister.Size = new Size(118, 42);
            btnOpenRegister.TabIndex = 6;
            btnOpenRegister.Text = "Register";
            btnOpenRegister.UseVisualStyleBackColor = true;
            btnOpenRegister.Click += btnOpenRegister_Click;
            // 
            // btnLogin
            // 
            btnLogin.Location = new Point(25, 189);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(112, 42);
            btnLogin.TabIndex = 5;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(316, 275);
            Controls.Add(btnLogin);
            Controls.Add(btnOpenRegister);
            Controls.Add(chkShow);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(lblPassword);
            Controls.Add(lblEmail);
            Name = "LoginForm";
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblEmail;
        private Label lblPassword;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private CheckBox chkShow;
        private Button btnLogin;
        private Button btnOpenRegister;
    }
}
