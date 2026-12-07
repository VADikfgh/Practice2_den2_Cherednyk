using System.Text;
using DormitoryRecords.Data;
using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DormitoryRecords.Pages.Residents;

public class IndexModel : PageModel
{
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public List<Resident> Residents { get; private set; } = [];

    public async Task OnGetAsync()
    {
        var query = _context.Residents
            .Include(r => r.Dormitory)
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(r =>
                r.FullName.Contains(term) ||
                r.DormitoryName.Contains(term) ||
                r.Phone.Contains(term) ||
                (r.Dormitory != null && r.Dormitory.Number.Contains(term)));
        }

        Residents = await query
            .OrderBy(r => r.Id)
            .ToListAsync();
    }

    public async Task<IActionResult> OnPostDeleteAsync(int id)
    {
        var resident = await _context.Residents.FindAsync(id);
        if (resident == null)
        {
            TempData["Message"] = "Запис не знайдено.";
            return RedirectToPage();
        }

        try
        {
            _context.Residents.Remove(resident);
            await _context.SaveChangesAsync();
            TempData["Message"] = "Запис видалено.";
        }
        catch (DbUpdateException)
        {
            TempData["Message"] = "Неможливо видалити запис через обмеження зв'язків у базі даних.";
        }

        return RedirectToPage();
    }

    public async Task<IActionResult> OnGetExportAsync()
    {
        var items = await _context.Residents
            .Include(r => r.Dormitory)
            .AsNoTracking()
            .OrderBy(r => r.Id)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("Id;FullName;DormitoryName;RoomNumber;CheckInDate;Phone;IsCheckedOut");

        foreach (var r in items)
        {
            var dormName = r.Dormitory?.Number ?? r.DormitoryName;
            sb.AppendLine($"{r.Id};{EscapeCsv(r.FullName)};{EscapeCsv(dormName)};{r.RoomNumber};{r.CheckInDate:yyyy-MM-dd};{EscapeCsv(r.Phone)};{r.IsCheckedOut}");
        }

        var encoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: true);
        var bytes = encoding.GetBytes(sb.ToString());
        return File(bytes, "text/csv; charset=utf-8", "residents.csv");
    }

    private static string EscapeCsv(string value)
    {
        if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
        {
            return $"\"{value.Replace("\"", "\"\"")}\"";
        }
        return value;
    }
}