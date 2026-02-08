using FitFileModifier.Data.Db;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
public class DataContext : DbContext {

    public DbSet<Token> Tokens { get; set; }
    
    public DataContext(DbContextOptions options) : base(options) { }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder) { 
        modelBuilder.Entity<Token>().HasKey(e => e.TokenId); 
     
    }
}