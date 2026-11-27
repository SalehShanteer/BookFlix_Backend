using BookFlix.Core.Services.Validation;
using Microsoft.AspNetCore.Authentication;

namespace BookFlix.Web.Services
{
    public interface IExternalAuthService
    {
        Task<Result<(AuthenticationProperties Properties, string Name)>> CreateChallengeAsync(int providerId, string callbackUrl, string returnUrl);
        Task<Result<(string AccessToken, string RefreshToken, string ReturnUrl)>> HandleCallbackAsync(HttpContext httpContext, int providerId, string returnUrl);
    }
}
