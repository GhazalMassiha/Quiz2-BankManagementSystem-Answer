

using Microsoft.EntityFrameworkCore.Storage;
using Quiz2_Issue1.Persistence;

namespace Quiz2_Issue1.Infrastructures
{
    public class UnitOfWork
    {
        private AppDbContext _context = new AppDbContext();
        private IDbContextTransaction _transaction;

        public void BeginTransaction()
        {
            _transaction = _context.Database.BeginTransaction();
        }

        public void Commit()
        {
            Save();
            _transaction?.Commit();
            _transaction = null;
        }

        public void Rollback()
        {
            _transaction?.Rollback();
            _transaction = null;
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}
