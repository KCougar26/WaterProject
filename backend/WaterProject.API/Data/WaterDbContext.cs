using Microsoft.EntityFrameworkCore;
// Make sure to import the namespace where your 'Project' class lives!
// using WaterProject.API.Models; 

namespace WaterProject.API.Data;

public class WaterDbContext : DbContext
{
    // FIX: Moved the ')' to the correct side of the '>'
    public WaterDbContext(DbContextOptions<WaterDbContext> options) : base(options)
    {
    }

    public DbSet<Project> Projects { get; set; }
}