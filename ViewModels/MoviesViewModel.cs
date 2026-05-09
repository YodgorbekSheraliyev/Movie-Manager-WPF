using MovieManager.Helpers;
using MovieManager.Models;
using MovieManager.Navigation;
using MovieManager.Services;
using MovieManager.ViewModels.Base;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace MovieManager.ViewModels
{
    public class MoviesViewModel : ViewModelBase
    {
        private readonly INavigationService _navigationService;
        private readonly IMovieService _movieService;

        public MoviesViewModel(INavigationService navigationService, IMovieService movieService)
        {
            _navigationService = navigationService;
            _movieService = movieService;

            LoadMovies();
            PlayMovieCommand = new RelayCommand(param =>
            {
                if (param is Movie movie)
                {
                    //_navigationService.NavigateTo(new VideoPlayerViewModel(movie));

                }
            });
        }

        public ObservableCollection<Movie> Movies { get; } = new();
        public ICommand PlayMovieCommand { get; }

        private async void LoadMovies()
        {
            var movies = await _movieService.GetMoviesAsync();
            foreach (var movie in movies)
                Movies.Add(movie);
        }

    }
}