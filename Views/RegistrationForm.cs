using System;
using System.Windows.Forms;
using NetMirrorWinForms.Data;

namespace NetMirrorWinForms.Views
{
    public partial class RegistrationForm : Form
    {
        private DatabaseService _db = new DatabaseService();

        public RegistrationForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = textEmail.Text.Trim();
            string password = textPassword.Text;
            string confirm = cnfrmpswrd.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please fill in all fields.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_db.RegisterUser(username, password))
            {
                MessageBox.Show("Registration successful! You can now log in.");
                this.Close();
            }
            else
            {
                MessageBox.Show("Registration failed. Username may already exist.");
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            textPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            cnfrmpswrd.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void label4_Click(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
    }
}
