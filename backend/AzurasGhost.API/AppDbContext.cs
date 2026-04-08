using AzurasGhost.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AzurasGhost.API;

public class AppDbContext : DbContext {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    public DbSet<Thought> Thoughts { get; set; }
    public DbSet<Song> Songs { get; set; }
}