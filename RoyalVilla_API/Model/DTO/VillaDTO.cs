using System.ComponentModel.DataAnnotations;

namespace RoyalVilla_API.Model.DTO
{
    public class VillaDTO
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public string? Details { get; set; }
        public double Rate { get; set; }
        public int Sqrft { get; set; }
        public int Occupancy { get; set; }
        public string? ImgUrl { get; set; }
    }
}
