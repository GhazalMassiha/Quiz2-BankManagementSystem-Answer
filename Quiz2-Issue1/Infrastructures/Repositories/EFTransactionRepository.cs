

using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Quiz2_Issue1.Interfaces.RepositoryContracts;
using Quiz2_Issue1.Persistence;
using Quiz2_Issue1.Domain.Entities;

namespace Quiz2_Issue1.Infrastructures.Repositories
{
    public class EFTransactionRepository : ITransactionRepository
    {
        private AppDbContext _context = new AppDbContext();

        public List<Transaction> GetTransactionsByCardNumber (string cardNum)
        {
            return _context.Transactions.Where(x => x.SourceCardNumber == cardNum || x.DestinationCardNumber == cardNum).ToList(); 
        }

        public void Add (Transaction transaction)
        {
            _context.Transactions.Add(transaction);

            Save();
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
