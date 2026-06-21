using ClubManagementSystem.Domain.Common;
using ClubManagementSystem.Domain.Enums;

namespace ClubManagementSystem.Domain.Entities;

public class Member : BaseEntity
{
    public string MemberNumber { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateTime? DateOfBirth { get; set; }
    public MembershipType MembershipType { get; set; } = MembershipType.Full;
    public MemberStatus Status { get; set; } = MemberStatus.Pending;
    public DateTime JoinDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpirationDate { get; set; }
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? PostalCode { get; set; }
    public string? Country { get; set; }
    public string? Notes { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}
