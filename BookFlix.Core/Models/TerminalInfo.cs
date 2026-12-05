namespace BookFlix.Core.Models
{
    public record TerminalInfo(Guid ClientDeviceId, string DeviceName, string Browser, string IPAddress);
}
