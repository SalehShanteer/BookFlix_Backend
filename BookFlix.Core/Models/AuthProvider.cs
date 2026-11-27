namespace BookFlix.Core.Models
{
    public class AuthProvider : LookupEntity
    {
        public ICollection<UserLogin> UserLogins { get; set; } = new List<UserLogin>();
    }
}
