using System.ComponentModel.DataAnnotations;

using Sahakari.Web.Domain.Enums;

namespace Sahakari.Web.ViewModels.Members;

public class MemberEditVm
{
    public int Id { get; set; }

    [Display(Name = "Member No")]
    public string MembershipNo { get; set; } = string.Empty;

    [Required]
    [StringLength(150)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Middle Name")]
    public string? MiddleName { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Date of Birth")]
    public DateOnly? DateOfBirth { get; set; }

    [Display(Name = "Gender")]
    public Gender Gender { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [EmailAddress]
    [StringLength(255)]
    public string? Email { get; set; }

    [Required]
    [StringLength(500)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Joined Date")]
    public DateOnly? JoinedAt { get; set; }

    [Display(Name = "Status")]
    public MemberStatus Status { get; set; }
}
