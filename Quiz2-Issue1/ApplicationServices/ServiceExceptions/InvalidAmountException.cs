

namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class InvalidAmountException : Exception
    {
        public InvalidAmountException() { }

        public InvalidAmountException(string message) : base(message) { }
    }
}
