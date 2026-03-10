using GameStore.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameStore.Data;

public class BalneoContext(DbContextOptions<BalneoContext> options) : DbContext(options)
{
    public DbSet<Foglalasok> Foglalasok => Set<Foglalasok>();
    public DbSet<Foglaloi_adatok> Foglaloi_adatok => Set<Foglaloi_adatok>();
    public DbSet<Szoba> Szoba => Set<Szoba>();
    
}
