using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using altaapi.Models;

namespace altaapi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AltaController : ControllerBase
    {
        private readonly AltaContext _context;

        public AltaController(AltaContext context)
        {
            _context = context;
        }

        
        [HttpGet("summary")]
        public async Task<IActionResult> GetUserPlaySummary(
            int? year = null,
            int? month = null,
            int? day = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            var query = _context.UserPlays.AsQueryable();

            
            if (fromDate.HasValue)
                query = query.Where(up => up.PlayDate >= fromDate.Value);

            if (toDate.HasValue)
                query = query.Where(up => up.PlayDate <= toDate.Value);

            
            if (!fromDate.HasValue && !toDate.HasValue)
            {
                if (year.HasValue)
                    query = query.Where(up => up.PlayDate.Year == year.Value);
                if (month.HasValue)
                    query = query.Where(up => up.PlayDate.Month == month.Value);
                if (day.HasValue)
                    query = query.Where(up => up.PlayDate.Day == day.Value);
            }

         
            var summary = await query
                .Include(up => up.User)
                .GroupBy(up => new { up.UserId, up.User.Name })
                .Select(g => new UserPlaySummaryDto
                {
                    UserId = g.Key.UserId,
                    UserName = g.Key.Name,
                    TotalScore = g.Sum(x => x.Score)
                })
                .OrderByDescending(x => x.TotalScore)
                .ToListAsync();


            return Ok(new
            {
                Summary = summary,
            });
        }


    }
}
