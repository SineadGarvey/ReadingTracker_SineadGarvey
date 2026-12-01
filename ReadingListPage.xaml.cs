using ReadingTracker_SineadGarvey.Models;

namespace ReadingTracker_SineadGarvey;

public partial class ReadingListPage : ContentPage
{
    public ReadingListPage()
    {
        InitializeComponent();
        BindingContext = App.ReadingList;
    }

    // adding on appearing event
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (App.ReadingList.Books.Count == 0)
        {
            await App.ReadingList.LoadBookAsync();
        }
    }

    // adding Add book clicked event
    private async void AddBook_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(BookEditPage));
    }


    // adding Saved books _ selection changed event
    private async void SavedBooks_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedBook = e.CurrentSelection.FirstOrDefault() as SavedBook;
        if (selectedBook == null) return;

        if (sender is CollectionView cv)
            cv.SelectedItem = null;

        await Shell.Current.GoToAsync(nameof(BookEditPage), new Dictionary<string, object>
            {
                { "Book", selectedBook }
            });
    }
}