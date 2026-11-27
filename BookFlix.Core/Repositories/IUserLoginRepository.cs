using BookFlix.Core.Models;

namespace BookFlix.Core.Repositories
{
    public interface IUserLoginRepository
    {
        Task<UserLogin> GetByProviderAndKeyAsync(int providerId, string providerKey);
        Task<UserLogin> AddAsync(UserLogin entity);
        Task SaveChangesAsync();
    }
}
