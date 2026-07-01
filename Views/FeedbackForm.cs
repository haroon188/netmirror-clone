using System;
using System.Windows.Forms;
using NetMirrorWinForms.Data;

namespace NetMirrorWinForms.Views
{
    public partial class FeedbackForm : Form
    {
        private DatabaseService _db = new DatabaseService();

        public FeedbackForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string email = txtEmail.Text;
            string rating = comboBox1.SelectedItem?.ToString() ?? "";
            string comments = TxtFeedBack.Text;

            _db.SubmitFeedback(name, email, rating, comments);
            MessageBox.Show("Thank you for your feedback!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}
