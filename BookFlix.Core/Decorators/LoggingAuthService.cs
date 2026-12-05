using BookFlix.Core.Logging;
using BookFlix.Core.Models;
using BookFlix.Core.Service_Interfaces;
using BookFlix.Core.Services.Validation;
using Microsoft.Extensions.Logging;

namespace BookFlix.Core.Decorators
{
    public class LoggingAuthService : IAuthService
    {
        private readonly IAuthService _inner;
        private readonly ILogger<LoggingAuthService> _logger;

        public LoggingAuthService(IAuthService inner, ILogger<LoggingAuthService> logger)
        {
            _inner = inner;
            _logger = logger;
        }

        public async Task<Result<(string AccessToken, string RefreshToken)>> LoginAsync(string email, string password, TerminalInfo terminalInfo)
        {
            _logger.LogLoginExecuting(email, terminalInfo.IPAddress);

            var result = await _inner.LoginAsync(email, password, terminalInfo);

            if (result.IsFailure)
            {
                _logger.LogLoginFailed(email, result.Error.Key);
            }
            else
            {
                _logger.LogLoginSuccess(email, terminalInfo.IPAddress);
            }

            return result;
        }

        public async Task<Result<(string AccessToken, string RefreshToken)>> ProcessExternalLoginAsync(int providerId, string providerKey, string email, string name, TerminalInfo terminalInfo)
        {
            _logger.LogExternalLoginExecuting(providerId, email, terminalInfo.IPAddress);

            var result = await _inner.ProcessExternalLoginAsync(providerId, providerKey, email, name, terminalInfo);

            if (result.IsFailure)
            {
                _logger.LogExternalLoginFailed(providerId, email, result.Error.Key);
            }
            else
            {
                _logger.LogExternalLoginSuccess(providerId, email, terminalInfo.IPAddress);
            }

            return result;
        }
    }
}
