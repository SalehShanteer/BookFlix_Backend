using BookFlix.Core.Helpers;
using BookFlix.Core.Models;
using BookFlix.Core.Repositories;
using BookFlix.Core.Service_Interfaces;
using BookFlix.Core.Services.Validation;
using System.Text.RegularExpressions;
using static BookFlix.Core.Enums.GeneralEnums;

namespace BookFlix.Core.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IUserLogRepository _userLogRepository;
        private readonly IJwtService _jwtService;
        private readonly IRoleRepository _roleRepository;
        private readonly IUserLoginRepository _userLoginRepository;
        private readonly IAuthProviderRepository _authProviderRepository;
        private readonly ITerminalRepository _terminalRepository;

        public AuthService(
            IUserRepository userRepository,
            IUserLogRepository userLogRepository,
            IJwtService jwtService,
            IRoleRepository roleRepository,
            IUserLoginRepository userLoginRepository,
            IAuthProviderRepository authProviderRepository,
            ITerminalRepository terminalRepository)
        {
            _userRepository = userRepository;
            _userLogRepository = userLogRepository;
            _jwtService = jwtService;
            _roleRepository = roleRepository;
            _userLoginRepository = userLoginRepository;
            _authProviderRepository = authProviderRepository;
            _terminalRepository = terminalRepository;
        }

        public async Task<Result<(string AccessToken, string RefreshToken)>> LoginAsync(string email, string password, TerminalInfo terminalInfo)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                return Result.Failure<(string, string)>(Error.Validation("InvalidCredentials"));
            }

            var user = await _userRepository.GetByEmailAsync(email);
            bool isPasswordValid = user is not null && PasswordHelper.VerifyPassword(password, user.PasswordHash);

            if (user is null || !isPasswordValid)
            {
                if (user is not null)
                {
                    await LogLoginAttempt(user.ID, false, terminalInfo.IPAddress);
                }
                return Result.Failure<(string, string)>(Error.NotFound("InvalidCredentials"));
            }

            await LogLoginAttempt(user.ID, true, terminalInfo.IPAddress);
            return await ReturnTokens(user, terminalInfo);
        }

        public async Task<Result<(string AccessToken, string RefreshToken)>> ProcessExternalLoginAsync(int providerId, string providerKey, string email, string name, TerminalInfo terminalInfo)
        {
            if (string.IsNullOrWhiteSpace(providerKey) || string.IsNullOrWhiteSpace(email))
            {
                return Result.Failure<(string, string)>(Error.Validation("ProviderKeyAndEmailRequired"));
            }

            var provider = await _authProviderRepository.GetByIDAsync(providerId);
            if (provider is null)
            {
                return Result.Failure<(string, string)>(Error.NotFound("AuthProviderNotFound"));
            }

            var userLogin = await _userLoginRepository.GetByProviderAndKeyAsync(provider.ID, providerKey);
            User user = userLogin?.User;

            if (user is null)
            {
                user = await _userRepository.GetByEmailAsync(email);

                if (user is not null)
                {
                    var newLogin = new UserLogin
                    {
                        UserID = user.ID,
                        ProviderID = provider.ID,
                        ProviderKey = providerKey,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _userLoginRepository.AddAsync(newLogin);
                    await _userLoginRepository.SaveChangesAsync();
                }
                else
                {
                    var defaultRole = await _roleRepository.GetByNameAsync("User");
                    if (defaultRole is null)
                    {
                        return Result.Failure<(string, string)>(Error.NotFound("UserRoleNotFound"));
                    }

                    var username = await GenerateUniqueUsernameAsync(name, email);

                    user = new User
                    {
                        Username = username,
                        Email = email,
                        PasswordHash = null,
                        CreatedAt = DateTime.UtcNow,
                        Roles = new List<Role> { defaultRole },
                        UserLogins = new List<UserLogin>
                        {
                            new UserLogin
                            {
                                ProviderID = provider.ID,
                                ProviderKey = providerKey,
                                CreatedAt = DateTime.UtcNow
                            }
                        }
                    };

                    await _userRepository.AddAsync(user);
                    await _userRepository.SaveChangesAsync();
                }
            }

            await LogLoginAttempt(user.ID, true, terminalInfo.IPAddress);
            return await ReturnTokens(user, terminalInfo);
        }

        private async Task<string> GenerateUniqueUsernameAsync(string displayName, string email)
        {
            string rawName = !string.IsNullOrWhiteSpace(displayName) ? displayName : email.Split('@')[0];

            string cleaned = Regex.Replace(rawName, @"[^\p{L}\p{N}_]", "");
            if (cleaned.Length < 4)
            {
                cleaned = "user_" + cleaned;
            }
            if (cleaned.Length > 20)
            {
                cleaned = cleaned.Substring(0, 20);
            }

            string candidate = cleaned;
            int suffix = 1;

            while (await _userRepository.IsUsernameExistAsync(candidate))
            {
                string suffixStr = suffix.ToString();
                int maxBaseLen = 30 - suffixStr.Length;
                string baseTrimmed = cleaned.Length > maxBaseLen ? cleaned.Substring(0, maxBaseLen) : cleaned;
                candidate = $"{baseTrimmed}{suffixStr}";
                suffix++;
            }

            return candidate;
        }

        private async Task LogLoginAttempt(Guid userID, bool isSuccess, string ipAddress)
        {
            var log = new UserLog
            {
                UserID = userID,
                EventType = EventType.Login,
                Success = isSuccess,
                IpAddress = ipAddress,
            };
            await _userLogRepository.AddAsync(log);
        }

        private async Task<Result<(string AccessToken, string RefreshToken)>> ReturnTokens(User user, TerminalInfo terminalInfo)
        {
            string accessToken = _jwtService.GenerateJwtToken(user);
            var now = DateTime.UtcNow;

            var terminal = await _terminalRepository.GetByUserAndDeviceAsync(user.ID, terminalInfo.ClientDeviceId);

            if (terminal is not null)
            {
                terminal.DeviceName = terminalInfo.DeviceName;
                terminal.Browser = terminalInfo.Browser;
                terminal.IPAddress = terminalInfo.IPAddress;
                terminal.LastActiveAt = now;
                terminal.RevokedAt = null;

                foreach (var activeToken in terminal.RefreshTokens.Where(rt => rt.IsActive))
                {
                    activeToken.RevokedAt = now;
                }
            }
            else
            {
                terminal = new Terminal
                {
                    ID = Guid.NewGuid(),
                    UserID = user.ID,
                    ClientDeviceId = terminalInfo.ClientDeviceId,
                    DeviceName = terminalInfo.DeviceName,
                    Browser = terminalInfo.Browser,
                    IPAddress = terminalInfo.IPAddress,
                    CreatedAt = now,
                    LastActiveAt = now
                };
                await _terminalRepository.AddAsync(terminal);
            }

            var (refreshToken, rawRefreshToken) = _jwtService.GenerateRefreshToken(terminal.ID);
            terminal.RefreshTokens.Add(refreshToken);
            await _userRepository.SaveChangesAsync();

            return Result.Success((accessToken, rawRefreshToken));
        }
    }
}
