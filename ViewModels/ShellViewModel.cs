using Microsoft.Extensions.DependencyInjection;
using MovieManager.Helpers;
using MovieManager.Navigation;
using MovieManager.Services;
using MovieManager.ViewModels.Base;
using System.Windows.Input;

namespace MovieManager.ViewModels
{
    public class ShellViewModel: ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IServiceProvider _serviceProvider;

        private ViewModelBase _currentPage;
        public ViewModelBase CurrentPage
        {
            get => _currentPage;
            set
            {
                _currentPage = value;
                OnPropertyChanged(nameof(CurrentPage));
            }
        }

        private AppPage _selectedPage;
        public AppPage SelectedPage
        {
            get => _selectedPage;
            set
            {
                _selectedPage = value;
                OnPropertyChanged(nameof(SelectedPage));
            }
        }
        public ShellViewModel(INavigationService navigationService, IServiceProvider serviceProvider)
        {
            _navigationService = navigationService;
            _serviceProvider = serviceProvider;

            NavigateHomeCommand = new RelayCommand(NavigateHome);
            NavigateMoviesCommand = new RelayCommand(NavigateMovies);
            LogoutCommand = new RelayCommand(Logout);
            NavigateUploadMovieCommand = new RelayCommand(NavigateUploadMovie);

            HomeViewModel = _serviceProvider.GetRequiredService<HomeViewModel>();
            MoviesViewModel = _serviceProvider.GetRequiredService<MoviesViewModel>();

            // Default page
            CurrentPage = HomeViewModel;
        }

        // Internal pages
        public HomeViewModel HomeViewModel { get; }
        public MoviesViewModel MoviesViewModel { get; }

        // Sidebar navigation commands
        public ICommand NavigateHomeCommand { get; }
        public ICommand NavigateMoviesCommand { get; }
        public ICommand LogoutCommand { get; }
        public ICommand NavigateUploadMovieCommand { get; }

        private void NavigateUploadMovie(object param)
        {
            CurrentPage = _serviceProvider.GetRequiredService<UploadMovieViewModel>();
            SelectedPage = AppPage.UploadMovie;
        }

        private void Logout(object param)
        {
            // Clear session or user state here if needed

            // Navigate back to login
            _navigationService.NavigateToLogin();
        }
        private void NavigateHome(object param)
        {
            CurrentPage = _serviceProvider.GetRequiredService<HomeViewModel>();
            SelectedPage = AppPage.Home;
        }
        private void NavigateMovies(object param)
        {
            CurrentPage = _serviceProvider.GetRequiredService<MoviesViewModel>();
            SelectedPage = AppPage.Movies;
        }
    }
}
