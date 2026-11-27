using Microsoft.AspNetCore.Mvc;

namespace BookFlix.Web.Helpers
{
    public static class RedirectHelper
    {
        public static string ResolveOAuthRedirectUrl(IUrlHelper urlHelper, IConfiguration configuration, string returnUrl)
        {
            var defaultUrl = configuration["Frontend:OAuthCallbackUrl"];
            if (string.IsNullOrWhiteSpace(defaultUrl))
            {
                throw new InvalidOperationException("Frontend:OAuthCallbackUrl configuration is missing.");
            }

            if (urlHelper.IsLocalUrl(returnUrl) || IsSameHostAndPort(returnUrl, defaultUrl))
            {
                return returnUrl;
            }

            return defaultUrl;
        }

        private static bool IsSameHostAndPort(string returnUrl, string defaultUrl)
        {
            return Uri.TryCreate(returnUrl, UriKind.Absolute, out var returnUri) &&
                   Uri.TryCreate(defaultUrl, UriKind.Absolute, out var defaultUri) &&
                   string.Equals(returnUri.Host, defaultUri.Host, StringComparison.OrdinalIgnoreCase) &&
                   returnUri.Port == defaultUri.Port;
        }
    }
}
