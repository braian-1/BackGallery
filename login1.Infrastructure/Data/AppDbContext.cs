using login1.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace login.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }
    
    public DbSet<User> Users { get; set; }
    public DbSet<Image> Images { get; set; }
}