using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class RecetaDetallesConfiguration : IEntityTypeConfiguration<RecetaDetalles>
    {
        public void Configure(EntityTypeBuilder<RecetaDetalles> entity)
        {
            entity.Property(e => e.Cantidad)
                    .HasMaxLength(50)
                    .IsUnicode(false);

            entity.Property(e => e.Date)
                .HasColumnType("datetime")
                .HasDefaultValueSql("(getdate())");

            entity.Property(e => e.Indicaciones).HasColumnType("text");

            entity.Property(e => e.NombreProducto)
                .HasMaxLength(150)
                .IsUnicode(false);

            entity.HasOne(d => d.IdRecetaNavigation)
                .WithMany(p => p.RecetaDetalles)
                .HasForeignKey(d => d.IdReceta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_recetadetalles_receta");
        }
    }
}
