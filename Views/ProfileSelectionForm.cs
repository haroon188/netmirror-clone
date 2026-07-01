using System;
using System.Drawing;
using System.Windows.Forms;
using NetMirrorWinForms.Data;

namespace NetMirrorWinForms.Views
{
    public partial class ProfileSelectionForm : Form
    {
        private DatabaseService _db = new DatabaseService();

        public ProfileSelectionForm()
        {
            InitializeComponent();

            // Center the title label dynamically based on client width
            lblTitle.Left = (this.ClientSize.Width - lblTitle.PreferredWidth) / 2;

            LoadProfiles();

            this.FormClosed += (s, e) => Application.Exit();
        }

        private void LoadProfiles()
        {
            _profilesPanel.Controls.Clear();
            var profiles = _db.GetProfiles();

            foreach (var p in profiles)
            {
                var pnl = new Panel
                {
                    Width = 150,
                    Height = 200,
                    Margin = new Padding(20)
                };

                var avatarBox = new PictureBox
                {
                    Width = 150,
                    Height = 150,
                    BackColor = ColorTranslator.FromHtml(p.ColorHex),
                    Cursor = Cursors.Hand
                };

                string pName = p.Name;
                avatarBox.Paint += (s, e) =>
                {
                    string initial = pName.Length > 0 ? pName.Substring(0, 1).ToUpper() : "?";
                    var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    e.Graphics.DrawString(initial, new Font("Segoe UI", 48, FontStyle.Bold), Brushes.White, avatarBox.ClientRectangle, format);
                };

                var nameLabel = new Label
                {
                    Text = pName,
                    Font = new Font("Segoe UI", 16),
                    ForeColor = Color.Gray,
                    AutoSize = false,
                    Width = 150,
                    Height = 40,
                    Top = 160,
                    TextAlign = ContentAlignment.MiddleCenter
                };

                avatarBox.MouseEnter += (s, e) =>
                {
                    nameLabel.ForeColor = Color.White;
                    avatarBox.Invalidate();
                };
                avatarBox.MouseLeave += (s, e) =>
                {
                    nameLabel.ForeColor = Color.Gray;
                    avatarBox.Invalidate();
                };

                avatarBox.Click += (s, e) =>
                {
                    DatabaseService.CurrentProfile = pName;
                    var mainForm = new MainForm();
                    mainForm.Show();
                    this.Hide();
                };

                pnl.Controls.Add(avatarBox);
                pnl.Controls.Add(nameLabel);
                _profilesPanel.Controls.Add(pnl);
            }

            // Add the "+" button
            var addPnl = new Panel
            {
                Width = 150,
                Height = 200,
                Margin = new Padding(20)
            };

            var addBox = new PictureBox
            {
                Width = 150,
                Height = 150,
                BackColor = Color.Transparent,
                Cursor = Cursors.Hand,
                BorderStyle = BorderStyle.FixedSingle
            };

            addBox.Paint += (s, e) =>
            {
                var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                e.Graphics.DrawString("+", new Font("Segoe UI", 60, FontStyle.Regular), Brushes.Gray, addBox.ClientRectangle, format);
            };

            var addLabel = new Label
            {
                Text = "Add Profile",
                Font = new Font("Segoe UI", 16),
                ForeColor = Color.Gray,
                AutoSize = false,
                Width = 150,
                Height = 40,
                Top = 160,
                TextAlign = ContentAlignment.MiddleCenter
            };

            addBox.MouseEnter += (s, e) => { addLabel.ForeColor = Color.White; addBox.BackColor = Color.FromArgb(30, 30, 30); };
            addBox.MouseLeave += (s, e) => { addLabel.ForeColor = Color.Gray; addBox.BackColor = Color.Transparent; };

            addBox.Click += (s, e) =>
            {
                var createForm = new CreateProfileForm();
                if (createForm.ShowDialog() == DialogResult.OK)
                {
                    LoadProfiles(); // Refresh to show the newly added profile
                }
            };

            addPnl.Controls.Add(addBox);
            addPnl.Controls.Add(addLabel);
            _profilesPanel.Controls.Add(addPnl);

            _profilesPanel.Left = (this.ClientSize.Width - _profilesPanel.PreferredSize.Width) / 2;
        }
    }
}
