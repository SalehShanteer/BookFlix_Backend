using BookFlix.Core.Models;

namespace BookFlix.Core.Repositories
{
    public interface ITerminalRepository
    {
        Task<Terminal> GetByUserAndDeviceAsync(Guid userId, string clientDeviceId);
        Task AddAsync(Terminal terminal);
    }
}
