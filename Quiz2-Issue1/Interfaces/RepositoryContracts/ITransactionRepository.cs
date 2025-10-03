
using Quiz2_Issue1.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Quiz2_Issue1.Interfaces.RepositoryContracts
{
    public interface ITransactionRepository
    {
        public List<Transaction> GetTransactionsByCardNumber(string cardNum);
        public void Add(Transaction transaction);
        public void Save();
    }
}
