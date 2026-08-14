using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinebook.Models
{
    [Table("BOOKING_SEAT")]
    public class BookingSeat
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [Column("BOOKING_ID")]
        [ForeignKey(nameof(Booking))]
        public long BookingId { get; set; }
        public Booking? Booking { get; set; }

        [Column("SEAT_ID")]
        [ForeignKey(nameof(Seat))]
        public long SeatId { get; set; }
        public Seat? Seat { get; set; }
    }
}
