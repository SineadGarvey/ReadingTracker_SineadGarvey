using ReadingTracker_SineadGarvey.ViewModel;

namespace ReadingTracker_SineadGarvey
{
    public partial class App : Application
    {
        // creating shared internet client used by all pages
        public static HttpClient Http { get; } = new();
        public App()
        {
            InitializeComponent();
            AppSettings.ApplyTheme();
            // identifies our app to Open Library(required by API)
            Http.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0");
         
        }
         public static ReadingListViewModel ReadingList { get; } = new ReadingListViewModel();
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}