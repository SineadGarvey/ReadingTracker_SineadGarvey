using ReadingTracker_SineadGarvey.Models;
namespace ReadingTracker_SineadGarvey;

[QueryProperty(nameof(Book), "Book")]
public partial class BookDetailPage : ContentPage
{
	private BookSearchResult? _book;
	private bool? _isWide;

	public BookSearchResult? Book
	{
		get => _book;
		set
		{
			_book = value;
			BindingContext = _book;
		}
	}
	
	
	public BookDetailPage()
	{
		InitializeComponent();
	}

    // adapts layout - side by side on windows and stacked on android 
    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
		if (width <= 0 || height <= 0) return;

		bool wide = width > 600;
		if (_isWide == wide) return;
		_isWide = wide;

		if(wide)
		{
			DetailGrid.RowDefinitions = new RowDefinitionCollection { new RowDefinition(GridLength.Auto) };
			DetailGrid.ColumnDefinitions = new ColumnDefinitionCollection
			{
				new ColumnDefinition(GridLength.Auto),
				new ColumnDefinition(GridLength.Star)
			};

			Grid.SetRow(CoverImage, 0);
            Grid.SetColumn(CoverImage, 0);
			Grid.SetRow(InfoLayout, 0);
            Grid.SetColumn(InfoLayout, 1);

        }
		else
		{
            DetailGrid.ColumnDefinitions = new ColumnDefinitionCollection { new ColumnDefinition(GridLength.Star) };
            DetailGrid.RowDefinitions = new RowDefinitionCollection
                {
                    new RowDefinition(GridLength.Auto),
                    new RowDefinition(GridLength.Auto)
                };
            Grid.SetRow(CoverImage, 0);
            Grid.SetColumn(CoverImage, 0);
            Grid.SetRow(InfoLayout, 1);
            Grid.SetColumn(InfoLayout, 0);
        }
    }

	
}