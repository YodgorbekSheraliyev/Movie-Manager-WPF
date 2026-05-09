using Microsoft.Extensions.DependencyInjection;
using MovieManager.Navigation;
using MovieManager.ViewModels;
using System.Configuration;
using System.Data;
using System.Windows;

namespace MovieManager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var window = new MainWindow
            {
                DataContext = new MainViewModel()
            };

            window.Show();
        }
    }

}
