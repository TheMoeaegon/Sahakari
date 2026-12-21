using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Sahakari.Web.Domain;

namespace Sahakari.Web.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("members");
        builder.HasKey(m => m.Id);

        builder.Property(m => m.MemberNo)
            .HasMaxLength(30)
            .IsRequired();

        builder.Property(m => m.FullName)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(m => m.Phone)
            .HasMaxLength(30);

        builder.Property(m => m.Address)
            .HasMaxLength(500);

        builder.Property(m => m.CreatedBy)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(m => m.UpdatedBy)
            .HasMaxLength(100);

        builder.HasIndex(m => m.MemberNo).IsUnique();
    }
}