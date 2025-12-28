using BlinMarket.Database;
using BlinMarket.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BlinMarket.Pages.Items;

public class Edit(AppDbContext context) : PageModel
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

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        context.Attach(Item!).State = EntityState.Modified;

        try
        {
            await context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!ItemExists(Item!.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("/items/index");
    }

    private bool ItemExists(int id)
    {
        return context.Items.Any(e => e.Id == id);
    }
}