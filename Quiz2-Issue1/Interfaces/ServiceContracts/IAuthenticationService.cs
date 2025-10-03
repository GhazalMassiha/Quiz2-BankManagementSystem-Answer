

using Quiz2_Issue1.Domain.Entities;

namespace Quiz2_Issue1.Interfaces.ServiceContracts
{
    public interface IAuthenticationService
    {
        public Card Login(string cardNum, string password);
        public void DisableAccount(string cardNum);
    }
}
