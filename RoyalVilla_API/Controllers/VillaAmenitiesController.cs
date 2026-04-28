using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RoyalVilla_API.Data;
using RoyalVilla_API.Model;
using RoyalVilla_API.Model.DTO;
using System.Threading.Tasks;

namespace RoyalVilla_API.Controllers
{
    [Route("api/villa-amenities")]
    [ApiController]
    public class VillaAmenitiesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public VillaAmenitiesController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        //GET ALL VILLAS
        [HttpGet]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaAmenitiesDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<Object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VillaAmenitiesDTO>>>> GetVillaAmenities()
        {
            var villaAmenities = await _context.VillaAmenities.ToListAsync();
            var villaAmenitiesDTOs = _mapper.Map<List<VillaAmenitiesDTO>>(villaAmenities);
            var response = ApiResponse<IEnumerable<VillaAmenitiesDTO>>.Ok(villaAmenitiesDTOs, "All villas amenities Successfully fetched");
            return Ok(response);
        }


        //GET A VILLA AMENITIES BY ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<VillaAmenitiesDTO>>> GetVillaAmenityById(int id)
        {
            try
            {
                if(id <= 0)
                {
                    return  ApiResponse<VillaAmenitiesDTO>.BadRequest("Not a valid villa Id", "Villa id is required");
                }

                var villaAmenity = await _context.VillaAmenities.FirstOrDefaultAsync(u => u.Id == id);

                if (villaAmenity == null) {
                    return ApiResponse<VillaAmenitiesDTO>.NotFound("Villa doesn't exist"); ;
                }

                var villaAmenitiesDTO = _mapper.Map<VillaAmenitiesDTO>(villaAmenity);
                var response = ApiResponse<VillaAmenitiesDTO>.Ok(villaAmenitiesDTO, "Villa Successfully fetched");

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving villa {ex.Message}");
            }
        }

        //CREATE A VILLA AMENITY
        [HttpPost]
        public async Task<ActionResult<ApiResponse<VillaAmenitiesDTO>>> CreateVillaAmenity(VillaAmenitiesCreateDTO villaAmenitiesCreateDTO)
        {
            try
            {
                if (villaAmenitiesCreateDTO == null)
                {
                    return ApiResponse<VillaAmenitiesDTO>.BadRequest("Villa data is required", "Please make sure you provided all info");
                }

                var villaExists = await _context.Villa.FirstOrDefaultAsync(u => u.Id == villaAmenitiesCreateDTO.VillaId);

                if(villaExists == null)
                {
                    return BadRequest(ApiResponse<object>.BadRequest($"Villa with id {villaAmenitiesCreateDTO.VillaId} does not exist", "Erro with no existing Villa"));
                }

                VillaAmenities villaAmenities = _mapper.Map<VillaAmenities>(villaAmenitiesCreateDTO);

                await _context.VillaAmenities.AddAsync(villaAmenities);
                await _context.SaveChangesAsync();

                var villaAmenitiesDTO = _mapper.Map<VillaAmenitiesDTO>(villaAmenities);
                var response = ApiResponse<VillaAmenitiesDTO>.CreatedAt(villaAmenitiesDTO, "Villa Amenity Successfully created");

                return CreatedAtAction(nameof(CreateVillaAmenity), response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error occured while creating villa {ex.Message}");
            }
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<VillaAmenitiesUpdateDTO>> UpdateVillaAmenities(int id, [FromBody] VillaAmenitiesDTO villaAmenitiesDTO)
        {
            try
            {
                if (villaAmenitiesDTO == null)
                {
                    return BadRequest("Villa data is required");
                }
                if(id != villaAmenitiesDTO.Id)
                {
                    return BadRequest("Villa ID mismatch");
                }

                var existingVillaAmenities = await _context.VillaAmenities.FirstOrDefaultAsync(u => u.Id == id);

                if(existingVillaAmenities == null)
                {
                    return NotFound("Villa not found");
                }

                _mapper.Map(villaAmenitiesDTO, existingVillaAmenities);
                await _context.SaveChangesAsync(); // Save changes to the database

                return Ok(villaAmenitiesDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error occured while creating villa {ex.Message}");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<VillaDTO>> deleteVillaAmenities(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Villa id is required");
                }

                var existingVillaAmenities = await _context.VillaAmenities.FirstOrDefaultAsync(u => u.Id == id);

                if (existingVillaAmenities == null)
                {
                    return NotFound("Villa not found");
                }

                _context.Remove(existingVillaAmenities); // Save changes to the database
                await _context.SaveChangesAsync();

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error occured while creating villa {ex.Message}");
            }
        }
    }
}
