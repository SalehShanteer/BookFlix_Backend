namespace BookFlix.Web.Extensions
{
    public static class HttpRequestExtension
    {
        public const string RefreshTokenCookieName = "bf-refresh-token";
        public const string DeviceCookieName = "device_id";

        public static string GetRefreshTokenFromCookies(this HttpRequest request)
        {
            if (request.Cookies.TryGetValue(RefreshTokenCookieName, out var refreshToken))
            {
                return refreshToken;
            }
            return null;
        }

        public static string GetDeviceIdFromCookies(this HttpRequest request)
        {
            return request.Cookies.TryGetValue(DeviceCookieName, out var deviceId) ? deviceId : null;
        }
    }
}
