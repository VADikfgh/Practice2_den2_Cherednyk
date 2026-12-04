using System.Text;
using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DormitoryRecords.Pages.Residents;

public class IndexModel : PageModel
{
    [BindProperty(SupportsGet = true)]
    public string? Search { get; set; }

    public List<Resident> Residents { get; private set; } = [];

    public void OnGet()
    {
        var query = ResidentStore.GetAll().AsEnumerable();

        if (!string.IsNullOrWhiteSpace(Search))
        {
            var term = Search.Trim();
            query = query.Where(r =>
                r.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                r.DormitoryName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                r.Phone.Contains(term, StringComparison.OrdinalIgnoreCase));
        }

        Residents = query.ToList();
    }

    public IActionResult OnPostDelete(int id)
    {
        TempData["Message"] = ResidentStore.Remove(id)
            ? "Запис видалено."
            : "Запис не знайдено.";

        return RedirectToPage();
    }

    public IActionResult OnGetExport()
    {
        var items = ResidentStore.GetAll();
        var sb = new StringBuilder();
        sb.AppendLine("Id;FullName;DormitoryName;RoomNumber;CheckInDate;Phone;IsCheckedOut");

        foreach (var r in items)
        {
            sb.AppendLine($"{r.Id};{EscapeCsv(r.FullName)};{EscapeCsv(r.DormitoryName)};{r.RoomNumber};{r.CheckInDate:yyyy-MM-dd};{EscapeCsv(r.Phone)};{r.IsCheckedOut}");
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