using Microsoft.EntityFrameworkCore;

namespace SchoolAPI.Models;

public class SchoolDbContext : DbContext
{
    public SchoolDbContext(DbContextOptions<SchoolDbContext> options) : base(options) { }

    public DbSet<School> Schools { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<School>().HasData(
            new School
            {
                Id = 1,
                Name = "Eniso",
                Sections = "IA, GTE, GMP",
                Director = "Mohamed Ben Ahmed",
                Rating = 4.8,
                WebSite = "https://eniso.rnu.tn/"
            },
            new School
            {
                Id = 2,
                Name = "ISSATMH",
                Sections = "TIC, EEA",
                Director = "Mohamed Mansour",
                Rating = 4.2,
                WebSite = "https://issatmh.rnu.tn/"
            },
            new School
            {
                Id = 3,
                Name = "ISET Ksar Hellal",
                Sections = "MEC, Textille",
                Director = "Mohamed Trabelsi",
                Rating = 3.9,
                WebSite = null
            }
        );
    }
}
