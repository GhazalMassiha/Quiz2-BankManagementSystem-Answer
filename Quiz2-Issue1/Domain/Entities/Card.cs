

namespace Quiz2_Issue1.Domain.Entities
{
    public class Card
    {
        public int CardId { get; set; }
        public string CardNumber { get; set; }
        public string Password { get; set; }
        public string HolderName { get; set; }
        public decimal Balance { get; set; }
        public bool IsActive { get; set; }
        public int FailedAttempts {  get; set; }


        //// --- Navigation Properties ---
        //public List<Transaction> TransactionIds { get; set; }
        //public Transaction RelatedTransactions { get; set; }

    }
}
