
using Quiz2_Issue1.Interfaces.RepositoryContracts;
using Quiz2_Issue1.Domain.Entities;
using Quiz2_Issue1.Persistence;

namespace Quiz2_Issue1.Infrastructures.Repositories
{
    public class EFCardRepository : ICardRepository
    {
        private AppDbContext _context = new AppDbContext();

        public Card GetByCardNumber (string cardNum)
        {
            return _context.Cards.FirstOrDefault(x => x.CardNumber == cardNum);
        }

        public void DisableAccount(Card card)
        {
            card.IsActive = false;

            Save();
        }

        public void Update(Card card)
        {
                var updatedAccount = _context.Cards.FirstOrDefault(a => a.CardNumber == card.CardNumber);

                if (updatedAccount != null)
                {
                    updatedAccount.Balance = card.Balance;
                    updatedAccount.Password = card.Password;
                }

                Save();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
