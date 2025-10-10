

namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class DailyTransferLimitException : Exception
    {
        public DailyTransferLimitException() { }

        public DailyTransferLimitException(string message) : base(message) { }
    }
}
