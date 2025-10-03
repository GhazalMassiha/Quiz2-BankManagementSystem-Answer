

using Microsoft.EntityFrameworkCore;
using Quiz2_Issue1.Domain.Entities;

namespace Quiz2_Issue1.Interfaces.RepositoryContracts
{
    public interface ICardRepository
    {
        public Card GetByCardNumber(string cardNum);
        public void DisableAccount (Card card);
        public void Update(Card card);
        public void Save();
    }
}
