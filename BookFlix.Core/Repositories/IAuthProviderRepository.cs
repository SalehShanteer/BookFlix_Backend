using BookFlix.Core.Models;

namespace BookFlix.Core.Repositories
{
    public interface IAuthProviderRepository
    {
        Task<AuthProvider> GetByIDAsync(int id);
        Task<AuthProvider> GetByNameAsync(string name);
        Task<IReadOnlyCollection<AuthProvider>> GetAllAsync();
    }
}
