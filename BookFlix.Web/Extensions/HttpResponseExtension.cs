namespace BookFlix.Web.Extensions
{
    public static class HttpResponseExtension
    {
        public const string AccessTokenCookieName = "bf-access-token";
        public const string RefreshTokenCookieName = "bf-refresh-token";
        public const string DeviceCookieName = HttpRequestExtension.DeviceCookieName;
        private const string RefreshTokenCookiePath = "/api/auth";

        public static void SetDeviceIdCookie(this HttpResponse response, string deviceId)
        {
            response.Cookies.Append(DeviceCookieName, deviceId, new CookieOptions
            {
                HttpOnly = true,
                Secure = response.HttpContext.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddYears(1)
            });
        }

        public static void SetTokenCookies(this HttpResponse response, string accessToken, string refreshToken, IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("Jwt");

            double accessExpiryMinutes = double.TryParse(jwtSettings["ExpireMinutes"], out var accMin) ? accMin : 30;
            double refreshExpiryDays = double.TryParse(jwtSettings["RefreshTokenExpireDays"], out var refDays) ? refDays : 7;
            var isHttps = response.HttpContext.Request.IsHttps;
            var sameSiteMode = isHttps ? SameSiteMode.None : SameSiteMode.Lax;
           
            var accessTokenOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = isHttps,
                SameSite = sameSiteMode,
                Path = "/",
                Expires = DateTimeOffset.UtcNow.AddMinutes(accessExpiryMinutes)
            };

            var refreshTokenOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = isHttps || sameSiteMode == SameSiteMode.None,
                SameSite = sameSiteMode,
                Path = RefreshTokenCookiePath,
                Expires = DateTimeOffset.UtcNow.AddDays(refreshExpiryDays)
            };

            response.Cookies.Append(AccessTokenCookieName, accessToken, accessTokenOptions);
            response.Cookies.Append(RefreshTokenCookieName, refreshToken, refreshTokenOptions);
        }

        public static void DeleteTokenCookies(this HttpResponse response, IConfiguration configuration = null)
        {
            var isHttps = response.HttpContext.Request.IsHttps;
            var sameSiteConfig = configuration?["Jwt:CookieSameSite"];
            var sameSiteMode = sameSiteConfig?.ToLower() switch
            {
                "strict" => SameSiteMode.Strict,
                "lax" => SameSiteMode.Lax,
                "none" => SameSiteMode.None,
                _ => isHttps ? SameSiteMode.None : SameSiteMode.Lax
            };

            var accessTokenOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = isHttps || sameSiteMode == SameSiteMode.None,
                SameSite = sameSiteMode,
                Path = "/"
            };

            var refreshTokenOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = isHttps || sameSiteMode == SameSiteMode.None,
                SameSite = sameSiteMode,
                Path = RefreshTokenCookiePath
            };
            response.Cookies.Delete(AccessTokenCookieName, accessTokenOptions);
            response.Cookies.Delete(RefreshTokenCookieName, refreshTokenOptions);
        }
    }
}
