using Sahakari.Web.Domain.Enums;

namespace Sahakari.Web.Domain;

public class PersonDocument
{
    public int Id { get; set; }

    public int PersonId { get; set; }
    public Person Person { get; set; } = null!;

    public DocumentType DocumentType { get; set; }
    public string DocumentNumber { get; set; } = string.Empty;
    public string NormalizedDocumentNumber { get; set; } = string.Empty;
    public DateOnly? IssuedDate { get; set; }
    public DateOnly? ExpiryDate { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;

    public DateTimeOffset UpdatedAt { get; set; }
    public int UpdatedById { get; set; }
    public User UpdatedBy { get; set; } = null!;
}