using Sahakari.Web.Domain.Enums;

namespace Sahakari.Web.ViewModels.Members;

public class MemberListItemVm
{
    public int Id { get; set; }
    public string MembershipNo { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public DateOnly JoinedAt { get; set; }
    public MemberStatus Status { get; set; }
}
