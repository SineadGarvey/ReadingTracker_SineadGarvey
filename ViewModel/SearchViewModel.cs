using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using ReadingTracker_SineadGarvey.Models;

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
