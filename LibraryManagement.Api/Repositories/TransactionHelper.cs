using LibraryManagement.Api.Repositories.Interfaces;
using System.Data;

namespace LibraryManagement.Api.Repositories
{
    // All dependencies are added through interfaces through the constructor with is constructor injection and we are using the 
    // service collection for dependency inversion container, the dependency injection is satisfied through constructor
    public class TransactionHelper:ITransactionHelper
    {
        private readonly IDbConnection _db;

        public TransactionHelper(IDbConnection db)
        {
            _db = db;
        }
        public async Task ExecuteAsync(
        IEnumerable<Func<IDbTransaction, Task>> operations)
        {

            bool wasClosed = _db.State == ConnectionState.Closed;

            if (wasClosed)
                _db.Open();

            try
            {
                using var transaction = _db.BeginTransaction();

                try
                {
                    foreach (var operation in operations)
                    {
                        await operation(transaction);
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            finally
            {
                if (wasClosed)
                    _db.Close();
            }

        }
       
    }
}
