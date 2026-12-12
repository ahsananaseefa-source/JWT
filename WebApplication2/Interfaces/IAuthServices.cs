using JWT_OPERATIONS.DTOs;

namespace JWT_OPERATIONS.Interfaces
{
    public interface IAuthServices

    {
        string? Register(RegisterDto registerDto);
        string? Login(LoginDto loginDto);
    }
}
