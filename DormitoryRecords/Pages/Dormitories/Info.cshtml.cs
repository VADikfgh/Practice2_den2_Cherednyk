using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DormitoryRecords.Pages.Dormitories;

public class InfoModel : PageModel
{
    public string? Number { get; private set; }

    public void OnGet(string? number)
    {
        Number = number;
    }
}