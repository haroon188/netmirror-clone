using System;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Windows.Forms;
using NetMirrorWinForms.Models;
using NetMirrorWinForms.Data;

namespace NetMirrorWinForms.Views
{
    public partial class MovieCardControl : UserControl
    {
        private readonly Movie _movie;

        public event EventHandler CardClicked;

        public MovieCardControl(Movie movie)
        {
            _movie = movie;

            InitializeComponent();

            // Set dynamic text from movie data
            _titleLabel.Text = _movie.Title;
            _metaLabel.Text = $"{_movie.Year} •  {_movie.Rating:F1}";

            // Wire up hover and click events
            _posterBox.MouseEnter += (s, e) => _overlayPanel.Visible = true;
            _overlayPanel.MouseLeave += (s, e) => _overlayPanel.Visible = false;
            _posterBox.Click += (s, e) => CardClicked?.Invoke(this, EventArgs.Empty);
            _overlayPanel.Click += (s, e) => CardClicked?.Invoke(this, EventArgs.Empty);
            playBtn.Click += (s, e) => CardClicked?.Invoke(this, EventArgs.Empty);

            _overlayPanel.BringToFront();

            LoadImageAsync();
        }

        private async void LoadImageAsync()
        {
            if (string.IsNullOrEmpty(_movie.PosterPath))
            {
                var tmdb = new TMDBService();
                _movie.PosterPath = await tmdb.GetPosterAsync(_movie.Title);
            }

            if (string.IsNullOrEmpty(_movie.PosterPath)) return;
            try
            {
                using (var client = new HttpClient())
                {
                    var bytes = await client.GetByteArrayAsync(_movie.PosterPath);
                    using (var ms = new MemoryStream(bytes))
                    {
                        _posterBox.Image = Image.FromStream(ms);
                    }
                }
            }
            catch { }
        }
    }
}
