using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Models;
using LibraryManagement.Api.Repositories.Interfaces;
using LibraryManagement.Api.Services.Interfaces;

namespace LibraryManagement.Api.Services;
// sounds like it doesnt violate SRP, but shouldnt it use both books repo and member repo


// All dependencies are added through interfaces through the constructor with is constructor injection and we are using the 
// service collection for dependency inversion container, the dependency injection is satisfied through constructor
public class ReportsService : IReportsService 
{
    private readonly IReportsRepository _reportsRepository;

    public ReportsService(IReportsRepository reportsRepository) {
        _reportsRepository = reportsRepository;
    }

    public async Task<IEnumerable<BorrowTransactions>> GetOverdueBooksAsync() 
    {
        return await _reportsRepository.GetOverdueBooksAsync();
    }

    public async Task<MemberStatsDto?> GetMemberStatsAsync(int memberId) 
    {
        return await _reportsRepository.GetMemberStatsAsync(memberId);
    }
}