using WebApi.Helpers;

namespace WebApi.Services
{
    public class UserAuthorizationService : IUserAuthorizationService
    {
        private readonly DataContext _context;

        public UserAuthorizationService(DataContext context)
        {
            _context = context;
        }

        public bool IsAdmin(int userId)
        {
            var user = _context.Users.Find(userId);
            return user?.Role == "Admin";
        }

        public bool IsUser(int userId)
        {
            var user = _context.Users.Find(userId);
            return user?.Role == "User";
        }

        public string GetUserRole(int userId)
        {
            var user = _context.Users.Find(userId);
            return user?.Role ?? "User";
        }

        public bool CanAccessUser(int currentUserId, int targetUserId)
        {
            // Admin can access anyone, users can only access themselves
            return IsAdmin(currentUserId) || currentUserId == targetUserId;
        }
    }
}