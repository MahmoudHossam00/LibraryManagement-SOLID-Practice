using LibraryManagement.Api.Models;
// i didnt notice any violations of liskov rule in the interface we added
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
