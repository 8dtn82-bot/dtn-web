using Microsoft.EntityFrameworkCore;
using Demeshkevich.Domain.Entities;

namespace Demeshkevich.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Dish> Dishes { get; set; }
    public DbSet<Category> Categories { get; set; }
}
