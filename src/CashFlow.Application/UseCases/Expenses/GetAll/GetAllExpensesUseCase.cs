using AutoMapper;
using CashFlow.Communication.Response;
using CashFlow.Domain.Repositories.Expenses;

namespace CashFlow.Application.UseCases.Expenses.GetAll
{
    internal class GetAllExpensesUseCase : IGetAllExpensesUseCase
    {
        private readonly IExpenseReadRepository _repository;
        private readonly IMapper _mapper;

        public GetAllExpensesUseCase(
            IExpenseReadRepository repository,
            IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<ResponsesExpenseJson> Execute()
        {
            var result = await _repository.GetAll();

            var listExpenseShort = _mapper.Map<List<ResponseShortExpenseJson>>(result);

            return new ResponsesExpenseJson
            {
                Expenses = listExpenseShort
            };
        }
    }
}