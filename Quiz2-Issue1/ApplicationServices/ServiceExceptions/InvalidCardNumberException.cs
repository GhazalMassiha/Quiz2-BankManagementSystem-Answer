

namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class InvalidCardNumberException : Exception
    {
        public InvalidCardNumberException() { }

        public InvalidCardNumberException(string message) : base(message) { }
    }
}
