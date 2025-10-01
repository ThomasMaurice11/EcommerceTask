using Xunit;
using Moq;
using EcommerceApi.Services;
using EcommerceApi.Models;
using EcommerceApi.Models.DTOs;
using EcommerceApi.Repositories;

namespace EcommerceApi.Tests.Services
{
    public class AuthServiceTests
    {
        private readonly Mock<IUserRepository> _userRepositoryMock;
        private readonly Mock<IRefreshTokenRepository> _refreshTokenRepositoryMock;
        private readonly Mock<IJwtService> _jwtServiceMock;
        private readonly Mock<IConfiguration> _configurationMock;
        private readonly AuthService _authService;

        public AuthServiceTests()
        {
            _userRepositoryMock = new Mock<IUserRepository>();
            _refreshTokenRepositoryMock = new Mock<IRefreshTokenRepository>();
            _jwtServiceMock = new Mock<IJwtService>();
            _configurationMock = new Mock<IConfiguration>();

            _configurationMock.Setup(x => x["Jwt:AccessTokenExpirationMinutes"]).Returns("15");
            _configurationMock.Setup(x => x["Jwt:RefreshTokenExpirationDays"]).Returns("7");

            _authService = new AuthService(
                _userRepositoryMock.Object,
                _refreshTokenRepositoryMock.Object,
                _jwtServiceMock.Object,
                _configurationMock.Object);
        }

        [Fact]
        public async Task LoginAsync_ValidCredentials_ReturnsAuthResponse()
        {
            // Arrange
            var loginDto = new LoginDto { UserName = "testuser", Password = "password123" };
            var user = new User
            {
                Id = 1,
                UserName = "testuser",
                Email = "test@example.com",
                Password = "hashedpassword"
            };

            _userRepositoryMock.Setup(x => x.GetByUserNameAsync("testuser")).ReturnsAsync(user);
            _jwtServiceMock.Setup(x => x.GenerateAccessToken(user)).Returns("access-token");
            _jwtServiceMock.Setup(x => x.GenerateRefreshToken()).Returns("refresh-token");

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("access-token", result.AccessToken);
            Assert.Equal("refresh-token", result.RefreshToken);
            Assert.Equal("testuser", result.User.UserName);
        }

        [Fact]
        public async Task LoginAsync_InvalidCredentials_ReturnsNull()
        {
            // Arrange
            var loginDto = new LoginDto { UserName = "testuser", Password = "wrongpassword" };
            var user = new User
            {
                Id = 1,
                UserName = "testuser",
                Email = "test@example.com",
                Password = "hashedpassword"
            };

            _userRepositoryMock.Setup(x => x.GetByUserNameAsync("testuser")).ReturnsAsync(user);

            // Act
            var result = await _authService.LoginAsync(loginDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task RegisterAsync_ValidUser_ReturnsTrue()
        {
            // Arrange
            var createUserDto = new CreateUserDto
            {
                UserName = "newuser",
                Email = "new@example.com",
                Password = "password123"
            };

            _userRepositoryMock.Setup(x => x.UserNameExistsAsync("newuser")).ReturnsAsync(false);
            _userRepositoryMock.Setup(x => x.EmailExistsAsync("new@example.com")).ReturnsAsync(false);
            _userRepositoryMock.Setup(x => x.CreateAsync(It.IsAny<User>())).ReturnsAsync(new User());

            // Act
            var result = await _authService.RegisterAsync(createUserDto);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task RegisterAsync_ExistingUsername_ReturnsFalse()
        {
            // Arrange
            var createUserDto = new CreateUserDto
            {
                UserName = "existinguser",
                Email = "new@example.com",
                Password = "password123"
            };

            _userRepositoryMock.Setup(x => x.UserNameExistsAsync("existinguser")).ReturnsAsync(true);

            // Act
            var result = await _authService.RegisterAsync(createUserDto);

            // Assert
            Assert.False(result);
        }
    }
}
