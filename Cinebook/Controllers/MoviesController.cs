using Microsoft.AspNetCore.Mvc;
using System.ComponentModel;
using Cinebook.Services;
using System.Threading.Tasks;

namespace CineBook.Controllers
{
    [ApiController]
    [Route("api/movies")]
    public class MoviesController : ControllerBase
    {
        private readonly IMovieService _movieService;

        public MoviesController(IMovieService movieService)
        {
            _movieService = movieService;
        }

        //[HttpGet]
        //public IActionResult GetMovies()
        //{
        //    throw new Exception("Test Middle");
        //}

        //[HttpPost]
        //public IActionResult CreateMovie()
        //{
        //    return Created("api/movies/1", "movie baru dibuat");
        //}

        //[HttpPost]
        //[Route(CreateBookingNew)]


        [HttpGet] // GET /api/movies?search=&page=&limit=
        public async Task<IActionResult> GetMovies(
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int limit = 10)
        {
           // throw new Exception("Test Middle");
            var movies = await _movieService.GetAllAsync(search, page, limit);
            return Ok(movies);
        }
    }
}

