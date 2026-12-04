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
        if (string.IsNullOrWhiteSpace(Resident.FullName))
        {
            ModelState.AddModelError("Resident.FullName", "Вкажіть ПІБ мешканця.");
        }

        if (string.IsNullOrWhiteSpace(Resident.DormitoryName))
        {
            ModelState.AddModelError("Resident.DormitoryName", "Вкажіть назву гуртожитку.");
        }

        if (Resident.RoomNumber < 1 || Resident.RoomNumber > 999)
        {
            ModelState.AddModelError("Resident.RoomNumber", "Номер кімнати має бути від 1 до 999.");
        }

        if (string.IsNullOrWhiteSpace(Resident.Phone))
        {
            ModelState.AddModelError("Resident.Phone", "Вкажіть номер телефону.");
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        ResidentStore.Add(Resident);
        TempData["Message"] = $"Мешканця {Resident.FullName} додано.";
        return RedirectToPage("Index");
    }
}