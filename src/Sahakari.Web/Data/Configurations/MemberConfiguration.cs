using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Sahakari.Web.Domain;

namespace Sahakari.Web.Data.Configurations;

public class MemberConfiguration : IEntityTypeConfiguration<Member>
{
    public void Configure(EntityTypeBuilder<Member> builder)
    {
        builder.ToTable("members");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");

        builder.Property(x => x.PersonId).HasColumnName("person_id");
        builder.Property(x => x.MembershipNo).HasColumnName("membership_no").HasMaxLength(50).IsRequired();
        builder.Property(x => x.JoinedAt).HasColumnName("joined_at");
        builder.Property(x => x.Status)
            .HasColumnName("status")
            .HasMaxLength(30)
            .HasConversion<string>()
            .IsRequired();

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").ValueGeneratedOnAdd();
        builder.Property(x => x.CreatedById).HasColumnName("created_by");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").ValueGeneratedOnAdd();
        builder.Property(x => x.UpdatedById).HasColumnName("updated_by");

        builder.HasIndex(x => x.PersonId).IsUnique();     // one member record per person
        builder.HasIndex(x => x.MembershipNo).IsUnique();

        builder.HasOne(member => member.Person)
            .WithOne(person => person.Member)
            .HasForeignKey<Member>(member => member.PersonId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasOne(member => member.CreatedBy)
            .WithMany()
            .HasForeignKey(member => member.CreatedById)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(member => member.UpdatedBy)
            .WithMany().HasForeignKey(member => member.UpdatedById)
            .OnDelete(DeleteBehavior.Restrict);

    }
}