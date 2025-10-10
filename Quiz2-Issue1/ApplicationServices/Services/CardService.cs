

using ConsoleTables;
using Quiz2_Issue1.ApplicationServices.ServiceExceptions;
using Quiz2_Issue1.Domain.Entities;
using Quiz2_Issue1.Infrastructures;
using Quiz2_Issue1.Infrastructures.Repositories;
using Quiz2_Issue1.Interfaces.ServiceContracts;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Quiz2_Issue1.ApplicationServices.Services
{
    public class CardService : ICardService
    {
        private EFCardRepository _cardRepo = new EFCardRepository();
        private EFTransactionRepository _transactionRepo = new EFTransactionRepository();
        private AuthenticationService _authenticationService = new AuthenticationService();
        private UnitOfWork _unitOfWork = new UnitOfWork();
        private const decimal DailyLimit = 250m;

        public void ChangePassword(string cardNum, string oldPassword, string newPassword)
        {
            var card = _authenticationService.Login(cardNum, oldPassword);
            if (card == null)
            {
                throw new InvalidPasswordException("\nInvalid Old Password.");
            }
            if (string.IsNullOrWhiteSpace(newPassword))
            {
                throw new NewPasswordException("\nNew Password Cannot Be Null.");
            }

            card.Password = newPassword;
            _cardRepo.Update(card);
            _unitOfWork.Commit();
        }

        public string GetCardHolderName (string cardNum)
        {
            Card card = _cardRepo.GetByCardNumber(cardNum);
            return card.HolderName;
        }

        public void Transfer (string sourceNum, string destinationNum, decimal amount)
        {
            ValidateDestinationCardNumber(destinationNum);
            ValidateAmount(amount);
            ValidateTransfer(sourceNum, destinationNum, amount);

            Card sourceCard = _cardRepo.GetByCardNumber(sourceNum);
            Card destCard = _cardRepo.GetByCardNumber(destinationNum);

            /*sourceCard.Balance -= amount;
            destCard.Balance += amount;

            var transaction = new Transaction
            {
                SourceCardNumber = sourceCard.CardNumber,
                DestinationCardNumber = destCard.CardNumber,
                Amount = amount,
                TransactionDate = DateTime.Now,
                IsSuccessful = true
            };

            _cardRepo.Update(sourceCard);
            _cardRepo.Update(destCard);
            _transactionRepo.Add(transaction);*/

            DateTime today = DateTime.Now.Date;

            var todays = _transactionRepo
                .GetTransactionsByCardNumber(sourceNum)
                .Where(t => t.TransactionDate.Date == today && t.IsSuccessful)
                .ToList();

            
            decimal sumToday = todays.Sum(t => t.Amount);
            decimal fee = (amount > 1000m) ? amount * 0.015m : amount * 0.005m;

            if (sumToday + amount + fee > DailyLimit)
            {
                throw new DailyTransferLimitException("\nDaily Transfer Limit Exceeded.");
            }


            decimal totalDeduct = amount + fee;
            if (sourceCard.Balance < totalDeduct)
            {
                throw new InsufficientBalanceException("Insufficient Balance.");
            }


            _unitOfWork.BeginTransaction();
            try
            {
                sourceCard.Balance -= totalDeduct;
                _cardRepo.Update(sourceCard);

                destCard.Balance += amount;
                _cardRepo.Update(destCard);

                Transaction tx = new Transaction
                {
                    SourceCardNumber = sourceCard.CardNumber,
                    DestinationCardNumber = destCard.CardNumber,
                    Amount = amount,
                    TransactionDate = DateTime.UtcNow,
                    IsSuccessful = true
                };

                _transactionRepo.Add(tx);
                _unitOfWork.Commit();
            }
            catch (Exception)
            {
                _unitOfWork.Rollback();

                _unitOfWork.BeginTransaction();
                Transaction failedTx = new Transaction
                {
                    SourceCardNumber = sourceCard.CardNumber,
                    DestinationCardNumber = destCard.CardNumber,
                    Amount = amount,
                    TransactionDate = DateTime.UtcNow,
                    IsSuccessful = false
                };
                _transactionRepo.Add(failedTx);
                _unitOfWork.Commit();

                throw new RollBackException("Transfer Failed And Rolled Back.");
            }
        }

        public void PrintTransactionsForCard(string cardNum)
        {
            List<Transaction> transactionsList = _transactionRepo.GetTransactionsByCardNumber(cardNum);

            if (transactionsList == null || transactionsList.Count == 0)
            {
                Console.WriteLine("\nNo Transactions Found For CardNumber " + cardNum);
                return;
            }

            var table = new ConsoleTable("ID", "SourceCard", "DestinationCard", "Amount", "Date", "Success");

            foreach (var t in transactionsList)
            {
                table.AddRow(
                    t.TransactionId,
                    t.SourceCardNumber,
                    t.DestinationCardNumber,
                    t.Amount,
                    t.TransactionDate,
                    t.IsSuccessful
                );
            }

            table.Write();
        }

        // --- Helper Methods ---

        private void ValidateDestinationCardNumber (string destNum)
        {
            if (destNum == null || destNum.Length != 16)
            {
                throw new InvalidCardNumberLength("\nDestination Card Number Must Be 16 Characters.");
            }

            var dest = _cardRepo.GetByCardNumber(destNum);
            if (dest == null)
            {
                throw new InvalidCardNumberException("\nInvalid Destination Card Number.");
            }
            if (!dest.IsActive)
            {
                throw new CardNotActiveException("\nDestination Card Number Not Active. Cannot Proceed Action.");
            }
        }

        private void ValidateAmount (decimal amount)
        {
            if (amount <= 0)
            {
                throw new InvalidAmountException("\nAmount Must Be a Positive Number.");
            }
        }

        private void ValidateTransfer(string sourceNum, string destinationNum, decimal amount)
        {
            if (sourceNum == destinationNum)
            {
                throw new TransferToSameAccountException("\nCannot Transfer To Same Account.");
            }

            var card = _cardRepo.GetByCardNumber(sourceNum);
            if (card.Balance < amount)
            {
                throw new InsufficientBalanceException("\nTransfer Amount Exceeds Your Balance. Transfer Failed.");
            }
        }
    }
}
