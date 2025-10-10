

namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class RollBackException : Exception
    {
        public RollBackException() { }

        public RollBackException(string message) : base(message) { }
    }
}
