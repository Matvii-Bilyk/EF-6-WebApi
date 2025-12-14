using Microsoft.EntityFrameworkCore;
using MyApp.WebApi.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Assignment> Assignments { get; set; }
    public DbSet<Student> Students { get; set; }
}
