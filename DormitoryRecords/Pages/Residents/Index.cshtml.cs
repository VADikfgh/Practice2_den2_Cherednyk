using System.Text;
using DormitoryRecords.Data;
using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DormitoryRecords.Pages.Residents;

public class IndexModel : PageModel
{
    private const int PageSize = 5;
    private readonly AppDbContext _context;

    public IndexModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? DormitoryId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? RoomNumber { get; set; }

    public string? CurrentSort { get; set; }
    public string NameSort { get; set; } = "";
    public string DateSort { get; set; } = "";
    public string? GeneratedSql { get; set; }

    public SelectList DormitoryOptions { get; set; } = default!;
    public PaginatedList<Resident> Residents { get; set; } = default!;

    public async Task OnGetAsync(string? sortOrder, int? pageIndex)
    {
        CurrentSort = sortOrder;
        NameSort = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
        DateSort = sortOrder == "date" ? "date_desc" : "date";

        var dormitories = await _context.Dormitories
            .OrderBy(d => d.Number)
            .ToListAsync();

        DormitoryOptions = new SelectList(dormitories, "Id", "Number", DormitoryId);

        IQueryable<Resident> query = _context.Residents
            .Include(r => r.Dormitory)
            .AsNoTracking();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(r =>
                r.FullName.Contains(term) ||
                r.DormitoryName.Contains(term) ||
                r.Phone.Contains(term) ||
                (r.Dormitory != null && r.Dormitory.Number.Contains(term)));
        }

        if (DormitoryId.HasValue)
        {
            query = query.Where(r => r.DormitoryId == DormitoryId.Value);
        }

        if (RoomNumber.HasValue && RoomNumber.Value > 0)
        {
            query = query.Where(r => r.RoomNumber == RoomNumber.Value);
        }

        query = sortOrder switch
        {
            "name_desc" => query.OrderByDescending(r => r.FullName),
            "date"      => query.OrderBy(r => r.CheckInDate),
            "date_desc" => query.OrderByDescending(r => r.CheckInDate),
            _           => query.OrderBy(r => r.FullName)
        };

        int currentPage = pageIndex ?? 1;
        var pagedQuery = query.Skip((currentPage - 1) * PageSize).Take(PageSize);
        GeneratedSql = pagedQuery.ToQueryString();

        Residents = await PaginatedList<Resident>.CreateAsync(query, currentPage, PageSize);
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