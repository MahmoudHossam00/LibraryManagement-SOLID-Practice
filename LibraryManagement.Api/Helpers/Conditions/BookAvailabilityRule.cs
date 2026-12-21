using LibraryManagement.Api.Helpers.Interfaces;
using LibraryManagement.Api.Models;
// i didnt notice any violations of liskov rule in the interface we added
//note that we added another interface IErrorMessage
namespace LibraryManagement.Api.Helpers.Conditions
{
    public class BookAvailabilityCondition : ICondition,IErrorMessage
    {
        public string ErrorMessage => "No copies available.";

        public bool isSatisfied(BorrowParameters parameters) => parameters.Book.isAvailableForBorrowing();
    }
}
