using BlinMarket.Database;
using BlinMarket.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BlinMarket.Pages.Events;

public class Index(AppDbContext ctx) : PageModel
{
    public bool IsAdmin => true;
    public IList<Event> Events { get; set; } = [];

    public async Task OnGetAsync()
    {
        Events = await ctx.Events.ToListAsync();
    }
}