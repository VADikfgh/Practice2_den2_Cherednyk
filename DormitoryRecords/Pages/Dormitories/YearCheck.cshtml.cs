using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DormitoryRecords.Pages.Dormitories;

public class YearCheckModel : PageModel
{
    public int Year { get; private set; }

    public void OnGet(int year)
    {
        Year = year;
    }
}