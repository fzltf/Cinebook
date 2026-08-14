using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinebook.Models
{
    [Table("USER")]
    public class User
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [Required]
        [Column("EMAIL")]
        [MaxLength(100)]
        public string Email { get; set; } = String.Empty;

        [Required]
        [Column("PASSWORD")]
        [MaxLength(255)]
        public string Password { get; set; } = String.Empty;

        [Required]
        [Column("NAMA")]
        [MaxLength(100)]
        public string Nama {  get; set; }

        public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    }
}
