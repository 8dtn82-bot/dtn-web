using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Demeshkevich.UI.Areas.Admin.Pages;

[Authorize(Policy = "admin")]
public class DeleteModel : PageModel
{
    public IActionResult OnGet(int? id)
    {
        return RedirectToPage("./Index");
    }
}
