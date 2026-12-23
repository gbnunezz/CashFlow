using CashFlow.Domain.Repositories.Users;
using Moq;

namespace CommonTestUtilities.Repositories.Users
{
    public class UserWriteOnlyReporitoryBuilder
    {
        public static IUserWriteRepository Builder()
        {
            var mock = new Mock<IUserWriteRepository>();
            return mock.Object;
        }
    }
}
