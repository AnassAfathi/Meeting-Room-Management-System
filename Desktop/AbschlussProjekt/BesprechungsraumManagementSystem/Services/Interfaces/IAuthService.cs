using BesprechungsraumManagementSystem.DTOs.Auth;
using BesprechungsraumManagementSystem.Models;

namespace BesprechungsraumManagementSystem.Services.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> LoginAsync(Login request);

    }
}
