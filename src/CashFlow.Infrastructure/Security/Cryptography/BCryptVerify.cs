using CashFlow.Domain.Security.Cryptography;
using BC = BCrypt.Net.BCrypt;

namespace CashFlow.Infrastructure.Security.Cryptography
{
    internal class BCryptVerify : IPasswordVerify
    {
        public bool Verify(string password, string hash)
        {
            return BC.Verify(password, hash);
        }
    }
}
