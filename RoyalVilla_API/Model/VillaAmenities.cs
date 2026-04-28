using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RoyalVilla_API.Model
{
    public class VillaAmenities
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedDate { get; set; }

        [Required]
        [ForeignKey("Villa")]
        public int VillaId { get; set; }

        public Villa? Villa { get; set; }

    }
}
