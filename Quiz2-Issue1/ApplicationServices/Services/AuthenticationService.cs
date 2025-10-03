
using Quiz2_Issue1.ApplicationServices.ServiceExceptions;
using Quiz2_Issue1.Domain.Entities;
using Quiz2_Issue1.Infrastructures.Repositories;
using Quiz2_Issue1.Interfaces.RepositoryContracts;
using Quiz2_Issue1.Interfaces.ServiceContracts;


namespace Quiz2_Issue1.ApplicationServices.Services
{
    public class AuthenticationService : IAuthenticationService
    {
        private EFCardRepository _cardRepo = new EFCardRepository();
        public Card Login (string cardNum, string password)
        {
            var card = _cardRepo.GetByCardNumber(cardNum);

            if (card == null || card.CardNumber == null)
            {
                throw new InvalidCardNumberException("\nInvalid Card Number.");
            }
            if (card.CardNumber.Length != 16)
            {
                throw new InvalidCardNumberLength("\nCard Number Must Be 16 Characters.");
            }
            if (card.Password != password)
            {
                throw new InvalidPasswordException("\nInvalid Password For This Card Number.");
            }
            if (card.IsActive == false)
            {
                throw new CardNotActiveException("\nCard Number Not Active. Cannot Proceed Action.");
            }

            return card;
        }

        public void DisableAccount (string cardNum)
        {
            var card = _cardRepo.GetByCardNumber(cardNum);

            _cardRepo.DisableAccount(card);
        }
    }
}
