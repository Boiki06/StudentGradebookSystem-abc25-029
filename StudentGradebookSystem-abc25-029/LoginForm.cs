using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace StudentGradebookSystem_abc25_029
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            this.BackColor = Color.WhiteSmoke;
            this.Font = new Font("Segoe UI", 10);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            txtPassword.UseSystemPasswordChar = true;
            btnLogin.BackColor = Color.RoyalBlue;
            btnLogin.ForeColor = Color.White;
            btnLogin.FlatStyle = FlatStyle.Flat;

            btnOpenRegister.BackColor = Color.SeaGreen;
            btnOpenRegister.ForeColor = Color.White;
            btnOpenRegister.FlatStyle = FlatStyle.Flat;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtEmail.Text) ||
                    string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Please enter email and password");
                    return;
                }

                if (!File.Exists(Session.UsersFilePath))
                {
                    MessageBox.Show("Users file not found");
                    return;
                }

                bool found = false;
string[] lines = File.ReadAllLines(Session.UsersFilePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line))
                        continue;

                    string[] data = line.Split('#');

                    if (data.Length < 9)
                        continue;

                    if (txtEmail.Text.Trim().ToLower() ==
                        data[1].Trim().ToLower() &&
                        txtPassword.Text == data[2])
                    {
                        Session.StaffID = data[0];
                        Session.UserRole = data[7];
                        Session.FullName = data[3] + " " + data[4];

                        found = true;
                        break;
                    }
                }

                if (found)
                {
                    MessageBox.Show("Login Successful");
                   MainMenu menu = new MainMenu();
                    menu.Show();

                    this.Hide();

                    menu.FormClosed += (s, args) => this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid Login Details");
                    txtPassword.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void chkShow_CheckedChanged(object sender, EventArgs e)
        {

            txtPassword.UseSystemPasswordChar = !chkShow.Checked;
        }

        // designer event wired directly to chkShow_CheckedChanged above

        private void btnOpenRegister_Click(object sender, EventArgs e)
        {
            RegisterForm frm = new RegisterForm();
            frm.ShowDialog();
        }
    }
}
