using AgenciaTurismo.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Data;

public class AgenciaTurismoDbContext : IdentityDbContext
{
    public DbSet<Cliente> Clientes { get; set; }
    public DbSet<Destino> Destinos { get; set; }
    public DbSet<PacoteTuristico> PacoteTuristicos { get; set; }
    public DbSet<Reserva> Reservas { get; set; }
    
    public AgenciaTurismoDbContext(DbContextOptions<AgenciaTurismoDbContext> options) : base(options) {}

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Reserva>()
            .HasOne(r => r.Cliente)
            .WithMany(c => c.Reservas)
            .HasForeignKey(r => r.ClienteId);

        modelBuilder.Entity<Reserva>()
            .HasIndex(r => new { r.ClienteId, r.PacoteTuristicoId, r.DataReserva }).IsUnique();
        base.OnModelCreating(modelBuilder);
    }
}