using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinebook.Models
{
    public enum BookingStatus
    {
        PENDING,
        SUCCESS,
        CANCELLED
    }

    [Table("BOOKING")]
    public class Booking
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }
       

        [Column("USER_ID")]
        [ForeignKey(nameof(User))]
        public long UserId { get; set; }
        public User? User { get; set; }

        [Column("SCHEDULE_ID")]
        [ForeignKey(nameof(Schedule))]
        public long ScheduleId { get; set; }
        public Schedule? Schedule { get; set; }

        [Column("TOTAL_TICKETS")]
        public int TotalTickets { get; set; }


        [Column("TOtal_PRICE", TypeName = "decimal(10,2)")]
        public decimal TotalPrice { get; set; }

        [Column("STATUS")]
        public BookingStatus Status {get; set;} = BookingStatus.PENDING;

        public ICollection<BookingSeat> BookingSeats { get; set; } = new List<BookingSeat>();

    }
}
