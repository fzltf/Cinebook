using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cinebook.Models
{
    [Table("THEATER")]
    public class Theater
    {
        [Key]
        [Column("ID")]
        public long Id { get; set; }

        [Required]
        [Column("NAME")]
        [MaxLength(100)]
        public string Name { get; set; }

        //[Required]
        [Column("LOCATION")]
        [MaxLength(255)]
        public string Location { get; set; }

        public ICollection<Schedule> Schedules { get; set; } = new List<Schedule>();

    }
}
