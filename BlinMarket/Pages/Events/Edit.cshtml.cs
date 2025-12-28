using BlinMarket.Database;
using BlinMarket.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlinMarket.Pages.Events;

public class Edit
(
    AppDbContext ctx
) : PageModel
{
    [BindProperty]
    public Event Event { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(long? id)
    {
        if (id == null) return RedirectToPage("Index");

        var ev = await ctx.Events.FindAsync(id.Value);
        if (ev == null) return NotFound();

        Event = ev;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var ev = await ctx.Events.FindAsync(Event.Id);
        if (ev == null) return NotFound();

        ev.Title = Event.Title;
        ev.Date = Event.Date;
        ev.Description = Event.Description;

        await ctx.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}