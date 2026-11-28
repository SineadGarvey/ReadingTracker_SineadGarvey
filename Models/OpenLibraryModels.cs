using System.Text.Json.Serialization;

namespace ReadingTracker_SineadGarvey.Models
{
    public class OpenLibraryResponse
    {
        // matches the outer 'docs' list that Open Library sends back
        [JsonPropertyName("docs")]
        public List<BookSearchResult> Docs { get; set; } = new();
    }

    // Book 1
    public class BookSearchResult
    {
        [JsonPropertyName("key")]
        public string Key { get; set; } = " ";

        [JsonPropertyName("title")]
        public string Title { get; set; } = " Untitled";


        [JsonPropertyName("author_name")]
        public List<string>? AuthorNames { get; set; }


        [JsonPropertyName("first_publish_year")]
        public int? FirstPublishYear { get; set; }


        [JsonPropertyName("cover_i")]
        public int? CoverId { get; set; }


        [JsonPropertyName("edition_count")]
        public int? EditionCount { get; set; }


        // formatting fields for XAML Lables and images 
        [JsonIgnore]
        public string AuthorDisplay
        {
            get
            {
                if (AuthorNames != null && AuthorNames.Count() > 0)
                {
                    return string.Join(", ", AuthorNames);
                }
                return "Unknown Author";
            }
        }


        [JsonIgnore]
        public string YearDisplay
        {
            get
            {
                if (FirstPublishYear.HasValue)
                {
                    return FirstPublishYear.Value.ToString();
                }
                return "Year unknown";
            }
        }


        [JsonIgnore]
        public string CoverImageUrl
        {
            get
            {
                if (CoverId.HasValue)
                {
                    return $"https://covers.openlibrary.org/b/id/{CoverId.Value}-M.jpg";
                }
                return "";
            }
        }

    }

}