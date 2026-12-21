using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Mappers;
using LibraryManagement.Api.Models;
using LibraryManagement.Api.Repositories.Interfaces;
using LibraryManagement.Api.Services.Interfaces;

namespace LibraryManagement.Api.Services;

// All dependencies are added through interfaces through the constructor with is constructor injection and we are using the 
// service collection for dependency inversion container, the dependency injection is satisfied through constructor
public class MemberService : IMemberService 
{
    private readonly IMemberRepository _memberRepository;

    public MemberService(IMemberRepository memberRepository) 
    {
        _memberRepository = memberRepository;
    }

    public async Task<IEnumerable<MembersDto>> GetAllAsync() 
    {
        var members = await _memberRepository.GetAllAsync();
        //return members.Select(m => new MembersDto {
        //    MemberId = m.MemberId,
        //    Name = m.Name,
        //    Email = m.Email,
        //    Phone = m.Phone,
        //    MembershipDate = m.MembershipDate
        //});
        return members.Select(m =>MemberMapper.ToDto(m));
        //making mapping in its own single respnsibility class


    }

    public async Task<MembersDto?> GetByIdAsync(int id) 
    {
        var member = await _memberRepository.GetByIdAsync(id);
        if (member == null) return null;

        //return new MembersDto {
        //    MemberId = member.MemberId,
        //    Name = member.Name,
        //    Email = member.Email,
        //    Phone = member.Phone,
        //    MembershipDate = member.MembershipDate
        //};
        return MemberMapper.ToDto(member);

        //making mapping in its own single respnsibility class
    }

    public async Task<int> RegisterAsync(CreateMemberRequest request) 
    {
        //var member = new Members {
        //    Name = request.Name,
        //    Email = request.Email,
        //    Phone = request.Phone,
        //    MembershipDate = DateTime.Now
        //};
        var member = MemberMapper.ToEntity(request);

        //making mapping in its own single respnsibility class

        return await _memberRepository.AddAsync(member);
    }

    public async Task<int> UpdateAsync(MembersDto memberDto) 
    {
        //var member = new Members {
        //    MemberId = memberDto.MemberId,
        //    Name = memberDto.Name,
        //    Email = memberDto.Email,
        //    Phone = memberDto.Phone,
        //    MembershipDate = memberDto.MembershipDate
        //};
        var member = MemberMapper.ToEntity(memberDto);
        //making mapping in its own single respnsibility class
        return await _memberRepository.UpdateAsync(member);
    }

    public async Task<int> DeleteAsync(int id) 
    {
        return await _memberRepository.DeleteAsync(id);
    }
    //Does this violate SRP ?
    public async Task<IEnumerable<MemberHistoryDto>> GetBorrowHistoryAsync(int memberId) 
    {
        return await _memberRepository.GetBorrowHistoryAsync(memberId);
    }
}
