using System.Security.Claims;
using DormitoryRecords.Data;
using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DormitoryRecords.Pages.Requests;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public IList<HousingRequest> Requests { get; set; } = new List<HousingRequest>();

    public bool IsAdmin { get; private set; }

    public async Task OnGetAsync()
    {
        IsAdmin = User.IsInRole("Admin");
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "guest";

        var query = _context.HousingRequests
            .AsNoTracking()
            .Include(hr => hr.Dormitory)
            .AsQueryable();

        if (!IsAdmin)
        {
            query = query.Where(hr => hr.OwnerUserId == userId);
        }

        Requests = await query
            .OrderByDescending(hr => hr.CreatedAt)
            .ToListAsync();
    }
}