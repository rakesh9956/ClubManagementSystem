namespace ClubManagementSystem.Domain.Repositories;

public interface IUnitOfWork
{
    IMemberRepository Members { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
