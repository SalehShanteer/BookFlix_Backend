using BookFlix.Core.Models;

namespace BookFlix.Core.Repositories
{
    public interface ITerminalRepository
    {
        Task<Terminal> GetByUserAndDeviceAsync(Guid userId, Guid clientDeviceId);
        Task AddAsync(Terminal terminal);
    }
}
