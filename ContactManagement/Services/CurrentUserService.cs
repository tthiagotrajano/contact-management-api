using ContactManagement.Exceptions;
using ContactManagement.Interfaces;
using System.Security.Claims;

namespace ContactManagement.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public bool IsAuthenticated =>
            _httpContextAccessor.HttpContext?.User?.Identity?.IsAuthenticated == true;

        public long GetUserId()
        {
            var httpContext = _httpContextAccessor.HttpContext;

            if (httpContext == null)
            {
                throw new HttpContextUnavailableException("Invalid HTTP Context.");
            }

            var user = httpContext.User;

            if (!IsAuthenticated)
            {
                throw new UnauthorizedException("User not authenticated.");
            }

            var userIdClaim = user.FindFirst("id")?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !long.TryParse(userIdClaim, out var userId))
            {
                throw new ValidationException("User ID invalid.");
            }

            return userId;
        }

        public string? GetEmail()
        {
            return _httpContextAccessor.HttpContext?.User?.FindFirst(ClaimTypes.Email)?.Value;
        }
    }
}
