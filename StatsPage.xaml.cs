using ReadingTracker_SineadGarvey.ViewModel;

namespace ReadingTracker_SineadGarvey
{
    public partial class StatsPage : ContentPage
    {
        private readonly StatsViewModel _viewModel;

        public StatsPage()
        {
            InitializeComponent();
            _viewModel = new StatsViewModel();
            BindingContext = _viewModel;
            GoalEntry.Text = _viewModel.AnnualGoal.ToString();
        }

        // Runs every time the user switches to the Stats tab
        protected override async void OnAppearing()
        {
            base.OnAppearing();

            // Make sure saved books are loaded even if the user opens Stats before Reading List
            if (App.ReadingList.Books.Count == 0)
            {
                await App.ReadingList.LoadBookAsync();
            }

            _viewModel.RefreshStats(App.ReadingList.Books);
            GoalEntry.Text = _viewModel.AnnualGoal.ToString();

            // Smoothly animate the progress bar to the latest goal percentage
            ChallengeProgressBar.Progress = 0;
            await ChallengeProgressBar.ProgressTo(_viewModel.GoalProgress, 500, Easing.CubicOut);
        }

        // Code-behind for Save Goal button: validates input, saves to Preferences, and updates the bar
        private async void SaveGoal_Clicked(object sender, EventArgs e)
        {
            string input = GoalEntry.Text?.Trim() ?? "";

            if (!int.TryParse(input, out int newGoal) || newGoal < 1 || newGoal > 500)
            {
                await DisplayAlertAsync("Invalid Goal", "Please enter a whole number between 1 and 500.", "OK");
                return;
            }

            _viewModel.UpdateGoal(newGoal);
            _viewModel.RefreshStats(App.ReadingList.Books);
            await ChallengeProgressBar.ProgressTo(_viewModel.GoalProgress, 400, Easing.CubicOut);
        }
    }
}
