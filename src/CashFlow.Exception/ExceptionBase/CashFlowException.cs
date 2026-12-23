using CashFlow.Communication.Response;

namespace CashFlow.Exception.ExceptionBase
{
    public abstract class CashFlowException : SystemException
    {
        public abstract int StatusCode { get; }
        public ResponseErrorJson ErrorMessages { get; set; }

        protected CashFlowException(List<string> errorMessages)
        {
            ErrorMessages = new ResponseErrorJson(errorMessages);
        }
        protected CashFlowException(string errorMessages)
        {
            ErrorMessages = new ResponseErrorJson(errorMessages);
        }

    }
}
