using System.ComponentModel.DataAnnotations;

namespace Sahakari.Web.ViewModels.Members;

public class MemberDetailsVm
{
    public int Id { get; set; }

    [Display(Name = "Member No")]
    public string MemberNo { get; set; } = string.Empty;

    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public string? Address { get; set; }

    [Display(Name = "Membership Date")]
    public DateOnly MembershipDate { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; }

    [Display(Name = "Created At (UTC)")]
    public DateTime CreatedAtUtc { get; set; }

    [Display(Name = "Created By")]
    public string CreatedBy { get; set; } = string.Empty;

    [Display(Name = "Updated At (UTC)")]
    public DateTime? UpdatedAtUtc { get; set; }

    [Display(Name = "Updated By")]
    public string? UpdatedBy { get; set; }
}
