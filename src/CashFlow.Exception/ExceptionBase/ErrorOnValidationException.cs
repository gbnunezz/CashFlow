using CashFlow.Communication.Response;
using System.Net;

namespace CashFlow.Exception.ExceptionBase
{
    public class ErrorOnValidationException : CashFlowException
    {
        public ErrorOnValidationException(List<string> errorMessages) : base(errorMessages)
        {
        }

        public ErrorOnValidationException(string errorMessages) : base(errorMessages)
        {
        }

        public override int StatusCode => (int)HttpStatusCode.BadRequest;
    }
}
