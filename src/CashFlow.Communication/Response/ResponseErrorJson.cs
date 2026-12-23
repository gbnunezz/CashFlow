namespace CashFlow.Communication.Response
{
    public class ResponseErrorJson
    {
        public List<string> ErrorMessages { get; set; } = [];

        public ResponseErrorJson(List<string> errorMessages)
        {
            ErrorMessages = errorMessages;
        }
        public ResponseErrorJson(string errorMessages)
        {
            ErrorMessages.Add(errorMessages);
        }
    }
}
