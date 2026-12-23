using System.ComponentModel.DataAnnotations;

namespace Sahakari.Web.ViewModels.Members;

public class MemberEditVm
{
    public int Id { get; set; }

    [Display(Name = "Member No")]
    public string MemberNo { get; set; } = string.Empty;

    [Required]
    [StringLength(200)]
    [Display(Name = "Full Name")]
    public string FullName { get; set; } = string.Empty;

    [StringLength(30)]
    public string? Phone { get; set; }

    [StringLength(500)]
    public string? Address { get; set; }

    [Required]
    [DataType(DataType.Date)]
    [Display(Name = "Membership Date")]
    public DateOnly? MembershipDate { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;
}
