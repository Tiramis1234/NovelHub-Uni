using System.Security.Claims;

namespace server.Infrastructure
{
    public static class ClaimsPrincipalExtensions
    {
        /// <summary>Id of the signed-in user, or null for anonymous requests.</summary>
        public static int? GetUserId(this ClaimsPrincipal principal)
        {
            var value = principal.FindFirstValue("sub");
            return int.TryParse(value, out var id) ? id : null;
        }

        /// <summary>Id of the signed-in user; only use on endpoints marked [Authorize].</summary>
        public static int GetRequiredUserId(this ClaimsPrincipal principal) =>
            principal.GetUserId() ?? throw new InvalidOperationException("Endpoint requires an authenticated user.");
    }
}
