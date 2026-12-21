using LibraryManagement.Api.Helpers.Interfaces;
using LibraryManagement.Api.Models;
// i didnt notice any violations of liskov rule in the interface we added

namespace LibraryManagement.Api.Helpers.Conditions
{
    public class BookAvailabilityCondition : ICondition
    {
        public string ErrorMessage => "No copies available.";

        public bool isSatisfied(BorrowParameters parameters) => parameters.Book.isAvailableForBorrowing();
    }
}
