using Microsoft.AspNetCore.Mvc;
using BeinHazmanimFinderAPI.Repos;
using BeinHazmanimFinderAPI.Models;
using BeinHazmanimFinderAPI.Services;

namespace BeinHazmanimFinderAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AccommodationController : ControllerBase
    {
        private readonly IAccommodationRepo _accommodationRepo;
        private readonly IUserServices _userServices;

        public AccommodationController(
            IAccommodationRepo accommodationRepo,
            IUserServices userServices
        )
        {
            _accommodationRepo = accommodationRepo;
            _userServices = userServices;
        }


        //GET /api/accommodations
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Accommodation>>> GetAll()
        {
            var all = await _accommodationRepo.GetAllAsync();
            return Ok(all);
        }

        //GET /api/accommodations/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Accommodation>> GetById(int id)
        {
            var exist = await _accommodationRepo.GetById(id);
            if(exist == null) return NotFound();

            return Ok(exist);
        }

        //POST /api/accommodations
        [HttpPost]
        public async Task<ActionResult<Accommodation>> Create([FromBody]Accommodation accommodation)
        {
            var created = await _accommodationRepo.Create(accommodation);
            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id },
                created
            );
        }

        //PUT /api/accommodations/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Accommodation accommodation)
        {
            var exist = await _accommodationRepo.Update(id, accommodation);
            if(exist == null) return NotFound();

            return NoContent();
        }

        //DELETE /api/accommodations/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exist = await _accommodationRepo.Delete(id);
            if(!exist) return NotFound();

            return NoContent();
        }

        //GET /api/accommodations/search?
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Accommodation>>> SearchAccommodation(
            [FromQuery] string? city,
            [FromQuery] decimal? maxPrice,
            [FromQuery] bool? accessible
        )
        {
            var search = await _userServices.SearchAccommodation(city, maxPrice, accessible);
            return Ok(search);
        }

        //GET /api/accommodations/types
        [HttpGet("types")]
        public async Task<ActionResult<IEnumerable<string>>> DistinctTypes()
        {
            var result = await _userServices.DistinctAccommodationTypes();
            string types = "";
            foreach (var item in result)
            {
                types += item + "\n";
            }
            return Ok(types);
        }
    }
}