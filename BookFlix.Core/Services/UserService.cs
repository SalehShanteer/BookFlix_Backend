using BookFlix.Core.Helpers;
using BookFlix.Core.Models;
using BookFlix.Core.Repositories;
using BookFlix.Core.Service_Interfaces;
using BookFlix.Core.Services.Validation;

namespace BookFlix.Core.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IRoleRepository _roleRepository;
        private readonly IRefreshTokenRepository _refreshTokenRepository;
        private readonly IJwtService _jwtService;
        private readonly ICurrentUserContext _currentUserContext;
        private readonly IFileService<User> _fileService;

        public UserService(IUserRepository userRepository, IRoleRepository roleRepository, IRefreshTokenRepository refreshTokenRepository, IJwtService jwtService, ICurrentUserContext currentUserContext, IFileService<User> fileService)
        {
            _userRepository = userRepository;
            _roleRepository = roleRepository;
            _refreshTokenRepository = refreshTokenRepository;
            _jwtService = jwtService;
            _currentUserContext = currentUserContext;
            _fileService = fileService;
        }

        public async Task<Result<(Stream Stream, string ContentType)>> GetUserProfileStreamAsync(Guid userID)
        {
            var userResult = await GetUserByIDAsync(userID);
            if (userResult.IsFailure) return Result.Failure<(Stream, string)>(userResult.Error);

            var fileID = userResult.Value.FileID;
            if (!fileID.HasValue) return Result.Failure<(Stream, string)>(Error.NotFound("UserProfileImageNotFound"));

            return await _fileService.GetFileStreamAsync(fileID.Value);
        }

        public async Task<Result<Guid>> UploadProfileImageAsync(Guid userID, FileUploadModel file)
        {
            return await _fileService.UploadFileAsync(userID, file);
        }

        private async Task<Result<User>> AddUserAsync(User user)
        {
            var result = await ValidateUser(user);

            if (result.IsFailure) return Result.Failure<User>(result.Error);

            user.PasswordHash = PasswordHelper.HashPassword(user.PasswordHash);
            var userToAdd = await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return Result.Success(userToAdd);
        }

        public async Task<Result<User>> AddUserAsUserAsync(User user)
        {
            var userRole = await _roleRepository.GetByNameAsync("User");
            if (userRole is null)
            {
                return Result.Failure<User>(Error.NotFound("UserRoleNotFound"));
            }
            user.Roles.Add(userRole);
            return await AddUserAsync(user);
        }

        public async Task<Result<User>> AddUserAsAdminAsync(User user)
        {
            var adminRole = await _roleRepository.GetByNameAsync("Admin");
            if (adminRole is null)
            {
                return Result.Failure<User>(Error.NotFound("AdminRoleNotFound"));
            }
            user.Roles.Add(adminRole);
            return await AddUserAsync(user);
        }

        public async Task<IReadOnlyCollection<User>> GetAllUsersAsync() => await _userRepository.GetAllAsync();

        public async Task<Result<User>> GetUserByIDAsync(Guid id)
        {
            var user = await _userRepository.GetByIDAsync(id);
            if (user is null) return Result.Failure<User>(Error.NotFound("UserNotFound"));
            return Result.Success(user);
        } 

        public async Task<User> GetUserByRefreshTokenAsync(string token)
        {
            var hashedToken = _jwtService.HashRefreshToken(token);
            var refreshToken = await _refreshTokenRepository.GetByTokenAsync(hashedToken);
            if (refreshToken is null || !refreshToken.IsActive || refreshToken.Terminal is null || refreshToken.Terminal.RevokedAt is not null)
                return null;

            return await _userRepository.GetByIDWithRelationsAsync(refreshToken.Terminal.UserID);
        }

        public async Task<Result> UpdateUserPasswordAsync(Guid userID, string currentPassword, string newPassword)
        {
            if (!IsCurrentUserOrAdmin(userID)) return Result.Failure(Error.Forbidden("AccessDenied"));

            var existingUser = await _userRepository.GetByIDForUpdateAsync(userID);

            if (existingUser is null) return ReturnUserNotFound();

            if (existingUser.PasswordHash is not null && !PasswordHelper.VerifyPassword(currentPassword, existingUser.PasswordHash))
            {
                return Result.Failure(Error.Validation("OldPasswordIncorrect"));
            }
            else if (existingUser.PasswordHash is not null && currentPassword == newPassword)
            {
                return Result.Failure<User>(Error.Validation("NewPasswordEqualsOldPassword"));
            }
            else
            {
                var passwordResult = ValidatePassword(newPassword);
                if (passwordResult.IsFailure) return passwordResult;
            }

            existingUser.PasswordHash = PasswordHelper.HashPassword(newPassword);
            existingUser.UpdatedAt = DateTime.UtcNow;

            await _userRepository.SaveChangesAsync();

            return Result.Success();
        }

        public async Task<Result<User>> UpdateUserUsernameAsync(Guid id, string username)
        {
            var existingUser = await _userRepository.GetByIDForUpdateAsync(id);

            if (existingUser is null) return ReturnUserNotFound();
            if (existingUser.Username != username)
            {
                var usernameResult = await ValidateUsername(username);
                if (usernameResult.IsFailure) return Result.Failure<User>(Error.Validation(usernameResult.Error.Key));
            }

            existingUser.Username = username;
            existingUser.UpdatedAt = DateTime.UtcNow;
            await _userRepository.SaveChangesAsync();
            return Result.Success(existingUser);
        }

        public async Task<Result<User>> UpdateUserEmailAsync(Guid id, string email)
        {
            var existingUser = await _userRepository.GetByIDForUpdateAsync(id);

            if (existingUser is null) return ReturnUserNotFound();

            if (existingUser.Email != email)
            {
                var emailResult = await ValidateEmail(email);
                if (emailResult.IsFailure) return Result.Failure<User>(Error.Validation(emailResult.Error.Key));
            }

            existingUser.Email = email;
            existingUser.UpdatedAt = DateTime.UtcNow;
            await _userRepository.SaveChangesAsync();

            return Result.Success(existingUser);
        }

        public async Task<Result<User>> UpdateUserProfileAsync(Guid id, string username, string email)
        {
            var existingUser = await _userRepository.GetByIDForUpdateAsync(id);
            if (existingUser is null) return ReturnUserNotFound();

            if (!string.IsNullOrWhiteSpace(username) && existingUser.Username != username)
            {
                var usernameResult = await ValidateUsername(username);
                if (usernameResult.IsFailure) return Result.Failure<User>(Error.Validation(usernameResult.Error.Key));
                existingUser.Username = username;
            }

            if (!string.IsNullOrWhiteSpace(email) && existingUser.Email != email)
            {
                var emailResult = await ValidateEmail(email);
                if (emailResult.IsFailure) return Result.Failure<User>(Error.Validation(emailResult.Error.Key));
                existingUser.Email = email;
            }

            existingUser.UpdatedAt = DateTime.UtcNow;
            await _userRepository.SaveChangesAsync();

            return Result.Success(existingUser);
        }

        public async Task<Result<(string AccessToken, string RefreshToken)>> UpdateUserRefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrWhiteSpace(refreshToken))
                return UnauthorizedRequest("InvalidRefreshToken");

            var user = await GetUserByRefreshTokenAsync(refreshToken);
            if (user is null) return UnauthorizedRequest("InvalidRefreshToken");

            var hashedToken = _jwtService.HashRefreshToken(refreshToken);
            var storedToken = user.Terminals
                .SelectMany(t => t.RefreshTokens)
                .FirstOrDefault(rt => rt.Token == hashedToken);
            if (storedToken is null || !storedToken.IsActive || storedToken.Terminal.RevokedAt is not null)
                return UnauthorizedRequest("RefreshTokenExpiredOrRevoked");

            // Issue new tokens
            var newAccessToken = _jwtService.GenerateJwtToken(user);
            var (newRefreshToken, rawNewRefreshToken) = _jwtService.GenerateRefreshToken(storedToken.TerminalID, storedToken.ExpiresAt);

            // Revoke old token
            storedToken.RevokedAt = DateTime.UtcNow;
            storedToken.Terminal.LastActiveAt = DateTime.UtcNow;
            storedToken.Terminal.RefreshTokens.Add(newRefreshToken);

            await _userRepository.SaveChangesAsync();

            return Result.Success((newAccessToken, rawNewRefreshToken));
        }
        public async Task RevokeUserRefreshTokenAsync(string refreshToken)
        {
            if (string.IsNullOrEmpty(refreshToken)) return;

            var refreshTokenToRevoke = await _refreshTokenRepository.GetByTokenAsync(_jwtService.HashRefreshToken(refreshToken));

            if (refreshTokenToRevoke is not null)
            {
                refreshTokenToRevoke.RevokedAt = DateTime.UtcNow;
                await _refreshTokenRepository.SaveChangesAsync();
            }
        }

        public Guid GetCurrentUserID() => _currentUserContext.UserID;
     
        private async Task<bool> IsUsernameUsedBeforeAsync(string username) => await _userRepository.IsUsernameExistAsync(username);

        private async Task<bool> IsEmailUsedBeforeAsync(string email) => await _userRepository.IsEmailExistAsync(email);

        private async Task<Result> ValidateUsername(string username)
        {
            if (await IsUsernameUsedBeforeAsync(username))
            {
                return Result.Failure(Error.Conflict("UsernameUsed"));
            }

            return Result.Success();
        }

        private async Task<Result> ValidateEmail(string email)
        {
            if (await IsEmailUsedBeforeAsync(email))
            {
                return Result.Failure(Error.Conflict("EmailUsed"));
            }

            return Result.Success();
        }

        private bool IsCurrentUserOrAdmin(Guid userID)
        {
            var currentUserId = _currentUserContext.UserID;
            var isAdmin = _currentUserContext.IsAdmin;
            return currentUserId == userID || isAdmin;
        }
        private static Result ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                return Result.Failure(Error.Validation("PasswordEmpty"));
            }

            if (!PasswordHelper.IsStrongPassword(password))
            {
                return Result.Failure(Error.Validation("PasswordWeak"));
            }

            return Result.Success();
        }
        private async Task<Result> ValidateUser(User user)
        {
            var usernameResult = await ValidateUsername(user.Username);
            if (usernameResult.IsFailure) return usernameResult;

            var emailResult = await ValidateEmail(user.Email);
            if (emailResult.IsFailure) return emailResult;

            var passwordResult = ValidatePassword(user.PasswordHash);
            if (passwordResult.IsFailure) return passwordResult;

            return Result.Success();
        }

        private static Result<User> ReturnUserNotFound()
        {
            return Result.Failure<User>(Error.NotFound("UserNotFound"));
        }

        private static Result<(string AccessToken, string RefreshToken)> UnauthorizedRequest(string message)
        {
            return Result.Failure<(string, string)>(Error.Unauthorized(message));
        }
    }
}