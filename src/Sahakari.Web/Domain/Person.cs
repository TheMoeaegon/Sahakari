using Sahakari.Web.Domain.Enums;

namespace Sahakari.Web.Domain;

public class Person
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public string? MiddleName { get; set; }
    public required string LastName { get; set; }

    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public required string Address { get; set; }

    public int CreatedById { get; set; }
    public User CreatedBy { get; set; } = null!;
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
    public int UpdatedById { get; set; }
    public User UpdatedBy { get; set; } = null!;

    // Navigation properties (relationships)
    public ICollection<PersonDocument> Documents { get; set; } = [];
    public Member? Member { get; set; }

    // Guardianships where this person is the guardian (rows linked via GuardianPersonId).
    public ICollection<MemberGuardian> Guardianships { get; set; } = [];
}