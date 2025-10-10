

namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class NewPasswordException : Exception
    { 
        public NewPasswordException() { }

        public NewPasswordException(string message) : base(message) { }
    }
}
