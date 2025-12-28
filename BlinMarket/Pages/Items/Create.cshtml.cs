using BlinMarket.Database;
using BlinMarket.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlinMarket.Pages.Items;

public class Create(AppDbContext context) : PageModel
{
    [BindProperty] public Item Item { get; set; } = null!;

    public IActionResult OnGet()
    {
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        context.Items.Add(Item);
        await context.SaveChangesAsync();

        return RedirectToPage("/items/index");
    }
}