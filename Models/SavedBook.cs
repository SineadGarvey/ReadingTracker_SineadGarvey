using System.Text.Json.Serialization;

namespace ReadingTracker_SineadGarvey.Models
{
    public class SavedBook
    {
        public string Id {  get; set; } = Guid.NewGuid().ToString();
        public string Title { get; set; } = " ";
        public string Author { get; set; } = " ";
        public int Year{ get; set; }
        public string CoverImageUrl { get; set; } = " ";
        public string Notes { get; set; } = " ";

        [JsonIgnore]
        public string YearDisplay => Year > 0 ? Year.ToString() : "Unknown";

        // converts open library search result into a book that can be saved locally
        public static SavedBook FromSearchResult(BookSearchResult result)
        {
            int.TryParse(result.YearDisplay, out int parsedYear);

            return new SavedBook
            {
                Title = result.Title ?? "Untitled",
                Author = result.AuthorDisplay ?? "Unknown Author",
                Year = parsedYear,
                CoverImageUrl = result.CoverImageUrl ?? ""
            };
        }

    }
}
