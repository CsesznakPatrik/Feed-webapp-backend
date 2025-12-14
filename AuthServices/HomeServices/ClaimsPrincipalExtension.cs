using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace FeedBackend.AuthServices.HomeServices
{
    public static class ClaimsPrincipalExtension
    {
        public static int GetUserId(this ClaimsPrincipal token)
        {
            var userIdClaim = token.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);

            if (userIdClaim is null)
                throw new UnauthorizedAccessException("Invalid token: UserId claim is missing.");

            string userId = userIdClaim.Value;

            int.TryParse(userId, out int userIdInt);

            if (userIdInt == 0)
                throw new UnauthorizedAccessException("Invalid token: UserId claim is not a valid integer.");

            return userIdInt;
        }
    }
}
