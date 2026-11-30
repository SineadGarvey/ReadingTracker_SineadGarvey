using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker_SineadGarvey.Models;


using System.Text.Json;

namespace ReadingTracker_SineadGarvey.ViewModel
{
    public class SearchViewModel :INotifyPropertyChanged
    {
        // 1. Holds lists of books shown on screen 
        private ObservableCollection<BookSearchResult> _books = new();

        private ObservableCollection<BookSearchResult> Books 
            { get { return _books; }
            set
            {
                if(_books!= value)
                {
                    _books = value;
                    OnPropertyChanged();
                }
            }
        }


        // 2. add IsLoading 
        private bool _IsLoading = false;
        private bool IsLoading
        {
            get { return _IsLoading; }
            set
            {
                if (_IsLoading != value)
                {
                    _IsLoading = value;
                    OnPropertyChanged();
                }
            }
        }


        // 3. Add ErrorMessage

        private string _ErrorMessage = " ";
        private string ErrorMessage
        {
            get { return _ErrorMessage; }
            set
            {
                if (_ErrorMessage != value)
                {
                    _ErrorMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        // fetches matching books from open library
        public async Task SeachBookAsync(string query)
        {

            // person searching for the book 
            if(string.IsNullOrWhiteSpace(query))
            {
                ErrorMessage = "Please enter a book title or author";
                return;
            }

            try
            {
                // resetting the screen
                IsLoading = true;
                ErrorMessage = " ";
                Books.Clear();


                string encodedQuery = Uri.EscapeDataString(query.Trim()); // translates string to url code
                string url = $"https://openlibrary.org/search.json?q={encodedQuery}&limit=20";
                string json = await App.Http.GetStringAsync(url);

                // translates json text to C# 
                OpenLibraryResponse? response = JsonSerializer.Deserialize<OpenLibraryResponse>(json);


                // displaying the results 
                if(response?.Docs != null && response?.Docs.Count > 0)
                {
                    foreach(BookSearchResult book in response.Docs)
                    {
                        Books.Add(book);
                    }
                }
                else
                {
                    ErrorMessage = "no books found. try another search";
                }
            }

            // safety net and cleanup 
            catch (Exception ex)
            {
                ErrorMessage = $"Could not load books : {ex.Message}";
            }

            finally 
            {
                IsLoading = false;
            }
        }


        // adding PropertyChanged - it tells XAML to redraw when property changes 
        public event PropertyChangedEventHandler? PropertyChanged;

        // It automatically grabs the name of whichever property just changed
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            // safely tells the XAML screen to redraw it.
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
