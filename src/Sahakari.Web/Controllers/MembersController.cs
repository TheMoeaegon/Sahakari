using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Sahakari.Web.Data;
using Sahakari.Web.Domain;
using Sahakari.Web.ViewModels.Members;

namespace Sahakari.Web.Controllers;

public class MembersController : Controller
{
    private const int PageSize = 4;
    private const string AuditUser = "system";

    private readonly ApplicationDbContext _db;
    private readonly ILogger<MembersController> _logger;

    public MembersController(ApplicationDbContext db, ILogger<MembersController> logger)
    {
        _db = db;
        _logger = logger;
    }

    private bool IsHtmxRequest =>
        Request.Headers.ContainsKey("HX-Request");

    // GET: /Members
    public async Task<IActionResult> Index(string? q, int page = 1)
    {
        ViewData["Title"] = "Members";

        if (page < 1) page = 1;

        var query = _db.Members.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(q))
        {
            var term = q.Trim();
            var pattern = $"%{term}%";
            query = query.Where(m =>
                EF.Functions.ILike(m.MemberNo, pattern) ||
                EF.Functions.ILike(m.FullName, pattern) ||
                (m.Phone != null && EF.Functions.ILike(m.Phone, pattern)));
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));
        if (page > totalPages) page = totalPages;

        var items = await query
            .OrderByDescending(m => m.Id)
            .Skip((page - 1) * PageSize)
            .Take(PageSize)
            .ToListAsync();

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
            MembershipDate = DateOnly.FromDateTime(DateTime.Today)
        };

        return IsHtmxRequest ? PartialView(vm) : View(vm);
    }

    // POST: /Members/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(MemberCreateVm vm)
    {
        ViewData["Title"] = "Register Member";

        if (!ModelState.IsValid)
        {
            _logger.LogWarning("Member registration failed validation.");
            return IsHtmxRequest ? PartialView(vm) : View(vm);
        }

        var memberNo = vm.MemberNo.Trim();
        var fullName = vm.FullName.Trim();

        var exists = await _db.Members.AnyAsync(m => m.MemberNo == memberNo);
        if (exists)
        {
            _logger.LogWarning("Duplicate member number {MemberNo} rejected.", memberNo);
            ModelState.AddModelError(nameof(vm.MemberNo), "Member number already exists.");
            return IsHtmxRequest ? PartialView(vm) : View(vm);
        }

        var member = new Member
        {
            MemberNo = memberNo,
            FullName = fullName,
            Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim(),
            Address = string.IsNullOrWhiteSpace(vm.Address) ? null : vm.Address.Trim(),
            MembershipDate = vm.MembershipDate!.Value,
            IsActive = true,
            CreatedAtUtc = DateTime.UtcNow,
            CreatedBy = AuditUser
        };

        _db.Members.Add(member);

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("Created member {MemberId} with number {MemberNo} by {User}.",
                member.Id, member.MemberNo, AuditUser);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            _logger.LogWarning(ex, "Database unique violation while creating member {MemberNo}.", memberNo);
            ModelState.AddModelError(nameof(vm.MemberNo), "Member number already exists.");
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
            .SingleOrDefaultAsync(m => m.Id == id);

        if (member is null)
        {
            _logger.LogWarning("Member {MemberId} not found for details.", id);
            return NotFound();
        }

        var vm = new MemberDetailsVm
        {
            Id = member.Id,
            MemberNo = member.MemberNo,
            FullName = member.FullName,
            Phone = member.Phone,
            Address = member.Address,
            MembershipDate = member.MembershipDate,
            IsActive = member.IsActive,
            CreatedAtUtc = member.CreatedAtUtc,
            CreatedBy = member.CreatedBy,
            UpdatedAtUtc = member.UpdatedAtUtc,
            UpdatedBy = member.UpdatedBy
        };

        return IsHtmxRequest ? PartialView(vm) : View(vm);
    }

    // GET: /Members/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        ViewData["Title"] = "Edit Member";

        var member = await _db.Members
            .AsNoTracking()
            .SingleOrDefaultAsync(m => m.Id == id);

        if (member is null)
        {
            _logger.LogWarning("Member {MemberId} not found for edit.", id);
            return NotFound();
        }

        var vm = new MemberEditVm
        {
            Id = member.Id,
            MemberNo = member.MemberNo,
            FullName = member.FullName,
            Phone = member.Phone,
            Address = member.Address,
            MembershipDate = member.MembershipDate,
            IsActive = member.IsActive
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

        var member = await _db.Members.SingleOrDefaultAsync(m => m.Id == id);
        if (member is null)
        {
            _logger.LogWarning("Member {MemberId} not found during edit post.", id);
            return NotFound();
        }

        member.FullName = vm.FullName.Trim();
        member.Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim();
        member.Address = string.IsNullOrWhiteSpace(vm.Address) ? null : vm.Address.Trim();
        member.MembershipDate = vm.MembershipDate!.Value;
        member.IsActive = vm.IsActive;
        member.UpdatedAtUtc = DateTime.UtcNow;
        member.UpdatedBy = AuditUser;

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("Updated member {MemberId} by {User}.", member.Id, AuditUser);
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

        member.IsActive = !member.IsActive;
        member.UpdatedAtUtc = DateTime.UtcNow;
        member.UpdatedBy = AuditUser;

        await _db.SaveChangesAsync();
        _logger.LogInformation("Set member {MemberId} active status to {IsActive} by {User}.",
            member.Id, member.IsActive, AuditUser);

        return RedirectToAction(nameof(Details), new { id = member.Id });
    }
}
