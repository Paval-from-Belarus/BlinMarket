using BlinMarket.Database;
using BlinMarket.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace BlinMarket.Pages.Items;

public class IndexModel(AppDbContext ctx) : PageModel
{
    public IList<Item> Items { get; set; } = new List<Item>();

    public async Task OnGetAsync()
    {
        Items = await ctx.Items.ToListAsync();
    }
}