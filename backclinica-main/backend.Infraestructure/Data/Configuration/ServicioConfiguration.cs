using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace backend.Infraestructure.Data.Configuration
{
    public class ServiciosConfiguration : IEntityTypeConfiguration<Servicio>
    {
        public void Configure(EntityTypeBuilder<Servicio> entity)
        {
            entity.ToTable("Servicios");

            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Descripcion)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.Property(e => e.Costo)
                .HasColumnType("decimal(10, 2)")
                .IsRequired();

            // Enfermeria nullable con default 0
            entity.Property(e => e.Enfermeria)
                .HasDefaultValue(false)
                .IsRequired(false); // <-- importante

            entity.Property(e => e.Erased)
                .HasDefaultValue(false);

            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");
        }
    }
}
