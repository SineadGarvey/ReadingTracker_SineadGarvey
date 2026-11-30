using ReadingTracker_SineadGarvey.ViewModel;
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
     
    }
}
