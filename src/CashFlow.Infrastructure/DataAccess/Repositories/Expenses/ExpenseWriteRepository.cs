using CashFlow.Domain.Entities;
using CashFlow.Domain.Repositories.Expenses;
using Microsoft.EntityFrameworkCore;

namespace CashFlow.Infrastructure.DataAccess.Repositories.Expenses
{
    internal class ExpenseWriteRepository : IExpenseWriteRepository
    {
        private readonly CashFlowDbContext _dbContext;

        public ExpenseWriteRepository(CashFlowDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task Add(Expense expense)
        {
            await _dbContext.Expenses.AddAsync(expense);
        }

        public async Task<bool> Delete(long id)
        {
            var entity = await _dbContext.Expenses.FirstOrDefaultAsync(expense => expense.Id == id);

            if (entity is null)
            {
                return false;
            }

            _dbContext.Expenses.Remove(entity);
            return true;
        }

        public void Update(Expense request)
        {
            _dbContext.Expenses.Update(request);
        }
    }
}
