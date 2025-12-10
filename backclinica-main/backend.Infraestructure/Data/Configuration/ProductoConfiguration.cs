using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class ProductoConfiguration : IEntityTypeConfiguration<Producto>
    {
        public void Configure(EntityTypeBuilder<Producto> builder)
        {
            builder.Property(e => e.Codigo)
                    .IsRequired()
                    .HasMaxLength(50)
                    .IsUnicode(false);

            builder.Property(e => e.CodigoInterno)
                   .HasMaxLength(50)
                   .IsUnicode(false);

            builder.Property(e => e.Date).HasColumnType("datetime");

            builder.Property(e => e.Descripcion)
                .HasMaxLength(300)
                .IsUnicode(false);

            builder.Property(e => e.FechaMovimiento).HasColumnType("datetime");

            builder.Property(e => e.Marca)
                .HasMaxLength(50)
                .IsUnicode(false);

            builder.Property(e => e.PrecioCompra).HasColumnType("decimal(6, 2)");

            builder.Property(e => e.PrecioVenta).HasColumnType("decimal(6, 2)");

            builder.Property(e => e.Unidad)
                .HasMaxLength(50)
                .IsUnicode(false);

            builder.HasOne(d => d.IdCategoriaNavigation)
                .WithMany(p => p.Producto)
                .HasForeignKey(d => d.IdCategoria)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_producto_categoria");
        }
    }
}
