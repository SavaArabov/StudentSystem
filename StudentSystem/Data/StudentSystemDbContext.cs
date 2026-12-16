using Microsoft.EntityFrameworkCore;

namespace StudentSystem.Data;

public class StudentSystemDbContext : DbContext
{

    public StudentSystemDbContext()
    {
        
    }
    public StudentSystemDbContext(DbContextOptions<StudentSystemDbContext> options)
        : base(options)
    {
        
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<HomeWork> HomeWorks { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Resource> Resources { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if(!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlServer("Data Source=localhost,1433;Persist Security Info=True;Database=BoardGame;User ID=sa;Password=Strong!Password123;Pooling=False;MultipleActiveResultSets=False;Encrypt=True;TrustServerCertificate=True;Application Name=\"SQL Server Management Studio\";Command Timeout=0");
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<Student>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.Students);

        builder.Entity<Student>()
            .HasMany(s => s.Homeworks)
            .WithOne(h => h.Student);

        builder.Entity<Course>()
            .HasMany(c => c.Homeworks)
            .WithOne(h => h.Course);

        builder.Entity<Course>()
            .HasMany(c => c.Resources)
            .WithOne(r => r.Course);
    }




}