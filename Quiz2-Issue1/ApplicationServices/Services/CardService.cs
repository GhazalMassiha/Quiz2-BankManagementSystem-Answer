

using ConsoleTables;
using Quiz2_Issue1.ApplicationServices.ServiceExceptions;
using Quiz2_Issue1.Domain.Entities;
using Quiz2_Issue1.Infrastructures.Repositories;
using Quiz2_Issue1.Interfaces.ServiceContracts;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Quiz2_Issue1.ApplicationServices.Services
{
    public class CardService : ICardService
    {
        private EFCardRepository _cardRepo = new EFCardRepository();
        private EFTransactionRepository _transactionRepo = new EFTransactionRepository();

        public void Transfer (string sourceNum, string destinationNum, decimal amount)
        {
            ValidateDestinationCardNumber(destinationNum);
            ValidateAmount(amount);
            ValidateTransfer(sourceNum, destinationNum, amount);

            Card sourceCard = _cardRepo.GetByCardNumber(sourceNum);
            Card destCard = _cardRepo.GetByCardNumber(destinationNum);

            sourceCard.Balance -= amount;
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
            _transactionRepo.Add(transaction);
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
            var card =_cardRepo.GetByCardNumber(destNum);

            if (card == null || card.CardNumber == null)
            {
                throw new InvalidCardNumberException("\nInvalid Destination Card Number.");
            }
            if (card.CardNumber.Length != 16)
            {
                throw new InvalidCardNumberLength("\nDestination Card Number Must Be 16 Characters.");
            }
            if (card.IsActive == false)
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
