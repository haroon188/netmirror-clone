using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using NetMirrorWinForms.Models;
using NetMirrorWinForms.Data;

namespace NetMirrorWinForms.Views
{
    public partial class MovieDetailForm : Form
    {
        private Movie _movie;
        private List<Movie> _allMovies;
        private DatabaseService _db = new DatabaseService();
        private Label[] _starLabels;

        public MovieDetailForm(Movie movie, List<Movie> allMovies)
        {
            _movie = movie;
            _allMovies = allMovies;

            InitializeComponent();

            // Set dynamic text from the movie data
            this.Text = movie.Title;
            this.BackColor = GetGlowColor();
            titleLabel.Text = _movie.Title;
            metaLabel.Text = $"{_movie.Year} • {_movie.Duration} • ⭐ {_movie.Rating:F1}";
            statsLabel.Text = $"Release: {_movie.Year}  |  Rating: {_movie.Rating:F1}  |  Full HD";
            descLabel.Text = _movie.Description;
            castLabel.Text = $"Cast: {string.Join(", ", _movie.Cast)}";
            genresLabel.Text = $"Genres: {string.Join(", ", _movie.Genres)}";

            // Set button text based on movie state
            _myListBtn.Text = _movie.IsInWatchlist ? "✓ In List" : "+ My List";
            _downloadBtn.Text = _movie.IsDownloaded ? "✓ Downloaded" : "⬇️ Download";

            // Wire up My List button
            _myListBtn.Click += (s, e) =>
            {
                _db.ToggleWatchlist(_movie);
                _myListBtn.Text = _movie.IsInWatchlist ? "✓ In List" : "+ My List";
            };

            // Create star rating labels dynamically
            _starLabels = new Label[5];
            for (int i = 0; i < 5; i++)
            {
                var s = new Label
                {
                    Text = "★",
                    Font = new Font("Segoe UI", 18),
                    AutoSize = true,
                    Location = new Point(metaLabel.Right + 20 + (i * 25), metaLabel.Top - 5),
                    Cursor = Cursors.Hand,
                    Tag = i + 1
                };
                s.Click += (sender, e) =>
                {
                    int rating = (int)((Label)sender).Tag;
                    _db.UpdateRating(_movie, rating);
                    UpdateStars();
                };
                _starLabels[i] = s;
                rightPanel.Controls.Add(s);
            }
            UpdateStars();

            // Reposition description and buttons based on actual label positions
            descLabel.Location = new Point(40, metaLabel.Bottom + 15);
            int btnY = descLabel.Bottom + 30;
            watchBtn.Location = new Point(40, btnY);
            trailerBtn.Location = new Point(190, btnY);
            _myListBtn.Location = new Point(300, btnY);
            _downloadBtn.Location = new Point(430, btnY);
            castLabel.Location = new Point(40, btnY + 70);
            genresLabel.Location = new Point(40, castLabel.Bottom + 10);

            LoadImageAsync();
        }

        private async void LoadImageAsync()
        {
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

        private void UpdateStars()
        {
            int rating = _movie.PersonalRating;
            for (int i = 0; i < 5; i++)
            {
                if (i < rating)
                {
                    _starLabels[i].ForeColor = Color.Gold;
                    _starLabels[i].Text = "★";
                }
                else
                {
                    _starLabels[i].ForeColor = Color.Gray;
                    _starLabels[i].Text = "☆";
                }
            }
        }

        private async void DownloadClick(object sender, EventArgs e)
        {
            if (_movie.IsDownloaded) return;
            _downloadBtn.Enabled = false;
            for (int i = 0; i <= 100; i += 10)
            {
                _downloadBtn.Text = $"Down... {i}%";
                await Task.Delay(100);
            }
            _db.ToggleDownload(_movie);
            _downloadBtn.Text = "✓ Downloaded";
            _downloadBtn.Enabled = true;
        }

        private void WatchClick(object sender, EventArgs e)
        {
            string url = _movie.TmdbId > 0 
                ? (_movie.IsSeries ? $"https://vidsrc.net/embed/tv?tmdb={_movie.TmdbId}&season=1&episode=1" : $"https://vidsrc.net/embed/movie?tmdb={_movie.TmdbId}")
                : $"https://www.google.com/search?q=watch+{Uri.EscapeDataString(_movie.Title)}+free+online";
            
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private void TrailerClick(object sender, EventArgs e)
        {
            string url = !string.IsNullOrEmpty(_movie.TrailerUrl) 
                ? _movie.TrailerUrl 
                : $"https://www.youtube.com/results?search_query={Uri.EscapeDataString(_movie.Title)}+trailer";
            
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private Color GetGlowColor()
        {
            string cat = (_movie.Category ?? "").ToLower();
            if (cat.Contains("action") || cat.Contains("crime")) return Color.Red;
            if (cat.Contains("sci-fi")) return Color.Cyan;
            if (cat.Contains("fantasy")) return Color.BlueViolet;
            if (cat.Contains("comedy")) return Color.Orange;
            if (cat.Contains("anime")) return Color.Magenta;
            if (cat.Contains("horror") || cat.Contains("thriller")) return Color.DarkRed;
            return Color.FromArgb(60, 60, 60);
        }
    }
}
