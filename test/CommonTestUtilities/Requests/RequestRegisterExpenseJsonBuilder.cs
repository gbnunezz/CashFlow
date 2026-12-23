using Bogus;
using CashFlow.Communication.Enums;
using CashFlow.Communication.Requests;

namespace CommonTestUtilities.Requests
{
    public static class RequestRegisterExpenseJsonBuilder
    {
        public static RequestExpenseJson Build()
        {
            var faker = new Faker();

            return new RequestExpenseJson
            {
                Title = faker.Commerce.ProductName(),
                Date = faker.Date.Past(),
                Description = faker.Commerce.ProductDescription(),
                PaymentType = faker.PickRandom<PaymentType>(),
                Amount = faker.Random.Decimal(min:1, max: 10000)
            };
        }
    }
}
