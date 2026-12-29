// Domain/Member.cs
using Sahakari.Web.Domain.Enums;

namespace Sahakari.Web.Domain;

public class Member
{
    public int Id { get; set; }

    public int PersonId { get; set; }          // UNIQUE FK -> people.id
    public Person Person { get; set; } = null!;

    public string MembershipNo { get; set; } = string.Empty;
    public DateOnly JoinedAt { get; set; }
    public MemberStatus Status { get; set; }

    public DateTimeOffset CreatedAt { get; set; }
    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;

    public DateTimeOffset UpdatedAt { get; set; }
    public int UpdatedById { get; set; }
    public User UpdatedBy { get; set; } = null!;

    public ICollection<MemberGuardian> Guardians { get; set; } = [];
}