using BlinMarket.Database;
using BlinMarket.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlinMarket.Pages.Items;

public class Delete(AppDbContext context) : PageModel
{
    [BindProperty] public Item? Item { get; set; }

    public async Task<IActionResult> OnGetAsync(int id)
    {
        Item = await context.Items.FindAsync(id);

        if (Item == null)
        {
            return NotFound();
        }

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int id)
    {
        Item = await context.Items.FindAsync(id);

        if (Item == null) return RedirectToPage("/items/index");

        context.Items.Remove(Item);
        await context.SaveChangesAsync();

        return RedirectToPage("/items/index");
    }
}