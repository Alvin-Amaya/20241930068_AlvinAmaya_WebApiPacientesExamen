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
                entity.Property(e => e.id)
                    .HasColumnName("id")
                    .HasColumnType("INT");

                entity.Property(e => e.nombreCompleto)
                    .HasColumnName("nombrecompleto")
                    .HasColumnType("VARCHAR(500)");

                entity.Property(e => e.numeroIdentidad)
                    .HasColumnName('numeroidentidad')
                    .HasColumnType('VARCHAR(20)');

                entity.Property(e => e.fechaNacimiento)
                    .HasColumnName('fechanacimiento')
                    .HasColumnType('TIMESTAMP');

                entity.Property(e => e.telefono)
                    .HasColumnName('telefono')
                    .HasColumnType('VARCHAR(10)');

                entity.Property(e => e.activo)
                    .HasColumnName('activo')
                    .HasColumnType('bit');
            });
        }
    }
}
