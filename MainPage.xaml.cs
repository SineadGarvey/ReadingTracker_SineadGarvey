using ReadingTracker_SineadGarvey.ViewModel;
using ReadingTracker_SineadGarvey.Models;
namespace ReadingTracker_SineadGarvey
{
    public partial class MainPage : ContentPage
    {
        private SearchViewModel _viewModel;
        public MainPage()
        {
            InitializeComponent();
            _viewModel = new SearchViewModel();
            BindingContext = _viewModel;
        }

        // Runs when user clicks search or press enter 
        private async void SearchButton_Clicked(object send, EventArgs e)
        {
            await _viewModel.SeachBookAsync(SearchEntry.Text ?? " ");
        }


        // opens bookDetailPage when user clicks on book in list
        private async void BookCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedBook = e.CurrentSelection.FirstOrDefault() as BookSearchResult;
            if (selectedBook == null) return;

            // clears selections - tapping same book again works when going back 
            if (sender is CollectionView cv)
                cv.SelectedItem = null;

            await Shell.Current.GoToAsync(nameof(BookDetailPage), new Dictionary<string, object>
            {
                {"Book", selectedBook }
            });
        }
    }
}
