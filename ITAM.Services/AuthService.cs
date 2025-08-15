using ITAM.Core.Interfaces;
using ITAM.Core.Models;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ITAM.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;

        public AuthService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<User> AuthenticateAsync(string username, string password)
        {
            var user = await _userRepository.GetUserByUsernameAsync(username);
            if (user == null || !VerifyPassword(password, user.PasswordHash))
            {
                return null;
            }
            return user;
        }

        public bool IsUserInRole(User user, string roleName)
        {
            return user.Role?.RoleName == roleName;
        }

        public bool HasPermission(User user, string permissionName)
        {
            // Logic kiểm tra quyền hạn chi tiết hơn sẽ được thêm vào đây,
            // có thể cần một bảng RolePermissions trong DB và một Repository tương ứng.
            // Hiện tại, dựa trên tài liệu, quyền hạn được xác định bởi Role.
            return true; // placeholder
        }

        public string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Encoding.UTF8.GetString(hashedBytes);
            }
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            return HashPassword(password) == passwordHash;
        }
    }
}