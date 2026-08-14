using System.ComponentModel.DataAnnotations;

namespace Cinebook.DTOs
{
    public class CreateBookingRequest
    {
        public long ScheduleId { get; set; }
        public List<long> SeatIds { get; set; } = new();
        public int TotalTickets { get; set; }
        public decimal TotalPrice { get; set; }
    }

}


