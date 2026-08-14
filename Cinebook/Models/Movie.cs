using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinebook.Models
{
    [Table("MOVIE")]
    public class Movie
    {
        [Key]
        [Column("ID")]

        public long Id { get; set; }

        [Required]
        [Column("TITLE")]
        [MaxLength(255)]

        public string Title { get; set; } = string.Empty;

        [Column("DESCRIPTION")]
        public string? Description { get; set; }

        [Column("DURATION")]
        public int Duration { get; set; }

        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();
    }
}
