using DormitoryRecords.Data;
using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DormitoryRecords.Pages.Residents;

public class CreateModel : PageModel
{
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public Resident Resident { get; set; } = new()
    {
        CheckInDate = DateTime.Today
    };

    public SelectList DormitoryOptions { get; set; } = new(Array.Empty<SelectListItem>());

    public async Task OnGetAsync()
    {
        await LoadDormitoriesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadDormitoriesAsync();
            return Page();
        }

        var dormitory = await _context.Dormitories
            .FirstOrDefaultAsync(d => d.Id == Resident.DormitoryId || d.Number == Resident.DormitoryName);

        if (dormitory == null)
        {
            ModelState.AddModelError("Resident.DormitoryId", "Оберіть коректний гуртожиток.");
            await LoadDormitoriesAsync();
            return Page();
        }

        Resident.DormitoryId = dormitory.Id;
        Resident.DormitoryName = dormitory.Number;

        var countInRoom = await _context.Residents
            .CountAsync(r => r.DormitoryId == dormitory.Id && r.RoomNumber == Resident.RoomNumber && !r.IsCheckedOut);

        if (countInRoom >= 4)
        {
            ModelState.AddModelError("Resident.RoomNumber", "У цій кімнаті вже зареєстровано максимум 4 мешканці.");
            ModelState.AddModelError(string.Empty, "Перевищено ліміт заселення (не більше 4 мешканців у кімнаті).");
            await LoadDormitoriesAsync();
            return Page();
        }

        try
        {
            _context.Residents.Add(Resident);
            await _context.SaveChangesAsync();
            TempData["Message"] = $"Мешканця {Resident.FullName} додано.";
            return RedirectToPage("Index");
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("Resident.Phone", "Мешканець з таким номером телефону вже існує.");
            await LoadDormitoriesAsync();
            return Page();
        }
    }

    private async Task LoadDormitoriesAsync()
    {
        var dormitories = await _context.Dormitories
            .OrderBy(d => d.Id)
            .ToListAsync();

        DormitoryOptions = new SelectList(dormitories, nameof(Dormitory.Id), nameof(Dormitory.Number), Resident.DormitoryId);
    }
}