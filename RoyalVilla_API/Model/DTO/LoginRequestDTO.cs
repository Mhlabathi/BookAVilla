using System.ComponentModel.DataAnnotations;

namespace RoyalVilla_API.Model.DTO
{
    public class LoginRequestDTO
    {
        [Required]
        public required string Email { get; set; }

        [Required]
        public required string Password { get; set; }
    }
}
