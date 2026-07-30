
using BeinHazmanimFinderAPI.Models;
using BeinHazmanimFinderAPI.Repos;
using BeinHazmanimFinderAPI.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace BeinHazmanimFinderAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ActivityPlaceController : ControllerBase
    {
        private readonly IActivityPlaceRepo _activityPlaceRepo;
        private readonly IUserServices _userServices;

        public ActivityPlaceController(
            IActivityPlaceRepo activityPlaceRepo,
            IUserServices userServices
        )
        {
            _activityPlaceRepo = activityPlaceRepo;
            _userServices = userServices;
        }

        //GET /api/activityplaces
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActivityPlace>>> GetAll()
        {
            var all = await _activityPlaceRepo.GetAll();
            return Ok(all);
        }

        //GET /api/activityplaces/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<ActivityPlace>> GetById(int id)
        {
            var exist = await _activityPlaceRepo.GetById(id);
            if(exist == null) return NotFound();

            return Ok(exist);
        }

        //POST /api/activityplaces
        [HttpPost]
        public async Task<ActionResult<ActivityPlace>> Create(ActivityPlace activityPlace)
        {
            var created = await _activityPlaceRepo.Create(activityPlace);

            return CreatedAtAction(
                nameof(GetById),
                new { id = created.Id},
                created
            );
        }

        //PUT /api/activityplaces/{id}
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, ActivityPlace activityPlace)
        {
            var exist = await _activityPlaceRepo.Update(id, activityPlace);
            if(exist == null) return NotFound();

            return NoContent();
        }

        //DELETE /api/activityplaces/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exist = await _activityPlaceRepo.Delete(id);
            if(!exist) return NotFound();

            return NoContent();
        }

        //GET /api/activityplaces/search?
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ActivityPlace>>> SearchActivityPlaces(
            [FromQuery] string? category, 
            [FromQuery] string? city, 
            [FromQuery] decimal? naxPrice, 
            [FromQuery] string audience
        )
        {
            var search = await _userServices.SearchActivityPlaces(category, city, naxPrice, audience);
            return Ok(search);
        }
    }
}