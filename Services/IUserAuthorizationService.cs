namespace WebApi.Services
{
    public interface IUserAuthorizationService
    {
        bool IsAdmin(int userId);
        bool IsUser(int userId);
        bool CanAccessUser(int currentUserId, int targetUserId);
        string GetUserRole(int userId);
    }
}