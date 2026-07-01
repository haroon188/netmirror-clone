using System.Collections.Generic;

namespace NetMirrorWinForms.Models
{
    public class Episode
    {
        public int EpisodeNumber { get; set; }
        public string Title { get; set; } = "";
        public string Duration { get; set; } = "";
        public string Description { get; set; } = "";
        public string ThumbnailPath { get; set; } = "";
    }

    public class ProfileModel
    {
        public string Name { get; set; } = "";
        public string ColorHex { get; set; } = "#808080";
    }

    public class Movie
    {
        public int Id { get; set; }
        public int TmdbId { get; set; }
        public string Title { get; set; } = "";
        public int Year { get; set; }
        public double Rating { get; set; }
        public string Duration { get; set; } = "";
        public List<string> Genres { get; set; } = new List<string>();
        public string Description { get; set; } = "";
        public List<string> Cast { get; set; } = new List<string>();
        public string Category { get; set; } = "";
        public bool IsSeries { get; set; }
        public int TrendingRank { get; set; }
        public string PosterPath { get; set; } = "";
        public string Platform { get; set; } = "Netflix";
        public List<Episode> Episodes { get; set; } = new List<Episode>();
        public List<int> SimilarIds { get; set; } = new List<int>();
        
        // User specific
        public bool IsInWatchlist { get; set; }
        public int Progress { get; set; }
        public string TrailerUrl { get; set; } = "";
        public int PersonalRating { get; set; }
        public bool IsDownloaded { get; set; }
    }
}
