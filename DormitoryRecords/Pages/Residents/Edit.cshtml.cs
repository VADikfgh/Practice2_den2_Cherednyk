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
            IsCheckedOut = resident.IsCheckedOut,
            RowVersion = resident.RowVersion
        };

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        var existing = await _context.Residents
            .FirstOrDefaultAsync(r => r.Id == id);

        if (existing is null)
        {
            return NotFound();
        }

        if (Resident?.RowVersion is not null)
        {
            _context.Entry(existing).Property(r => r.RowVersion).OriginalValue = Resident.RowVersion;
        }

        var updated = await TryUpdateModelAsync(
            existing,
            "Resident",
            r => r.FullName,
            r => r.DormitoryId,
            r => r.DormitoryName,
            r => r.RoomNumber,
            r => r.CheckInDate,
            r => r.Phone,
            r => r.Notes,
            r => r.IsCheckedOut);

        if (!updated || !ModelState.IsValid)
        {
            return Page();
        }

        var dormitory = await _context.Dormitories
            .FirstOrDefaultAsync(d => d.Id == existing.DormitoryId || d.Number == existing.DormitoryName);

        if (dormitory is not null)
        {
            existing.DormitoryId = dormitory.Id;
            existing.DormitoryName = dormitory.Number;
        }

        var countInRoom = await _context.Residents
            .CountAsync(r =>
                r.Id != existing.Id &&
                r.RoomNumber == existing.RoomNumber &&
                !r.IsCheckedOut &&
                ((dormitory != null && r.DormitoryId == dormitory.Id) ||
                 (dormitory == null && r.DormitoryName == existing.DormitoryName)));

        if (!existing.IsCheckedOut && countInRoom >= 4)
        {
            ModelState.AddModelError("Resident.RoomNumber", "У цій кімнаті вже зареєстровано максимум 4 мешканці.");
            ModelState.AddModelError(string.Empty, "Перевищено ліміт заселення (не більше 4 мешканців у кімнаті).");
            return Page();
        }

        try
        {
            await _context.SaveChangesAsync();
            TempData["Message"] = $"Дані мешканця {existing.FullName} оновлено.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateConcurrencyException)
        {
            ModelState.AddModelError(string.Empty,
                "Запис змінив інший користувач. Перезавантажте сторінку, щоб переглянути актуальні дані.");
            return Page();
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Resident.Phone", "Мешканець з таким номером телефону вже існує.");
            return Page();
        }
    }
}