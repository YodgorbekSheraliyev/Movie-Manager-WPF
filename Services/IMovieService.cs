using MovieManager.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MovieManager.Services
{
    public interface IMovieService
    {
        Task<List<Movie>> GetMoviesAsync();
    }
}
