using ITAM.Core.Models;
using System.Threading.Tasks;

namespace ITAM.Core.Interfaces
{
    public interface IAuthService
    {
        Task<User> AuthenticateAsync(string username, string password);
        bool IsUserInRole(User user, string roleName);
        bool HasPermission(User user, string permissionName);
        string HashPassword(string password);
        bool VerifyPassword(string password, string passwordHash);
    }
}