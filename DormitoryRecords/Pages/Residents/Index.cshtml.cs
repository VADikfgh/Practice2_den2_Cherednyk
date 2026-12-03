using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DormitoryRecords.Pages.Residents;

public class IndexModel : PageModel
{
    public List<ResidentItem> Residents { get; private set; } = [];

    public void OnGet()
    {
        Residents =
        [
            new ResidentItem("Іван Коваленко", 1, "304"),
            new ResidentItem("Марія Шевченко", 2, "112"),
            new ResidentItem("Олег Бондар", 1, "418")
        ];
    }

    public record ResidentItem(string FullName, int DormNumber, string RoomNumber);
}