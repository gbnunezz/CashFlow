using CashFlow.Domain.Entities;

namespace CashFlow.Domain.Repositories.Users
{
    public interface IUserReadRepository
    {
        Task<bool> ExistActiveUserWithEmail(string email);
        Task<User?> GetEmailAndPassword(string email);
    }
}
