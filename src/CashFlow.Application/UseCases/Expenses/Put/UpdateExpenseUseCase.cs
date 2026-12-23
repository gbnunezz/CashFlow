using AutoMapper;
using CashFlow.Application.UseCases.Expenses.Register;
using CashFlow.Communication.Requests;
using CashFlow.Domain.Repositories;
using CashFlow.Domain.Repositories.Expenses;
using CashFlow.Exception;
using CashFlow.Exception.ExceptionBase;

namespace CashFlow.Application.UseCases.Expenses.Put
{
    internal class UpdateExpenseUseCase : IUpdateExpenseUseCase
    {
        private readonly IMapper _mapper;
        private readonly IExpenseWriteRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IExpenseReadRepository _get;

        public UpdateExpenseUseCase(
            IMapper mapper,
            IExpenseWriteRepository repository,
            IUnitOfWork unitOfWork,
            IExpenseReadRepository get)
        {
            _mapper = mapper;
            _repository = repository;
            _unitOfWork = unitOfWork;
            _get = get;
        }

        public async Task Execute(long id, RequestExpenseJson request)
        {
            Validate(request);

            var expense = await _get.GetById(id);
            if (expense is null)
                throw new NotFoundException(ResourceErrorMessages.EXPENSE_NOT_FOUND);

            _mapper.Map(request, expense);

            _repository.Update(expense);
            await _unitOfWork.Commit();
        }

        private static void Validate(RequestExpenseJson request)
        {
            var validator = new ExpenseValidator();
            var result = validator.Validate(request);

            if (!result.IsValid)
            {
                var errorMessages = result.Errors.Select(x => x.ErrorMessage).ToList();
                throw new ErrorOnValidationException(errorMessages);
            }
        }
    }
}