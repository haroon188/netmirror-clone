using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NetMirrorWinForms.Models;

namespace NetMirrorWinForms.Data
{
    public class TMDBService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;
        private const string BaseUrl = "https://api.themoviedb.org/3";
        private const string PosterBaseUrl = "https://image.tmdb.org/t/p/w500";
        private static readonly string CacheFilePath = "tmdb_cache.json";
        private static Dictionary<string, Movie> _movieCache = new Dictionary<string, Movie>();
        private static bool _cacheLoaded = false;

        public TMDBService()
        {
            _httpClient = new HttpClient();
            _httpClient.Timeout = TimeSpan.FromSeconds(8);
            _httpClient.DefaultRequestHeaders.Add("User-Agent", "NetMirrorWinForms");
            try { DotNetEnv.Env.Load(); } catch { }
            
            _apiKey = Environment.GetEnvironmentVariable("TMDB_API_KEY");
            if (string.IsNullOrEmpty(_apiKey))
            {
                _apiKey = "3f5d7ef5ab909b6974a2bfcdf1b29633";
            }
            LoadCache();
        }

        private void LoadCache()
        {
            if (!_cacheLoaded && File.Exists(CacheFilePath))
            {
                try
                {
                    var json = File.ReadAllText(CacheFilePath);
                    _movieCache = JsonConvert.DeserializeObject<Dictionary<string, Movie>>(json) ?? new Dictionary<string, Movie>();
                }
                catch { _movieCache = new Dictionary<string, Movie>(); }
                _cacheLoaded = true;
            }
        }

        public bool ApplyCacheIfAvailable(Movie movie)
        {
            if (_movieCache.ContainsKey(movie.Title))
            {
                var cached = _movieCache[movie.Title];
                if (cached.TmdbId == -1)
                {
                    movie.TmdbId = -1;
                    return true;
                }
                if (!string.IsNullOrEmpty(cached.PosterPath) && cached.PosterPath.Contains("tmdb.org"))
                {
                    movie.PosterPath = cached.PosterPath;
                    movie.Description = cached.Description;
                    movie.Duration = cached.Duration;
                    movie.IsSeries = cached.IsSeries;
                    movie.TmdbId = cached.TmdbId;
                    if (cached.Genres != null && cached.Genres.Count > 0) movie.Genres = cached.Genres;
                    if (cached.Cast != null && cached.Cast.Count > 0) movie.Cast = cached.Cast;
                    if (cached.Episodes != null && cached.Episodes.Count > 0) movie.Episodes = cached.Episodes;
                    movie.TrailerUrl = cached.TrailerUrl;
                    return true;
                }
            }
            return false;
        }

        public async Task<string> GetPosterAsync(string title)
        {
            try
            {
                var url = $"{BaseUrl}/search/multi?api_key={_apiKey}&query={Uri.EscapeDataString(title)}";
                var json = await _httpClient.GetStringAsync(url);
                dynamic obj = JsonConvert.DeserializeObject(json);
                if (obj.results != null && obj.results.Count > 0)
                {
                    string path = obj.results[0].poster_path;
                    if (!string.IsNullOrEmpty(path))
                    {
                        return PosterBaseUrl + path;
                    }
                }
            }
            catch { }
            return null;
        }
    }
}
