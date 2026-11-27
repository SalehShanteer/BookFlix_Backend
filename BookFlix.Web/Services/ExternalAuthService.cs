using BookFlix.Core.Repositories;
using BookFlix.Core.Service_Interfaces;
using BookFlix.Core.Services.Validation;
using Microsoft.AspNetCore.Authentication;
using System.Security.Claims;

namespace BookFlix.Web.Services
{
    public class ExternalAuthService : IExternalAuthService
    {
        private readonly IAuthProviderRepository _authProviderRepository;
        private readonly IAuthenticationSchemeProvider _schemeProvider;
        private readonly IAuthService _authService;

        public ExternalAuthService(IAuthProviderRepository authProviderRepository, IAuthenticationSchemeProvider schemeProvider, IAuthService authService)
        {
            _authProviderRepository = authProviderRepository;
            _schemeProvider = schemeProvider;
            _authService = authService;
        }

        public async Task<Result<(AuthenticationProperties Properties, string Name)>> CreateChallengeAsync(int providerId, string callbackUrl, string returnUrl)
        {
            var provider = await _authProviderRepository.GetByIDAsync(providerId);
            if (provider is null)
            {
                return Result.Failure<(AuthenticationProperties, string)>(Error.NotFound("AuthProviderNotFound"));
            }

            var scheme = await _schemeProvider.GetSchemeAsync(provider.Name);
            if (scheme is null)
            {
                return Result.Failure<(AuthenticationProperties, string)>(Error.Validation("ProviderNotConfigured"));
            }

            var properties = new AuthenticationProperties
            {
                RedirectUri = callbackUrl,
                Items =
                {
                    { "providerId", providerId.ToString() }
                }
            };

            if (!string.IsNullOrWhiteSpace(returnUrl))
            {
                properties.Items["returnUrl"] = returnUrl;
            }

            return Result.Success((properties, provider.Name));
        }

        public async Task<Result<(string AccessToken, string RefreshToken, string ReturnUrl)>> HandleCallbackAsync(HttpContext httpContext, int providerId, string returnUrl)
        {
            var authResult = await httpContext.AuthenticateAsync(WebServiceRegistration.ExternalCookieScheme);
            if (!authResult.Succeeded || authResult.Principal is null)
            {
                return Result.Failure<(string, string, string)>(Error.Unauthorized("ExternalAuthenticationFailed"));
            }

            if (string.IsNullOrWhiteSpace(returnUrl) && authResult.Properties?.Items.TryGetValue("returnUrl", out var storedReturnUrl) == true)
            {
                returnUrl = storedReturnUrl;
            }

            var principal = authResult.Principal;
            var providerKey = principal.FindFirstValue(ClaimTypes.NameIdentifier)
                           ?? principal.FindFirstValue("sub");
            var email = principal.FindFirstValue(ClaimTypes.Email);
            var name = principal.FindFirstValue(ClaimTypes.Name);

            await httpContext.SignOutAsync(WebServiceRegistration.ExternalCookieScheme);

            if (string.IsNullOrWhiteSpace(providerKey) || string.IsNullOrWhiteSpace(email))
            {
                return Result.Failure<(string, string, string)>(Error.Validation("ExternalProviderMissingRequiredClaims"));
            }

            string ipAddress = httpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
            var result = await _authService.ProcessExternalLoginAsync(providerId, providerKey, email, name, ipAddress);

            if (result.IsFailure)
            {
                return Result.Failure<(string, string, string)>(result.Error);
            }

            return Result.Success((result.Value.AccessToken, result.Value.RefreshToken, returnUrl));
        }
    }
}
