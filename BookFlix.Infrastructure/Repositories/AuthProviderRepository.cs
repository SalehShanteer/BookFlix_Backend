using BookFlix.Core.Models;
using BookFlix.Core.Repositories;
using BookFlix.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookFlix.Infrastructure.Repositories
{
    internal class AuthProviderRepository : IAuthProviderRepository
    {
        private readonly AppDbContext _context;

        public AuthProviderRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyCollection<AuthProvider>> GetAllAsync()
        {
            return await _context.AuthProviders.AsNoTracking().ToListAsync();
        }

        public async Task<AuthProvider> GetByIDAsync(int id)
        {
            return await _context.AuthProviders.FindAsync(id);
        }

        public async Task<AuthProvider> GetByNameAsync(string name)
        {
            return await _context.AuthProviders.FirstOrDefaultAsync(p => p.Name.ToLower() == name.ToLower());
        }
    }
}
