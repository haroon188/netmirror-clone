using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using NetMirrorWinForms.Models;

namespace NetMirrorWinForms.Data
{
    public class DatabaseService
    {
        private const string ConnectionString = "Data Source=project.db";
        public static string CurrentProfile = "Haroon";

        private static readonly string UserPrefsPath = "user_prefs.json";
        private static Dictionary<string, Dictionary<string, UserData>> _userPrefs = new Dictionary<string, Dictionary<string, UserData>>();
        private static bool _prefsLoaded = false;

        public class UserData
        {
            public bool IsInWatchlist { get; set; }
            public int Progress { get; set; }
            public int PersonalRating { get; set; }
            public bool IsDownloaded { get; set; }
        }

        public void LoadUserPrefs()
        {
            if (!_prefsLoaded && File.Exists(UserPrefsPath))
            {
                try
                {
                    var json = File.ReadAllText(UserPrefsPath);
                    _userPrefs = JsonConvert.DeserializeObject<Dictionary<string, Dictionary<string, UserData>>>(json) 
                        ?? new Dictionary<string, Dictionary<string, UserData>>();
                }
                catch
                {
                    _userPrefs = new Dictionary<string, Dictionary<string, UserData>>();
                }
                _prefsLoaded = true;
            }
            if (!_userPrefs.ContainsKey(CurrentProfile))
            {
                _userPrefs[CurrentProfile] = new Dictionary<string, UserData>();
            }
        }

        public void SaveUserPrefs()
        {
            try
            {
                var json = JsonConvert.SerializeObject(_userPrefs);
                File.WriteAllText(UserPrefsPath, json);
            }
            catch { }
        }

        public void ToggleWatchlist(Movie movie)
        {
            movie.IsInWatchlist = !movie.IsInWatchlist;
            var profileDict = _userPrefs[CurrentProfile];
            var key = movie.Id.ToString();
            if (!profileDict.ContainsKey(key)) profileDict[key] = new UserData();
            profileDict[key].IsInWatchlist = movie.IsInWatchlist;
            SaveUserPrefs();
        }

        public void UpdateProgress(Movie movie, int progress)
        {
            movie.Progress = progress;
            var profileDict = _userPrefs[CurrentProfile];
            var key = movie.Id.ToString();
            if (!profileDict.ContainsKey(key)) profileDict[key] = new UserData();
            profileDict[key].Progress = progress;
            SaveUserPrefs();
        }

        public void UpdateRating(Movie movie, int rating)
        {
            movie.PersonalRating = rating;
            var profileDict = _userPrefs[CurrentProfile];
            var key = movie.Id.ToString();
            if (!profileDict.ContainsKey(key)) profileDict[key] = new UserData();
            profileDict[key].PersonalRating = rating;
            SaveUserPrefs();
        }

        public void ToggleDownload(Movie movie)
        {
            movie.IsDownloaded = !movie.IsDownloaded;
            var profileDict = _userPrefs[CurrentProfile];
            var key = movie.Id.ToString();
            if (!profileDict.ContainsKey(key)) profileDict[key] = new UserData();
            profileDict[key].IsDownloaded = movie.IsDownloaded;
            SaveUserPrefs();
        }

        public List<Movie> GetAllMovies(TMDBService tmdbService = null)
        {
            LoadUserPrefs();
            var movies = new List<Movie>();

            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                var command = connection.CreateCommand();
                command.CommandText = "SELECT movie_id, title, genre, release_year, imdb_rating, duration_mins, platform FROM streaming_catalog ORDER BY imdb_rating DESC";

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var dbPlatform = reader.GetString(6);
                        var m = new Movie
                        {
                            Id = reader.GetInt32(0),
                            Title = reader.GetString(1),
                            Category = reader.IsDBNull(2) ? "" : reader.GetString(2),
                            Year = reader.IsDBNull(3) ? 2024 : reader.GetInt32(3),
                            Rating = reader.IsDBNull(4) ? 0.0 : reader.GetDouble(4),
                            Duration = (reader.IsDBNull(5) ? 120 : reader.GetInt32(5)).ToString() + " mins",
                            Platform = dbPlatform,
                            Description = $"A {reader.GetString(2)} title."
                        };

                        if (tmdbService != null)
                        {
                            tmdbService.ApplyCacheIfAvailable(m);
                        }

                        if (!string.IsNullOrEmpty(m.Category))
                        {
                            foreach (var g in m.Category.Split('/'))
                            {
                                m.Genres.Add(g.Trim());
                            }
                        }

                        var titleLower = m.Title.ToLower();
                        if (titleLower.Contains("season") || titleLower.Contains("series") || m.Title == "Breaking Bad" || m.Title == "Stranger Things")
                        {
                            m.IsSeries = true;
                            if (!m.Duration.Contains("Season")) m.Duration = "1 Season";
                            for (int j = 1; j <= 8; j++)
                            {
                                m.Episodes.Add(new Episode { EpisodeNumber = j, Title = $"Episode {j}", Duration = "45m", Description = "An exciting episode." });
                            }
                        }

                        var profileDict = _userPrefs[CurrentProfile];
                        var key = m.Id.ToString();
                        if (profileDict.ContainsKey(key))
                        {
                            m.IsInWatchlist = profileDict[key].IsInWatchlist;
                            m.Progress = profileDict[key].Progress;
                            m.PersonalRating = profileDict[key].PersonalRating;
                            m.IsDownloaded = profileDict[key].IsDownloaded;
                        }

                        movies.Add(m);
                    }
                }
            }
            return movies;
        }

        // New Module Integration Methods
        public List<ProfileModel> GetProfiles()
        {
            var list = new List<ProfileModel>();
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var cmd = connection.CreateCommand();
                    cmd.CommandText = "SELECT name, color FROM profiles ORDER BY id";
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ProfileModel
                            {
                                Name = reader.GetString(0),
                                ColorHex = reader.GetString(1)
                            });
                        }
                    }
                }
            }
            catch { }
            return list;
        }

        public bool AddProfile(string name, string colorHex)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var cmd = connection.CreateCommand();
                    cmd.CommandText = "INSERT INTO profiles (name, color) VALUES ($name, $color)";
                    cmd.Parameters.AddWithValue("$name", name);
                    cmd.Parameters.AddWithValue("$color", colorHex);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public bool AuthenticateUser(string username, string password)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var cmd = connection.CreateCommand();
                    cmd.CommandText = "SELECT COUNT(*) FROM users WHERE username = $user AND password = $pass";
                    cmd.Parameters.AddWithValue("$user", username);
                    cmd.Parameters.AddWithValue("$pass", password);
                    long count = (long)cmd.ExecuteScalar();
                    return count > 0;
                }
            }
            catch { return false; }
        }

        public bool RegisterUser(string username, string password)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var cmd = connection.CreateCommand();
                    cmd.CommandText = "INSERT INTO users (username, password) VALUES ($user, $pass)";
                    cmd.Parameters.AddWithValue("$user", username);
                    cmd.Parameters.AddWithValue("$pass", password);
                    cmd.ExecuteNonQuery();
                    return true;
                }
            }
            catch { return false; }
        }

        public void SubmitFeedback(string name, string email, string rating, string comments)
        {
            try
            {
                using (var connection = new SqliteConnection(ConnectionString))
                {
                    connection.Open();
                    var cmd = connection.CreateCommand();
                    cmd.CommandText = "INSERT INTO feedback (name, email, rating, comments) VALUES ($name, $email, $rating, $comments)";
                    cmd.Parameters.AddWithValue("$name", name ?? "");
                    cmd.Parameters.AddWithValue("$email", email ?? "");
                    cmd.Parameters.AddWithValue("$rating", rating ?? "");
                    cmd.Parameters.AddWithValue("$comments", comments ?? "");
                    cmd.ExecuteNonQuery();
                }
            }
            catch { }
        }
    }
}
