

using ConsoleTables;
using Quiz2_Issue1.Domain.Entities;

namespace Quiz2_Issue1.Interfaces.ServiceContracts
{
    public interface ICardService
    {
        public void ChangePassword(string cardNum, string oldPassword, string newPassword);
        public string GetCardHolderName(string cardNum);
        public void Transfer(string sourceNum, string destinationNum, decimal amount);
        public void PrintTransactionsForCard(string cardNum);
    }
}
