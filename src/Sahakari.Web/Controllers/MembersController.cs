using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Sahakari.Web.Data;
using Sahakari.Web.Domain;
using Sahakari.Web.ViewModels.Members;

namespace Sahakari.Web.Controllers;

public class MembersController : Controller
{
    private readonly ApplicationDbContext _db;

    public MembersController(ApplicationDbContext db)
    {
        _db = db;
    }

    private bool IsHtmxRequest =>
        Request.Headers.ContainsKey("HX-Request");

    // GET: /Members
    public async Task<IActionResult> Index(string? q)
    {
        ViewData["Title"] = "Members";
        ViewData["Query"] = q;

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

        var members = await query
            .OrderByDescending(m => m.Id)
            .ToListAsync();

        return IsHtmxRequest ? PartialView(members) : View(members);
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
            return IsHtmxRequest ? PartialView(vm) : View(vm);
        }

        var memberNo = vm.MemberNo.Trim();
        var fullName = vm.FullName.Trim();

        var exists = await _db.Members.AnyAsync(m => m.MemberNo == memberNo);
        if (exists)
        {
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
            CreatedBy = "system"
        };

        _db.Members.Add(member);

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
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
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return IsHtmxRequest ? PartialView(vm) : View(vm);
        }

        var member = await _db.Members.SingleOrDefaultAsync(m => m.Id == id);
        if (member is null)
        {
            return NotFound();
        }

        member.FullName = vm.FullName.Trim();
        member.Phone = string.IsNullOrWhiteSpace(vm.Phone) ? null : vm.Phone.Trim();
        member.Address = string.IsNullOrWhiteSpace(vm.Address) ? null : vm.Address.Trim();
        member.MembershipDate = vm.MembershipDate!.Value;
        member.IsActive = vm.IsActive;
        member.UpdatedAtUtc = DateTime.UtcNow;
        member.UpdatedBy = "system";

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            var stillExists = await _db.Members.AnyAsync(m => m.Id == id);
            if (!stillExists)
            {
                return NotFound();
            }

            throw;
        }

        return RedirectToAction(nameof(Details), new { id = member.Id });
    }
}
