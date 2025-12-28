using BlinMarket.Database;
using BlinMarket.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BlinMarket.Pages.Events;

public class Create(AppDbContext ctx) : PageModel
{
    [BindProperty] public Event Event { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        ctx.Events.Add(Event);
        await ctx.SaveChangesAsync();

        return RedirectToPage("Index");
    }
}