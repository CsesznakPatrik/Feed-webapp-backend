using FeedBackend.AuthServices.HomeServices;
using FeedBackend.Modell;
using FeedBackend.Modell.RequestModells;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FeedBackend.Controller
{
    [ApiController]
    [Route("Home")]
    public class HomeController(FeedDbContext context, ITokenIdAuth tokenAuth) : ControllerBase
    {
        private readonly FeedDbContext _context = context;
        private readonly ITokenIdAuth _tokenAuth = tokenAuth;
        [HttpGet("SearchUser")]
        [Authorize]
        public async Task<IActionResult> SearchQuery([FromQuery]string query="")
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return null;
            }

            string loweredQuery = query.ToLower();

            var result = await _context.Users
                .Where(u => u.Username.ToLower().Contains(loweredQuery))
                .Select(u => new {u.Id, u.Username })
                .Take(5)
                .ToListAsync();

            return Ok(result);
        }
        [HttpGet("GetFeed")]
        [Authorize]
        public async Task<IActionResult> GetFeeds()
        {
            var list = await _context.Feeds.Select(f => new { f.User.Username, f.Description, f.CreatedAt })
                                                    .OrderByDescending(f=> f.CreatedAt)
                                                    .ToListAsync();
            return Ok(list); 
        }
        [HttpPost("PostNewFeed")]
        [Authorize]
        public async Task<IActionResult> PostNewFeed([FromBody] string Description)
        {

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (string.IsNullOrWhiteSpace(Description))
                return BadRequest(new { message = "Error in posting the Feed: can't be empty!" });

            try
            {
            
            int userId = _tokenAuth.AuthorizeIdToken(User).Result;
            _context.Feeds.Add(new Feed {Description = Description, UserId = userId  });
             await _context.SaveChangesAsync();
            return Ok(new {message = "Posting the feed has been successful" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch(Exception ex)
            {
                return BadRequest(new {message = ex.Message });
            }

        }

        [HttpGet("GetUser")]
        [Authorize]
        public async Task<IActionResult> GetUser([FromQuery] int userId = 0)
        {
            try
            {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (userId == 0)
            {
                return BadRequest(new {message = "the selected user is not valid" });
            }

                var returnList = await _context.Users.Where(u => u.Id == userId).SelectMany(u=> u.Feeds).Select(f => new { f.User.Username, f.Description, f.CreatedAt }).ToListAsync();
                if (returnList.Count == 0)
                {
                    return NotFound(new { message = "No feeds found for this user" });
                }
                return Ok(returnList);
            }
            
            catch(Exception ex)
            {
                return BadRequest(new {message = ex.Message });
            }
        }
    }
}
