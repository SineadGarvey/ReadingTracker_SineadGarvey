using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Windows.Input;
using ReadingTracker_SineadGarvey.Models;


namespace ReadingTracker_SineadGarvey.ViewModel
{
    public class ReadingListViewModel : INotifyPropertyChanged
    {
        private readonly string _filePath = Path.Combine(FileSystem.Current.AppDataDirectory, "readingList.json");
        private const string ShelfNameKey = "ShelfName";

        private ObservableCollection<SavedBook> _books = new();
        public ObservableCollection<SavedBook> Books
        {
            get => _books;
            set
            {
                if (_books != value)
                {
                    _books = value;
                    OnPropertyChanged();
                }
            }
        }

        private string _shelfName = "My Reading List";
        public string ShelfName
        {
            get => _shelfName;
            set
            {
                if (_shelfName != value)
                {
                    _shelfName = value;
                    Preferences.Default.Set(ShelfNameKey, _shelfName);
                    OnPropertyChanged();
                }
            }
        }

        public ICommand SortCommand { get; }
        public ReadingListViewModel()
        {
            // Load saved shelf name from preferences 
            _shelfName = Preferences.Default.Get(ShelfNameKey, "My Reading List");

            // wire up sort buttons(title, author, year)
            SortCommand = new Command<string>(SortBooks);

        }
        // load saved books from local JSON file
        public async Task LoadBookAsync()
        {
            if (!File.Exists(_filePath)) return;

            try
            {
                string json = await File.ReadAllTextAsync(_filePath);
                var loaded = JsonSerializer.Deserialize<List<SavedBook>>(json);

                Books.Clear();

                if (loaded != null)
                {
                    foreach (var book in loaded) 
                    Books.Add(book);

                }
            }

            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading reading list :{ex.Message}");
            }

            SortBooks(AppSettings.DefaultSort);
        }
        // save current list back to local json file
        public async Task SaveBookAsync()
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(Books.ToList(), options);
                await File.WriteAllTextAsync(_filePath, json);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error loading reading list :{ex.Message}");
            }
        }

        // add new book (returns false if its already saved)
        public async Task <bool> AddBookAsync(SavedBook book)
        {
            bool exists = Books.Any(b =>
            b.Title.Equals(book.Title, StringComparison.OrdinalIgnoreCase) &&
            b.Author.Equals(book.Author, StringComparison.OrdinalIgnoreCase));

            if (exists)
                return false;

            Books.Add(book);
            await SaveBookAsync();
            return true;
        }

        // Update an existing book (used by BookEditPage later)
        public async Task ReplaceBookAsync(SavedBook oldBook, SavedBook updatedBook)
        {
            int index = Books.IndexOf(oldBook);
            if(index >=0)
            {
                Books[index] = updatedBook;
                await SaveBookAsync();
            }
        }

        // remove a book from the list 
        public async Task DeleteBookAsync(SavedBook book)
        {
            if(Books.Remove(book))
                await SaveBookAsync();

        }

        // sort the collection by Title, Author or Year
        public void SortBooks(string sortBy)
        {
            IEnumerable<SavedBook> sorted = sortBy switch
            {
                "Title" => Books.OrderBy(b => b.Title),
                "Author" => Books.OrderBy(b => b.Author),
                "Year" => Books.OrderByDescending(b => b.Year),
                _ => Books
            };

            Books = new ObservableCollection<SavedBook>(sorted);

        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string?  propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        // Forces the CollectionView to redraw items (used when cover display size changes)
        public void RefreshBookList()
        {
            Books = new ObservableCollection<SavedBook>(Books);
        }
    }
}
