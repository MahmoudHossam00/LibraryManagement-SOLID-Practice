using LibraryManagement.Api.Helpers.Interfaces;
using LibraryManagement.Api.Models;

namespace LibraryManagement.Api.Helpers.Conditions
{
    public class BookAvailabilityCondition : ICondition
    {
        public string ErrorMessage => "No copies available.";

        public bool isSatisfied(BorrowParameters parameters) => parameters.Book.isAvailableForBorrowing();
    }
}
