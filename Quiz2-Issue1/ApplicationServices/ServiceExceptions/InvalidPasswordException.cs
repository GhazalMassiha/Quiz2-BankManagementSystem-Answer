

namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class InvalidPasswordException : Exception
    {
        public InvalidPasswordException() { }

        public InvalidPasswordException(string message) : base(message) { }
    }
}
