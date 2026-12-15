using Microsoft.EntityFrameworkCore;

namespace ProductHub.Infrastructure.Persistence;

public class ProductHubDbContext : DbContext
{
    public ProductHubDbContext(DbContextOptions<ProductHubDbContext> options)
        : base(options)
    {
    }
}