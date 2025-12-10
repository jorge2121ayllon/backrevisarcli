using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class VentaConfiguration : IEntityTypeConfiguration<Venta>
    {
        public void Configure(EntityTypeBuilder<Venta> builder)
        {
            builder.Property(e => e.Celular)
                   .HasMaxLength(50)
                   .IsUnicode(false);
            builder.Property(e => e.Nit)
                 .HasMaxLength(50)
                 .IsUnicode(false);


            builder.Property(e => e.Date).HasColumnType("datetime");

            builder.Property(e => e.DescuentoPrecio).HasColumnType("decimal(6, 2)");

            builder.Property(e => e.NombreCliente)
                .IsRequired()
                .HasMaxLength(100)
                .IsUnicode(false);
            builder.Property(e => e.Qr).HasColumnType("decimal(6, 2)");
            builder.Property(e => e.Efectivo).HasColumnType("decimal(6, 2)");
            builder.Property(e => e.Total).HasColumnType("decimal(6, 2)");

            builder.Property(e => e.Precio).HasColumnType("decimal(6, 2)");
          
        }
    }
}
