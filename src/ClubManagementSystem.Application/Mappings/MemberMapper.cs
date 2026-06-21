using ClubManagementSystem.Application.DTOs.Members;
using ClubManagementSystem.Domain.Entities;

namespace ClubManagementSystem.Application.Mappings;

public static class MemberMapper
{
    public static MemberDto ToDto(Member member) => new()
    {
        Id = member.Id,
        MemberNumber = member.MemberNumber,
        FirstName = member.FirstName,
        LastName = member.LastName,
        FullName = member.FullName,
        Email = member.Email,
        Phone = member.Phone,
        DateOfBirth = member.DateOfBirth,
        MembershipType = member.MembershipType,
        Status = member.Status,
        JoinDate = member.JoinDate,
        ExpirationDate = member.ExpirationDate,
        AddressLine1 = member.AddressLine1,
        AddressLine2 = member.AddressLine2,
        City = member.City,
        State = member.State,
        PostalCode = member.PostalCode,
        Country = member.Country,
        Notes = member.Notes,
        CreatedAt = member.CreatedAt,
        UpdatedAt = member.UpdatedAt
    };

    public static Member ToEntity(CreateMemberDto dto) => new()
    {
        MemberNumber = dto.MemberNumber.Trim(),
        FirstName = dto.FirstName.Trim(),
        LastName = dto.LastName.Trim(),
        Email = dto.Email.Trim().ToLowerInvariant(),
        Phone = dto.Phone?.Trim(),
        DateOfBirth = dto.DateOfBirth,
        MembershipType = dto.MembershipType,
        Status = dto.Status,
        JoinDate = dto.JoinDate,
        ExpirationDate = dto.ExpirationDate,
        AddressLine1 = dto.AddressLine1?.Trim(),
        AddressLine2 = dto.AddressLine2?.Trim(),
        City = dto.City?.Trim(),
        State = dto.State?.Trim(),
        PostalCode = dto.PostalCode?.Trim(),
        Country = dto.Country?.Trim(),
        Notes = dto.Notes?.Trim()
    };

    public static void ApplyUpdate(Member member, UpdateMemberDto dto)
    {
        member.MemberNumber = dto.MemberNumber.Trim();
        member.FirstName = dto.FirstName.Trim();
        member.LastName = dto.LastName.Trim();
        member.Email = dto.Email.Trim().ToLowerInvariant();
        member.Phone = dto.Phone?.Trim();
        member.DateOfBirth = dto.DateOfBirth;
        member.MembershipType = dto.MembershipType;
        member.Status = dto.Status;
        member.JoinDate = dto.JoinDate;
        member.ExpirationDate = dto.ExpirationDate;
        member.AddressLine1 = dto.AddressLine1?.Trim();
        member.AddressLine2 = dto.AddressLine2?.Trim();
        member.City = dto.City?.Trim();
        member.State = dto.State?.Trim();
        member.PostalCode = dto.PostalCode?.Trim();
        member.Country = dto.Country?.Trim();
        member.Notes = dto.Notes?.Trim();
        member.UpdatedAt = DateTime.UtcNow;
    }
}
