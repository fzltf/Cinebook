using Cinebook.Models;

namespace Cinebook.Services
{
    public interface ISeatService
    {
        Task<List<Seat>> GetByScheduleIdAsync(long scheduleId);
    }

}
