using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DormitoryRecords.Pages.Residents;

public class EditModel : PageModel
{
    [BindProperty]
    public Resident Resident { get; set; } = default!;

    public IActionResult OnGet(int id)
    {
        var resident = ResidentStore.Find(id);
        if (resident is null)
        {
            return NotFound();
        }

        Resident = new Resident
        {
            Id = resident.Id,
            FullName = resident.FullName,
            DormitoryName = resident.DormitoryName,
            RoomNumber = resident.RoomNumber,
            CheckInDate = resident.CheckInDate,
            Phone = resident.Phone,
            Notes = resident.Notes,
            IsCheckedOut = resident.IsCheckedOut
        };

        return Page();
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (ResidentStore.Find(Resident.Id) is null)
        {
            return NotFound();
        }

        if (ResidentStore.CountInRoom(Resident.DormitoryName, Resident.RoomNumber, excludeResidentId: Resident.Id) >= 4)
        {
            ModelState.AddModelError("Resident.RoomNumber", "У цій кімнаті вже зареєстровано максимум 4 мешканці.");
            ModelState.AddModelError(string.Empty, "Перевищено ліміт заселення (не більше 4 мешканців у кімнаті).");
            return Page();
        }

        ResidentStore.Update(Resident);
        TempData["Message"] = $"Дані мешканця {Resident.FullName} оновлено.";
        return RedirectToPage("Index");
    }
}