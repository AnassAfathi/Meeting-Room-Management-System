namespace BesprechungsraumManagementSystem.DTOs.Auth
{
    public class AuthResponse
    {
        public bool Success { get; set; }

        public string Message { get; set; } = string.Empty;

        public string? Token { get; set; }

        public object? User { get; set; }

        public static AuthResponse Fail(string message)
        {
            return new AuthResponse
            {
                Success = false,
                Message = message
            };
        }

        public static AuthResponse Ok(string token)
        {
            return new AuthResponse
            {
                Success = true,
                Message = "Login successful.",
                Token = token
            };
        }
    }
}
