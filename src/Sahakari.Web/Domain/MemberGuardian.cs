// Domain/MemberGuardian.cs
namespace Sahakari.Web.Domain;

public class MemberGuardian
{
    public int Id { get; set; }

    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public int GuardianPersonId { get; set; }      // FK -> people.id
    public Person GuardianPerson { get; set; } = null!;

    public string Relationship { get; set; } = string.Empty;
    public DateOnly ValidFrom { get; set; }
    public DateOnly? ValidUntil { get; set; }       // NULL = current guardian
    public DateOnly? ConsentDate { get; set; }
    public string? Notes { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;

    public DateTimeOffset UpdatedAt { get; set; }
    public int UpdatedById { get; set; }
    public User UpdatedBy { get; set; } = null!;
}