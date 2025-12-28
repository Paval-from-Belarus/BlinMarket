using BlinMarket.Database;
using BlinMarket.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlinMarket.Pages.Events;

public class Delete(AppDbContext ctx) : PageModel
{
    [BindProperty]
    public Event? Event { get; set; }

    public async Task<IActionResult> OnGetAsync(long? id)
    {
        if (id == null) return RedirectToPage("Index");

        Event = await ctx.Events.FindAsync(id.Value);
        if (Event == null) return NotFound();

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(long? id)
    {
        if (id == null) return RedirectToPage("Index");

        var ev = await ctx.Events.FindAsync(id.Value);
        if (ev == null) return NotFound();

        ctx.Events.Remove(ev);
        await ctx.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}