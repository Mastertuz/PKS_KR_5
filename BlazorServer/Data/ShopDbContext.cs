using BlazorServer.Models;
using Microsoft.EntityFrameworkCore;

namespace BlazorServer.Data;

public class ShopDbContext(DbContextOptions<ShopDbContext> options) : DbContext(options)
{
    public DbSet<Product> Products => Set<Product>();
}
