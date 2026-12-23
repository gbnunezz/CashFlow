using CashFlow.Communication.Requests;
using CashFlow.Communication.Response;
using CashFlow.Domain.Repositories.Users;
using CashFlow.Domain.Security.Cryptography;
using CashFlow.Domain.Security.Tokens;
using CashFlow.Exception.ExceptionBase;

namespace CashFlow.Application.UseCases.Users.DoLogin
{
    internal class DoLoginUseCase : IDoLoginUseCase
    {
        public DoLoginUseCase(
            IUserReadRepository repository,
            IPasswordVerify passwordVerify,
            IAccessTokenGenerator accessTokenGenerator)
        {
            _repository = repository;
            _passwordVerify = passwordVerify;
            _accessTokenGenerator = accessTokenGenerator;
        }
        private readonly IUserReadRepository _repository;
        private readonly IPasswordVerify _passwordVerify;
        private readonly IAccessTokenGenerator _accessTokenGenerator;
        public async Task<ResponseRegisterUserJson> Execute(RequestLoginJson request)
        {
            var user = await _repository.GetEmailAndPassword(request.Email);

            if (user is null)
            {
                throw new InvalidLoginException();
            }

            var passwordMath = _passwordVerify.Verify(request.Password, user.Password);

            if (passwordMath == false)
            {
                throw new InvalidLoginException();
            }

            return new ResponseRegisterUserJson()
            {
                Name = user.Name,
                Token = _accessTokenGenerator.Generate(user)
            };
        }
    }
}
