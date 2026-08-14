using CineBook.DTOs;

namespace Cinebook.Services
{
    public interface IScheduleService
    {
        Task<List<ScheduleResponse>> GetAllAsync();
        Task<ScheduleResponse?> GetByIdAsync(long id);
    }

}
