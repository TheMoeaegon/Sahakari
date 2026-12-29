using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using Sahakari.Web.Domain;

namespace Sahakari.Web.Data.Configurations;

public class PersonDocumentConfiguration : IEntityTypeConfiguration<PersonDocument>
{
    public void Configure(EntityTypeBuilder<PersonDocument> builder)
    {
        builder.ToTable("person_documents");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id");
        builder.Property(x => x.PersonId).HasColumnName("person_id");
        builder.Property(x => x.DocumentType)
            .HasColumnName("document_type")
            .HasMaxLength(30)
            .HasConversion<string>()               // enum <-> VARCHAR
            .IsRequired();


        builder.Property(x => x.DocumentNumber).HasColumnName("document_number").HasMaxLength(100).IsRequired();
        builder.Property(x => x.NormalizedDocumentNumber).HasColumnName("normalized_document_number").HasMaxLength(100).IsRequired();
        builder.Property(x => x.IssuedDate).HasColumnName("issued_date");
        builder.Property(x => x.ExpiryDate).HasColumnName("expiry_date");

        builder.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()").ValueGeneratedOnAdd();
        builder.Property(x => x.CreatedById).HasColumnName("created_by");
        builder.Property(x => x.UpdatedAt).HasColumnName("updated_at").HasDefaultValueSql("now()").ValueGeneratedOnAdd();
        builder.Property(x => x.UpdatedById).HasColumnName("updated_by");

        builder.HasOne(pd => pd.Person)
            .WithMany(person => person.Documents)
            .HasForeignKey(pd => pd.PersonId)
            .OnDelete(DeleteBehavior.Restrict);

        // A document identity must not be assigned to two different people.
        // (Also prevents duplicate records for the same person+document identity.)
        builder.HasIndex(x => new { x.DocumentType, x.NormalizedDocumentNumber }).IsUnique();

        builder.HasOne(x => x.CreatedBy).WithMany().HasForeignKey(x => x.CreatedById).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(x => x.UpdatedBy).WithMany().HasForeignKey(x => x.UpdatedById).OnDelete(DeleteBehavior.Restrict);
    }
}