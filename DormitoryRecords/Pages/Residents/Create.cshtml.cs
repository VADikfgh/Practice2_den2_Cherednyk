using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DormitoryRecords.Pages.Residents;

public class CreateModel : PageModel
{
    [BindProperty]
    public Resident Resident { get; set; } = new()
    {
        CheckInDate = DateTime.Today
    };

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (ResidentStore.CountInRoom(Resident.DormitoryName, Resident.RoomNumber) >= 4)
        {
            ModelState.AddModelError("Resident.RoomNumber", "У цій кімнаті вже зареєстровано максимум 4 мешканці.");
            ModelState.AddModelError(string.Empty, "Перевищено ліміт заселення (не більше 4 мешканців у кімнаті).");
            return Page();
        }

        ResidentStore.Add(Resident);
        TempData["Message"] = $"Мешканця {Resident.FullName} додано.";
        return RedirectToPage("Index");
    }
}