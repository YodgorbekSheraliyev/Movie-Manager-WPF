using MovieManager.Helpers;
using MovieManager.Models;
using MovieManager.Navigation;
using MovieManager.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MovieManager.ViewModels
{
    public class HomeViewModel : ViewModelBase
    {
        public INavigationService _navigationService;
        // Movie preview list
        public ObservableCollection<Movie> RecentMovies { get; set; }

        // Selected Movie in the preview list
        public Movie? _selectedMovie;
        public Movie? SelectedMovie
        {
            get => _selectedMovie;
            set
            {
                _selectedMovie = value;
                OnPropertyChanged(nameof(SelectedMovie));
            }
        }

        // Commands
        public ICommand OpenMovieCommand { get; }
        public ICommand OpenMoviesLibraryCommand { get; }

        public HomeViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            RecentMovies = new ObservableCollection<Movie>
            {
                new Movie { Title = "Inception", Genre = "Sci-Fi", Year = 2010, PosterUrl="https://cdn.pixabay.com/photo/2023/07/20/00/02/retro-8138124_1280.png" },
                new Movie { Title = "The Dark Knight", Genre = "Action", Year = 2008, PosterUrl="/Images/IMG_0810.PNG" },
                new Movie { Title = "Interstellar", Genre = "Sci-Fi", Year = 2014 },
                new Movie { Title = "Inception", Genre = "Sci-Fi", Year = 2010 },
                new Movie { Title = "The Dark Knight", Genre = "Action", Year = 2008 },
                new Movie { Title = "Interstellar", Genre = "Sci-Fi", Year = 2014 },
                new Movie { Title = "Inception", Genre = "Sci-Fi", Year = 2010 },
                new Movie { Title = "The Dark Knight", Genre = "Action", Year = 2008 },
                new Movie { Title = "Interstellar", Genre = "Sci-Fi", Year = 2014 },
                new Movie { Title = "Inception", Genre = "Sci-Fi", Year = 2010 },
                new Movie { Title = "The Dark Knight", Genre = "Action", Year = 2008 },
                new Movie { Title = "Interstellar", Genre = "Sci-Fi", Year = 2014 },
            };

            // Commands
            OpenMovieCommand = new RelayCommand(param =>
            {
                if (param is Movie movie)
                    OpenMovieDetails(movie);
            });

            OpenMoviesLibraryCommand = new RelayCommand(param =>
            {
                OpenMoviesLibrary();
            });
            _navigationService = navigationService;
        }

        private void OpenMovieDetails(Movie movie)
        {
            System.Diagnostics.Debug.WriteLine($"Open movie: {movie.Title}");

        }

        private void OpenMoviesLibrary()
        {
            // Here you would navigate to MoviesViewModel full list
            System.Diagnostics.Debug.WriteLine("Navigate to full Movies Library");
        }
    }
}
