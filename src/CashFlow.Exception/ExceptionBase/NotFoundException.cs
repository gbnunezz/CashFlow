using CashFlow.Communication.Response;
using System.Net;

namespace CashFlow.Exception.ExceptionBase
{
    public class NotFoundException : CashFlowException
    {
        public NotFoundException(List<string> errorMessages) : base(errorMessages)
        {
        }

        public NotFoundException(string errorMessages) : base(errorMessages)
        {
        }

        public override int StatusCode => (int)HttpStatusCode.NotFound;
    }
}
