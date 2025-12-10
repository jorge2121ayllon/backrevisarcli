using backend.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace backend.Infraestructure.Data.Configuration
{
    public class ReciboConfiguration : IEntityTypeConfiguration<Recibo>
    {
        public void Configure(EntityTypeBuilder<Recibo> entity)
        {
            entity.Property(e => e.Cliente)
                   .HasMaxLength(50)
                   .IsUnicode(false);

            entity.Property(e => e.Date).HasColumnType("datetime");

            entity.Property(e => e.Descripcion)
                .HasColumnName("descripcion")
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Total).HasColumnType("decimal(6, 2)");

            entity.HasOne(d => d.IdVentaNavigation)
                .WithMany(p => p.Recibos)//se puso recibos porque ya hay en la entidad una varible con el nombre de recibo
                .HasForeignKey(d => d.IdVenta)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_venta_recibo");
        }
    }
}
