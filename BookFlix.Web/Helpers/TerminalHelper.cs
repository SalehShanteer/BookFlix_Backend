using BookFlix.Core.Extensions;
using BookFlix.Core.Models;
using BookFlix.Web.Extensions;

namespace BookFlix.Web.Helpers
{
    public static class TerminalHelper
    {
        public static TerminalInfo GetTerminalInfo(this HttpContext httpContext)
        {
            var deviceId = httpContext.Request.GetDeviceIdFromCookies();

            CreateDeviceIdCookieIfNotExist(httpContext, deviceId);

            var userAgent = httpContext.Request.Headers.UserAgent.FirstOrDefault();
            var deviceName = InferDeviceName(userAgent);

            if (!Guid.TryParse(deviceId, out var parsedDeviceId))
            {
                parsedDeviceId = Guid.NewGuid();
                httpContext.Response.SetDeviceIdCookie(parsedDeviceId.ToString("N"));
            }

            return new TerminalInfo(
                parsedDeviceId,
                deviceName.Truncate(100),
                userAgent.Truncate(100),
                (httpContext.Connection.RemoteIpAddress?.ToString() ?? "Unknown").Truncate(45));
        }

        private static void CreateDeviceIdCookieIfNotExist(HttpContext httpContext, string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                deviceId = Guid.NewGuid().ToString("N");
                httpContext.Response.SetDeviceIdCookie(deviceId);
            }
        }

        private static string InferDeviceName(string userAgent)
        {
            if (string.IsNullOrWhiteSpace(userAgent)) return "Unknown";
            if (userAgent.Contains("iPhone", StringComparison.OrdinalIgnoreCase)) return "iPhone";
            if (userAgent.Contains("iPad", StringComparison.OrdinalIgnoreCase)) return "iPad";
            if (userAgent.Contains("Android", StringComparison.OrdinalIgnoreCase)) return "Android";
            if (userAgent.Contains("Windows", StringComparison.OrdinalIgnoreCase)) return "Windows";
            if (userAgent.Contains("Macintosh", StringComparison.OrdinalIgnoreCase) || userAgent.Contains("Mac OS", StringComparison.OrdinalIgnoreCase)) return "macOS";
            if (userAgent.Contains("Linux", StringComparison.OrdinalIgnoreCase)) return "Linux";
            return "Unknown";
        }
    }
}
