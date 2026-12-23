using CashFlow.Domain.Entities;
using CashFlow.Domain.Repositories.Expenses;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Infrastructure.DataAccess.Repositories.Expenses
{
    internal class ExpenseReadRepository : IExpenseReadRepository
    {
        private readonly CashFlowDbContext _dbContext;

        public ExpenseReadRepository(CashFlowDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<List<Expense>> GetAll() =>
            await _dbContext.Expenses.AsNoTracking().ToListAsync();

        public async Task<Expense?> GetById(long id) =>
            await _dbContext.Expenses.AsNoTracking().FirstOrDefaultAsync(expense => expense.Id == id);
    }
}
