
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
            if (cardNum == null || cardNum.Length != 16)
                throw new InvalidCardNumberLength("Card Number Must Be 16 Characters.");

            var card = _cardRepo.GetByCardNumber(cardNum);
            if (card == null)
                throw new InvalidCardNumberException("Invalid Card Number.");

            if (!card.IsActive)
                throw new CardNotActiveException("Card Not Active.");

            if (card.Password != password)
            {
                RegisterFailedAttempt(card);
                throw new InvalidPasswordException("Invalid Password.");
            }

            ResetFailedAttempts(card);
            return card;
        }

        // --- Helper Methods ---

        private void RegisterFailedAttempt(Card card)
        {
            card.FailedAttempts += 1;
            if (card.FailedAttempts >= 3)
            {
                card.IsActive = false;
            }
            _cardRepo.Update(card);
        }

        private void ResetFailedAttempts(Card card)
        {
            card.FailedAttempts = 0;
            _cardRepo.Update(card);
        }
    }
}
