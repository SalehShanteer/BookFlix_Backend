using BookFlix.Core.Models;
using BookFlix.Core.Repositories;
using BookFlix.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookFlix.Infrastructure.Repositories
{
    internal class UserLoginRepository : IUserLoginRepository
    {
        private readonly AppDbContext _context;

        public UserLoginRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<UserLogin> GetByProviderAndKeyAsync(int providerId, string providerKey)
        {
            return await _context.UserLogins
                .Include(ul => ul.User)
                    .ThenInclude(u => u.Roles)
                .Include(ul => ul.User)
                    .ThenInclude(u => u.Terminals)
                        .ThenInclude(t => t.RefreshTokens)
                .Include(ul => ul.Provider)
                .FirstOrDefaultAsync(ul => ul.ProviderID == providerId && ul.ProviderKey == providerKey);
        }

        public async Task<UserLogin> AddAsync(UserLogin entity)
        {
            await _context.UserLogins.AddAsync(entity);
            return entity;
        }

        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();
    }
}
