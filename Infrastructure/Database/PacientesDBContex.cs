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
                entity.ToTable("pacientes");
                entity.HasKey(e => e.id);
                entity.Property(e => e.id);
                entity.Property(e => e.nombreCompleto);
                entity.Property(e => e.numeroIdentidad);
                entity.Property(e => e.fechaNacimiento);
                entity.Property(e => e.telefono);
                entity.Property(e => e.activo);
            });
        }
    }
}
