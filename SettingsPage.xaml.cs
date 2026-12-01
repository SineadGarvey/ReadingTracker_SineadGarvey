namespace ReadingTracker_SineadGarvey
{
    public partial class SettingsPage : ContentPage
    {
        // Prevents SelectedIndexChanged from running while we load saved values on startup
        private bool _isLoading = true;

        public SettingsPage()
        {
            InitializeComponent();
            LoadCurrentSettings();
        }

        private void LoadCurrentSettings()
        {
            _isLoading = true;
            ThemePicker.SelectedItem = AppSettings.Theme;
            SortPicker.SelectedItem = AppSettings.DefaultSort;
            CoverSizePicker.SelectedItem = AppSettings.CoverSize;
            _isLoading = false;
        }

        // Code-behind for Appearance picker: saves preference and updates app theme immediately
        private void ThemePicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            string selected = ThemePicker.SelectedItem?.ToString() ?? "System";
            AppSettings.Theme = selected;
        }

        // Code-behind for Default Sort picker: saves preference and re-sorts the saved library
        private void SortPicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            string selected = SortPicker.SelectedItem?.ToString() ?? "Title";
            AppSettings.DefaultSort = selected;

            if (App.ReadingList.Books.Count > 0)
            {
                App.ReadingList.SortBooks(selected);
            }
        }

        // Code-behind for Cover Size picker: saves preference and refreshes Reading List thumbnails
        private void CoverSizePicker_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoading) return;

            string selected = CoverSizePicker.SelectedItem?.ToString() ?? "Medium";
            AppSettings.CoverSize = selected;

            if (App.ReadingList.Books.Count > 0)
            {
                App.ReadingList.RefreshBookList();
            }
        }

        // Code-behind for Reset button: restores all settings to defaults
        private async void ResetButton_Clicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlertAsync(
                "Reset Settings",
                "Restore appearance, default sort, and cover size to their default values?",
                "Reset",
                "Cancel");

            if (!confirm) return;

            AppSettings.ResetToDefaults();
            LoadCurrentSettings();

            if (App.ReadingList.Books.Count > 0)
            {
                App.ReadingList.SortBooks(AppSettings.DefaultSort);
                App.ReadingList.RefreshBookList();
            }
        }
    }
}