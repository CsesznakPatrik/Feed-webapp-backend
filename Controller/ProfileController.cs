using FeedBackend.AuthServices.HomeServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FeedBackend.Controller
{
    [ApiController]
    [Route("User")]
    public class ProfileController(ITokenIdAuth tokenAuth, FeedDbContext context):ControllerBase
    {
        private readonly ITokenIdAuth _tokenAuth = tokenAuth;
        private readonly FeedDbContext _context = context;

        [HttpGet("MyUser")]
        [Authorize]
        public async Task<IActionResult> GetMyUser()
        {
            try
            {
                //authorize user id from the token
                int id = _tokenAuth.AuthorizeIdToken(User).Result;

                //get the users feeds
                var feeds = await _context.Users.Where(u => u.Id == id).SelectMany(f => f.Feeds).Select(f => new { f.User.Username, f.Description, f.CreatedAt }).ToListAsync();
                return Ok(feeds);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });

            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }



        }




    }
}
