using Microsoft.EntityFrameworkCore;
using EcommerceApi.Models;
using EcommerceApi.Models.DTOs;
using EcommerceApi.Repositories;
using System.Security.Cryptography;
using System.Text;

namespace EcommerceApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IJwtService _jwtService;
        private readonly IConfiguration _configuration;

        public AuthService(
            IUserRepository userRepository,
            IRefreshTokenRepository refreshTokenRepository,
            IJwtService jwtService,
            IConfiguration configuration)
        {
            _userRepository = userRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _jwtService = jwtService;
            _configuration = configuration;
        }

        public async Task<AuthResponseDto?> LoginAsync(LoginDto loginDto)
        {
            var user = await _userRepository.GetByUserNameAsync(loginDto.UserName);
            if (user == null || !VerifyPassword(loginDto.Password, user.Password))
            {
                return null;
            }

            // Update last login time
            user.LastLoginTime = DateTime.UtcNow;
            await _userRepository.UpdateAsync(user);

            // Generate tokens
            var accessToken = _jwtService.GenerateAccessToken(user);
            var refreshToken = _jwtService.GenerateRefreshToken();

            // Save refresh token
            var refreshTokenEntity = new RefreshToken
            {
                Token = refreshToken,
                UserId = user.Id.ToString(),
                ExpiresAt = DateTime.UtcNow.AddDays(Convert.ToInt32(_configuration["Jwt:RefreshTokenExpirationDays"]))
            };
            await _refreshTokenRepository.CreateAsync(refreshTokenEntity);

            return new AuthResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration["Jwt:AccessTokenExpirationMinutes"])),
                User = new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    LastLoginTime = user.LastLoginTime,
                    CreatedAt = user.CreatedAt
                }
            };
        }

        public async Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken)
        {
            var tokenEntity = await _refreshTokenRepository.GetByTokenAsync(refreshToken);
            if (tokenEntity == null)
            {
                return null;
            }

            var user = await _userRepository.GetByIdAsync(Convert.ToInt32(tokenEntity.UserId));
            if (user == null)
            {
                return null;
            }

            // Revoke old token
            await _refreshTokenRepository.RevokeTokenAsync(refreshToken);

            // Generate new tokens
            var newAccessToken = _jwtService.GenerateAccessToken(user);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            // Save new refresh token
            var newRefreshTokenEntity = new RefreshToken
            {
                Token = newRefreshToken,
                UserId = user.Id.ToString(),
                ExpiresAt = DateTime.UtcNow.AddDays(Convert.ToInt32(_configuration["Jwt:RefreshTokenExpirationDays"]))
            };
            await _refreshTokenRepository.CreateAsync(newRefreshTokenEntity);

            return new AuthResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresAt = DateTime.UtcNow.AddMinutes(Convert.ToInt32(_configuration["Jwt:AccessTokenExpirationMinutes"])),
                User = new UserDto
                {
                    Id = user.Id,
                    UserName = user.UserName,
                    Email = user.Email,
                    LastLoginTime = user.LastLoginTime,
                    CreatedAt = user.CreatedAt
                }
            };
        }

        public async Task<bool> RegisterAsync(CreateUserDto createUserDto)
        {
            // Check if username or email already exists
            if (await _userRepository.UserNameExistsAsync(createUserDto.UserName) ||
                await _userRepository.EmailExistsAsync(createUserDto.Email))
            {
                return false;
            }

            var user = new User
            {
                UserName = createUserDto.UserName,
                Password = HashPassword(createUserDto.Password),
                Email = createUserDto.Email
            };

            await _userRepository.CreateAsync(user);
            return true;
        }

        public async Task LogoutAsync(string refreshToken)
        {
            await _refreshTokenRepository.RevokeTokenAsync(refreshToken);
        }

        public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user == null || !VerifyPassword(currentPassword, user.Password))
            {
                return false;
            }

            user.Password = HashPassword(newPassword);
            await _userRepository.UpdateAsync(user);

            // Revoke all refresh tokens for security
            await _refreshTokenRepository.RevokeAllUserTokensAsync(userId.ToString());

            return true;
        }

        private string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashedBytes);
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            return HashPassword(password) == hashedPassword;
        }
    }
}
