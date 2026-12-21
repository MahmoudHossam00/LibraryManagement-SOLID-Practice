using LibraryManagement.Api.Models;
// i didnt notice any violations of liskov rule in the interface we added
namespace LibraryManagement.Api.Helpers.Interfaces
{
    //For interface Segregation the example i found is on the code i already added before, what if the client doesnt want error messages at all
    // so we will seperate it
    public interface ICondition
    {
        public bool isSatisfied(BorrowParameters parameters);
    }
    public interface IErrorMessage
    {
        public string ErrorMessage { get; }
    }
    public class BorrowParameters()
    {
        public Books? Book { get; init; }

        public Members? Member { get; init; }
        public List<BorrowTransactions>? membertransactions { get; init; }
    }
}
