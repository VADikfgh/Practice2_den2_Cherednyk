using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace DormitoryRecords.Pages;

public class LoginModel : PageModel
{
    [BindProperty]
    public string Role { get; set; } = "User";

    [BindProperty]
    public string UserName { get; set; } = "student1";

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        var selectedRole = Role == "Admin" ? "Admin" : "User";
        var cleanName = string.IsNullOrWhiteSpace(UserName)
            ? (selectedRole == "Admin" ? "admin" : "student1")
            : UserName.Trim();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, $"{selectedRole.ToLower()}:{cleanName.ToLower()}"),
            new(ClaimTypes.Name, cleanName),
            new(ClaimTypes.Role, selectedRole)
        };

        var identity = new ClaimsIdentity(claims, "Cookies");
        await HttpContext.SignInAsync("Cookies", new ClaimsPrincipal(identity));

        if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
        {
            return Redirect(returnUrl);
        }

        return RedirectToPage("/Requests/Index");
    }
}