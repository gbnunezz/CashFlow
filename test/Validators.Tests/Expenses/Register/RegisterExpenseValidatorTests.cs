using CashFlow.Application.UseCases.Expenses.Register;
using CashFlow.Communication.Enums;
using CashFlow.Exception;
using CommonTestUtilities.Requests;
using FluentAssertions;

namespace Validators.Tests.Expenses.Register
{
    public class RegisterExpenseValidatorTests
    {
        [Fact]
        public void Success()
        {
            var Validator = new ExpenseValidator();

            var request = RequestRegisterExpenseJsonBuilder.Build();

            var response = Validator.Validate(request);

            response.IsValid.Should().BeTrue();
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("                                                                                           ")]
        public void Error_Title_Required(string title)
        {
            var Validator = new ExpenseValidator();

            var request = RequestRegisterExpenseJsonBuilder.Build();
            request.Title = title;

            var response = Validator.Validate(request);

            response.IsValid.Should().BeFalse();
            response.Errors.Should().ContainSingle().And.Contain(error => error.ErrorMessage.Equals(ResourceErrorMessages.TITLE_REQUIRED));
        }

        [Fact]
        public void Error_Date_Future()
        {
            var Validator = new ExpenseValidator();

            var request = RequestRegisterExpenseJsonBuilder.Build();
            request.Date = DateTime.UtcNow.AddDays(1);

            var response = Validator.Validate(request);

            response.IsValid.Should().BeFalse();
            response.Errors.Should().ContainSingle().And.Contain(error => error.ErrorMessage.Equals(ResourceErrorMessages.EXPENSE_CANNOT_BE_FOR_THE_FUTURE));
        }

        [Fact]
        public void Error_Payment_Type_Invalid()
        {
            var Validator = new ExpenseValidator();

            var request = RequestRegisterExpenseJsonBuilder.Build();
            request.PaymentType = (PaymentType)200;

            var response = Validator.Validate(request);

            response.IsValid.Should().BeFalse();
            response.Errors.Should().ContainSingle().And.Contain(error => error.ErrorMessage.Equals(ResourceErrorMessages.PAYMENT_TYPE_INVALID));
        }

        [Theory]
        [InlineData(0)]
        [InlineData(-1)]
        [InlineData(-7)]
        [InlineData(-100)]
        public void Error_Amount_Invalid(decimal amount)
        {
            var Validator = new ExpenseValidator();

            var request = RequestRegisterExpenseJsonBuilder.Build();
            request.Amount = amount;

            var response = Validator.Validate(request);

            response.IsValid.Should().BeFalse();
            response.Errors.Should().ContainSingle().And.Contain(error => error.ErrorMessage.Equals(ResourceErrorMessages.AMOUNT_MUST_BE_GREATER_THAN_ZERO));
        }
    }
}
