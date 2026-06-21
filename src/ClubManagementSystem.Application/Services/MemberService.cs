using ClubManagementSystem.Application.DTOs.Common;
using ClubManagementSystem.Application.DTOs.Members;
using ClubManagementSystem.Application.Interfaces;
using ClubManagementSystem.Application.Mappings;
using ClubManagementSystem.Domain.Enums;
using ClubManagementSystem.Domain.Repositories;

namespace ClubManagementSystem.Application.Services;

public class MemberService(IUnitOfWork unitOfWork) : IMemberService
{
    public async Task<MemberDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var member = await unitOfWork.Members.GetByIdAsync(id, cancellationToken);
        return member is null ? null : MemberMapper.ToDto(member);
    }

    public async Task<PagedResultDto<MemberDto>> GetPagedAsync(
        int page,
        int pageSize,
        string? search,
        MemberStatus? status,
        MembershipType? membershipType,
        CancellationToken cancellationToken = default)
    {
        var (items, totalCount) = await unitOfWork.Members.GetPagedAsync(
            page, pageSize, search, status, membershipType, cancellationToken);

        return new PagedResultDto<MemberDto>
        {
            Items = items.Select(MemberMapper.ToDto).ToList(),
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<MemberDto> CreateAsync(CreateMemberDto dto, CancellationToken cancellationToken = default)
    {
        if (await unitOfWork.Members.MemberNumberExistsAsync(dto.MemberNumber, cancellationToken: cancellationToken))
            throw new InvalidOperationException($"Member number '{dto.MemberNumber}' already exists.");

        if (await unitOfWork.Members.EmailExistsAsync(dto.Email, cancellationToken: cancellationToken))
            throw new InvalidOperationException($"Email '{dto.Email}' is already registered.");

        var member = MemberMapper.ToEntity(dto);
        await unitOfWork.Members.AddAsync(member, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MemberMapper.ToDto(member);
    }

    public async Task<MemberDto?> UpdateAsync(Guid id, UpdateMemberDto dto, CancellationToken cancellationToken = default)
    {
        var member = await unitOfWork.Members.GetByIdAsync(id, cancellationToken);
        if (member is null)
            return null;

        if (await unitOfWork.Members.MemberNumberExistsAsync(dto.MemberNumber, id, cancellationToken))
            throw new InvalidOperationException($"Member number '{dto.MemberNumber}' already exists.");

        if (await unitOfWork.Members.EmailExistsAsync(dto.Email, id, cancellationToken))
            throw new InvalidOperationException($"Email '{dto.Email}' is already registered.");

        MemberMapper.ApplyUpdate(member, dto);
        unitOfWork.Members.Update(member);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return MemberMapper.ToDto(member);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var member = await unitOfWork.Members.GetByIdAsync(id, cancellationToken);
        if (member is null)
            return false;

        unitOfWork.Members.Delete(member);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return true;
    }
}
