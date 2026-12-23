using CashFlow.Domain.Entities;
using CashFlow.Domain.Repositories.Users;

namespace CashFlow.Infrastructure.DataAccess.Repositories.Users
{
    internal class UserWriteRepository : IUserWriteRepository
    {
        private readonly CashFlowDbContext _context;

        public UserWriteRepository(CashFlowDbContext context)
        {
            _context = context;
        }

        public async Task Add(User user)
        {
            await _context.Users.AddAsync(user);
        }
    }
}
