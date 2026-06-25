namespace BesprechungsraumManagementSystem.Services.Interfaces
{
    public interface ICurrentUserService
    {
        int? GetUserId();

        string? GetEmail();

        bool IsInRole(string role);
    }
}
