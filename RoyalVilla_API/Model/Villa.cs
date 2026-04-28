using System.ComponentModel.DataAnnotations;

namespace RoyalVilla_API.Model
{
    public class Villa
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public required string Name { get; set; }
        public string? Details { get; set; }
        public double Rate { get; set; }
        
        public int Sqrft { get; set; }
        public int Occupancy { get; set; }
        public string? ImgUrl { get; set; }
        public DateTime CreateDate { get; set; }
        public DateTime? UpdateDate { get; set; }

        public IEnumerable<VillaAmenities>? Amenities { get; set; }
    }
}
