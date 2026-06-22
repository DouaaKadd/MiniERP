using Microsoft.EntityFrameworkCore;
using MiniERP.Models;

namespace MiniERP.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Producte> Productes => Set<Producte>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Dades d'exemple inicials
        modelBuilder.Entity<Producte>().HasData(
            new Producte { Id = 1, Nom = "Teclat mecànic", Descripcio = "Teclat amb switches blaus", Preu = 49.90m, Stock = 25, DataAlta = new DateTime(2026, 1, 10) },
            new Producte { Id = 2, Nom = "Ratolí òptic", Descripcio = "Ratolí sense fil 1600 DPI", Preu = 19.95m, Stock = 60, DataAlta = new DateTime(2026, 1, 12) },
            new Producte { Id = 3, Nom = "Monitor 24\"", Descripcio = "Pantalla Full HD IPS", Preu = 129.00m, Stock = 8, DataAlta = new DateTime(2026, 2, 1) }
        );
    }
}
