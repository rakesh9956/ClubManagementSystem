using ClubManagementSystem.Domain.Entities;
using ClubManagementSystem.Domain.Enums;
using ClubManagementSystem.Domain.Repositories;
using ClubManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ClubManagementSystem.Infrastructure.Repositories;

public class MemberRepository(ApplicationDbContext context) : IMemberRepository
{
    public async Task<Member?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await context.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.Id == id, cancellationToken);
    }

    public async Task<Member?> GetByMemberNumberAsync(string memberNumber, CancellationToken cancellationToken = default)
    {
        return await context.Members
            .AsNoTracking()
            .FirstOrDefaultAsync(m => m.MemberNumber == memberNumber, cancellationToken);
    }

    public async Task<(IReadOnlyList<Member> Items, int TotalCount)> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        MemberStatus? status,
        MembershipType? membershipType,
        CancellationToken cancellationToken = default)
    {
        var query = context.Members.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(m =>
                m.FirstName.ToLower().Contains(term) ||
                m.LastName.ToLower().Contains(term) ||
                m.Email.ToLower().Contains(term) ||
                m.MemberNumber.ToLower().Contains(term));
        }

        if (status.HasValue)
            query = query.Where(m => m.Status == status.Value);

        if (membershipType.HasValue)
            query = query.Where(m => m.MembershipType == membershipType.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var items = await query
            .OrderByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public async Task AddAsync(Member member, CancellationToken cancellationToken = default)
    {
        await context.Members.AddAsync(member, cancellationToken);
    }

    public void Update(Member member)
    {
        context.Members.Update(member);
    }

    public void Delete(Member member)
    {
        member.IsDeleted = true;
        member.UpdatedAt = DateTime.UtcNow;
        context.Members.Update(member);
    }

    public async Task<bool> MemberNumberExistsAsync(string memberNumber, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = context.Members.Where(m => m.MemberNumber == memberNumber.Trim());
        if (excludeId.HasValue)
            query = query.Where(m => m.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> EmailExistsAsync(string email, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();
        var query = context.Members.Where(m => m.Email == normalizedEmail);
        if (excludeId.HasValue)
            query = query.Where(m => m.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
