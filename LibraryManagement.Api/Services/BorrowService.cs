using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Helpers.Interfaces;
using LibraryManagement.Api.Models;
using LibraryManagement.Api.Repositories.Interfaces;
using LibraryManagement.Api.Services.Interfaces;
using System.Data;
//using System.Data.Common;
//using System.Transactions;

namespace LibraryManagement.Api.Services;

// All dependencies are added through interfaces through the constructor with is constructor injection and we are using the 
// service collection for dependency inversion container, the dependency injection is satisfied through constructor
public class BorrowService : IBorrowService 
{

    private readonly IEnumerable<ICondition> _borrowConditions;
    //private readonly IDbConnection _db;
    // We replaced IDbConnection with transaction helper to avoid having multiple reasons to change, like if we changed db the code will change because
    // now the responsibility of applying transactions is following the transaction helper, not the borrow service, because transaction isnt the responsibility of
    // service and isnt the responsibility of repository
    private readonly ITransactionHelper _transactionHelper;
    private readonly IBookRepository _bookRepository;
    private readonly IBorrowRepository _borrowRepository;
    private readonly IMemberRepository _memberRepository;

    public BorrowService(IEnumerable<ICondition> borrowConditions,ITransactionHelper transactionHelper, IBookRepository bookRepository, IBorrowRepository borrowRepository, IMemberRepository memberRepository) 
    {
        _transactionHelper = transactionHelper;
        _bookRepository = bookRepository;
        _borrowRepository = borrowRepository;
        _memberRepository = memberRepository;
        _borrowConditions = borrowConditions;
    }

    // for OCP if we try to add more conditions for borrowing, we will need to change this class, so its not ready for modicitaion
    // we will make a method
    public async Task<BorrowResponseDto> BorrowBookAsync(BorrowRequestDto request) 
    {
        

        try 
        {
            var book = await _bookRepository.GetByIdAsync(request.BookId);
            if (book == null)
                return new BorrowResponseDto { Success = false, Message = "Book not found." };
            var member = await _memberRepository.GetByIdAsync(request.MemberId);
            if (member == null)
                return new BorrowResponseDto { Success = false, Message = "member not found." };

            //if (book.CopiesAvailable <= 0)
            //    return new BorrowResponseDto { Success = false, Message = "No copies available." };

            // To Apply OCP, in case we are extending the conditions, we might need to add more conditions for borrowing, so we use interface for this
            //if (!book.isAvailableForBorrowing())
            //    return new BorrowResponseDto { Success = false, Message = "No copies available." }; // this violates ocp but we forgot to change it
            foreach (var condition in _borrowConditions)
            {
                if (!condition.isSatisfied(new BorrowParameters() { Book=book,Member=member}))
                {
                    return new BorrowResponseDto
                    {
                        Success = false,
                        Message = condition is IErrorMessage conditionwithmsg?  conditionwithmsg.ErrorMessage : "Unknown Error" 
                    };
                }
            }

            //await _borrowRepository.AddTransactionAsync(request);

            book.CopiesAvailable -= 1;
            //await _bookRepository.UpdateAsync(book, transaction);
            
            //transactionsList.Add(_borrowRepository.AddTransactionAsync(request))
            await _transactionHelper.ExecuteAsync(new List<Func<IDbTransaction, Task>>()
            {
                t=> _borrowRepository.AddTransactionAsync(request,t),
                t=> _bookRepository.UpdateAsync(book,t)
            });
            return new BorrowResponseDto { Success = true, Message = "Book borrowed successfully." };
        } catch (Exception ex) {
            //transaction.Rollback();
            return new BorrowResponseDto { Success = false, Message = $"Error borrowing book: {ex.Message}" };
        }
    }

    public async Task<BorrowResponseDto> ReturnBookAsync(int transactionId) 
    {
        //if (_db.State != ConnectionState.Open)
            //_db.Open();

        //using var transaction = _db.BeginTransaction();

        try 
        {
            // Update return date and fine calculation
            //await _borrowRepository.ReturnBookAsync(transactionId, transaction);

            // Fetch transaction to get BookId (inside transaction)
            var borrowTransaction = await _borrowRepository.GetByIdAsync(transactionId);

            if (borrowTransaction == null)
                return new BorrowResponseDto { Success = false, Message = "Transaction not found." };

            // Increment available copies (inside transaction)
            var book = await _bookRepository.GetByIdAsync(borrowTransaction.BookId); // you can add overload if needed
            if (book == null) {
                return new BorrowResponseDto { Success = false, Message = "Book not found." };

                
            }

            //Code refactored to bring error if the book is null

            book.CopiesAvailable += 1;
            //await _bookRepository.UpdateAsync(book, transaction);
            await _transactionHelper.ExecuteAsync(new List<Func<IDbTransaction, Task>>()
            {
                t=>_borrowRepository.ReturnBookAsync(transactionId,t),
                t=>_bookRepository.UpdateAsync(book,t)
            });

            //transaction.Commit();
            return new BorrowResponseDto { Success = true, Message = "Book returned successfully." };
        } catch (Exception ex) {
            //transaction.Rollback();
            return new BorrowResponseDto { Success = false, Message = $"Error returning book: {ex.Message}" };
        }
    }

    public async Task<IEnumerable<BorrowTransactions>> GetAllTransactionsAsync() 
    {
        return await _borrowRepository.GetAllTransactionsAsync();
    }

    public async Task<BorrowTransactions?> GetTransactionByIdAsync(int transactionId) 
    {
        return await _borrowRepository.GetByIdAsync(transactionId);
    }
}
