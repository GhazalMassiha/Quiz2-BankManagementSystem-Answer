
namespace Quiz2_Issue1.ApplicationServices.ServiceExceptions
{
    public class InvalidCardNumberLength : Exception
    {
        public InvalidCardNumberLength() { }

        public InvalidCardNumberLength(string message) : base(message) { }
    }
}
