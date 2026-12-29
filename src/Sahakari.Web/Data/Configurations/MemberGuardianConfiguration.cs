using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Sahakari.Web.Domain;

namespace Sahakari.Web.Data.Configurations;

public class MemberGuardianConfiguration : IEntityTypeConfiguration<MemberGuardian>
{
    public void Configure(EntityTypeBuilder<MemberGuardian> builder)
    {
        builder.ToTable("member_guardians");
        

        builder.HasKey(mg => mg.Id);
        builder.Property(mg => mg.Id).HasColumnName("id");

        builder.Property(mg => mg.MemberId).HasColumnName("member_id");
        builder.Property(x => x.GuardianPersonId).HasColumnName("guardian_person_id");
        builder.Property(x => x.Relationship).HasColumnName("relationship").HasMaxLength(30).IsRequired();
        builder.Property(x => x.ValidFrom).HasColumnName("valid_from");
        builder.Property(x => x.ValidUntil).HasColumnName("valid_until");
        builder.Property(x => x.ConsentDate).HasColumnName("consent_date");
        builder.Property(x => x.Notes).HasColumnName("notes");

        builder.Property(mg => mg.CreatedById).HasColumnName("created_by");
        builder.Property(mg => mg.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").ValueGeneratedOnAdd();
        builder.Property(mg => mg.UpdatedById).HasColumnName("updated_by");
        builder.Property(mg => mg.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").ValueGeneratedOnAdd();


        builder.HasOne(x => x.Member)
                    .WithMany(m => m.Guardians)
                    .HasForeignKey(x => x.MemberId)
                    .OnDelete(DeleteBehavior.Restrict);

        // Guardian is also a Person (a different relationship to the same table)
        builder.HasOne(x => x.GuardianPerson)
            .WithMany(p => p.Guardianships)
            .HasForeignKey(x => x.GuardianPersonId)
            .OnDelete(DeleteBehavior.Restrict);

        // One active guardian per member: only one row per member where valid_until IS NULL.
        // This is a PostgreSQL partial unique index.
        builder.HasIndex(x => x.MemberId)
            .IsUnique()
            .HasFilter("\"valid_until\" IS NULL");

        builder.HasOne(x => x.CreatedBy).WithMany().HasForeignKey(x => x.CreatedById).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.UpdatedBy).WithMany().HasForeignKey(x => x.UpdatedById).OnDelete(DeleteBehavior.Restrict);

    }
}