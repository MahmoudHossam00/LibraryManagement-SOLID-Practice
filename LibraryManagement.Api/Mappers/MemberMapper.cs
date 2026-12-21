using LibraryManagement.Api.DTOs;
using LibraryManagement.Api.Models;

namespace LibraryManagement.Api.Mappers
{
    public class MemberMapper
    {
        public static MembersDto ToDto(Members member)
        {
            return new MembersDto
            {
                MemberId = member.MemberId,
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                MembershipDate = member.MembershipDate
            };
        }

        public static Members ToEntity(CreateMemberRequest request)
        {
            return new Members
            {
                Name = request.Name,
                Email = request.Email,
                Phone = request.Phone
            };
        }

        public static Members ToEntity(MembersDto dto)
        {
            return new Members
            {
                MemberId = dto.MemberId,
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone,
                MembershipDate = dto.MembershipDate
            };
        }
    }
}
