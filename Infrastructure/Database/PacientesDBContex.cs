using _20241930068_AlvinAmaya_WebApiPacientesExamen.Entities;
using Microsoft.EntityFrameworkCore;

namespace _20241930068_AlvinAmaya_WebApiPacientesExamen.Infrastructure.Database
{
    public class PacientesDBContex : DbContext
    {
        public PacientesDBContex(DbContextOptions options) : base(options) {}

        public DbSet<Paciente> Pacientes => Set<Paciente>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Paciente>(entity =>
            {
                //entity.ToTable("Pacientes");
                entity.HasKey(e => e.id);
                entity.Property(e => e.id);
                entity.Property(e => e.nombreCompleto).IsRequired();
                entity.Property(e => e.numeroIdentidad).IsRequired();
                entity.Property(e => e.fechaNacimiento).IsRequired();
                entity.Property(e => e.telefono).IsRequired();
                entity.Property(e => e.activo).IsRequired();
            });
        }
    }
}
