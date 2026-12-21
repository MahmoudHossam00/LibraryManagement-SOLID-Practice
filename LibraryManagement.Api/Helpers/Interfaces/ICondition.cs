using LibraryManagement.Api.Models;

namespace LibraryManagement.Api.Helpers.Interfaces
{
    public interface ICondition
    {
        public string ErrorMessage {  get; }
        public bool isSatisfied(BorrowParameters parameters);
    }

    public class BorrowParameters()
    {
        public Books? Book { get; init; }

        public Members? Member { get; init; }
        public List<BorrowTransactions>? membertransactions { get; init; }
    }
}
