using BesprechungsraumManagementSystem.DTOs.Auth;
using BesprechungsraumManagementSystem.Models;
using BesprechungsraumManagementSystem.Repositories.Interfaces;

namespace BesprechungsraumManagementSystem.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly JwtTokenService _jwtTokenService;
        private readonly PasswordHasher _passwordHasher;
        public AuthService(IUserRepository userRepository, JwtTokenService jwtTokenService, PasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _jwtTokenService = jwtTokenService;
            _passwordHasher = passwordHasher;
        }

        public async Task<AuthResponse> LoginAsync(Login request)
        {
            var user = await _userRepository.GetByEmailWithRolesAsync(request.Email);

            if (user == null)
                return AuthResponse.Fail("Invalid email.");

            if (!_passwordHasher.VerifyPassword(request.Password, user.PasswordHash))
                return AuthResponse.Fail("Invalid email or password.");

            var token = _jwtTokenService.GenerateToken(user);

            return AuthResponse.Ok(token);
        }
    }
}
