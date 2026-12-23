using CashFlow.Domain.Entities;

namespace CashFlow.Domain.Repositories.Expenses
{
    public interface IExpenseWriteRepository
    {
        Task Add(Expense expense);

        /// <summary>
        /// retorna true se a despesa foi deletada, caso contrário, retorna false.
        /// </summary>
        /// <param name="id">The identifier of the expense to delete.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains <c>true</c> if the expense was
        /// deleted; otherwise, <c>false</c>.</returns>
        Task<bool> Delete(long id);

        void Update(Expense request);
    }
}
