using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infraestructure.Data.Configuration
{
    public class ConsultaServiciosConfiguration : IEntityTypeConfiguration<ConsultaServicio>
    {
        public void Configure(EntityTypeBuilder<ConsultaServicio> entity)
        {
            entity.ToTable("ConsultaServicios");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Cantidad)
                .HasDefaultValue(1)
                .IsRequired();

            entity.Property(e => e.CostoUnitario)
                .HasColumnType("decimal(10, 2)")
                .IsRequired();

            // Campo calculado opcional si no lo manejas directamente en C#
            // entity.Ignore(e => e.Subtotal);

            entity.HasOne(d => d.Consulta)
                .WithMany(p => p.ConsultaServicios)
                .HasForeignKey(d => d.IdConsulta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_consulta_servicio_consulta");

            entity.HasOne(d => d.Servicio)
                .WithMany(p => p.ConsultaServicios)
                .HasForeignKey(d => d.IdServicio)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_consulta_servicio_servicio");
        }
    }
}
