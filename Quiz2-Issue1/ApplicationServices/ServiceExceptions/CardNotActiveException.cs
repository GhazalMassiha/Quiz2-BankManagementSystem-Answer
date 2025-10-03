

namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class CardNotActiveException : Exception
    {
        public CardNotActiveException() { }

        public CardNotActiveException(string message) : base(message) { }
    }
}
