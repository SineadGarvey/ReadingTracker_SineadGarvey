namespace ReadingTracker_SineadGarvey;

public partial class ReadingListPage : ContentPage
{
	public ReadingListPage()
	{
		InitializeComponent();
		BindingContext = App.ReadingList;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		if(App.ReadingList.Books.Count ==0)
		{
			await App.ReadingList.LoadBookAsync();
		}
	}
}