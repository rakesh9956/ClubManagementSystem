using ClubManagementSystem.Domain.Repositories;
using ClubManagementSystem.Infrastructure.Persistence;

namespace ClubManagementSystem.Infrastructure.Repositories;

public class UnitOfWork(ApplicationDbContext context, IMemberRepository memberRepository) : IUnitOfWork
{
    public IMemberRepository Members { get; } = memberRepository;

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return context.SaveChangesAsync(cancellationToken);
    }
}
