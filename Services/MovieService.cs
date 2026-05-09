using MovieManager.Models;
using System.IO;

namespace MovieManager.Services
{
    public class MovieService : IMovieService
    {
        public Task<List<Movie>> GetMoviesAsync()
        {
            return Task.FromResult(new List<Movie>
            {
                new Movie
                {
                    Genre="TEST",
                    PosterUrl="TEST",
                    Title="TEST",
                    Year=2026,
                    VideoSource=Path.GetFullPath("Assets/2026-03-17 06-54-19.mp4"),

                }
            });
        }
    }
}
