

namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class TransferToSameAccountException : Exception
    {
        public TransferToSameAccountException() { }

        public TransferToSameAccountException(string message) : base(message) { }
    }
}
