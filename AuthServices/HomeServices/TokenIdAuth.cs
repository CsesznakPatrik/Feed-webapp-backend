using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FeedBackend.AuthServices.HomeServices
{
    public interface ITokenIdAuth
    {
        Task<int> AuthorizeIdToken(ClaimsPrincipal token);
    }
    public class TokenIdAuth(FeedDbContext context) : ITokenIdAuth
    {
        private readonly FeedDbContext _context = context;
        public async Task<int> AuthorizeIdToken(ClaimsPrincipal token)
        {
            var userIdClaim = token.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            if (userIdClaim is null)
                throw new UnauthorizedAccessException("Invalid token: UserId claim is missing.");

            string userId = userIdClaim.Value;

            int.TryParse(userId, out int userIdInt);
            if (userIdInt == 0)
                throw new UnauthorizedAccessException("Invalid token: UserId claim is not a valid integer.");
            int Id = await _context.Users.Where(u => u.Id == userIdInt).Select(u => u.Id).FirstOrDefaultAsync();
            if (Id == 0)
                throw new UnauthorizedAccessException("Invalid token: User does not exist.");
            return Id;
        }
    }
}
