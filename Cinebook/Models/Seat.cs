using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinebook.Models
{
    [Table("SEAT")]
    public class Seat
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [Column("SCHEDULE_ID")]
        [ForeignKey(nameof(Schedule))]
        public long ScheduleId { get; set; }
        public Schedule? Schedule { get; set; }

        [Column("SEAT_NUMBER")]
        public string SeatNumber { get; set; } = string.Empty;

        [Column("IS_AVAILABLE")]
        public bool IsAvailable { get; set; } = true;

        public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();
    }
}
