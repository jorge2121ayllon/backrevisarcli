using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class DetalleCompraConfiguration : IEntityTypeConfiguration<DetalleCompra>
    {
        public void Configure(EntityTypeBuilder<DetalleCompra> builder)
        {
            builder.Property(e => e.Date).HasColumnType("datetime");

            builder.Property(e => e.SubTotal).HasColumnType("decimal(6, 2)");

            builder.HasOne(d => d.IdCompraNavigation)
                .WithMany(p => p.DetalleCompra)
                .HasForeignKey(d => d.IdCompra)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_compra_detalleCompra");

            builder.HasOne(d => d.IdProductoNavigation)
                .WithMany(p => p.DetalleCompra)
                .HasForeignKey(d => d.IdProducto)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_detalleCompra_producto");
        }
    }
}
