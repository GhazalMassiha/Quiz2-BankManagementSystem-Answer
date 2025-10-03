

namespace Quiz2_Issue1.Domain.Entities
{
    public class Transaction
    {
        public int TransactionId { get; set; }

        public string SourceCardNumber { get; set; }
        //public Card SourceCard { get; set; }

        public string DestinationCardNumber { get; set; }
        //public Card DestinationCard { get; set; }

        public decimal Amount { get; set; }
        public DateTime TransactionDate { get; set; }
        public bool IsSuccessful { get; set; }


   
    }
}
