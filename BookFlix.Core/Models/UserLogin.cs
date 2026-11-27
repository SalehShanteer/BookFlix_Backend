namespace BookFlix.Core.Models
{
    public class UserLogin : BaseEntity
    {
        public Guid UserID { get; set; }
        public int ProviderID { get; set; }
        public string ProviderKey { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; }
        public AuthProvider Provider { get; set; }
    }
}
