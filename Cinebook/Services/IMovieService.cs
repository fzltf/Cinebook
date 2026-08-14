using Cinebook.Models;

namespace Cinebook.Services
{
    public interface IMovieService
    {
        Task<List<Movie>> GetAllAsync(string? search, int page, int limit);
        Task<Movie?> GetByIdAsync(long id);
        //Task<string> CreateAsync(string title);
    }
}
