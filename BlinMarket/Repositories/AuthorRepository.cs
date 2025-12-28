using BlinMarket.Database;

namespace BlinMarket.Repositories;

public class AuthorRepository(ILogger<AuthorRepository> logger, AppDbContext ctx)
{
    private readonly ILogger<AuthorRepository> _logger = logger;
    private readonly AppDbContext _ctx = ctx;
    
    
    
}