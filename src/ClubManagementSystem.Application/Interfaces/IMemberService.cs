using ClubManagementSystem.Application.DTOs.Common;
using ClubManagementSystem.Application.DTOs.Members;
using ClubManagementSystem.Domain.Enums;

namespace ClubManagementSystem.Application.Interfaces;

public interface IMemberService
{
    Task<MemberDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResultDto<MemberDto>> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        MemberStatus? status,
        MembershipType? membershipType,
        CancellationToken cancellationToken = default);
    Task<MemberDto> CreateAsync(CreateMemberDto dto, CancellationToken cancellationToken = default);
    Task<MemberDto?> UpdateAsync(Guid id, UpdateMemberDto dto, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
