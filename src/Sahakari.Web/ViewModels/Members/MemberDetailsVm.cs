using System.ComponentModel.DataAnnotations;

using Sahakari.Web.Domain.Enums;

namespace Sahakari.Web.ViewModels.Members;

public class MemberDetailsVm
{
    public int Id { get; set; }

    [Display(Name = "Member No")]
    public string MembershipNo { get; set; } = string.Empty;

    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Date of Birth")]
    public DateOnly DateOfBirth { get; set; }

    public Gender Gender { get; set; }

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string Address { get; set; } = string.Empty;

    [Display(Name = "Joined Date")]
    public DateOnly JoinedAt { get; set; }

    public MemberStatus Status { get; set; }

    [Display(Name = "Created At")]
    public DateTimeOffset CreatedAt { get; set; }

    [Display(Name = "Created By")]
    public string CreatedBy { get; set; } = string.Empty;

    [Display(Name = "Updated At")]
    public DateTimeOffset UpdatedAt { get; set; }

    [Display(Name = "Updated By")]
    public string UpdatedBy { get; set; } = string.Empty;
}
