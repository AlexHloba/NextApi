using Microsoft.AspNetCore.Identity;
using NextApi.Dtos;
using NextApi.Models;
using NextApi.Repositories;

namespace NextApi.Services
{
    public class AuthService : IAuthService
    {
        private readonly UserManager<User> _userManager;
        private readonly ITokenService _tokenService;
        private readonly IUserRepository _userRepository;

        public AuthService(UserManager<User> userManager, ITokenService tokenService, IUserRepository userRepository)
        {
            _userManager = userManager;
            _tokenService = tokenService;
            _userRepository = userRepository;
        }

        public async Task<AuthResponse?> LoginAsync(LoginRequest request, string ipAddress)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
                return null;

            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken(ipAddress);

            refreshToken.UserId = user.Id;
            await _tokenService.AddRefreshTokenAsync(refreshToken);

            return new AuthResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<AuthResponse?> RegisterAsync(RegisterRequest request, string ipAddress)
        {
            if (request.Password != request.ConfirmPassword)
                throw new ArgumentException("Passwords don't match");

            // Проверяем, существует ли пользователь с таким email
            var existingUser = await _userRepository.GetByEmailAsync(request.Email);
            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists");

            var user = new User
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                UserName = request.Email,
                CreatedAt = DateTime.UtcNow
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(e => e.Description)));

            var accessToken = _tokenService.GenerateAccessToken(user);
            var refreshToken = _tokenService.GenerateRefreshToken(ipAddress);

            refreshToken.UserId = user.Id;
            await _tokenService.AddRefreshTokenAsync(refreshToken);

            return new AuthResponse
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email!,
                AccessToken = accessToken,
                RefreshToken = refreshToken.Token
            };
        }

        public async Task<AuthResponse?> RefreshTokenAsync(string token, string ipAddress)
        {
            var refreshToken = await _tokenService.GetRefreshTokenAsync(token);
            if (refreshToken == null || !refreshToken.IsActive)
                return null;

            var newRefreshToken = await _tokenService.RotateRefreshTokenAsync(refreshToken, ipAddress);
            newRefreshToken.UserId = refreshToken.UserId;
            await _tokenService.AddRefreshTokenAsync(newRefreshToken);

            var accessToken = _tokenService.GenerateAccessToken(refreshToken.User);

            return new AuthResponse
            {
                Id = refreshToken.User.Id,
                FirstName = refreshToken.User.FirstName,
                LastName = refreshToken.User.LastName,
                Email = refreshToken.User.Email!,
                AccessToken = accessToken,
                RefreshToken = newRefreshToken.Token
            };
        }

        public async Task<bool> RevokeTokenAsync(string token, string ipAddress)
        {
            var refreshToken = await _tokenService.GetRefreshTokenAsync(token);
            if (refreshToken == null || !refreshToken.IsActive)
                return false;

            await _tokenService.RevokeRefreshTokenAsync(token, ipAddress, "Revoked without replacement");
            return true;
        }
    }
}