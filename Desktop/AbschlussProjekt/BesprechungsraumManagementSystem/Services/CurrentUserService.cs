using BesprechungsraumManagementSystem.Services.Interfaces;
using System.Security.Claims;

namespace BesprechungsraumManagementSystem.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        public CurrentUserService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? GetEmail()
        {
            return _httpContextAccessor
           .HttpContext?
           .User
           .FindFirst(ClaimTypes.Email)?
           .Value;
        }

        public int? GetUserId()
        {
            var userIdClaim = _httpContextAccessor
                        .HttpContext?
                        .User
                        .FindFirst(ClaimTypes.NameIdentifier);

            if (userIdClaim == null)
                return null;

            if (!int.TryParse(userIdClaim.Value, out var userId))
                return null;

            return userId;
        }

        public bool IsInRole(string role)
        {
            return _httpContextAccessor
                        .HttpContext?
                        .User
                        .IsInRole(role) ?? false;
        }
    }
}
