using CashFlow.Domain.Repositories;
using CashFlow.Domain.Repositories.Expenses;
using CashFlow.Exception;
using CashFlow.Exception.ExceptionBase;

namespace CashFlow.Application.UseCases.Expenses.Delete
{
    internal class DeleteExpenseUseCase : IDeleteExpenseUseCase
    {
        public DeleteExpenseUseCase(
            IExpenseWriteRepository repository,
            IUnitOfWork unitOfWork)
        {
            _repository = repository;
            _unitOfWork = unitOfWork;
        }
        private readonly IExpenseWriteRepository _repository;

        private readonly IUnitOfWork _unitOfWork;
        public async Task Execute(long id)
        {
            var exists = await _repository.Delete(id);
            if (exists is false)
            {
                throw new NotFoundException(ResourceErrorMessages.EXPENSE_NOT_FOUND);
            }

            await _unitOfWork.Commit();
        }

    }
}
