using CashFlow.Communication.Requests;

namespace CashFlow.Application.UseCases.Expenses.Put
{
    public interface IUpdateExpenseUseCase
    {
        Task Execute(long id, RequestExpenseJson request);
    }
}
