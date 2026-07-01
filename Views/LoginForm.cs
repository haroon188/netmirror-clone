using System;
using System.Windows.Forms;
using NetMirrorWinForms.Data;

namespace NetMirrorWinForms.Views
{
    public partial class LoginForm : Form
    {
        private DatabaseService _db = new DatabaseService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textEmail.Text.Trim();
            string password = textPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all fields.", "Empty Fields", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_db.AuthenticateUser(username, password))
            {
                var mainForm = new ProfileSelectionForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            textPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void login_Load(object sender, EventArgs e)
        {
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            var reg = new RegistrationForm();
            reg.ShowDialog();
        }
    }
}
