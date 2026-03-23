using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace RoyalVilla_API.Model
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [Required]
        [EmailAddress]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Role { get; set; } = "Customer";
        public DateTime CreatedDate { get; set; }
        public DateTime UpdateDate { get; set; }
    }
}
