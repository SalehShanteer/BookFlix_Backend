using BookFlix.Core.Models;
using BookFlix.Core.Repositories;
using BookFlix.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookFlix.Infrastructure.Repositories
{
    internal class TerminalRepository : ITerminalRepository
    {
        private readonly AppDbContext _context;

        public TerminalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<Terminal> GetByUserAndDeviceAsync(Guid userId, string clientDeviceId)
        {
            return await _context.Terminals
                .Include(t => t.RefreshTokens)
                .FirstOrDefaultAsync(t => t.UserID == userId && t.ClientDeviceId == clientDeviceId);
        }

        public async Task AddAsync(Terminal terminal)
        {
            await _context.Terminals.AddAsync(terminal);
        }
    }
}
