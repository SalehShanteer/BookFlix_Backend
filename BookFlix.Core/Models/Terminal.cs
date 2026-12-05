namespace BookFlix.Core.Models
{
    public class Terminal : BaseEntity
    {
        public Guid UserID { get; set; }
        public string ClientDeviceId { get; set; }
        public string DeviceName { get; set; }
        public string Browser { get; set; }
        public string IPAddress { get; set; }
        public DateTime LastActiveAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? RevokedAt { get; set; }

        public User User { get; set; }
        public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
    }
}
