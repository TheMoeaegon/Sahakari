using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Npgsql;

using Sahakari.Web.Data;
using Sahakari.Web.Domain;
using Sahakari.Web.Domain.Enums;
using Sahakari.Web.ViewModels.Members;

namespace Sahakari.Web.Controllers;

public class MembersController : Controller
{
    private const int PageSize = 4;

    private readonly ApplicationDbContext _db;
    private readonly ILogger<MembersController> _logger;

    public MembersController(ApplicationDbContext db, ILogger<MembersController> logger)
    {
        _db = db;
        _logger = logger;
    }

    private bool IsHtmxRequest =>
        Request.Headers.ContainsKey("HX-Request");

    private async Task<int?> GetAuditUserIdAsync()
    {
        return await _db.Users
            .AsNoTracking()
            .Where(u => u.IsActive)
            .OrderBy(u => u.Id)
            .Select(u => (int?)u.Id)
            .FirstOrDefaultAsync();
    }

    private static string FormatFullName(string firstName, string? middleName, string lastName)
    {
        return string.IsNullOrWhiteSpace(middleName)
            ? $"{firstName} {lastName}"
            : $"{firstName} {middleName} {lastName}";
    }

    // GET: /Members
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        ViewData["Title"] = "Members";

        if (page < 1) page = 1;

        var query = _db.Members.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            var pattern = $"%{term}%";
            query = query.Where(m =>
                EF.Functions.ILike(m.MembershipNo, pattern) ||
                EF.Functions.ILike(m.Person.FirstName, pattern) ||
                EF.Functions.ILike(m.Person.LastName, pattern) ||
                (m.Person.Phone != null && EF.Functions.ILike(m.Person.Phone, pattern)));
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        if (page > totalPages) page = totalPages;

        var rows = await query
            .OrderByDescending(m => m.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .Select(m => new
            {
                m.Id,
                m.MembershipNo,
                m.Person.FirstName,
                m.Person.MiddleName,
                m.Person.LastName,
                m.Person.Phone,
                m.JoinedAt,
                m.Status
            })
            .ToListAsync();

        var items = rows.Select(r => new MemberListItemVm
        {
            Id = r.Id,
            MembershipNo = r.MembershipNo,
            FullName = FormatFullName(r.FirstName, r.MiddleName, r.LastName),
            Phone = r.Phone,
            JoinedAt = r.JoinedAt,
            Status = r.Status
        }).ToList();

        var vm = new MemberListVm
        {
            Items = items,
            Query = q?.Trim(),
            Page = page,
            PageSize = PageSize,
            TotalCount = totalCount,
            TotalPages = totalPages
        };

        return IsHtmxRequest ? PartialView(vm) : View(vm);
    }

    // GET: /Members/Create
    public IActionResult Create()
    {
        ViewData["Title"] = "Register Member";
        var vm = new MemberCreateVm
        {
            JoinedAt = DateOnly.FromDateTime(DateTime.Today)
        };

        return IsHtmxRequest ? PartialView(vm) : View(vm);
    }

    // POST: /Members/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MemberCreateVm vm)
    {
        ViewData["Title"] = "Register Member";

        var memberNo = vm.MembershipNo.Trim();

        if (await _db.Members.AnyAsync(m => m.MembershipNo == memberNo))
        {
            _logger.LogWarning("Duplicate member number {MemberNo} rejected.", memberNo);
            ModelState.AddModelError(nameof(vm.MembershipNo), "Member number already exists.");
        }

        var userId = await GetAuditUserIdAsync();
        if (userId is null)
        {
            ModelState.AddModelError(string.Empty, "No active user exists to record CreatedBy/UpdatedBy. Seed at least one active user first.");
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Member registration failed validation.");
            return IsHtmxRequest ? PartialView(vm) : View(vm);
        }

        var now = DateTimeOffset.UtcNow;

        var member = new Member
        {
            MembershipNo = memberNo,
            JoinedAt = vm.JoinedAt!.Value,
            Status = MemberStatus.Active,
            Person = new Person
            {
                FirstName = vm.FirstName.Trim(),
                MiddleName = string.IsNullOrWhiteSpace(vm.MiddleName) ? null : vm.MiddleName.Trim(),
                LastName = vm.LastName.Trim(),
                DateOfBirth = vm.DateOfBirth!.Value,
                Gender = vm.Gender,
                Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim(),
                Email = string.IsNullOrWhiteSpace(vm.Email) ? null : vm.Email.Trim(),
                Address = vm.Address.Trim(),
                CreatedById = userId!.Value,
                UpdatedById = userId.Value,
                CreatedAt = now,
                UpdatedAt = now
            },
            CreatedById = userId.Value,
            UpdatedById = userId.Value,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Members.Add(member);

        try
        {
            // EF Core saves Person + Member together in a single transaction.
            await _db.SaveChangesAsync();
            _logger.LogInformation("Created member {MemberId} with number {MembershipNo} by user {UserId}.",
                member.Id, member.MembershipNo, userId.Value);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _logger.LogWarning(ex, "Database unique violation while creating member {MemberNo}.", memberNo);
            ModelState.AddModelError(nameof(vm.MembershipNo), "Member number already exists.");
            return IsHtmxRequest ? PartialView(vm) : View(vm);
        }

        return RedirectToAction(nameof(Index));
    }

    // GET: /Members/Details/5
    public async Task<IActionResult> Details(int id)
    {
        ViewData["Title"] = "Member Details";

        var member = await _db.Members
            .AsNoTracking()
            .Include(m => m.Person)
            .Include(m => m.CreatedBy)
            .Include(m => m.UpdatedBy)
            .SingleOrDefaultAsync(m => m.Id == id);

        if (member is null)
        {
            _logger.LogWarning("Member {MemberId} not found for details.", id);
            return NotFound();
        }

        var vm = new MemberDetailsVm
        {
            Id = member.Id,
            MembershipNo = member.MembershipNo,
            FullName = FormatFullName(member.Person.FirstName, member.Person.MiddleName, member.Person.LastName),
            DateOfBirth = member.Person.DateOfBirth,
            Gender = member.Person.Gender,
            Phone = member.Person.Phone,
            Email = member.Person.Email,
            Address = member.Person.Address,
            JoinedAt = member.JoinedAt,
            Status = member.Status,
            CreatedAt = member.CreatedAt,
            CreatedBy = member.CreatedBy.Username,
            UpdatedAt = member.UpdatedAt,
            UpdatedBy = member.UpdatedBy.Username
        };

        return IsHtmxRequest ? PartialView(vm) : View(vm);
    }

    // GET: /Members/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        ViewData["Title"] = "Edit Member";

        var member = await _db.Members
            .AsNoTracking()
            .Include(m => m.Person)
            .SingleOrDefaultAsync(m => m.Id == id);

        if (member is null)
        {
            _logger.LogWarning("Member {MemberId} not found for edit.", id);
            return NotFound();
        }

        var vm = new MemberEditVm
        {
            Id = member.Id,
            MembershipNo = member.MembershipNo,
            FirstName = member.Person.FirstName,
            MiddleName = member.Person.MiddleName,
            LastName = member.Person.LastName,
            DateOfBirth = member.Person.DateOfBirth,
            Gender = member.Person.Gender,
            Phone = member.Person.Phone,
            Email = member.Person.Email,
            Address = member.Person.Address,
            JoinedAt = member.JoinedAt,
            Status = member.Status
        };

        return IsHtmxRequest ? PartialView(vm) : View(vm);
    }

    // POST: /Members/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, MemberEditVm vm)
    {
        ViewData["Title"] = "Edit Member";

        if (id != vm.Id)
        {
            _logger.LogWarning("Edit id mismatch. Route id {RouteId}, form id {FormId}.", id, vm.Id);
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Edit validation failed for member {MemberId}.", id);
            return IsHtmxRequest ? PartialView(vm) : View(vm);
        }

        var member = await _db.Members
            .Include(m => m.Person)
            .SingleOrDefaultAsync(m => m.Id == id);
        if (member is null)
        {
            _logger.LogWarning("Member {MemberId} not found during edit post.", id);
            return NotFound();
        }

        var userId = await GetAuditUserIdAsync();
        if (userId is null)
        {
            ModelState.AddModelError(string.Empty, "No active user exists to record UpdatedBy. Seed at least one active user first.");
            return IsHtmxRequest ? PartialView(vm) : View(vm);
        }

        var now = DateTimeOffset.UtcNow;

        member.JoinedAt = vm.JoinedAt!.Value;
        member.Status = vm.Status;
        member.UpdatedAt = now;
        member.UpdatedById = userId.Value;

        member.Person.FirstName = vm.FirstName.Trim();
        member.Person.MiddleName = string.IsNullOrWhiteSpace(vm.MiddleName) ? null : vm.MiddleName.Trim();
        member.Person.LastName = vm.LastName.Trim();
        member.Person.DateOfBirth = vm.DateOfBirth!.Value;
        member.Person.Gender = vm.Gender;
        member.Person.Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim();
        member.Person.Email = string.IsNullOrWhiteSpace(vm.Email) ? null : vm.Email.Trim();
        member.Person.Address = vm.Address.Trim();
        member.Person.UpdatedAt = now;
        member.Person.UpdatedById = userId.Value;

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("Updated member {MemberId} by user {UserId}.", member.Id, userId.Value);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            var stillExists = await _db.Members.AnyAsync(m => m.Id == id);
            if (!stillExists)
            {
                _logger.LogWarning(ex, "Member {MemberId} deleted before edit could be saved.", id);
                return NotFound();
            }

            _logger.LogError(ex, "Concurrency conflict while editing member {MemberId}.", id);
            throw;
        }

        return RedirectToAction(nameof(Details), new { id = member.Id });
    }

    // POST: /Members/ToggleStatus/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        var member = await _db.Members.SingleOrDefaultAsync(m => m.Id == id);
        if (member is null)
        {
            _logger.LogWarning("Member {MemberId} not found for status toggle.", id);
            return NotFound();
        }

        var userId = await GetAuditUserIdAsync();
        if (userId is null)
        {
            _logger.LogWarning("No active user available to record status change for member {MemberId}.", id);
            return BadRequest("No active user available to record UpdatedBy.");
        }

        member.Status = member.Status == MemberStatus.Active ? MemberStatus.Suspended : MemberStatus.Active;
        member.UpdatedAt = DateTimeOffset.UtcNow;
        member.UpdatedById = userId.Value;

        await _db.SaveChangesAsync();
        _logger.LogInformation("Set member {MemberId} status to {Status} by user {UserId}.",
            member.Id, member.Status, userId.Value);

        return RedirectToAction(nameof(Details), new { id = member.Id });
    }
}
