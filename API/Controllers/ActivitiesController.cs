using Domain;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Persistence;

namespace API.Controllers
{
    public class ActivitiesController(AppDbContext appDbContext) : BaseApiController
    {
        [HttpGet]
        public async Task<ActionResult<List<Activity>>> GetActivities()
        {
            var activities = await appDbContext.Activities.ToListAsync();
            return Ok(activities);
        }

        [HttpGet("{activityId}")]
        public async Task<ActionResult<Activity>> GetActivityDetail(string activityId)
        {
            var activity = await appDbContext.Activities.FindAsync(activityId);

            if(activity == null) return NotFound();

            return Ok(activity);
        }
    }
}
