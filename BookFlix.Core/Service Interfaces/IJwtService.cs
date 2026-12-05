using BookFlix.Core.Models;

namespace BookFlix.Core.Service_Interfaces
{
    public interface IJwtService
    {
        string GenerateJwtToken(User user);
        (RefreshToken Entity, string RawToken) GenerateRefreshToken(Guid terminalID);
        (RefreshToken Entity, string RawToken) GenerateRefreshToken(Guid terminalID, DateTime expireDate);
        string HashRefreshToken(string rawToken);
        Task<bool> IsValidRefreshToken(string token);
    }

}
