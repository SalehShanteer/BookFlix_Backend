using BookFlix.Core.Models;
using BookFlix.Core.Services.Validation;

namespace BookFlix.Core.Service_Interfaces
{
    public interface IUserService
    {
        Task<Result<User>> AddUserAsUserAsync(User user);
        Task<Result<User>> AddUserAsAdminAsync(User user);
        Task<Result<User>> GetUserByIDAsync(Guid id);
        Task<User> GetUserByRefreshTokenAsync(string token);
        Task<Result> UpdateUserPasswordAsync(Guid userID, string currentPassword, string newPassword);
        Task<Result<User>> UpdateUserUsernameAsync(Guid id, string username);
        Task<Result<User>> UpdateUserEmailAsync(Guid id, string email);
        Task<Result<User>> UpdateUserProfileAsync(Guid id, string username, string email);
        Task<Result<(string AccessToken, string RefreshToken)>> UpdateUserRefreshTokenAsync(string refreshToken);
        Task RevokeUserRefreshTokenAsync(string refreshToken);
        Task<IReadOnlyCollection<User>> GetAllUsersAsync();
        Task<Result<(Stream Stream, string ContentType)>> GetUserProfileStreamAsync(Guid userID);
        Task<Result<Guid>> UploadProfileImageAsync(Guid userID, FileUploadModel file);
        Guid GetCurrentUserID();
    }
}
