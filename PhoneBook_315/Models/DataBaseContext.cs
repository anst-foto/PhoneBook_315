using Microsoft.EntityFrameworkCore;

namespace PhoneBook_315.Models;

public class DataBaseContext : DbContext
{
    public DbSet<Person> Persons { get; set; }
    public DbSet<Phone> Phones { get; set; }

    public DataBaseContext() : base()
    {
        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        const string connectionString = "Host=localhost;Port=5432;Database=PhoneBook;Username=postgres;Password=1234";
        optionsBuilder.UseNpgsql(connectionString);
    }
}