using Microsoft.EntityFrameworkCore;
using MoveActivity.Data.Model;

namespace MoveActivity.Data;

public class AppDbContext : DbContext
{
    public static string FileName { get; set; }
    
    public DbSet<Record> Records { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite($"Data Source = {FileName}"); 
        base.OnConfiguring(options);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Record>().HasKey(r => r.FileName); 
    }
}