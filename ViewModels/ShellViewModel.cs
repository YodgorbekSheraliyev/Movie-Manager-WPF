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
        public ShellViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;

            NavigateHomeCommand = new RelayCommand(NavigateHome);
            NavigateMoviesCommand = new RelayCommand(NavigateMovies);
            LogoutCommand = new RelayCommand(Logout);
            NavigateUploadMovieCommand = new RelayCommand(NavigateUploadMovie);

            HomeViewModel = new HomeViewModel();
            MoviesViewModel = new MoviesViewModel(_navigationService, new MovieService());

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
            CurrentPage = new UploadMovieViewModel();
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
            CurrentPage = new HomeViewModel();
            SelectedPage = AppPage.Home;
        }
        private void NavigateMovies(object param)
        {
            CurrentPage = new MoviesViewModel(_navigationService, new MovieService());
            SelectedPage = AppPage.Movies;
        }
    }
}
