using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using NetMirrorWinForms.Models;
using NetMirrorWinForms.Data;

namespace NetMirrorWinForms.Views
{
    public partial class MainForm : Form
    {
        private DatabaseService _db = new DatabaseService();
        private TMDBService _tmdb = new TMDBService();
        private List<Movie> _allPlatformMovies = new List<Movie>();
        private List<Movie> _allMovies = new List<Movie>();

        private List<Button> _navButtons = new List<Button>();
        private List<Button> _platformButtons = new List<Button>();

        private string _currentPlatform = "Netflix";
        private string _currentNav = "Home";

        private List<Movie> _heroMovies = new List<Movie>();
        private int _heroIndex = 0;
        private System.Windows.Forms.Timer _heroTimer;

        private Color _brandColor = Color.FromArgb(229, 9, 20);

        public MainForm()
        {
            InitializeComponent();
            InitializeUI();
            LoadDataAsync();

            this.FormClosed += (s, e) => Application.Exit();
        }

        private void InitializeUI()
        {
            // Header elements setup
            var logoBox = new PictureBox { BackColor = _brandColor, Size = new Size(20, 20), Location = new Point(24, 26) };
            _headerPanel.Controls.Add(logoBox);
            var logoText = new Label { Text = "Netflix", Font = new Font("Segoe UI", 16, FontStyle.Bold), ForeColor = Color.White, Location = new Point(50, 20), AutoSize = true };
            _headerPanel.Controls.Add(logoText);

            int platX = 150;
            string[] platforms = { "Netflix", "Disney+", "Prime Video" };
            foreach (var p in platforms)
            {
                var btn = new Button { Text = p, FlatStyle = FlatStyle.Flat, ForeColor = Color.Gray, Location = new Point(platX, 20), Size = new Size(90, 30), Cursor = Cursors.Hand };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += PlatformClick;
                _platformButtons.Add(btn);
                _headerPanel.Controls.Add(btn);
                platX += 100;
            }

            int navX = 480;
            string[] navs = { "Home", "Movies", "Series", "Anime", "My List", "Downloads", "Trending" };
            foreach (var n in navs)
            {
                var btn = new Button { Text = n, FlatStyle = FlatStyle.Flat, ForeColor = Color.Gray, Location = new Point(navX, 20), Size = new Size(90, 30), Cursor = Cursors.Hand };
                btn.FlatAppearance.BorderSize = 0;
                btn.Click += NavClick;
                _navButtons.Add(btn);
                _headerPanel.Controls.Add(btn);
                navX += 95;
            }

            var feedbackBtn = new Button { Text = "Feedback", FlatStyle = FlatStyle.Flat, ForeColor = Color.Orange, Location = new Point(navX, 20), Size = new Size(90, 30), Cursor = Cursors.Hand };
            feedbackBtn.FlatAppearance.BorderSize = 0;
            feedbackBtn.Click += (s, e) => { new FeedbackForm().ShowDialog(); };
            _headerPanel.Controls.Add(feedbackBtn);

            // Re-bind location of searchbox dynamically
            _searchBox.Location = new Point(navX + 100, 25);

            _heroTimer = new System.Windows.Forms.Timer { Interval = 8000 };
            _heroTimer.Tick += (s, e) => CycleHero(1);
            _heroTimer.Start();

            UpdateHeaderStyles();
        }

        private async void LoadDataAsync()
        {
            await Task.Run(() =>
            {
                _allMovies = _db.GetAllMovies(_tmdb);
            });

            this.Invoke((MethodInvoker)delegate { ExecuteNavigation(); });
        }

        private void PlatformClick(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            _currentPlatform = btn.Text;

            switch (_currentPlatform)
            {
                case "Netflix": _brandColor = Color.FromArgb(229, 9, 20); break;
                case "Disney+": _brandColor = Color.FromArgb(0, 113, 235); break;
                case "Prime Video": _brandColor = Color.FromArgb(0, 168, 225); break;
            }

            _headerPanel.Controls[0].BackColor = _brandColor;
            _headerPanel.Controls[1].Text = _currentPlatform;

            _currentNav = "Home";
            _searchBox.Text = "";
            UpdateHeaderStyles();
            ExecuteNavigation();
        }

        private void NavClick(object sender, EventArgs e)
        {
            var btn = (Button)sender;
            _currentNav = btn.Text;
            _searchBox.Text = "";
            UpdateHeaderStyles();
            ExecuteNavigation();
        }

        private void UpdateHeaderStyles()
        {
            foreach (var btn in _platformButtons)
            {
                if (btn.Text == _currentPlatform)
                {
                    btn.BackColor = Color.FromArgb(48, 54, 64);
                    btn.ForeColor = Color.White;
                }
                else
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.Gray;
                }
            }

            foreach (var btn in _navButtons)
            {
                if (btn.Text == _currentNav)
                {
                    btn.ForeColor = Color.White;
                    btn.Font = new Font(btn.Font, FontStyle.Bold);
                }
                else
                {
                    btn.ForeColor = Color.Gray;
                    btn.Font = new Font(btn.Font, FontStyle.Regular);
                }
            }
        }

        private void SearchChanged(object sender, EventArgs e)
        {
            ExecuteSearch();
        }

        private void ExecuteNavigation()
        {
            _sectionsPanel.Controls.Clear();

            string dbPlatform = _currentPlatform;
            if (dbPlatform == "Prime Video") dbPlatform = "Prime";

            _allPlatformMovies = _allMovies.Where(m => m.Platform == dbPlatform).ToList();
            var displayMovies = _allPlatformMovies;

            switch (_currentNav)
            {
                case "Home":
                    _heroPanel.Visible = true;
                    _heroMovies = _allPlatformMovies.Where(m => m.Category == "Featured" || m.Rating > 8.5).Take(5).ToList();
                    CycleHero(0);

                    var continueWatching = _allPlatformMovies.Where(m => m.Progress > 0).ToList();
                    if (continueWatching.Count > 0) AddSection("⏳ Continue Watching", continueWatching);

                    var topRated = _allPlatformMovies.Where(m => m.PersonalRating >= 4).ToList();
                    if (topRated.Count > 0) AddSection("⭐ Top Rated By You", topRated);

                    var cats = displayMovies.SelectMany(m => m.Genres).Distinct().Where(g => g != "Anime" && g != "Series").Take(6).ToList();
                    foreach (var c in cats)
                    {
                        AddSection(c, displayMovies.Where(m => m.Genres.Contains(c)).ToList());
                    }
                    break;

                case "My List":
                    _heroPanel.Visible = false;
                    var listM = _allPlatformMovies.Where(m => m.IsInWatchlist).ToList();
                    AddSection("📝 My Watchlist", listM);
                    break;

                case "Downloads":
                    _heroPanel.Visible = false;
                    var dls = _allPlatformMovies.Where(m => m.IsDownloaded).ToList();
                    AddSection("⬇️ My Downloads", dls);
                    break;

                default:
                    _heroPanel.Visible = false;
                    if (_currentNav == "Movies") displayMovies = _allPlatformMovies.Where(m => !m.IsSeries).ToList();
                    if (_currentNav == "Series") displayMovies = _allPlatformMovies.Where(m => m.IsSeries).ToList();
                    if (_currentNav == "Anime") displayMovies = _allPlatformMovies.Where(m => m.Category.Contains("Anime")).ToList();

                    var cates = displayMovies.SelectMany(m => m.Genres).Distinct().Where(g => g != "Anime" && g != "Series").Take(8).ToList();
                    foreach (var c in cates)
                    {
                        AddSection(c, displayMovies.Where(m => m.Genres.Contains(c)).ToList());
                    }
                    break;
            }

            PositionSections();
        }

        private void ExecuteSearch()
        {
            string q = _searchBox.Text.ToLower().Trim();
            if (string.IsNullOrEmpty(q))
            {
                ExecuteNavigation();
                return;
            }

            _heroPanel.Visible = false;
            _sectionsPanel.Controls.Clear();

            var results = _allPlatformMovies.Where(m =>
                m.Title.ToLower().Contains(q) ||
                (m.Category ?? "").ToLower().Contains(q) ||
                m.Genres.Any(g => g.ToLower().Contains(q)) ||
                m.Cast.Any(c => c.ToLower().Contains(q))
            ).ToList();

            AddSection($"Search Results for '{q}'", results);
            PositionSections();
        }

        private void AddSection(string title, List<Movie> movies)
        {
            if (movies.Count == 0) return;

            var pnl = new Panel { Width = _sectionsPanel.Width, Height = 360 };

            var lbl = new Label { Text = title, Font = new Font("Segoe UI", 18, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(0, 0) };
            pnl.Controls.Add(lbl);

            var flow = new FlowLayoutPanel
            {
                Top = 40,
                Left = 0,
                Width = _sectionsPanel.Width,
                Height = 320,
                AutoScroll = true,
                WrapContents = false
            };

            foreach (var m in movies)
            {
                var card = new MovieCardControl(m);
                card.CardClicked += (s, e) =>
                {
                    var detailForm = new MovieDetailForm(m, _allPlatformMovies);
                    detailForm.ShowDialog(this);
                    if (string.IsNullOrEmpty(_searchBox.Text)) ExecuteNavigation();
                };
                flow.Controls.Add(card);
            }

            pnl.Controls.Add(flow);
            _sectionsPanel.Controls.Add(pnl);
        }

        private void PositionSections()
        {
            int y = 0;
            foreach (Control ctrl in _sectionsPanel.Controls)
            {
                ctrl.Top = y;
                y += ctrl.Height + 20;
            }
            _sectionsPanel.Height = y;

            if (_heroPanel.Visible)
            {
                _sectionsPanel.Top = _heroPanel.Bottom + 40;
            }
            else
            {
                _sectionsPanel.Top = 20;
            }
        }

        private async void CycleHero(int dir)
        {
            if (_heroMovies.Count == 0) return;
            _heroIndex = (_heroIndex + dir + _heroMovies.Count) % _heroMovies.Count;
            var hm = _heroMovies[_heroIndex];

            _heroTitle.Text = hm.Title;
            _heroDesc.Text = hm.Description;

            if (!string.IsNullOrEmpty(hm.PosterPath))
            {
                try
                {
                    using (var client = new HttpClient())
                    {
                        var bytes = await client.GetByteArrayAsync(hm.PosterPath);
                        using (var ms = new MemoryStream(bytes))
                        {
                            _heroPictureBox.Image = Image.FromStream(ms);
                        }
                    }
                }
                catch { }
            }
        }
    }
}
