using System.Data;

namespace LibraryManagement.Api.Repositories.Interfaces
{
    public interface ITransactionHelper
    {
        Task ExecuteAsync(
IEnumerable<Func<IDbTransaction, Task>> operations);

    }
}
