using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infraestructure.Data.Configuration
{
    public class ConsultasConfiguration : IEntityTypeConfiguration<Consultas>
    {
        public void Configure(EntityTypeBuilder<Consultas> entity)
        {
            entity.ToTable("Consultas");

            // Índice
            entity.HasIndex(e => new { e.FechaConsulta, e.IdDoctor })
                  .HasName("IX_Consultas_Fecha_Doctor");

            // Propiedades base
            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Erased)
                .HasDefaultValue(false);

            // Propiedades específicas
            entity.Property(e => e.Descuento)
                .HasColumnType("decimal(10, 2)");

            entity.Property(e => e.Estado)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.Proceso)
                .HasMaxLength(50)
                .IsUnicode(false);

            entity.Property(e => e.FechaConsulta)
                .HasColumnType("date");

            entity.Property(e => e.HoraConsulta)
                .HasColumnType("time(7)");

            // Relaciones
            entity.HasOne(d => d.IdPacienteNavigation)
                .WithMany(p => p.Consultas)
                .HasForeignKey(d => d.IdPaciente)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_consultas_paciente");

            entity.HasOne(d => d.IdDoctorNavigation)
                .WithMany(p => p.Consultas)
                .HasForeignKey(d => d.IdDoctor)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_consultas_doctor");

            entity.HasOne(d => d.IdEspecialidadNavigation)
                .WithMany(p => p.Consultas)
                .HasForeignKey(d => d.IdEspecialidad)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_consultas_especialidad");

            entity.HasOne(d => d.IdRecepcionistaNavigation)
                .WithMany(p => p.Consultas)
                .HasForeignKey(d => d.IdRecepcionista)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_consultas_recepcionista");
        }
    }
}
