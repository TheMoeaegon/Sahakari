using Sahakari.Web.Domain;

namespace Sahakari.Web.ViewModels.Members;

public class MemberListVm
{
    public IReadOnlyList<Member> Items { get; set; } = Array.Empty<Member>();
    public string? Query { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public int TotalCount { get; set; }
    public int TotalPages { get; set; } = 1;

    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
}
