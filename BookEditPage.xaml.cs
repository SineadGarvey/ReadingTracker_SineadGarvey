using ReadingTracker_SineadGarvey.Models;

namespace ReadingTracker_SineadGarvey;

[QueryProperty(nameof(BookToEdit), "Book")]
public partial class BookEditPage : ContentPage
{
    private SavedBook? _bookToEdit;
    private string _customCoverFileName = "";
    private string _coverImageUrl = "";

    public SavedBook? BookToEdit
    {
        get => _bookToEdit;
        set
        {
            _bookToEdit = value;
            if (_bookToEdit != null)
            {
                Title = "Edit Book";
                TitleEntry.Text = _bookToEdit.Title;
                AuthorEntry.Text = _bookToEdit.Author;
                YearEntry.Text = _bookToEdit.Year > 0 ? _bookToEdit.Year.ToString() : "";
                StatusPicker.SelectedItem = _bookToEdit.Status;
                CurrentPageEntry.Text = _bookToEdit.CurrentPage > 0 ? _bookToEdit.CurrentPage.ToString() : "";
                TotalPagesEntry.Text = _bookToEdit.TotalPages > 0 ? _bookToEdit.TotalPages.ToString() : "";
                RatingPicker.SelectedIndex = Math.Clamp(_bookToEdit.Rating, 0, 5);
                ReviewEditor.Text = _bookToEdit.Review;

                _customCoverFileName = _bookToEdit.CustomCoverFileName;
                _coverImageUrl = _bookToEdit.CoverImageUrl;
                CoverPreview.Source = _bookToEdit.DisplayCover;
                DeleteButton.IsVisible = true;
            }
        }
    }
    public BookEditPage()
    {
        InitializeComponent();
        StatusPicker.SelectedIndex = 0;
        RatingPicker.SelectedIndex = 0;
    }

    // Lets the user pick an image from their device and copies it into AppDataDirectory
    private async void PickCover_Clicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select a book cover image",
                FileTypes = FilePickerFileType.Images
            });

            if (result == null) return;

            string ext = Path.GetExtension(result.FileName);
            if (string.IsNullOrWhiteSpace(ext)) ext = ".jpg";

            string fileName = $"cover_{Guid.NewGuid()}{ext}";
            string destPath = Path.Combine(FileSystem.Current.AppDataDirectory, fileName);

            await using var sourceStream = await result.OpenReadAsync();
            await using var destStream = File.Create(destPath);
            await sourceStream.CopyToAsync(destStream);

            _customCoverFileName = fileName;
            CoverPreview.Source = destPath;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Image Error", $"Could not load that image: {ex.Message}", "OK");
        }
    }
    
    //background code for save button

    private async void SaveButton_Clicked(object sender, EventArgs e)
    {
        string title = TitleEntry.Text?.Trim() ?? "";
        string author = AuthorEntry.Text?.Trim() ?? "";
        string yearText = YearEntry.Text?.Trim() ?? "";
        string currentPageText = CurrentPageEntry.Text?.Trim() ?? "";
        string totalPagesText = TotalPagesEntry.Text?.Trim() ?? "";

        // Validation
        if (string.IsNullOrWhiteSpace(title))
        {
            await DisplayAlertAsync("Missing Title", "Please enter a book title.", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(author))
        {
            await DisplayAlertAsync("Missing Author", "Please enter an author name.", "OK");
            return;
        }

        int year = 0;
        if (!string.IsNullOrWhiteSpace(yearText) &&
            (!int.TryParse(yearText, out year) || year < 0 || year > DateTime.Now.Year + 5))
        {
            await DisplayAlertAsync("Invalid Year", "Please enter a valid publication year.", "OK");
            return;
        }

        int currentPage = 0;
        if (!string.IsNullOrWhiteSpace(currentPageText) &&
            (!int.TryParse(currentPageText, out currentPage) || currentPage < 0))
        {
            await DisplayAlertAsync("Invalid Page", "Current page must be a whole number (0 or higher).", "OK");
            return;
        }

        int totalPages = 0;
        if (!string.IsNullOrWhiteSpace(totalPagesText) &&
            (!int.TryParse(totalPagesText, out totalPages) || totalPages < 0))
        {
            await DisplayAlertAsync("Invalid Page", "Total pages must be a whole number (0 or higher).", "OK");
            return;
        }

        if (totalPages > 0 && currentPage > totalPages)
        {
            await DisplayAlertAsync("Invalid Progress", "Current page cannot be greater than total pages.", "OK");
            return;
        }

        string status = StatusPicker.SelectedItem?.ToString() ?? "Want to Read";

        // Auto-complete page count if marked Completed with total pages filled in
        if (status == "Completed" && totalPages > 0 && currentPage == 0)
            currentPage = totalPages;

        // Track completion date for monthly reading statistics
        DateTime? dateCompleted = status == "Completed"
            ? (_bookToEdit?.DateCompleted ?? DateTime.Now)
            : null;

        var updatedBook = new SavedBook
        {
            Id = _bookToEdit?.Id ?? Guid.NewGuid().ToString(),
            Title = title,
            Author = author,
            Year = year,
            CoverImageUrl = _coverImageUrl,
            CustomCoverFileName = _customCoverFileName,
            Status = status,
            CurrentPage = currentPage,
            TotalPages = totalPages,
            Rating = Math.Max(0, RatingPicker.SelectedIndex),
            Review = ReviewEditor.Text?.Trim() ?? "",
            DateCompleted = dateCompleted
        };

        if (_bookToEdit != null)
        {
            await App.ReadingList.ReplaceBookAsync(_bookToEdit, updatedBook);
        }
        else
        {
            bool added = await App.ReadingList.AddBookAsync(updatedBook);
            if (!added)
            {
                await DisplayAlertAsync("Duplicate Book", "A book with that title and author is already in your list.", "OK");
                return;
            }
        }

        await Shell.Current.GoToAsync("..");
    }

    // background code for delete button
    private async void DeleteButton_Clicked(object sender, EventArgs e)
    {
        if (_bookToEdit == null) return;

        bool confirm = await DisplayAlertAsync(
            "Delete Book",
            $"Remove \"{_bookToEdit.Title}\" from your reading list?",
            "Delete",
            "Cancel");

        if (confirm)
        {
            await App.ReadingList.DeleteBookAsync(_bookToEdit);
            await Shell.Current.GoToAsync("..");
        }

    }
}