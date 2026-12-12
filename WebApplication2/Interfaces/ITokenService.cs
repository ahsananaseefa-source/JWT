using JWT_OPERATIONS.Models;

namespace JWT_OPERATIONS.Interfaces
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
