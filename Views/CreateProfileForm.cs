using System;
using System.Drawing;
using System.Windows.Forms;
using NetMirrorWinForms.Data;

namespace NetMirrorWinForms.Views
{
    public partial class CreateProfileForm : Form
    {
        private string _selectedColor = "#E50914"; // Default red

        public CreateProfileForm()
        {
            InitializeComponent();

            _previewBox.BackColor = ColorTranslator.FromHtml(_selectedColor);
            _previewBox.Paint += (s, e) =>
            {
                string initial = _nameTextBox.Text.Length > 0 ? _nameTextBox.Text.Substring(0, 1).ToUpper() : "?";
                var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString(initial, new Font("Segoe UI", 36, FontStyle.Bold), Brushes.White, _previewBox.ClientRectangle, format);
            };

            _nameTextBox.TextChanged += (s, e) => _previewBox.Invalidate();

            string[] colors = { "#E50914", "#0071EB", "#808080", "#8A2BE2", "#FFA500", "#228B22" };
            int cx = 200;
            foreach (var c in colors)
            {
                var cPanel = new Panel
                {
                    Size = new Size(30, 30),
                    Location = new Point(cx, 230),
                    BackColor = ColorTranslator.FromHtml(c),
                    Cursor = Cursors.Hand
                };
                cPanel.Click += (s, e) =>
                {
                    _selectedColor = c;
                    _previewBox.BackColor = ColorTranslator.FromHtml(c);
                    _previewBox.Invalidate();
                };
                this.Controls.Add(cPanel);
                cx += 40;
            }

            cancelBtn.FlatAppearance.BorderColor = Color.Gray;
            cancelBtn.Click += (s, e) => this.Close();
        }

        private void SaveBtn_Click(object sender, EventArgs e)
        {
            string name = _nameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a name.");
                return;
            }

            var db = new DatabaseService();
            if (db.AddProfile(name, _selectedColor))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to save profile. Name may already exist.");
            }
        }
    }
}
