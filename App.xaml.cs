using Microsoft.Extensions.DependencyInjection;

namespace ReadingTracker_SineadGarvey
{
    public partial class App : Application
    {
        // creating shared internet client used by all pages
        public static HttpClient Http { get; } = new();
        public App()
        {
            InitializeComponent();
            // identifies our app to Open Library(required by API)
            Http.DefaultRequestHeaders.UserAgent.ParseAdd("ReadingTracker/1.0");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}