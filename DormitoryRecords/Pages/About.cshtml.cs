using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DormitoryRecords.Pages;

public class AboutModel : PageModel
{
    public string ServerTime { get; private set; } = string.Empty;

    public void OnGet()
    {
        ServerTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }
}