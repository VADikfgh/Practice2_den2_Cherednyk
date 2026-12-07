using DormitoryRecords.Data;
using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace DormitoryRecords.Pages.Residents;

public class EditModel : PageModel
{
    private readonly AppDbContext _context;

    public EditModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Resident Resident { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int id)
    {
        var resident = await _context.Residents
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (resident is null)
        {
            return NotFound();
        }

        Resident = new Resident
        {
            Id = resident.Id,
            FullName = resident.FullName,
            DormitoryId = resident.DormitoryId,
            DormitoryName = resident.DormitoryName,
            RoomNumber = resident.RoomNumber,
            CheckInDate = resident.CheckInDate,
            Phone = resident.Phone,
            Notes = resident.Notes,
            IsCheckedOut = resident.IsCheckedOut
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var existing = await _context.Residents.FirstOrDefaultAsync(r => r.Id == Resident.Id);
        if (existing is null)
        {
            return NotFound();
        }

        var dormitory = await _context.Dormitories
            .FirstOrDefaultAsync(d => d.Id == Resident.DormitoryId || d.Number == Resident.DormitoryName);

        if (dormitory is not null)
        {
            existing.DormitoryId = dormitory.Id;
            existing.DormitoryName = dormitory.Number;
        }
        else
        {
            existing.DormitoryName = Resident.DormitoryName;
        }

        var countInRoom = await _context.Residents
            .CountAsync(r =>
                r.Id != Resident.Id &&
                r.RoomNumber == Resident.RoomNumber &&
                !r.IsCheckedOut &&
                ((dormitory != null && r.DormitoryId == dormitory.Id) ||
                 (dormitory == null && r.DormitoryName == Resident.DormitoryName)));

        if (countInRoom >= 4)
        {
            ModelState.AddModelError("Resident.RoomNumber", "У цій кімнаті вже зареєстровано максимум 4 мешканці.");
            ModelState.AddModelError(string.Empty, "Перевищено ліміт заселення (не більше 4 мешканців у кімнаті).");
            return Page();
        }

        existing.FullName = Resident.FullName;
        existing.RoomNumber = Resident.RoomNumber;
        existing.CheckInDate = Resident.CheckInDate;
        existing.Phone = Resident.Phone;
        existing.Notes = Resident.Notes;
        existing.IsCheckedOut = Resident.IsCheckedOut;

        try
        {
            await _context.SaveChangesAsync();
            TempData["Message"] = $"Дані мешканця {existing.FullName} оновлено.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Resident.Phone", "Мешканець з таким номером телефону вже існує.");
            return Page();
        }
    }
}