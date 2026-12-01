using System.Text.Json.Serialization;

namespace ReadingTracker_SineadGarvey.Models
{
    public class SavedBook
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
        public int Year { get; set; }
        public string CoverImageUrl { get; set; } = "";
        public string CustomCoverFileName { get; set; } = "";

        public string Status { get; set; } = "Want to Read";
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int Rating { get; set; } // 0 = Not rated, 1-5 stars
        public string Review { get; set; } = "";
        public DateTime? DateCompleted { get; set; }


        [JsonIgnore]
        public string YearDisplay => Year > 0 ? Year.ToString() : "Unknown";

        // uses the users custom picked image first: otherwise falls back to the Open library cover

        [JsonIgnore]
        public double CoverWidth => AppSettings.CoverWidth;

        [JsonIgnore]
        public double CoverHeight => AppSettings.CoverHeight;

        [JsonIgnore]
        public string DisplayCover
        {
            get
            {
                if(!string .IsNullOrWhiteSpace(CustomCoverFileName))
                {
                    string localPath = Path.Combine(FileSystem.Current.AppDataDirectory,
                        CustomCoverFileName);
                    if (File.Exists(localPath))
                        return localPath;
                }
                return CoverImageUrl;
            }
        }

        [JsonIgnore]
        public bool HasProgress => TotalPages > 0 || CurrentPage > 0;

        [JsonIgnore]
        public double ProgressFraction =>
            TotalPages > 0 ? Math.Clamp((double)CurrentPage / TotalPages, 0, 1) : 0;

        [JsonIgnore]
        public string ProgressDisplay
        {
            get
            {
                if (TotalPages > 0)
                {
                    int percent = (int)Math.Round(ProgressFraction * 100);
                    return $"{CurrentPage} / {TotalPages} pages({percent}%)";
                }
                return CurrentPage > 0 ? $"Page {CurrentPage}" : "";
            }
        }

        [JsonIgnore]
        public bool HasRating => Rating > 0;

        [JsonIgnore]
        public string RatingDisplay =>
            Rating > 0 ? $"{new string('★', Rating)}{new string('☆', 5 - Rating)} ({Rating}/5)" : "";
        // converts open library search result into a book that can be saved locally
        public static SavedBook FromSearchResult(BookSearchResult result)
        {
            int.TryParse(result.YearDisplay, out int parsedYear);

            return new SavedBook
            {
                Title = result.Title ?? "Untitled",
                Author = result.AuthorDisplay ?? "Unknown Author",
                Year = parsedYear,
                CoverImageUrl = result.CoverImageUrl ?? "",
                Status = "want to read"
            };
        }

    }
}
