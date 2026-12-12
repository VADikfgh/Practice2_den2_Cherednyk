using System.Security.Claims;
using DormitoryRecords.Data;
using DormitoryRecords.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DormitoryRecords.Pages.Requests;

public class CreateModel : PageModel
{
    private const int MaxResidentsPerRoom = 4;
    private readonly AppDbContext _context;

    public CreateModel(AppDbContext context)
    {
        _context = context;
    }

    [BindProperty]
    public HousingRequest HousingRequest { get; set; } = new()
    {
        DesiredCheckInDate = DateTime.Today
    };

    public SelectList DormitoryOptions { get; private set; } = default!;

    public async Task OnGetAsync()
    {
        await LoadDormitoriesAsync();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await LoadDormitoriesAsync();

        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "guest";
        HousingRequest.OwnerUserId = userId;
        HousingRequest.Status = RequestStatus.Pending;
        HousingRequest.RejectionReason = null;
        HousingRequest.CreatedAt = DateTime.UtcNow;

        ModelState.Remove($"{nameof(HousingRequest)}.{nameof(HousingRequest.OwnerUserId)}");

        if (!ModelState.IsValid)
        {
            return Page();
        }

        int occupiedCount = await _context.Residents.CountAsync(r =>
            !r.IsCheckedOut &&
            r.DormitoryId == HousingRequest.DormitoryId &&
            r.RoomNumber == HousingRequest.RoomNumber);

        if (occupiedCount >= MaxResidentsPerRoom)
        {
            HousingRequest.Status = RequestStatus.Rejected;
            HousingRequest.RejectionReason = $"Кімната {HousingRequest.RoomNumber} вже заповнена (максимум {MaxResidentsPerRoom} мешканці).";
            ModelState.AddModelError($"{nameof(HousingRequest)}.{nameof(HousingRequest.RoomNumber)}", HousingRequest.RejectionReason);
            return Page();
        }

        _context.HousingRequests.Add(HousingRequest);
        await _context.SaveChangesAsync();

        TempData["Message"] = "Заявку на поселення успішно подано.";
        return RedirectToPage("Index");
    }

    private async Task LoadDormitoriesAsync()
    {
        var dormitories = await _context.Dormitories
            .AsNoTracking()
            .OrderBy(d => d.Number)
            .ToListAsync();

        DormitoryOptions = new SelectList(dormitories, nameof(Dormitory.Id), nameof(Dormitory.Number), HousingRequest.DormitoryId);
    }
}