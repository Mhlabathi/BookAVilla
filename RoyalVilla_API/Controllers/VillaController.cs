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
    [Route("api/villa")]
    [ApiController]
    [Authorize(Roles = "Customer, Admin")]
    public class VillaController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public VillaController(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        //GET ALL VILLAS
        [HttpGet]
        [Authorize(Roles = "Admin")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<VillaDTO>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<Object>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<ApiResponse<IEnumerable<VillaDTO>>>> GetVillas()
        {
            var villas = await _context.Villa.ToListAsync();
            var villaDTOs = _mapper.Map<List<VillaDTO>>(villas);
            var response = ApiResponse<IEnumerable<VillaDTO>>.Ok(villaDTOs, "All villas Successfully fetched");
            return Ok(response);
        }


        //GET A VILLA BY ID
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> GetVillaById(int id)
        {
            try
            {
                if(id <= 0)
                {
                    return  ApiResponse<VillaDTO>.BadRequest("Not a valid villa Id", "Villa id is required");
                }

                var villa = await _context.Villa.FirstOrDefaultAsync(u => u.Id == id);

                if (villa == null) {
                    return ApiResponse<VillaDTO>.NotFound("Villa doesn't exist"); ;
                }

                var villaDTO = _mapper.Map<VillaDTO>(villa);
                var response = ApiResponse<VillaDTO>.Ok(villaDTO, "Villa Successfully fetched");

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error retrieving villa {ex.Message}");
            }
        }

        //CREATE A VILLA
        [HttpPost]
        public async Task<ActionResult<ApiResponse<VillaDTO>>> CreateVilla(CreateVillaDTO createVillaDTO)
        {
            try
            {
                if (createVillaDTO == null)
                {
                    return ApiResponse<VillaDTO>.BadRequest("Villa data is required", "Please make sure you provided all info");
                }

                Villa villa = _mapper.Map<Villa>(createVillaDTO);

                await _context.Villa.AddAsync(villa);
                await _context.SaveChangesAsync();

                var villaDTO = _mapper.Map<VillaDTO>(villa);
                var response = ApiResponse<VillaDTO>.CreatedAt(villaDTO, "Villa Successfully created");

                return CreatedAtAction(nameof(CreateVilla), response);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error occured while creating villa {ex.Message}");
            }
        }


        [HttpPut("{id:int}")]
        public async Task<ActionResult<UpdateVillaDTO>> UpdateVilla(int id, UpdateVillaDTO updateVillaDTO)
        {
            try
            {
                if (updateVillaDTO == null)
                {
                    return BadRequest("Villa data is required");
                }
                if(id != updateVillaDTO.Id)
                {
                    return BadRequest("Villa ID mismatch");
                }

                var existingVilla = await _context.Villa.FirstOrDefaultAsync(u => u.Id == id);

                if(existingVilla == null)
                {
                    return NotFound("Villa not found");
                }

                _mapper.Map(updateVillaDTO, existingVilla);
                existingVilla.UpdateDate = DateTime.UtcNow;
                await _context.SaveChangesAsync(); // Save changes to the database

                return Ok(updateVillaDTO);
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status500InternalServerError,
                    $"Error occured while creating villa {ex.Message}");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult<VillaDTO>> deleteVilla(int id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest("Villa id is required");
                }

                var existingVilla = await _context.Villa.FirstOrDefaultAsync(u => u.Id == id);

                if (existingVilla == null)
                {
                    return NotFound("Villa not found");
                }

                _context.Remove(existingVilla); // Save changes to the database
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
