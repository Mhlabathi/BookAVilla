using System.ComponentModel.DataAnnotations;

namespace RoyalVilla_API.Model.DTO
{
    public class UpdateVillaDTO
    {
        [Required]
        public required int Id { get; set; }
        
        public required string Name { get; set; }
        public string? Details { get; set; }
        public double Rate { get; set; }
        public int Sqrft { get; set; }
        public int Occupancy { get; set; }
        public string? ImageUrl { get; set; }
    }
}
