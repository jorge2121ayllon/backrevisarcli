using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infraestructure.Data.Configuration
{
    public class FichaMedicaPediatricaConfiguration : IEntityTypeConfiguration<FichaMedicaPediatrica>
    {
        public void Configure(EntityTypeBuilder<FichaMedicaPediatrica> entity)
        {
            // Campos básicos
            entity.Property(e => e.TutorTexto)
                  .HasMaxLength(200)
                  .IsUnicode(false);

            entity.Property(e => e.Direccion)
                  .HasMaxLength(300)
                  .IsUnicode(false);

            entity.Property(e => e.Telf)
                  .HasMaxLength(50)
                  .IsUnicode(false);

            // Campos largos
            entity.Property(e => e.Motivo).HasColumnType("varchar(max)");
            entity.Property(e => e.Complicaciones).HasColumnType("varchar(max)");
            entity.Property(e => e.HospitalizacionPost).HasColumnType("varchar(max)");

            entity.Property(e => e.EnfermedadesPrevias).HasColumnType("varchar(max)");
            entity.Property(e => e.Hospitalizaciones).HasColumnType("varchar(max)");
            entity.Property(e => e.Cirugias).HasColumnType("varchar(max)");
            entity.Property(e => e.Alergias).HasColumnType("varchar(max)");
            entity.Property(e => e.TratamientosActuales).HasColumnType("varchar(max)");

            entity.Property(e => e.Conducta).HasColumnType("varchar(max)");

            entity.Property(e => e.EnfermedadesFamilia).HasColumnType("varchar(max)");
            entity.Property(e => e.PosturaControl).HasColumnType("varchar(max)");
            entity.Property(e => e.TonoMuscular).HasColumnType("varchar(max)");
            entity.Property(e => e.Reflejos).HasColumnType("varchar(max)");
            entity.Property(e => e.Fuerza).HasColumnType("varchar(max)");
            entity.Property(e => e.Coordinacion).HasColumnType("varchar(max)");
            entity.Property(e => e.Respiratoria).HasColumnType("varchar(max)");

            entity.Property(e => e.ActividadesDiaria).HasColumnType("varchar(max)");
            entity.Property(e => e.Escalas).HasColumnType("varchar(max)");

            entity.Property(e => e.Pronostico).HasColumnType("varchar(max)");
            entity.Property(e => e.Recomendaciones).HasColumnType("varchar(max)");

            // Fechas
            entity.Property(e => e.Date)
                  .HasColumnType("datetime")
                  .HasDefaultValueSql("(getdate())");

            // Relación con Consultas
            entity.HasOne(d => d.IdConsultaNavigation)
                  .WithMany(p => p.FichaMedicaPediatrica)
                  .HasForeignKey(d => d.IdConsulta)
                  .OnDelete(DeleteBehavior.ClientSetNull)
                  .HasConstraintName("FK_ficha_pediatrica_consulta");
        }
    }
}
