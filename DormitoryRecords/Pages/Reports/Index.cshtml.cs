using DormitoryRecords.Data;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DormitoryRecords.Pages.Reports;

public record DormitoryStat(
    string DormitoryNumber,
    string Address,
    int ResidentsCount,
    int ActiveResidentsCount,
    double AvgRoomNumber);

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    public List<DormitoryStat> Stats { get; private set; } = [];
    public string? StatsSqlQuery { get; private set; }

    public async Task OnGetAsync()
    {
        var statsQuery = _context.Dormitories
            .AsNoTracking()
            .OrderBy(d => d.Number)
            .Select(d => new DormitoryStat(
                d.Number,
                d.Address,
                d.Residents.Count,
                d.Residents.Count(r => !r.IsCheckedOut),
                d.Residents.Count > 0 ? d.Residents.Average(r => (double)r.RoomNumber) : 0));

        StatsSqlQuery = statsQuery.ToQueryString();
        Stats = await statsQuery.ToListAsync();
    }
}