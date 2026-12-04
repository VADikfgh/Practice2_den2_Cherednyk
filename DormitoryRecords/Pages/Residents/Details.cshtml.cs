using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DormitoryRecords.Pages.Residents;

public class DetailsModel : PageModel
{
    public Resident Resident { get; private set; } = default!;

    public IActionResult OnGet(int id)
    {
        var resident = ResidentStore.Find(id);
        if (resident is null)
        {
            return NotFound();
        }

        Resident = resident;
        return Page();
    }

    public IActionResult OnPostCheckOut(int id)
    {
        var resident = ResidentStore.Find(id);
        if (resident is null)
        {
            return NotFound();
        }

        ResidentStore.MarkCheckedOut(id);
        TempData["Message"] = $"Мешканця {resident.FullName} позначено як виселеного.";
        return RedirectToPage(new { id });
    }
}