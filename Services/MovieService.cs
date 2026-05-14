using MovieManager.Models;
using System.IO;
using System.Net.Http;

namespace MovieManager.Services
{
    public class MovieService : IMovieService
    {
        //private HttpClient httpClient = new HttpClient() { BaseAddress =new Uri("")};

        public async Task<List<Movie>> GetMoviesAsync()
        {
            //var response = await httpClient.GetAsync("");

            return await Task.FromResult(new List<Movie>
            {
                new Movie
                {
                    Genre="TEST",
                    PosterUrl="https://cdn.pixabay.com/photo/2023/07/20/00/02/retro-8138124_1280.png",
                    Title="TEST",
                    Year=2026,
                    VideoSource=Path.GetFullPath("Assets/2026-03-17 06-54-19.mp4"),
                }

            });

            //return [];
        }

        public async Task UploadMovie()
        {
            using HttpClient httpClient = new HttpClient();
            using MultipartFormDataContent? form = new MultipartFormDataContent();

            form.Add(new StringContent(""), "");
        }
    }
}
