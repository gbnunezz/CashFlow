namespace CashFlow.Domain.Security.Cryptography
{
    public interface IPasswordVerify
    {
        bool Verify(string password, string hash);
    }
}
