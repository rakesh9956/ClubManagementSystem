using ClubManagementSystem.Domain.Entities;
using ClubManagementSystem.Domain.Enums;

namespace ClubManagementSystem.Domain.Repositories;

public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Member?> GetByMemberNumberAsync(string memberNumber, CancellationToken cancellationToken = default);
    Task<(IReadOnlyList<Member> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        MemberStatus? status,
        MembershipType? membershipType,
        CancellationToken cancellationToken = default);
    Task AddAsync(Member member, CancellationToken cancellationToken = default);
    void Update(Member member);
    void Delete(Member member);
    Task<bool> MemberNumberExistsAsync(string memberNumber, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default);
}
