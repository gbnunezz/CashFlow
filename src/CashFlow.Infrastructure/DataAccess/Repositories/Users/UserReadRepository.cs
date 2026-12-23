using CashFlow.Domain.Entities;
using CashFlow.Domain.Repositories.Users;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Infrastructure.DataAccess.Repositories.Users
{
    internal class UserReadRepository : IUserReadRepository
    {
        private readonly CashFlowDbContext _context;

        public UserReadRepository(CashFlowDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ExistActiveUserWithEmail(string email)
        {
            return await _context.Users.AnyAsync(user => user.Email.Equals(email));
        }

        public async Task<User?> GetEmailAndPassword(string email)
        {
            return await _context
                .Users
                .AsNoTracking()
                .FirstOrDefaultAsync(user => user.Email.Equals(email));
        }
    }
}
