

namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException() { }

        public InsufficientBalanceException(string message) : base(message) { }
    }
}
