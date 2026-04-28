using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens;
using RoyalVilla_API.Data;
using RoyalVilla_API.Model;
using RoyalVilla_API.Model.DTO;
using System.Security.Claims;
using System.Text;
using System.IdentityModel.Tokens.Jwt;

namespace RoyalVilla_API.Services
{
    public class AuthService : IAuthService
    {
        private ApplicationDbContext _db;
        private readonly IConfiguration _configuration;
        private IMapper _mapper;

        public AuthService(ApplicationDbContext db, IConfiguration configuration, IMapper mapper) 
        {
            _db = db;
            _configuration = configuration;
            _mapper = mapper;
        }
        public async Task<bool> IsEmailExistAsync(string email)
        {
            return await _db.Users.AnyAsync( u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<LoginResponseDTO?> LoginAsync(LoginRequestDTO loginRequestDTO)
        {
            try
            {
                User? user = await _db.Users.FirstOrDefaultAsync(u => u.Email.ToLower() == loginRequestDTO.Email.ToLower());

                if (user == null)
                {
                    return null;
                }

                //Generate Token
                var token = GenerateJwtToken(user);

                UserDTO userDTO = _mapper.Map<UserDTO>(user);
                return new LoginResponseDTO { 
                    UserDTO = userDTO,
                    Token = token
                };
            }
            catch( Exception ex)
            {
                throw new InvalidOperationException("An unexpected error occured during login", ex);
            }
        }

        public async Task<UserDTO?> RegisterAsync(RegisterationRequestDTO registerationRequestDTO)
        {
            if (await IsEmailExistAsync(registerationRequestDTO.Email))
            {
                throw new InvalidOperationException($"User with email '{registerationRequestDTO.Email}' Aleady exists");
            }

            User user = new User
            {
                Email = registerationRequestDTO.Email ,
                Name = registerationRequestDTO.Name ,
                Password = registerationRequestDTO.Password ,
                Role = registerationRequestDTO.Role ,
                CreatedDate = DateTime.UtcNow ,
            };

            await _db.Users.AddAsync(user);
            await _db.SaveChangesAsync();

            return _mapper.Map<UserDTO>(user);
        }

        public string GenerateJwtToken(User user) 
        {
            var key = Encoding.ASCII.GetBytes(_configuration.GetSection("JwtSettings")["Secrete"]);

            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                    new Claim(ClaimTypes.NameIdentifier, user.Email),
                    new Claim(ClaimTypes.NameIdentifier, user.Name),
                    new Claim(ClaimTypes.NameIdentifier, user.Role),
                }),
                Expires = DateTime.UtcNow.AddDays(7),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            };

            var tokenHandler = new JwtSecurityTokenHandler();
            var token = tokenHandler.CreateToken(tokenDescriptor);

            return tokenHandler.WriteToken(token);
        }
    }
}
