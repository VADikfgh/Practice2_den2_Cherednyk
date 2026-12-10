using DormitoryRecords.Data;
using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DormitoryRecords.Pages.Dormitories;

public class InfoModel : PageModel
{
    private readonly AppDbContext _context;

    public InfoModel(AppDbContext context)
    {
        _context = context;
    }

    public string? Number { get; private set; }
    public Dormitory? Dormitory { get; private set; }
    public List<Resident> Residents { get; private set; } = [];

    public async Task OnGetAsync(string? number)
    {
        Number = number?.Trim();

        if (string.IsNullOrWhiteSpace(Number))
        {
            return;
        }

        IQueryable<Dormitory> query = _context.Dormitories
            .Include(d => d.Residents)
            .AsNoTracking();

        if (int.TryParse(Number, out int dormId))
        {
            Dormitory = await query.FirstOrDefaultAsync(d => d.Id == dormId || d.Number == Number);
        }
        else
        {
            Dormitory = await query.FirstOrDefaultAsync(d => d.Number == Number);
        }

        if (Dormitory != null)
        {
            Residents = Dormitory.Residents
                .OrderBy(r => r.FullName)
                .ToList();
        }
    }
}