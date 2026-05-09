using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MovieManager.Navigation;
using MovieManager.Services;
using MovieManager.ViewModels;
using System.Windows;

namespace MovieManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static IHost AppHost { get; private set; }
        public App()
        {
            AppHost = Host.CreateDefaultBuilder().ConfigureServices((context, services) =>
            {
                // ViewModels
                services.AddSingleton<MainViewModel>();

                services.AddTransient<HomeViewModel>();
                services.AddTransient<LoginViewModel>();
                services.AddTransient<RegisterViewModel>();
                services.AddTransient<MoviesViewModel>();
                services.AddTransient<ShellViewModel>();
                services.AddTransient<UploadMovieViewModel>();
                services.AddTransient<VideoPlayerViewModel>();
                
                // Services
                services.AddSingleton<INavigationService, NavigationService>();
                services.AddSingleton<IMovieService, MovieService>();


                // Windows
                services.AddSingleton<MainWindow>();
            }).Build();
        }

        protected override async void OnStartup(StartupEventArgs e)
        {
            await AppHost.StartAsync();

            var mainWindow = AppHost.Services.GetRequiredService<MainWindow>();
            mainWindow.Show();

            base.OnStartup(e);
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            await AppHost.StopAsync();
            AppHost.Dispose();

            base.OnExit(e);
        }
    }

}
