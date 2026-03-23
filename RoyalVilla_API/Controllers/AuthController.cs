using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Data;
using RoyalVilla_API.Model;
using RoyalVilla_API.Model.DTO;
using RoyalVilla_API.Services;

namespace RoyalVilla_API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("/login")]
        [ProducesResponseType(typeof(ApiResponse<LoginResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<Object>), StatusCodes.Status500InternalServerError)]
        [ProducesResponseType(typeof(ApiResponse<Object>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(ApiResponse<Object>), StatusCodes.Status409Conflict)]
        public async Task<ActionResult<ApiResponse<LoginResponseDTO>>> Login([FromBody] LoginRequestDTO loginRequestDTO)
        {
            try
            {
                if (loginRequestDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Login Data is required", "Please fill all fields"));
                }

                LoginResponseDTO? loginResponseDTO = await _authService.LoginAsync(loginRequestDTO);
                if (loginResponseDTO == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest("Not Found", "Login Failed"));
                }

                //auth service
                var response = ApiResponse<LoginResponseDTO>.Ok(loginResponseDTO, "Login Successfully");
                return Ok(response);
            }
            catch (Exception ex) 
            {
                var errorResponse = ApiResponse<object>.Error("An error occured", 500, ex.Message);
                return StatusCode(500, errorResponse);
            }
            
        }

        //REGISTER USER
        [HttpPost("/register")]
        [ProducesResponseType(typeof(ApiResponse<UserDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<Object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<UserDTO>>> Register([FromBody]RegisterationRequestDTO registerationRequestDTO)
        {
            if (registerationRequestDTO == null)
            {
                return BadRequest(ApiResponse<object>.BadRequest("Registration Data is required", "Please fill all fields"));
            }

            UserDTO? userDTO = await _authService.RegisterAsync(registerationRequestDTO);
            //auth service
            var response = ApiResponse<UserDTO>.CreatedAt(userDTO, "Registered Successfully");
            return CreatedAtAction(nameof(Register), response);
        }

    }
}
