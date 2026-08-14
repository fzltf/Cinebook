using Cinebook.DTOs;
using Cinebook.Models;

namespace Cinebook.Services
{
    public interface IBookingService
    {
        Task<Booking?> GetByIdAsync(long id);
        Task<List<Booking>> GetAllAsync(string? status, DateTime? date);
        // Task<BookingDetailResponse?> CreateAsync(CreateBookingRequest request); sebelum
        Task<BookingDetailResponse?> CreateAsync(CreateBookingRequest request, long userId); //sesudah
        Task<BookingDetailResponse?> UpdateAsync(long id, CreateBookingRequest request);
        Task<bool> CancelAsync(long id);
        BookingDetailResponse ToDetailResponse(Booking booking);
    }


}
