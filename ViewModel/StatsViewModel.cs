using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using ReadingTracker_SineadGarvey.Models;

namespace ReadingTracker_SineadGarvey.ViewModel
{
    // Simple row class used to display monthly counts and top authors in the UI
    public class StatRow
    {
        public string Label { get; set; } = "";
        public string ValueText { get; set; } = "";
        public double BarFraction { get; set; }
    }

    public class StatsViewModel : INotifyPropertyChanged
    {
        private const string GoalKey = "AnnualReadingGoal";

        private int _annualGoal;
        private int _completedThisYear;
        private double _goalProgress;
        private string _goalStatusText = "";
        private string _goalMessage = "";

        private int _totalBooks;
        private int _totalCompleted;
        private int _totalPagesRead;
        private string _libraryBreakdownText = "";
        private string _averageRatingDisplay = "No ratings";

        private ObservableCollection<StatRow> _monthlyBreakdown = new();
        private ObservableCollection<StatRow> _topAuthors = new();

        public int CurrentYear => DateTime.Now.Year;
        public string ChallengeHeading => $"{CurrentYear} Reading Challenge";

        public int AnnualGoal
        {
            get => _annualGoal;
            set
            {
                if (_annualGoal != value)
                {
                    _annualGoal = value;
                    OnPropertyChanged();
                }
            }
        }

        public int CompletedThisYear
        {
            get => _completedThisYear;
            set
            {
                if (_completedThisYear != value)
                {
                    _completedThisYear = value;
                    OnPropertyChanged();
                }
            }
        }

        public double GoalProgress
        {
            get => _goalProgress;
            set
            {
                if (_goalProgress != value)
                {
                    _goalProgress = value;
                    OnPropertyChanged();
                }
            }
        }

        public string GoalStatusText
        {
            get => _goalStatusText;
            set
            {
                if (_goalStatusText != value)
                {
                    _goalStatusText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string GoalMessage
        {
            get => _goalMessage;
            set
            {
                if (_goalMessage != value)
                {
                    _goalMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public int TotalBooks
        {
            get => _totalBooks;
            set
            {
                if (_totalBooks != value)
                {
                    _totalBooks = value;
                    OnPropertyChanged();
                }
            }
        }

        public int TotalCompleted
        {
            get => _totalCompleted;
            set
            {
                if (_totalCompleted != value)
                {
                    _totalCompleted = value;
                    OnPropertyChanged();
                }
            }
        }

        public int TotalPagesRead
        {
            get => _totalPagesRead;
            set
            {
                if (_totalPagesRead != value)
                {
                    _totalPagesRead = value;
                    OnPropertyChanged();
                }
            }
        }

        public string LibraryBreakdownText
        {
            get => _libraryBreakdownText;
            set
            {
                if (_libraryBreakdownText != value)
                {
                    _libraryBreakdownText = value;
                    OnPropertyChanged();
                }
            }
        }

        public string AverageRatingDisplay
        {
            get => _averageRatingDisplay;
            set
            {
                if (_averageRatingDisplay != value)
                {
                    _averageRatingDisplay = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<StatRow> MonthlyBreakdown
        {
            get => _monthlyBreakdown;
            set
            {
                if (_monthlyBreakdown != value)
                {
                    _monthlyBreakdown = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HasMonthlyData));
                    OnPropertyChanged(nameof(NoMonthlyData));
                }
            }
        }

        public ObservableCollection<StatRow> TopAuthors
        {
            get => _topAuthors;
            set
            {
                if (_topAuthors != value)
                {
                    _topAuthors = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(HasAuthorData));
                    OnPropertyChanged(nameof(NoAuthorData));
                }
            }
        }

        public bool HasMonthlyData => MonthlyBreakdown.Count > 0;
        public bool NoMonthlyData => MonthlyBreakdown.Count == 0;
        public bool HasAuthorData => TopAuthors.Count > 0;
        public bool NoAuthorData => TopAuthors.Count == 0;

        public StatsViewModel()
        {
            // Load the saved yearly goal (defaults to 12 books on first run)
            _annualGoal = Preferences.Default.Get(GoalKey, 12);
        }

        // Saves the user's new yearly goal to local Preferences
        public void UpdateGoal(int newGoal)
        {
            AnnualGoal = newGoal;
            Preferences.Default.Set(GoalKey, newGoal);
        }

        // Recalculates all statistics from the user's saved reading list
        public void RefreshStats(IEnumerable<SavedBook> books)
        {
            int total = 0;
            int completedAllTime = 0;
            int completedThisYear = 0;
            int currentlyReading = 0;
            int wantToRead = 0;
            int pagesRead = 0;

            int ratingSum = 0;
            int ratedBookCount = 0;

            // Index 0 = January ... Index 11 = December
            int[] monthCounts = new int[12];
            var authorCounts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

            foreach (var book in books)
            {
                total++;
                pagesRead += book.CurrentPage;

                if (book.Status == "Completed")
                {
                    completedAllTime++;

                    if (book.Rating > 0)
                    {
                        ratingSum += book.Rating;
                        ratedBookCount++;
                    }

                    // Count completions in the current year by month
                    if (book.DateCompleted.HasValue && book.DateCompleted.Value.Year == CurrentYear)
                    {
                        completedThisYear++;
                        int monthIndex = book.DateCompleted.Value.Month - 1;
                        monthCounts[monthIndex]++;
                    }

                    // Count authors of completed books
                    if (!string.IsNullOrWhiteSpace(book.Author) && book.Author != "Unknown Author")
                    {
                        string author = book.Author.Trim();
                        if (authorCounts.ContainsKey(author))
                            authorCounts[author]++;
                        else
                            authorCounts[author] = 1;
                    }
                }
                else if (book.Status == "Currently Reading")
                {
                    currentlyReading++;
                }
                else
                {
                    wantToRead++;
                }
            }

            // Update summary stats
            TotalBooks = total;
            TotalCompleted = completedAllTime;
            CompletedThisYear = completedThisYear;
            TotalPagesRead = pagesRead;
            LibraryBreakdownText = $"{currentlyReading} reading · {wantToRead} to read";

            if (ratedBookCount > 0)
            {
                double average = (double)ratingSum / ratedBookCount;
                AverageRatingDisplay = $"{average:F1} ★";
            }
            else
            {
                AverageRatingDisplay = "No ratings";
            }

            // Update annual goal progress
            double progress = AnnualGoal > 0 ? (double)completedThisYear / AnnualGoal : 0;
            if (progress > 1.0)
                progress = 1.0;

            GoalProgress = progress;
            int percent = (int)Math.Round(progress * 100);
            GoalStatusText = $"{completedThisYear} of {AnnualGoal} books completed ({percent}%)";

            if (completedThisYear >= AnnualGoal && AnnualGoal > 0)
            {
                GoalMessage = $"Goal reached! You hit your {CurrentYear} target.";
            }
            else
            {
                int remaining = AnnualGoal - completedThisYear;
                string bookWord = remaining == 1 ? "book" : "books";
                GoalMessage = $"{remaining} more {bookWord} to reach your {CurrentYear} goal.";
            }

            // Build monthly breakdown rows
            int maxMonth = 1;
            for (int i = 0; i < 12; i++)
            {
                if (monthCounts[i] > maxMonth)
                    maxMonth = monthCounts[i];
            }

            var monthsList = new ObservableCollection<StatRow>();
            for (int i = 0; i < 12; i++)
            {
                if (monthCounts[i] > 0)
                {
                    string monthName = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(i + 1);
                    string bookWord = monthCounts[i] == 1 ? "book" : "books";

                    monthsList.Add(new StatRow
                    {
                        Label = monthName,
                        ValueText = $"{monthCounts[i]} {bookWord}",
                        BarFraction = (double)monthCounts[i] / maxMonth
                    });
                }
            }
            MonthlyBreakdown = monthsList;

            // Build top 5 most-read authors
            var topAuthorPairs = authorCounts
                .OrderByDescending(pair => pair.Value)
                .Take(5)
                .ToList();

            int maxAuthor = topAuthorPairs.Count > 0 ? topAuthorPairs[0].Value : 1;
            var authorsList = new ObservableCollection<StatRow>();

            foreach (var pair in topAuthorPairs)
            {
                string bookWord = pair.Value == 1 ? "book" : "books";
                authorsList.Add(new StatRow
                {
                    Label = pair.Key,
                    ValueText = $"{pair.Value} {bookWord}",
                    BarFraction = (double)pair.Value / maxAuthor
                });
            }
            TopAuthors = authorsList;
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
