using NextApi.Models;

namespace NextApi.Services
{
    public interface ITokenService
    {
        string GenerateAccessToken(User user);
        RefreshToken GenerateRefreshToken(string ipAddress);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task AddRefreshTokenAsync(RefreshToken refreshToken);
        Task RevokeRefreshTokenAsync(string token, string ipAddress, string? replacedByToken = null);
        Task RevokeDescendantRefreshTokensAsync(RefreshToken refreshToken, string ipAddress, string reason);
        Task<RefreshToken> RotateRefreshTokenAsync(RefreshToken refreshToken, string ipAddress);
    }
}