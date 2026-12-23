using CashFlow.Domain.Entities;

namespace CashFlow.Domain.Repositories.Expenses
{
    public interface IExpenseReadRepository
    {
        Task<List<Expense>> GetAll();
        Task<Expense?> GetById(long id);
    }
}
