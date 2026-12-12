using JWT_OPERATIONS.DTOs;
using JWT_OPERATIONS.Models;
using JWT_OPERATIONS.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace JWT_OPERATIONS.Services
{
    public class Authservice : IAuthServices
    {
        private readonly ITokenService _tokenService;
        private readonly UserStore _userstore;
        private readonly PasswordHasher<User> _passwordHasher;

        public Authservice(
            ITokenService tokenService,
            UserStore userstore)
        {
            _tokenService = tokenService;
            _userstore = userstore;
            _passwordHasher = new PasswordHasher<User>();
        }

        public string? Register(RegisterDto registerDto)
        {
            var existingUser = _userstore.Users
                .FirstOrDefault(u => string.Equals(u.Email, registerDto.Email, StringComparison.OrdinalIgnoreCase));

            if (existingUser != null)
            {
                return null;
            }

            var user = new User
            {
                Id = _userstore.Users.Count + 1,
                Email = registerDto.Email,
                Role = "User"
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, registerDto.Password);

            _userstore.Users.Add(user);
            return _tokenService.GenerateToken(user);
        }

        public string? Login(LoginDto loginDto)
        {
            var user = _userstore.Users
                .FirstOrDefault(u => string.Equals(u.Email, loginDto.Email, StringComparison.OrdinalIgnoreCase));

            if (user == null)
            {
                return null;
            }

            var result = _passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                loginDto.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return null;
            }

            return _tokenService.GenerateToken(user);
        }
    }
}