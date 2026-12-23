using AutoMapper;
using CashFlow.Communication.Response;
using CashFlow.Domain.Repositories.Expenses;
using CashFlow.Exception;
using CashFlow.Exception.ExceptionBase;

namespace CashFlow.Application.UseCases.Expenses.GetById
{
    internal class GetExpenseByIdUseCase : IGetExpenseByIdUseCase
    {
        private readonly IMapper _mapper;
        private readonly IExpenseReadRepository _repository;

        public GetExpenseByIdUseCase(
            IMapper mapper,
            IExpenseReadRepository repository)
        {
            _mapper = mapper;
            _repository = repository;
        }

        public async Task<ResponseExpenseJson> Execute(long id)
        {
            var expense = await _repository.GetById(id);
            if (expense is null)
            {
                throw new NotFoundException(ResourceErrorMessages.EXPENSE_NOT_FOUND);
            }

            return _mapper.Map<ResponseExpenseJson>(expense);
        }
    }
}
