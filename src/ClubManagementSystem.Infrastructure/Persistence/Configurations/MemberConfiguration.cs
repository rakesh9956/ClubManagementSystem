using ClubManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClubManagementSystem.Infrastructure.Persistence.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("Members");

        builder.HasKey(m => m.Id);

        builder.Property(m => m.MemberNumber)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(m => m.MemberNumber)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(m => m.FirstName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(m => m.Email)
            .IsRequired()
            .HasMaxLength(256);

        builder.HasIndex(m => m.Email)
            .IsUnique()
            .HasFilter("[IsDeleted] = 0");

        builder.Property(m => m.Phone)
            .HasMaxLength(20);

        builder.Property(m => m.AddressLine1).HasMaxLength(200);
        builder.Property(m => m.AddressLine2).HasMaxLength(200);
        builder.Property(m => m.City).HasMaxLength(100);
        builder.Property(m => m.State).HasMaxLength(100);
        builder.Property(m => m.PostalCode).HasMaxLength(20);
        builder.Property(m => m.Country).HasMaxLength(100);
        builder.Property(m => m.Notes).HasMaxLength(2000);

        builder.Property(m => m.MembershipType)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.Property(m => m.Status)
            .HasConversion<string>()
            .HasMaxLength(50);

        builder.HasQueryFilter(m => !m.IsDeleted);
    }
}
